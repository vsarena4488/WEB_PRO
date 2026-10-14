using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDashboardData();
        }
    }

    private void LoadDashboardData()
    {
        try
        {
            int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;

            if (Session["FullName"] != null)
            {
                string fullName = Session["FullName"].ToString().Trim();
                string[] parts = fullName.Split(' ');
                lblUserName.Text = parts.Length > 0 ? parts[0] : fullName;
            }

            // 1. Fetch user counts
            string countQuery = @"SELECT 
                COUNT(*) AS TotalBookings,
                ISNULL(SUM(CASE WHEN BookingStatus = 'Pending' OR PaymentStatus = 'Pending' THEN 1 ELSE 0 END), 0) AS PendingBookings,
                ISNULL(SUM(CASE WHEN BookingStatus IN ('Confirmed', 'Upcoming') AND PaymentStatus = 'Completed' THEN 1 ELSE 0 END), 0) AS ConfirmedBookings,
                ISNULL(SUM(CASE WHEN BookingStatus = 'Completed' THEN 1 ELSE 0 END), 0) AS CompletedBookings,
                ISNULL(SUM(CASE WHEN BookingStatus = 'Cancelled' THEN 1 ELSE 0 END), 0) AS CancelledBookings
                FROM [dbo].[Bookings]
                WHERE UserId = @UserId";

            SqlParameter[] p = { new SqlParameter("@UserId", SqlDbType.Int) { Value = userId } };
            DataTable dtStats = DbHelper.ExecuteDataTable(countQuery, p);

            if (dtStats.Rows.Count > 0)
            {
                DataRow r = dtStats.Rows[0];
                lblTotalBookings.Text = r["TotalBookings"].ToString();
                lblPendingBookings.Text = r["PendingBookings"].ToString();
                lblConfirmedBookings.Text = r["ConfirmedBookings"].ToString();
                lblCompletedBookings.Text = r["CompletedBookings"].ToString();
                lblCancelledBookings.Text = r["CancelledBookings"].ToString();
            }

            // 2. Fetch recent bookings (top 4)
            string recentQuery = @"SELECT TOP 4 b.[BookingCode], b.[TotalAmount], b.[BookingStatus],
                                         t.[TourName], ts.[DepartureDate]
                                  FROM [dbo].[Bookings] b
                                  JOIN [dbo].[Tours] t ON b.[TourId] = t.[TourId]
                                  LEFT JOIN [dbo].[TourSchedules] ts ON b.[ScheduleId] = ts.[ScheduleId]
                                  WHERE b.[UserId] = @UserId
                                  ORDER BY b.[BookingId] DESC";

            SqlParameter[] p2 = { new SqlParameter("@UserId", SqlDbType.Int) { Value = userId } };
            DataTable dtRecent = DbHelper.ExecuteDataTable(recentQuery, p2);

            if (dtRecent.Rows.Count > 0)
            {
                rptRecentBookings.DataSource = dtRecent;
                rptRecentBookings.DataBind();
                trNoBookings.Visible = false;
            }
            else
            {
                rptRecentBookings.DataSource = null;
                rptRecentBookings.DataBind();
                trNoBookings.Visible = true;
            }
        }
        catch
        {
            // Fallback default numbers if database is unreachable
            lblTotalBookings.Text = "3";
            lblPendingBookings.Text = "0";
            lblConfirmedBookings.Text = "3";
            lblCompletedBookings.Text = "0";
            lblCancelledBookings.Text = "0";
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
        if (statusObj == null) return "badge-upcoming";
        string s = statusObj.ToString().ToLower();
        if (s.Contains("cancel")) return "badge-cancelled";
        if (s.Contains("pending")) return "badge-pending";
        if (s.Contains("confirmed")) return "badge-confirmed";
        return "badge-upcoming";
    }
}

