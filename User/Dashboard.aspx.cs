using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_Dashboard : System.Web.UI.Page
{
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
            LoadDashboardData();
        }
    }

    private void LoadDashboardData()
    {
        if (Session["UserId"] == null) return;
        int userId = Convert.ToInt32(Session["UserId"]);

        if (Session["FullName"] != null)
        {
            string fullName = Session["FullName"].ToString().Trim();
            string[] parts = fullName.Split(' ');
            lblUserName.Text = parts.Length > 0 ? parts[0] : fullName;
        }

        try
        {
            // 1. Fetch user counts strictly for logged in UserId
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
                lblTotalBookings.Text = r["TotalBookings"] != DBNull.Value ? r["TotalBookings"].ToString() : "0";
                lblPendingBookings.Text = r["PendingBookings"] != DBNull.Value ? r["PendingBookings"].ToString() : "0";
                lblConfirmedBookings.Text = r["ConfirmedBookings"] != DBNull.Value ? r["ConfirmedBookings"].ToString() : "0";
                lblCompletedBookings.Text = r["CompletedBookings"] != DBNull.Value ? r["CompletedBookings"].ToString() : "0";
                lblCancelledBookings.Text = r["CancelledBookings"] != DBNull.Value ? r["CancelledBookings"].ToString() : "0";
            }
            else
            {
                lblTotalBookings.Text = "0";
                lblPendingBookings.Text = "0";
                lblConfirmedBookings.Text = "0";
                lblCompletedBookings.Text = "0";
                lblCancelledBookings.Text = "0";
            }

            // 2. Fetch recent bookings (top 4) strictly for logged in UserId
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

            // 3. Fetch latest active promo offers
            string offerQuery = @"SELECT TOP 2 [OfferId], [OfferCode], [Title], [Description], [DiscountPercent], [MaxDiscountAmount], [ValidUntil]
                                  FROM [dbo].[Offers]
                                  WHERE [Status] = 'Active' 
                                    AND ([ValidUntil] IS NULL OR [ValidUntil] >= CAST(GETDATE() AS DATE))
                                  ORDER BY [OfferId] DESC";
            DataTable dtOffers = DbHelper.ExecuteDataTable(offerQuery);
            if (dtOffers.Rows.Count > 0)
            {
                rptDashboardOffers.DataSource = dtOffers;
                rptDashboardOffers.DataBind();
                pnlDashboardOffers.Visible = true;
            }
            else
            {
                pnlDashboardOffers.Visible = false;
            }
        }
        catch
        {
            lblTotalBookings.Text = "0";
            lblPendingBookings.Text = "0";
            lblConfirmedBookings.Text = "0";
            lblCompletedBookings.Text = "0";
            lblCancelledBookings.Text = "0";
            rptRecentBookings.DataSource = null;
            rptRecentBookings.DataBind();
            trNoBookings.Visible = true;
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

    public string FormatOfferDiscount(object pctObj, object maxAmtObj)
    {
        decimal pct = pctObj != null && pctObj != DBNull.Value ? Convert.ToDecimal(pctObj) : 0;
        decimal maxAmt = maxAmtObj != null && maxAmtObj != DBNull.Value ? Convert.ToDecimal(maxAmtObj) : 0;
        if (pct > 0) return pct.ToString("0.##") + "%";
        if (maxAmt > 0) return "₹" + maxAmt.ToString("N0");
        return "Special";
    }

    public string FormatOfferValidity(object validObj)
    {
        if (validObj != null && validObj != DBNull.Value)
        {
            return "Valid till " + Convert.ToDateTime(validObj).ToString("dd MMM yyyy");
        }
        return "Limited time";
    }
}
