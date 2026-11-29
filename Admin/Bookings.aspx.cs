using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Bookings : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadPackageFilter();
            LoadBookings();
        }
    }

    private void LoadPackageFilter()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT TourId, TourName FROM [dbo].[Tours] ORDER BY TourName");
            ddlPackageFilter.Items.Clear();
            ddlPackageFilter.Items.Add(new ListItem("All Tour Packages", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlPackageFilter.Items.Add(new ListItem(r["TourName"].ToString(), r["TourId"].ToString()));
            }
        }
        catch
        {
        }
    }

    public void LoadBookings()
    {
        try
        {
            string search = txtBookingSearch.Text.Trim();
            string tourId = ddlPackageFilter.SelectedValue;
            string status = ddlBookingStatus.SelectedValue;

            string query = @"SELECT b.[BookingId], b.[BookingCode], b.[UserId], b.[TourId], b.[ScheduleId],
                                    b.[FirstName], b.[LastName], b.[Email], b.[Phone], b.[Adults], b.[Children],
                                    b.[TotalAmount], b.[PaymentMethod], b.[PaymentStatus], b.[BookingStatus], b.[CreatedAt],
                                    b.[SpecialRequests],
                                    t.[TourName], t.[Location], ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage],
                                    ts.[DepartureDate], ts.[ReturnDate]
                             FROM [dbo].[Bookings] b
                             JOIN [dbo].[Tours] t ON b.[TourId] = t.[TourId]
                             LEFT JOIN [dbo].[TourSchedules] ts ON b.[ScheduleId] = ts.[ScheduleId]
                             WHERE 1=1 ";

            List<SqlParameter> pList = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(search))
            {
                query += @" AND (b.[BookingCode] LIKE '%' + @Search + '%' 
                             OR b.[FirstName] LIKE '%' + @Search + '%' 
                             OR b.[LastName] LIKE '%' + @Search + '%' 
                             OR b.[Email] LIKE '%' + @Search + '%' 
                             OR b.[Phone] LIKE '%' + @Search + '%' 
                             OR t.[TourName] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }
            if (!string.IsNullOrEmpty(tourId))
            {
                query += " AND b.[TourId] = @TourId ";
                pList.Add(new SqlParameter("@TourId", Convert.ToInt32(tourId)));
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND b.[BookingStatus] = @Status ";
                pList.Add(new SqlParameter("@Status", status));
            }

            query += " ORDER BY b.[CreatedAt] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptBookings.DataSource = dt;
                rptBookings.DataBind();
                pnlNoBookings.Visible = false;
                lblBookingCount.Text = "Showing " + dt.Rows.Count + " booking" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptBookings.DataSource = null;
                rptBookings.DataBind();
                pnlNoBookings.Visible = true;
                lblBookingCount.Text = "Showing 0 bookings";
            }
        }
        catch (Exception ex)
        {
            pnlNoBookings.Visible = true;
            lblBookingCount.Text = "Error: " + ex.Message;
        }
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadBookings();
    }

    protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int bookingId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ConfirmBooking")
        {
            try
            {
                DbHelper.ExecuteNonQuery(@"UPDATE [dbo].[Bookings] 
                    SET [BookingStatus] = 'Confirmed', [PaymentStatus] = 'Paid' 
                    WHERE [BookingId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", bookingId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Booking', 'Booking Confirmed', @Desc, 'green', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Confirmed Booking ID: " + bookingId) });

                LoadBookings();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not confirm booking: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "CancelBooking")
        {
            try
            {
                // Retrieve schedule id and guest count to restore seats
                DataTable dt = DbHelper.ExecuteDataTable("SELECT [ScheduleId], [Adults], [Children], [BookingStatus] FROM [dbo].[Bookings] WHERE [BookingId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", bookingId) });

                if (dt.Rows.Count > 0)
                {
                    string prevStatus = dt.Rows[0]["BookingStatus"].ToString();
                    if (prevStatus != "Cancelled")
                    {
                        if (dt.Rows[0]["ScheduleId"] != DBNull.Value)
                        {
                            int schId = Convert.ToInt32(dt.Rows[0]["ScheduleId"]);
                            int totalGuests = Convert.ToInt32(dt.Rows[0]["Adults"]) + Convert.ToInt32(dt.Rows[0]["Children"]);
                            DbHelper.ExecuteNonQuery("UPDATE [dbo].[TourSchedules] SET [AvailableSeats] = [AvailableSeats] + @Seats WHERE [ScheduleId] = @SchId",
                                new SqlParameter[] {
                                    new SqlParameter("@Seats", totalGuests),
                                    new SqlParameter("@SchId", schId)
                                });
                        }
                    }
                }

                DbHelper.ExecuteNonQuery("UPDATE [dbo].[Bookings] SET [BookingStatus] = 'Cancelled' WHERE [BookingId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", bookingId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Booking', 'Booking Cancelled', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Cancelled Booking ID: " + bookingId) });

                LoadBookings();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not cancel booking: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "DeleteBooking")
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Bookings] WHERE [BookingId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", bookingId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Booking', 'Booking Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted Booking Record ID: " + bookingId) });

                LoadBookings();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete booking: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }

    public string FormatBookingDates(object depObj, object retObj)
    {
        if (depObj != null && depObj != DBNull.Value && retObj != null && retObj != DBNull.Value)
        {
            DateTime dep = Convert.ToDateTime(depObj);
            DateTime ret = Convert.ToDateTime(retObj);
            return dep.ToString("dd MMM") + " &ndash; " + ret.ToString("dd MMM yyyy");
        }
        return "Flexible Schedule";
    }

    public string GetStatusBadgeClass(object statusObj)
    {
        if (statusObj == null) return "status-badge-pending";
        string s = statusObj.ToString().ToLower();
        if (s.Contains("conf") || s.Contains("paid") || s.Contains("appr") || s.Contains("comp")) return "status-badge-confirmed";
        if (s.Contains("canc") || s.Contains("rej")) return "status-badge-cancelled";
        return "status-badge-pending";
    }
}
