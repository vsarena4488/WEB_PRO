using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_MyBookings : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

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
        if (Session["UserId"] == null) return;
        int userId = Convert.ToInt32(Session["UserId"]);

        try
        {
            // Strictly isolated by logged-in user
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
        catch
        {
            rptBookings.DataSource = null;
            rptBookings.DataBind();
            pnlNoBookings.Visible = true;
        }
    }

    protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "CancelBooking")
        {
            if (Session["UserId"] == null) return;
            int userId = Convert.ToInt32(Session["UserId"]);
            int bookingId = Convert.ToInt32(e.CommandArgument);

            try
            {
                // Strict isolation check & retrieve seat count to restore inventory
                DataTable dt = DbHelper.ExecuteDataTable(
                    "SELECT [ScheduleId], [Adults], [Children], [BookingStatus] FROM [dbo].[Bookings] WHERE [BookingId] = @Id AND [UserId] = @UserId",
                    new SqlParameter[] { 
                        new SqlParameter("@Id", bookingId),
                        new SqlParameter("@UserId", userId)
                    });

                if (dt.Rows.Count > 0)
                {
                    string prevStatus = dt.Rows[0]["BookingStatus"].ToString();
                    if (prevStatus != "Cancelled")
                    {
                        if (dt.Rows[0]["ScheduleId"] != DBNull.Value)
                        {
                            int schId = Convert.ToInt32(dt.Rows[0]["ScheduleId"]);
                            int totalGuests = Convert.ToInt32(dt.Rows[0]["Adults"]) + Convert.ToInt32(dt.Rows[0]["Children"]);
                            DbHelper.ExecuteNonQuery(
                                "UPDATE [dbo].[TourSchedules] SET [AvailableSeats] = [AvailableSeats] + @Seats WHERE [ScheduleId] = @SchId",
                                new SqlParameter[] {
                                    new SqlParameter("@Seats", totalGuests),
                                    new SqlParameter("@SchId", schId)
                                });
                        }

                        DbHelper.ExecuteNonQuery(
                            "UPDATE [dbo].[Bookings] SET [BookingStatus] = 'Cancelled' WHERE [BookingId] = @Id AND [UserId] = @UserId",
                            new SqlParameter[] {
                                new SqlParameter("@Id", bookingId),
                                new SqlParameter("@UserId", userId)
                            });

                        DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                            VALUES ('Booking', 'Booking Cancelled by User', @Desc, 'red', GETDATE())",
                            new SqlParameter[] { new SqlParameter("@Desc", "User ID " + userId + " cancelled booking ID " + bookingId) });
                    }
                }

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
