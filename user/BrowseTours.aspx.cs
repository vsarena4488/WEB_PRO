using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_BrowseTours : System.Web.UI.Page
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
            LoadCategories();
            LoadDestinations();

            if (Request.QueryString["q"] != null)
            {
                txtSearch.Text = Request.QueryString["q"];
            }

            LoadTours();
        }
    }

    private void LoadCategories()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT CategoryId, CategoryName FROM [dbo].[Categories] ORDER BY CategoryName");
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All Categories", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlCategory.Items.Add(new ListItem(r["CategoryName"].ToString(), r["CategoryId"].ToString()));
            }
        }
        catch
        {
        }
    }

    private void LoadDestinations()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT DISTINCT Location FROM [dbo].[Tours] WHERE Status = 'Active' ORDER BY Location");
            ddlDestination.Items.Clear();
            ddlDestination.Items.Add(new ListItem("All Destinations", ""));
            foreach (DataRow r in dt.Rows)
            {
                if (r["Location"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Location"].ToString()))
                {
                    string loc = r["Location"].ToString().Trim();
                    ddlDestination.Items.Add(new ListItem(loc, loc));
                }
            }
        }
        catch
        {
        }
    }

    public void LoadTours()
    {
        try
        {
            string search = txtSearch.Text.Trim();
            string destination = ddlDestination.SelectedValue;
            string priceFilter = ddlPrice.SelectedValue;
            string durationFilter = ddlDuration.SelectedValue;
            string categoryFilter = ddlCategory.SelectedValue;

            string query = @"SELECT t.[TourId], t.[CategoryId], t.[TourName], t.[Location], t.[Duration], t.[BasePrice], t.[Description],
                                    ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage],
                                    c.[CategoryName],
                                    (CASE WHEN EXISTS (SELECT 1 FROM [dbo].[Wishlist] w WHERE w.[TourId] = t.[TourId] AND w.[UserId] = @UserId) THEN 1 ELSE 0 END) AS [IsInWishlist]
                             FROM [dbo].[Tours] t
                             LEFT JOIN [dbo].[Categories] c ON t.[CategoryId] = c.[CategoryId]
                             WHERE t.[Status] = 'Active' ";

            List<SqlParameter> pList = new List<SqlParameter>();
            pList.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = CurrentUserId });

            if (!string.IsNullOrEmpty(search))
            {
                query += @" AND (t.[TourName] LIKE '%' + @Search + '%' 
                             OR t.[Location] LIKE '%' + @Search + '%' 
                             OR t.[Description] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }

            if (!string.IsNullOrEmpty(destination))
            {
                query += " AND t.[Location] = @Destination ";
                pList.Add(new SqlParameter("@Destination", destination));
            }

            if (!string.IsNullOrEmpty(categoryFilter))
            {
                query += " AND t.[CategoryId] = @CategoryId ";
                pList.Add(new SqlParameter("@CategoryId", Convert.ToInt32(categoryFilter)));
            }

            if (priceFilter == "1")
            {
                query += " AND t.[BasePrice] < 10000 ";
            }
            else if (priceFilter == "2")
            {
                query += " AND t.[BasePrice] >= 10000 AND t.[BasePrice] <= 20000 ";
            }
            else if (priceFilter == "3")
            {
                query += " AND t.[BasePrice] > 20000 ";
            }

            if (durationFilter == "short")
            {
                query += " AND (t.[Duration] LIKE '%3%' OR t.[Duration] LIKE '%4%') ";
            }
            else if (durationFilter == "medium")
            {
                query += " AND (t.[Duration] LIKE '%5%' OR t.[Duration] LIKE '%6%') ";
            }
            else if (durationFilter == "long")
            {
                query += " AND (t.[Duration] LIKE '%7%' OR t.[Duration] LIKE '%8%' OR t.[Duration] LIKE '%9%' OR t.[Duration] LIKE '%10%') ";
            }

            query += " ORDER BY t.[TourId] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptTours.DataSource = dt;
                rptTours.DataBind();
                pnlNoTours.Visible = false;
                lblTourCount.Text = "Showing " + dt.Rows.Count + " tour" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptTours.DataSource = null;
                rptTours.DataBind();
                pnlNoTours.Visible = true;
                lblTourCount.Text = "Showing 0 tours";
            }
        }
        catch (Exception ex)
        {
            pnlNoTours.Visible = true;
            lblTourCount.Text = "Error: " + ex.Message;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        LoadTours();
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadTours();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        ddlDestination.SelectedIndex = 0;
        ddlPrice.SelectedIndex = 0;
        ddlDuration.SelectedIndex = 0;
        ddlCategory.SelectedIndex = 0;
        LoadTours();
    }

    protected void rptTours_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "ToggleWishlist")
        {
            int tourId = Convert.ToInt32(e.CommandArgument);
            int uid = CurrentUserId;
            if (uid <= 0) return;

            try
            {
                object exists = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM [dbo].[Wishlist] WHERE [UserId] = @UserId AND [TourId] = @TourId",
                    new SqlParameter[] {
                        new SqlParameter("@UserId", uid),
                        new SqlParameter("@TourId", tourId)
                    });

                if (exists != null && Convert.ToInt32(exists) > 0)
                {
                    DbHelper.ExecuteNonQuery(
                        "DELETE FROM [dbo].[Wishlist] WHERE [UserId] = @UserId AND [TourId] = @TourId",
                        new SqlParameter[] {
                            new SqlParameter("@UserId", uid),
                            new SqlParameter("@TourId", tourId)
                        });
                }
                else
                {
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO [dbo].[Wishlist] ([UserId], [TourId], [AddedAt]) VALUES (@UserId, @TourId, GETDATE())",
                        new SqlParameter[] {
                            new SqlParameter("@UserId", uid),
                            new SqlParameter("@TourId", tourId)
                        });
                }

                LoadTours();
            }
            catch
            {
            }
        }
    }
}
