using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_TourDetails : System.Web.UI.Page
{
    private int TourId
    {
        get
        {
            if (ViewState["TourId"] != null) return (int)ViewState["TourId"];
            int tid = 1;
            if (int.TryParse(Request.QueryString["tourId"], out int qId))
            {
                tid = qId;
            }
            ViewState["TourId"] = tid;
            return tid;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTourDetails();
        }
    }

    private void LoadTourDetails()
    {
        try
        {
            string sql = @"
                SELECT TOP 1 t.TourId, t.TourName, t.Location, t.Duration, t.BasePrice, t.CoverImage,
                       s.ScheduleId, s.DepartureDate, s.ReturnDate, s.AvailableSeats
                FROM [dbo].[Tours] t
                LEFT JOIN [dbo].[TourSchedules] s ON t.TourId = s.TourId
                WHERE t.TourId = @TourId";

            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@TourId", TourId));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                string tourName = r["TourName"].ToString();
                string location = r["Location"].ToString();
                string duration = r["Duration"].ToString();
                decimal basePrice = Convert.ToDecimal(r["BasePrice"]);
                string cover = r["CoverImage"] != DBNull.Value ? r["CoverImage"].ToString() : "";

                litBreadcrumbName.Text = tourName;
                litTourTitle.Text = tourName;
                litLocation.Text = location;
                litDuration.Text = duration;
                litPrice.Text = basePrice.ToString("N0") + "/-";

                if (!string.IsNullOrEmpty(cover))
                {
                    imgTourHero.ImageUrl = ResolveUrl(cover);
                }

                if (r["DepartureDate"] != DBNull.Value && r["ReturnDate"] != DBNull.Value)
                {
                    DateTime dep = Convert.ToDateTime(r["DepartureDate"]);
                    DateTime ret = Convert.ToDateTime(r["ReturnDate"]);
                    txtDateRange.Text = dep.ToString("dd MMM yyyy") + " - " + ret.ToString("dd MMM yyyy");
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error loading tour details: " + ex.Message);
        }
    }

    protected void btnProceed_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/User/Booking.aspx?tourId=" + TourId);
    }
}
