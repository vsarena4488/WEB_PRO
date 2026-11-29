using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AddSchedule : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTourPackages();
        }
    }

    private void LoadTourPackages()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT TourId, TourName, Location FROM [dbo].[Tours] WHERE Status = 'Active' ORDER BY TourName");
            ddlTourPackage.Items.Clear();
            ddlTourPackage.Items.Add(new ListItem("Select a tour package...", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlTourPackage.Items.Add(new ListItem(r["TourName"].ToString() + " (" + r["Location"].ToString() + ")", r["TourId"].ToString()));
            }
        }
        catch
        {
        }
    }

    protected void btnCreateSchedule_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (Page.IsValid)
        {
            int tourId = 1;
            int.TryParse(ddlTourPackage.SelectedValue, out tourId);

            DateTime depDate = DateTime.Now.AddDays(7);
            DateTime.TryParse(txtDepartureDate.Text.Trim(), out depDate);

            DateTime retDate = depDate.AddDays(3);
            DateTime.TryParse(txtReturnDate.Text.Trim(), out retDate);

            int totalSeats = 30;
            int.TryParse(txtSeats.Text.Trim(), out totalSeats);
            if (totalSeats < 1) totalSeats = 30;

            decimal priceOverride = 0;
            decimal.TryParse(txtPriceOverride.Text.Trim(), out priceOverride);

            string status = ddlStatus.SelectedValue;

            try
            {
                string sql = @"INSERT INTO [dbo].[TourSchedules]
                    ([TourId], [DepartureDate], [ReturnDate], [TotalSeats], [AvailableSeats], [PriceOverride], [Status])
                    VALUES (@TourId, @DepartureDate, @ReturnDate, @TotalSeats, @AvailableSeats, @PriceOverride, @Status);";

                SqlParameter[] p = {
                    new SqlParameter("@TourId", SqlDbType.Int) { Value = tourId },
                    new SqlParameter("@DepartureDate", SqlDbType.Date) { Value = depDate },
                    new SqlParameter("@ReturnDate", SqlDbType.Date) { Value = retDate },
                    new SqlParameter("@TotalSeats", SqlDbType.Int) { Value = totalSeats },
                    new SqlParameter("@AvailableSeats", SqlDbType.Int) { Value = totalSeats },
                    new SqlParameter("@PriceOverride", SqlDbType.Decimal) { Value = priceOverride > 0 ? (object)priceOverride : DBNull.Value },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status }
                };

                DbHelper.ExecuteNonQuery(sql, p);

                // Activity log
                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Schedule', 'New Schedule Added', @Desc, 'green', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Schedule added for Departure: " + depDate.ToString("dd MMM yyyy")) });

                Response.Redirect("~/Admin/TourSchedules.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                vsAddSchedule.HeaderText = "Error creating schedule: " + ex.Message;
            }
        }
    }
}
