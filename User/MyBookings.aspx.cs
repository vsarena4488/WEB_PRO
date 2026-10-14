using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_MyBookings : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["booked"] == "1")
        {
            pnlBookingSuccess.Visible = true;
            string code = Request.QueryString["code"] ?? Session["LastBookingCode"]?.ToString();
            if (!string.IsNullOrEmpty(code))
            {
                lblSuccessMsg.Text = "Payment Successful! Your tour booking (" + code + ") has been confirmed.";
            }
        }

        if (!IsPostBack)
        {
            LoadUserBookings();
        }
    }

    private void LoadUserBookings()
    {
        try
        {
            int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;

            string query = @"SELECT b.[BookingId], b.[BookingCode], b.[UserId], b.[TourId], b.[ScheduleId],
                                    b.[FirstName], b.[LastName], b.[Adults], b.[Children],
                                    b.[TotalAmount], ISNULL(b.[PaymentMethod], 'Card') as [PaymentMethod],
                                    ISNULL(b.[PaymentStatus], 'Pending') as [PaymentStatus],
                                    ISNULL(b.[BookingStatus], 'Upcoming') as [BookingStatus],
                                    b.[CreatedAt],
                                    t.[TourName], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage],
                                    ts.[DepartureDate], ts.[ReturnDate]
                             FROM [dbo].[Bookings] b
                             JOIN [dbo].[Tours] t ON b.[TourId] = t.[TourId]
                             LEFT JOIN [dbo].[TourSchedules] ts ON b.[ScheduleId] = ts.[ScheduleId]
                             WHERE b.[UserId] = @UserId
                             ORDER BY b.[BookingId] DESC";

            SqlParameter[] p = { new SqlParameter("@UserId", SqlDbType.Int) { Value = userId } };
            DataTable dt = DbHelper.ExecuteDataTable(query, p);

            if (dt.Rows.Count > 0)
            {
                rptBookings.DataSource = dt;
                rptBookings.DataBind();
                pnlNoBookings.Visible = false;
            }
            else
            {
                rptBookings.DataSource = null;
                rptBookings.DataBind();
                pnlNoBookings.Visible = true;
            }
        }
        catch (Exception ex)
        {
            pnlNoBookings.Visible = true;
        }
    }

    protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "CancelBooking")
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);
            try
            {
                // Update booking status to Cancelled
                string cancelQuery = "UPDATE [dbo].[Bookings] SET [BookingStatus] = 'Cancelled' WHERE [BookingId] = @BookingId";
                SqlParameter[] p = { new SqlParameter("@BookingId", SqlDbType.Int) { Value = bookingId } };
                DbHelper.ExecuteNonQuery(cancelQuery, p);

                // Re-load list
                LoadUserBookings();
            }
            catch
            {
            }
        }
    }

    public string GetCategory(object statusObj)
    {
        if (statusObj == null) return "upcoming";
        string s = statusObj.ToString().ToLower();
        if (s.Contains("cancel")) return "cancelled";
        if (s.Contains("complete")) return "completed";
        return "upcoming";
    }

    public string FormatDates(object depObj, object retObj)
    {
        if (depObj != null && depObj != DBNull.Value && retObj != null && retObj != DBNull.Value)
        {
            DateTime dep = Convert.ToDateTime(depObj);
            DateTime ret = Convert.ToDateTime(retObj);
            return dep.ToString("dd MMM yyyy") + " &ndash; " + ret.ToString("dd MMM yyyy");
        }
        return DateTime.Now.AddDays(15).ToString("dd MMM yyyy") + " &ndash; " + DateTime.Now.AddDays(18).ToString("dd MMM yyyy");
    }

    public string GetStatusBadgeClass(object bookingStatus, object paymentStatus)
    {
        string b = bookingStatus != null ? bookingStatus.ToString().ToLower() : "";
        if (b.Contains("cancel")) return "badge-cancelled";
        if (b.Contains("complete")) return "badge-completed";
        if (b.Contains("confirmed") || b.Contains("upcoming")) return "badge-confirmed";
        return "badge-upcoming";
    }
}

