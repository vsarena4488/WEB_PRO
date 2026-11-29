using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_TourSchedules : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTourFilter();
            LoadSchedules();
        }
    }

    private void LoadTourFilter()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT TourId, TourName FROM [dbo].[Tours] ORDER BY TourName");
            ddlTourFilter.Items.Clear();
            ddlTourFilter.Items.Add(new ListItem("Filter by Tour Package...", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlTourFilter.Items.Add(new ListItem(r["TourName"].ToString(), r["TourId"].ToString()));
            }
        }
        catch
        {
        }
    }

    public void LoadSchedules()
    {
        try
        {
            string search = txtScheduleSearch.Text.Trim();
            string tourId = ddlTourFilter.SelectedValue;
            string status = ddlScheduleStatus.SelectedValue;

            string query = @"SELECT ts.[ScheduleId], ts.[TourId], ts.[DepartureDate], ts.[ReturnDate],
                                    ts.[TotalSeats], ts.[AvailableSeats], ts.[PriceOverride], ts.[Status],
                                    t.[TourName], t.[Location], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage]
                             FROM [dbo].[TourSchedules] ts
                             JOIN [dbo].[Tours] t ON ts.[TourId] = t.[TourId]
                             WHERE 1=1 ";

            System.Collections.Generic.List<SqlParameter> pList = new System.Collections.Generic.List<SqlParameter>();

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (t.[TourName] LIKE '%' + @Search + '%' OR t.[Location] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }
            if (!string.IsNullOrEmpty(tourId))
            {
                query += " AND ts.[TourId] = @TourId ";
                pList.Add(new SqlParameter("@TourId", Convert.ToInt32(tourId)));
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND ts.[Status] = @Status ";
                pList.Add(new SqlParameter("@Status", status));
            }

            query += " ORDER BY ts.[DepartureDate] ASC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptSchedules.DataSource = dt;
                rptSchedules.DataBind();
                pnlNoSchedules.Visible = false;
                lblScheduleCount.Text = "Showing " + dt.Rows.Count + " schedule" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptSchedules.DataSource = null;
                rptSchedules.DataBind();
                pnlNoSchedules.Visible = true;
                lblScheduleCount.Text = "Showing 0 schedules";
            }
        }
        catch (Exception ex)
        {
            pnlNoSchedules.Visible = true;
            lblScheduleCount.Text = "Error: " + ex.Message;
        }
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadSchedules();
    }

    protected void rptSchedules_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int scheduleId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "DeleteSchedule")
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[TourSchedules] WHERE [ScheduleId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", scheduleId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Schedule', 'Schedule Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted Schedule ID: " + scheduleId) });

                LoadSchedules();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete schedule: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "ToggleStatus")
        {
            try
            {
                string sql = @"UPDATE [dbo].[TourSchedules] 
                    SET [Status] = CASE 
                        WHEN [Status] = 'Upcoming' THEN 'Ongoing'
                        WHEN [Status] = 'Ongoing' THEN 'Completed'
                        ELSE 'Upcoming' END
                    WHERE [ScheduleId] = @Id";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@Id", scheduleId) });

                LoadSchedules();
            }
            catch
            {
            }
        }
    }

    public string FormatScheduleDates(object depObj, object retObj)
    {
        if (depObj != null && depObj != DBNull.Value && retObj != null && retObj != DBNull.Value)
        {
            DateTime dep = Convert.ToDateTime(depObj);
            DateTime ret = Convert.ToDateTime(retObj);
            return dep.ToString("dd MMM yyyy") + " &ndash; " + ret.ToString("dd MMM yyyy");
        }
        return "-";
    }

    public string GetStatusBadgeClass(object statusObj)
    {
        if (statusObj == null) return "status-badge-upcoming";
        string s = statusObj.ToString().ToLower();
        if (s.Contains("ongo")) return "status-badge-ongoing";
        if (s.Contains("comp")) return "status-badge-completed";
        return "status-badge-upcoming";
    }
}
