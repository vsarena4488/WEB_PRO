using System;
using System.Data;
using System.Web.UI;

public partial class Admin_Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadStats();
            LoadRecentUsers();
            LoadRecentBookings();
        }
    }

    private void LoadStats()
    {
        try
        {
            object users = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM [dbo].[Users]");
            if (users != null && users != DBNull.Value)
            {
                lblTotalUsers.Text = Convert.ToInt32(users).ToString("N0");
            }

            object tours = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM [dbo].[Tours] WHERE [Status] = 'Active'");
            if (tours != null && tours != DBNull.Value)
            {
                lblActiveTours.Text = Convert.ToInt32(tours).ToString("N0");
            }

            object bookings = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM [dbo].[Bookings]");
            if (bookings != null && bookings != DBNull.Value)
            {
                lblTotalBookings.Text = Convert.ToInt32(bookings).ToString("N0");
            }
        }
        catch
        {
        }
    }

    private void LoadRecentUsers()
    {
        try
        {
            string sql = "SELECT TOP 5 UserId, FullName, Email, Phone, Address, Status FROM [dbo].[Users] ORDER BY UserId DESC";
            DataTable dt = DbHelper.ExecuteDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                rptRecentUsers.DataSource = dt;
                rptRecentUsers.DataBind();
                pnlNoRecentUsers.Visible = false;
            }
            else
            {
                rptRecentUsers.DataSource = null;
                rptRecentUsers.DataBind();
                pnlNoRecentUsers.Visible = true;
            }
        }
        catch
        {
            pnlNoRecentUsers.Visible = true;
        }
    }

    private void LoadRecentBookings()
    {
        try
        {
            string sql = @"SELECT TOP 5 b.BookingId, b.BookingCode, b.FirstName, b.LastName, b.TotalAmount, b.BookingStatus,
                                        t.TourName, t.CoverImage, ts.DepartureDate
                           FROM [dbo].[Bookings] b
                           JOIN [dbo].[Tours] t ON b.TourId = t.TourId
                           LEFT JOIN [dbo].[TourSchedules] ts ON b.ScheduleId = ts.ScheduleId
                           ORDER BY b.BookingId DESC";
            DataTable dt = DbHelper.ExecuteDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                rptRecentBookings.DataSource = dt;
                rptRecentBookings.DataBind();
                pnlNoRecentBookings.Visible = false;
            }
            else
            {
                rptRecentBookings.DataSource = null;
                rptRecentBookings.DataBind();
                pnlNoRecentBookings.Visible = true;
            }
        }
        catch
        {
            pnlNoRecentBookings.Visible = true;
        }
    }

    public string FormatDate(object depObj)
    {
        if (depObj != null && depObj != DBNull.Value)
        {
            DateTime dep = Convert.ToDateTime(depObj);
            return dep.ToString("dd MMM yyyy");
        }
        return DateTime.Now.AddDays(15).ToString("dd MMM yyyy");
    }

    public string GetStatusClass(object statusObj)
    {
        if (statusObj == null) return "status-active";
        string s = statusObj.ToString().ToLower();
        if (s.Contains("cancel")) return "status-badge-cancelled";
        if (s.Contains("pending")) return "status-badge-pending";
        return "status-active";
    }
}
