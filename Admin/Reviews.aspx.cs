using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Reviews : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadReviews();
        }
    }

    public void LoadReviews()
    {
        try
        {
            string search = txtReviewSearch.Text.Trim();
            string rating = ddlRatingFilter.SelectedValue;
            string status = ddlReviewStatus.SelectedValue;

            string query = @"SELECT r.[ReviewId], r.[TourId], r.[UserId], r.[Rating], r.[Comment], r.[Status], r.[CreatedAt],
                                    t.[TourName], t.[Location], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage],
                                    u.[FullName], u.[Email]
                             FROM [dbo].[Reviews] r
                             JOIN [dbo].[Tours] t ON r.[TourId] = t.[TourId]
                             JOIN [dbo].[Users] u ON r.[UserId] = u.[UserId]
                             WHERE 1=1 ";

            List<SqlParameter> pList = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(search))
            {
                query += @" AND (u.[FullName] LIKE '%' + @Search + '%' 
                             OR t.[TourName] LIKE '%' + @Search + '%' 
                             OR r.[Comment] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }
            if (!string.IsNullOrEmpty(rating))
            {
                int rVal = Convert.ToInt32(rating);
                if (rVal == 3)
                {
                    query += " AND r.[Rating] <= 3 ";
                }
                else
                {
                    query += " AND r.[Rating] = @Rating ";
                    pList.Add(new SqlParameter("@Rating", rVal));
                }
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND r.[Status] = @Status ";
                pList.Add(new SqlParameter("@Status", status));
            }

            query += " ORDER BY r.[CreatedAt] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptReviews.DataSource = dt;
                rptReviews.DataBind();
                pnlNoReviews.Visible = false;
                lblReviewCount.Text = "Showing " + dt.Rows.Count + " review" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptReviews.DataSource = null;
                rptReviews.DataBind();
                pnlNoReviews.Visible = true;
                lblReviewCount.Text = "Showing 0 reviews";
            }
        }
        catch (Exception ex)
        {
            pnlNoReviews.Visible = true;
            lblReviewCount.Text = "Error: " + ex.Message;
        }
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadReviews();
    }

    protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int reviewId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ApproveReview")
        {
            try
            {
                DbHelper.ExecuteNonQuery("UPDATE [dbo].[Reviews] SET [Status] = 'Approved' WHERE [ReviewId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", reviewId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Review', 'Review Approved', @Desc, 'green', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Approved Review ID: " + reviewId) });

                LoadReviews();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not approve review: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "HideReview")
        {
            try
            {
                DbHelper.ExecuteNonQuery("UPDATE [dbo].[Reviews] SET [Status] = 'Hidden' WHERE [ReviewId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", reviewId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Review', 'Review Hidden', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Hidden Review ID: " + reviewId) });

                LoadReviews();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not hide review: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "DeleteReview")
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Reviews] WHERE [ReviewId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", reviewId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Review', 'Review Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted Review ID: " + reviewId) });

                LoadReviews();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete review: " + ex.Message.Replace("'", "") + "');", true);
            }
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
                sb.Append("<i class=\"fas fa-star star-gold\"></i>");
            }
            else
            {
                sb.Append("<i class=\"far fa-star star-gray\"></i>");
            }
        }
        return sb.ToString();
    }

    public string GetStatusClass(object statusObj)
    {
        string s = statusObj != null ? statusObj.ToString().ToLower() : "";
        if (s == "approved") return "status-badge-approved";
        if (s == "hidden" || s == "rejected") return "status-badge-hidden";
        return "status-badge-pending";
    }
}
