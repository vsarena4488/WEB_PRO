using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_Booking : System.Web.UI.Page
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
            // 1. Determine Tour ID from QueryString or default to 1
            int tourId = 1;
            if (!string.IsNullOrEmpty(Request.QueryString["tourId"]))
            {
                int.TryParse(Request.QueryString["tourId"], out tourId);
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out tourId);
            }
            hfTourId.Value = tourId.ToString();

            // 2. Load Tour & Schedule details
            LoadTourDetails(tourId);

            // 3. Load user profile if logged in
            if (Session["UserId"] != null)
            {
                try
                {
                    string query = "SELECT FullName, Email, Phone, IdType, IdNumber FROM [dbo].[Users] WHERE UserId = @UserId";
                    SqlParameter[] p = { new SqlParameter("@UserId", SqlDbType.Int) { Value = Session["UserId"] } };
                    DataTable dt = DbHelper.ExecuteDataTable(query, p);
                    if (dt.Rows.Count > 0)
                    {
                        string fullName = dt.Rows[0]["FullName"].ToString();
                        string[] parts = fullName.Trim().Split(' ');
                        if (parts.Length > 0) txtFirstName.Text = parts[0];
                        if (parts.Length > 1) txtLastName.Text = parts[parts.Length - 1];
                        txtEmail.Text = dt.Rows[0]["Email"].ToString();
                        if (dt.Rows[0]["Phone"] != DBNull.Value && !string.IsNullOrEmpty(dt.Rows[0]["Phone"].ToString()))
                            txtPhone.Text = dt.Rows[0]["Phone"].ToString();

                        if (dt.Rows[0]["IdNumber"] != DBNull.Value && !string.IsNullOrEmpty(dt.Rows[0]["IdNumber"].ToString()))
                            txtIdNumber.Text = dt.Rows[0]["IdNumber"].ToString();
                    }
                }
                catch
                {
                }
            }

            // 4. Initial price calculation
            RecalculatePrice();
        }
    }

    private void LoadTourDetails(int tourId)
    {
        try
        {
            string query = @"SELECT t.[TourId], t.[TourName], t.[Location], t.[Duration], t.[BasePrice], t.[CoverImage],
                                    ts.[ScheduleId], ts.[DepartureDate], ts.[ReturnDate], ts.[AvailableSeats]
                             FROM [dbo].[Tours] t
                             LEFT JOIN [dbo].[TourSchedules] ts ON t.[TourId] = ts.[TourId] AND ts.[Status] = 'Available'
                             WHERE t.[TourId] = @TourId";

            SqlParameter[] p = { new SqlParameter("@TourId", SqlDbType.Int) { Value = tourId } };
            DataTable dt = DbHelper.ExecuteDataTable(query, p);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblTourTitle.Text = row["TourName"].ToString();
                
                decimal basePrice = Convert.ToDecimal(row["BasePrice"]);
                hfBasePrice.Value = basePrice.ToString("F2");

                if (row["CoverImage"] != DBNull.Value && !string.IsNullOrEmpty(row["CoverImage"].ToString()))
                {
                    imgTourThumb.ImageUrl = row["CoverImage"].ToString();
                }

                if (row["ScheduleId"] != DBNull.Value)
                {
                    hfScheduleId.Value = row["ScheduleId"].ToString();
                    DateTime dep = Convert.ToDateTime(row["DepartureDate"]);
                    DateTime ret = Convert.ToDateTime(row["ReturnDate"]);
                    lblTourDates.Text = dep.ToString("dd MMM ''yy") + " &ndash; " + ret.ToString("dd MMM ''yy");
                }
                else
                {
                    hfScheduleId.Value = "1";
                    lblTourDates.Text = DateTime.Now.AddDays(15).ToString("dd MMM ''yy") + " &ndash; " + DateTime.Now.AddDays(18).ToString("dd MMM ''yy");
                }
            }
        }
        catch
        {
            // Default fallbacks
            lblTourTitle.Text = "Goa Beach Adventure";
            hfBasePrice.Value = "8999.00";
            hfScheduleId.Value = "1";
        }
    }

    protected void Guests_TextChanged(object sender, EventArgs e)
    {
        RecalculatePrice();
    }

    private void RecalculatePrice()
    {
        int adults = 1;
        int.TryParse(txtAdults.Text.Trim(), out adults);
        if (adults < 1) adults = 1;

        int children = 0;
        int.TryParse(txtChildren.Text.Trim(), out children);
        if (children < 0) children = 0;

        decimal basePricePerAdult = 8999.00m;
        decimal.TryParse(hfBasePrice.Value, out basePricePerAdult);

        // Children charged at 50% base price
        decimal basePriceTotal = (adults * basePricePerAdult) + (children * (basePricePerAdult * 0.5m));
        decimal gst = Math.Round(basePriceTotal * 0.18m, 2);
        decimal totalAmount = basePriceTotal + gst;

        hfTotalAmount.Value = totalAmount.ToString("F2");

        lblTourGuests.Text = adults + " Adult" + (adults > 1 ? "s" : "") + (children > 0 ? ", " + children + " Child" + (children > 1 ? "ren" : "") : "");
        lblPaxSummary.Text = adults + " Adult" + (adults > 1 ? "s" : "") + (children > 0 ? " + " + children + " Child" : "");
        lblBasePriceSummary.Text = basePriceTotal.ToString("N0") + "/-";
        lblGstSummary.Text = gst.ToString("N0") + "/-";
        lblTotalPayableSummary.Text = totalAmount.ToString("N0") + "/-";
    }

    protected void btnConfirmPay_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            try
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("~/Public/Login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                int userId = Convert.ToInt32(Session["UserId"]);
                int tourId = 1;
                int.TryParse(hfTourId.Value, out tourId);

                int scheduleId = 1;
                int.TryParse(hfScheduleId.Value, out scheduleId);

                int adults = 1;
                int.TryParse(txtAdults.Text.Trim(), out adults);
                if (adults < 1) adults = 1;

                int children = 0;
                int.TryParse(txtChildren.Text.Trim(), out children);
                if (children < 0) children = 0;

                decimal basePricePerAdult = 8999.00m;
                decimal.TryParse(hfBasePrice.Value, out basePricePerAdult);
                decimal basePriceTotal = (adults * basePricePerAdult) + (children * (basePricePerAdult * 0.5m));
                decimal gst = Math.Round(basePriceTotal * 0.18m, 2);
                decimal totalAmount = basePriceTotal + gst;

                string bookingCode = "BK-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(100, 999);

                string insertBooking = @"INSERT INTO [dbo].[Bookings] 
                    ([BookingCode], [UserId], [TourId], [ScheduleId], [FirstName], [LastName], [Email], [Phone], [IdType], [IdNumber], [Adults], [Children], [SpecialRequests], [TotalAmount], [PaymentMethod], [PaymentStatus], [BookingStatus], [CreatedAt])
                    OUTPUT INSERTED.BookingId
                    VALUES (@BookingCode, @UserId, @TourId, @ScheduleId, @FirstName, @LastName, @Email, @Phone, @IdType, @IdNumber, @Adults, @Children, @SpecialRequests, @TotalAmount, 'Card', 'Pending', 'Upcoming', GETDATE());";

                SqlParameter[] bParams = {
                    new SqlParameter("@BookingCode", SqlDbType.NVarChar, 50) { Value = bookingCode },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@TourId", SqlDbType.Int) { Value = tourId },
                    new SqlParameter("@ScheduleId", SqlDbType.Int) { Value = (object)scheduleId ?? DBNull.Value },
                    new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = txtFirstName.Text.Trim() },
                    new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = txtLastName.Text.Trim() },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = txtEmail.Text.Trim() },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 50) { Value = txtPhone.Text.Trim() },
                    new SqlParameter("@IdType", SqlDbType.NVarChar, 50) { Value = ddlIdType.SelectedItem != null ? ddlIdType.SelectedItem.Text : "Aadhar Card" },
                    new SqlParameter("@IdNumber", SqlDbType.NVarChar, 100) { Value = txtIdNumber.Text.Trim() },
                    new SqlParameter("@Adults", SqlDbType.Int) { Value = adults },
                    new SqlParameter("@Children", SqlDbType.Int) { Value = children },
                    new SqlParameter("@SpecialRequests", SqlDbType.NVarChar, 500) { Value = string.IsNullOrEmpty(txtSpecialRequests.Text) ? (object)DBNull.Value : txtSpecialRequests.Text.Trim() },
                    new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Value = totalAmount }
                };

                object newId = DbHelper.ExecuteScalar(insertBooking, bParams);
                int bookingId = Convert.ToInt32(newId);

                Session["CurrentBookingId"] = bookingId;
                Session["CurrentBookingCode"] = bookingCode;
                Session["CurrentBookingAmount"] = totalAmount;

                Response.Redirect("~/User/Payment.aspx?bookingId=" + bookingId);
            }
            catch (Exception ex)
            {
                vsBooking.HeaderText = "Booking failed: " + ex.Message;
            }
        }
    }
}

