using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_Payment : System.Web.UI.Page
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
            int bookingId = GetBookingId();
            if (bookingId <= 0)
            {
                Response.Redirect("~/User/BrowseTours.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            hfBookingId.Value = bookingId.ToString();
            LoadBookingDetails(bookingId);
        }
    }

    private int GetBookingId()
    {
        if (!string.IsNullOrEmpty(Request.QueryString["bookingId"]))
        {
            int id;
            if (int.TryParse(Request.QueryString["bookingId"], out id) && id > 0)
                return id;
        }

        if (Session["CurrentBookingId"] != null)
        {
            int id;
            if (int.TryParse(Session["CurrentBookingId"].ToString(), out id) && id > 0)
                return id;
        }

        if (Session["UserId"] == null) return 0;

        // Fallback: load the logged-in user's latest booking from database
        try
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            string query = "SELECT TOP 1 BookingId FROM [dbo].[Bookings] WHERE UserId = @UserId ORDER BY BookingId DESC";
            SqlParameter[] p = { new SqlParameter("@UserId", SqlDbType.Int) { Value = userId } };
            object result = DbHelper.ExecuteScalar(query, p);
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
        }
        catch
        {
        }

        return 0;
    }

    private void LoadBookingDetails(int bookingId)
    {
        try
        {
            string query = @"SELECT b.[BookingId], b.[BookingCode], b.[UserId], b.[TourId], b.[ScheduleId],
                                    b.[FirstName], b.[LastName], b.[Email], b.[Phone], b.[Adults], b.[Children],
                                    b.[TotalAmount], b.[PaymentStatus], b.[BookingStatus],
                                    t.[TourName], t.[BasePrice], t.[CoverImage],
                                    ts.[DepartureDate], ts.[ReturnDate]
                             FROM [dbo].[Bookings] b
                             JOIN [dbo].[Tours] t ON b.[TourId] = t.[TourId]
                             LEFT JOIN [dbo].[TourSchedules] ts ON b.[ScheduleId] = ts.[ScheduleId]
                             WHERE b.[BookingId] = @BookingId";

            SqlParameter[] p = { new SqlParameter("@BookingId", SqlDbType.Int) { Value = bookingId } };
            DataTable dt = DbHelper.ExecuteDataTable(query, p);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblTourName.Text = row["TourName"].ToString();
                string bookingCode = row["BookingCode"].ToString();
                lblBookingCode.Text = "Booking ID: " + bookingCode;

                if (row["CoverImage"] != DBNull.Value && !string.IsNullOrEmpty(row["CoverImage"].ToString()))
                {
                    imgTourThumb.ImageUrl = row["CoverImage"].ToString();
                }

                if (row["DepartureDate"] != DBNull.Value && row["ReturnDate"] != DBNull.Value)
                {
                    DateTime dep = Convert.ToDateTime(row["DepartureDate"]);
                    DateTime ret = Convert.ToDateTime(row["ReturnDate"]);
                    lblTourDates.Text = dep.ToString("dd MMM ''yy") + " &ndash; " + ret.ToString("dd MMM ''yy");
                }
                else
                {
                    lblTourDates.Text = DateTime.Now.AddDays(15).ToString("dd MMM ''yy") + " &ndash; " + DateTime.Now.AddDays(18).ToString("dd MMM ''yy");
                }

                int adults = Convert.ToInt32(row["Adults"]);
                int children = Convert.ToInt32(row["Children"]);
                lblGuests.Text = adults + " Adult" + (adults > 1 ? "s" : "") + (children > 0 ? ", " + children + " Child" + (children > 1 ? "ren" : "") : "");
                hfSeatsCount.Value = (adults + children).ToString();

                string firstName = row["FirstName"].ToString();
                string lastName = row["LastName"].ToString();
                lblContactName.Text = (firstName + " " + lastName).Trim();
                txtCardName.Text = lblContactName.Text;
                lblContactEmail.Text = row["Email"].ToString();
                lblContactPhone.Text = row["Phone"].ToString();

                decimal totalAmount = Convert.ToDecimal(row["TotalAmount"]);
                hfAmount.Value = totalAmount.ToString("F2");

                decimal basePriceTotal = Math.Round(totalAmount / 1.18m, 2);
                decimal gst = totalAmount - basePriceTotal;

                lblBasePrice.Text = basePriceTotal.ToString("N0") + "/-";
                lblGst.Text = gst.ToString("N0") + "/-";
                lblTotalPayable.Text = totalAmount.ToString("N0") + "/-";

                btnPayNow.Text = "Pay ₹" + totalAmount.ToString("N0");
                btnUpiPay.Text = "Confirm UPI Payment (₹" + totalAmount.ToString("N0") + ")";

                if (row["ScheduleId"] != DBNull.Value)
                {
                    hfScheduleId.Value = row["ScheduleId"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            pnlPaymentError.Visible = true;
            lblPaymentError.Text = "Unable to load booking details: " + ex.Message;
        }
    }

    protected void btnPayNow_Click(object sender, EventArgs e)
    {
        ProcessPayment("Credit / Debit Card");
    }

    protected void btnUpiPay_Click(object sender, EventArgs e)
    {
        ProcessPayment("UPI / QR");
    }

    private void ProcessPayment(string defaultMethod)
    {
        try
        {
            int bookingId = 1;
            int.TryParse(hfBookingId.Value, out bookingId);

            decimal amount = 21237.00m;
            decimal.TryParse(hfAmount.Value, out amount);

            string paymentMethod = defaultMethod;
            string cardName = txtCardName.Text.Trim();
            string rawCardNumber = txtCardNumber.Text.Trim();
            string maskedCard = "•••• •••• •••• 4444";

            if (paymentMethod == "UPI / QR")
            {
                cardName = lblContactName.Text;
                maskedCard = "UPI-" + DateTime.Now.ToString("yyyyMMdd") + "@okbank";
            }
            else
            {
                if (rawCardNumber.Length >= 4)
                {
                    maskedCard = "•••• •••• •••• " + rawCardNumber.Substring(rawCardNumber.Length - 4);
                }
            }

            string txnId = "TXN-" + new Random().Next(10000000, 99999999).ToString();

            // 1. Insert into Payments Table
            string insertPayment = @"INSERT INTO [dbo].[Payments] 
                ([BookingId], [PaymentMethod], [CardNumberMasked], [CardHolderName], [Amount], [PaymentStatus], [TransactionId], [CreatedAt])
                VALUES (@BookingId, @PaymentMethod, @MaskedCard, @CardHolderName, @Amount, 'Completed', @TxnId, GETDATE());";

            SqlParameter[] payParams = {
                new SqlParameter("@BookingId", SqlDbType.Int) { Value = bookingId },
                new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 50) { Value = paymentMethod },
                new SqlParameter("@MaskedCard", SqlDbType.NVarChar, 50) { Value = maskedCard },
                new SqlParameter("@CardHolderName", SqlDbType.NVarChar, 100) { Value = cardName },
                new SqlParameter("@Amount", SqlDbType.Decimal) { Value = amount },
                new SqlParameter("@TxnId", SqlDbType.NVarChar, 100) { Value = txnId }
            };

            DbHelper.ExecuteNonQuery(insertPayment, payParams);

            // 2. Update Bookings table
            string updateBooking = @"UPDATE [dbo].[Bookings] 
                SET [PaymentStatus] = 'Completed', [PaymentMethod] = @PaymentMethod, [BookingStatus] = 'Upcoming' 
                WHERE [BookingId] = @BookingId;";

            SqlParameter[] updateParams = {
                new SqlParameter("@BookingId", SqlDbType.Int) { Value = bookingId },
                new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 50) { Value = paymentMethod }
            };

            DbHelper.ExecuteNonQuery(updateBooking, updateParams);

            // 3. Decrement Seats in TourSchedules if scheduleId is valid
            try
            {
                int scheduleId = 0;
                int seatsCount = 1;
                int.TryParse(hfScheduleId.Value, out scheduleId);
                int.TryParse(hfSeatsCount.Value, out seatsCount);

                if (scheduleId > 0)
                {
                    string updateSeats = @"UPDATE [dbo].[TourSchedules] 
                        SET [AvailableSeats] = CASE WHEN [AvailableSeats] >= @Seats THEN [AvailableSeats] - @Seats ELSE 0 END 
                        WHERE [ScheduleId] = @ScheduleId;";

                    SqlParameter[] seatParams = {
                        new SqlParameter("@ScheduleId", SqlDbType.Int) { Value = scheduleId },
                        new SqlParameter("@Seats", SqlDbType.Int) { Value = seatsCount }
                    };
                    DbHelper.ExecuteNonQuery(updateSeats, seatParams);
                }
            }
            catch
            {
            }

            // 4. Log Admin Activity
            try
            {
                string actQuery = @"INSERT INTO [dbo].[AdminActivities] 
                    ([ActivityType], [Title], [Description], [BadgeColor], [Amount], [CreatedAt])
                    VALUES ('Payment', 'Payment Received', @Desc, 'green', @Amount, GETDATE());";

                SqlParameter[] actParams = {
                    new SqlParameter("@Desc", SqlDbType.NVarChar, 300) { Value = "Payment of Rs." + amount.ToString("N0") + " received for Booking #" + bookingId + " (" + txnId + ")" },
                    new SqlParameter("@Amount", SqlDbType.Decimal) { Value = amount }
                };

                DbHelper.ExecuteNonQuery(actQuery, actParams);
            }
            catch
            {
            }

            // Get BookingCode for notification
            string bookingCode = lblBookingCode.Text.Replace("Booking ID: ", "").Trim();
            Session["LastBookingCode"] = bookingCode;
            Session["LastBookingId"] = bookingId;

            Response.Redirect("~/User/MyBookings.aspx?booked=1&code=" + Server.UrlEncode(bookingCode));
        }
        catch (Exception ex)
        {
            pnlPaymentError.Visible = true;
            lblPaymentError.Text = "Payment processing failed: " + ex.Message;
        }
    }
}

