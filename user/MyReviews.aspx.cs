using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_MyReviews : System.Web.UI.Page
{
    private int CurrentUserId
    {
        get
        {
            if (Session["UserId"] != null && int.TryParse(Session["UserId"].ToString(), out int uid))
            {
                return uid;
            }
            return 0;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
        {
            LoadTourDropdown();
            LoadReviews();
        }
    }

    private void LoadTourDropdown()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT TourId, TourName FROM [dbo].[Tours] WHERE Status = 'Active' ORDER BY TourName");
            ddlReviewTour.Items.Clear();
            ddlReviewTour.Items.Add(new ListItem("Select Tour to Review...", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlReviewTour.Items.Add(new ListItem(r["TourName"].ToString(), r["TourId"].ToString()));
            }
        }
        catch
        {
        }
    }

    private void LoadReviews()
    {
        int uid = CurrentUserId;
        if (uid <= 0) return;

        try
        {
            // 1. Submitted reviews strictly for logged-in user
            string submittedQuery = @"SELECT r.[ReviewId], r.[TourId], r.[Rating], r.[Comment], r.[Status], r.[CreatedAt],
                                             t.[TourName], t.[Location], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage]
                                      FROM [dbo].[Reviews] r
                                      JOIN [dbo].[Tours] t ON r.[TourId] = t.[TourId]
                                      WHERE r.[UserId] = @UserId
                                      ORDER BY r.[ReviewId] DESC";

            SqlParameter[] p1 = { new SqlParameter("@UserId", SqlDbType.Int) { Value = uid } };
            DataTable dtSubmitted = DbHelper.ExecuteDataTable(submittedQuery, p1);

            lblSubmittedTabCount.Text = "Submitted (" + dtSubmitted.Rows.Count + ")";

            if (dtSubmitted.Rows.Count > 0)
            {
                rptSubmittedReviews.DataSource = dtSubmitted;
                rptSubmittedReviews.DataBind();
                pnlNoSubmitted.Visible = false;
            }
            else
            {
                rptSubmittedReviews.DataSource = null;
                rptSubmittedReviews.DataBind();
                pnlNoSubmitted.Visible = true;
            }

            // 2. Pending reviews (Booked tours not yet reviewed by user)
            string pendingQuery = @"SELECT DISTINCT b.[TourId], t.[TourName], t.[Location], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage]
                                   FROM [dbo].[Bookings] b
                                   JOIN [dbo].[Tours] t ON b.[TourId] = t.[TourId]
                                   WHERE b.[UserId] = @UserId 
                                     AND b.[TourId] NOT IN (SELECT r.[TourId] FROM [dbo].[Reviews] r WHERE r.[UserId] = @UserId)";

            SqlParameter[] p2 = { new SqlParameter("@UserId", SqlDbType.Int) { Value = uid } };
            DataTable dtPending = DbHelper.ExecuteDataTable(pendingQuery, p2);

            lblPendingTabCount.Text = "To Review (" + dtPending.Rows.Count + ")";
            lblPendingSectionCount.Text = "(" + dtPending.Rows.Count + ")";

            if (dtPending.Rows.Count > 0)
            {
                rptPendingReviews.DataSource = dtPending;
                rptPendingReviews.DataBind();
                pnlPendingSection.Visible = true;
            }
            else
            {
                rptPendingReviews.DataSource = null;
                rptPendingReviews.DataBind();
                pnlPendingSection.Visible = false;
            }
        }
        catch
        {
        }
    }

    protected void rptSubmittedReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteReview")
        {
            int reviewId = Convert.ToInt32(e.CommandArgument);
            int uid = CurrentUserId;
            if (uid <= 0) return;

            try
            {
                // Strict isolation: only delete if ReviewId belongs to this UserId
                DbHelper.ExecuteNonQuery(
                    "DELETE FROM [dbo].[Reviews] WHERE [ReviewId] = @ReviewId AND [UserId] = @UserId",
                    new SqlParameter[] {
                        new SqlParameter("@ReviewId", reviewId),
                        new SqlParameter("@UserId", uid)
                    });

                LoadReviews();
            }
            catch
            {
            }
        }
    }

    protected void rptPendingReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "WriteReview")
        {
            string tourId = e.CommandArgument.ToString();
            if (ddlReviewTour.Items.FindByValue(tourId) != null)
            {
                ddlReviewTour.SelectedValue = tourId;
            }
            pnlWriteReviewModal.Visible = true;
        }
    }

    protected void btnOpenWriteModal_Click(object sender, EventArgs e)
    {
        pnlWriteReviewModal.Visible = true;
    }

    protected void btnCloseModal_Click(object sender, EventArgs e)
    {
        pnlWriteReviewModal.Visible = false;
    }

    protected void btnSubmitReview_Click(object sender, EventArgs e)
    {
        int uid = CurrentUserId;
        if (uid <= 0) return;

        if (string.IsNullOrEmpty(ddlReviewTour.SelectedValue))
        {
            lblReviewError.Text = "Please select a tour package to review.";
            return;
        }

        int tourId = Convert.ToInt32(ddlReviewTour.SelectedValue);
        int rating = Convert.ToInt32(ddlRating.SelectedValue);
        string comment = txtReviewComment.Text.Trim();

        if (string.IsNullOrEmpty(comment))
        {
            lblReviewError.Text = "Please write a comment sharing your experience.";
            return;
        }

        try
        {
            string sql = @"INSERT INTO [dbo].[Reviews] ([TourId], [UserId], [Rating], [Comment], [Status], [CreatedAt])
                           VALUES (@TourId, @UserId, @Rating, @Comment, 'Approved', GETDATE())";

            DbHelper.ExecuteNonQuery(sql, new SqlParameter[] {
                new SqlParameter("@TourId", tourId),
                new SqlParameter("@UserId", uid),
                new SqlParameter("@Rating", rating),
                new SqlParameter("@Comment", comment)
            });

            pnlWriteReviewModal.Visible = false;
            txtReviewComment.Text = "";
            lblReviewError.Text = "";

            LoadReviews();
        }
        catch (Exception ex)
        {
            lblReviewError.Text = "Error submitting review: " + ex.Message;
        }
    }

    public string RenderStars(object ratingObj)
    {
        int rating = ratingObj != null && ratingObj != DBNull.Value ? Convert.ToInt32(ratingObj) : 5;
        StringBuilder sb = new StringBuilder();
        for (int i = 1; i <= 5; i++)
        {
            if (i <= rating)
            {
                sb.Append("<i class=\"fas fa-star\" style=\"color: #f59e0b; margin-right: 2px;\"></i>");
            }
            else
            {
                sb.Append("<i class=\"far fa-star\" style=\"color: #cbd5e1; margin-right: 2px;\"></i>");
            }
        }
        return sb.ToString();
    }
}
