using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Tours : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCategories();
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

    public void LoadTours()
    {
        try
        {
            string search = txtTourSearch.Text.Trim();
            string catId = ddlCategory.SelectedValue;
            string status = ddlStatus.SelectedValue;

            string query = @"SELECT t.[TourId], t.[TourName], t.[Location], t.[Duration], t.[BasePrice], 
                                    t.[Description], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage],
                                    t.[Status], c.[CategoryName]
                             FROM [dbo].[Tours] t
                             LEFT JOIN [dbo].[Categories] c ON t.[CategoryId] = c.[CategoryId]
                             WHERE 1=1 ";

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (t.[TourName] LIKE '%' + @Search + '%' OR t.[Location] LIKE '%' + @Search + '%') ";
            }
            if (!string.IsNullOrEmpty(catId))
            {
                query += " AND t.[CategoryId] = @CategoryId ";
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND t.[Status] = @Status ";
            }

            query += " ORDER BY t.[TourId] DESC";

            SqlCommand cmd = new SqlCommand();
            System.Collections.Generic.List<SqlParameter> pList = new System.Collections.Generic.List<SqlParameter>();
            if (!string.IsNullOrEmpty(search)) pList.Add(new SqlParameter("@Search", search));
            if (!string.IsNullOrEmpty(catId)) pList.Add(new SqlParameter("@CategoryId", Convert.ToInt32(catId)));
            if (!string.IsNullOrEmpty(status)) pList.Add(new SqlParameter("@Status", status));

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

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadTours();
    }

    protected void rptTours_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int tourId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ToggleStatus")
        {
            try
            {
                string sql = "UPDATE [dbo].[Tours] SET [Status] = CASE WHEN [Status] = 'Active' THEN 'Inactive' ELSE 'Active' END WHERE [TourId] = @TourId";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@TourId", tourId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Tour', 'Status Changed', @Desc, 'blue', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Toggled status for Tour ID: " + tourId) });

                LoadTours();
            }
            catch
            {
            }
        }
        else if (e.CommandName == "DeleteTour")
        {
            try
            {
                string sql = "DELETE FROM [dbo].[Tours] WHERE [TourId] = @TourId";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@TourId", tourId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Tour', 'Tour Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted Tour ID: " + tourId) });

                LoadTours();
            }
            catch (Exception ex)
            {
                // Can't delete if referenced by foreign key
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete tour: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }

    public string GetCleanOverview(object descObj)
    {
        if (descObj != null && descObj != DBNull.Value && !string.IsNullOrEmpty(descObj.ToString()))
        {
            return descObj.ToString().Replace("\"", "&quot;").Replace("\'", "&#39;");
        }
        return "Complete travel itinerary with luxury stays and sightseeing.";
    }
}
