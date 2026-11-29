using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AddOffer : System.Web.UI.Page
{
    private int _offerId = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] != null)
        {
            int.TryParse(Request.QueryString["id"], out _offerId);
        }

        if (!IsPostBack)
        {
            LoadTours();
            if (_offerId > 0)
            {
                LoadOfferForEdit(_offerId);
            }
            else
            {
                txtValidFrom.Text = DateTime.Today.ToString("dd/MM/yyyy");
                txtValidUntil.Text = DateTime.Today.AddMonths(1).ToString("dd/MM/yyyy");
            }
        }
    }

    private void LoadTours()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT TourId, TourName FROM [dbo].[Tours] ORDER BY TourName");
            ddlApplicableTours.Items.Clear();
            ddlApplicableTours.Items.Add(new ListItem("All Tours", "all"));
            foreach (DataRow r in dt.Rows)
            {
                ddlApplicableTours.Items.Add(new ListItem(r["TourName"].ToString(), r["TourId"].ToString()));
            }
        }
        catch
        {
        }
    }

    private void LoadOfferForEdit(int id)
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT * FROM [dbo].[Offers] WHERE [OfferId] = @Id",
                new SqlParameter[] { new SqlParameter("@Id", id) });

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtPromoCode.Text = r["OfferCode"].ToString();
                txtDiscountValue.Text = Convert.ToDecimal(r["DiscountPercent"]).ToString("0.##");
                if (r["ValidUntil"] != DBNull.Value)
                {
                    txtValidUntil.Text = Convert.ToDateTime(r["ValidUntil"]).ToString("dd/MM/yyyy");
                }
                txtTerms.Text = r["Description"] != DBNull.Value ? r["Description"].ToString() : "";
                if (ddlOfferStatus.Items.FindByValue(r["Status"].ToString()) != null)
                {
                    ddlOfferStatus.SelectedValue = r["Status"].ToString();
                }

                btnCreateOffer.Text = "Update Offer";
            }
        }
        catch
        {
        }
    }

    protected void btnCreateOffer_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (!Page.IsValid) return;

        try
        {
            string code = txtPromoCode.Text.Trim().ToUpper();
            string title = code + " Discount";
            string desc = txtTerms.Text.Trim();
            decimal discount = 0;
            decimal.TryParse(txtDiscountValue.Text.Trim(), out discount);

            decimal maxDiscount = 0;
            if (ddlDiscountType.SelectedValue == "fixed")
            {
                maxDiscount = discount;
                discount = 0;
            }

            DateTime validUntil = DateTime.Today.AddMonths(1);
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };
            if (!DateTime.TryParseExact(txtValidUntil.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out validUntil))
            {
                DateTime.TryParse(txtValidUntil.Text.Trim(), out validUntil);
            }

            string status = ddlOfferStatus.SelectedValue;

            if (_offerId > 0)
            {
                string sql = @"UPDATE [dbo].[Offers]
                               SET [OfferCode] = @Code,
                                   [Title] = @Title,
                                   [Description] = @Desc,
                                   [DiscountPercent] = @Discount,
                                   [MaxDiscountAmount] = @MaxDiscount,
                                   [ValidUntil] = @ValidUntil,
                                   [Status] = @Status
                               WHERE [OfferId] = @Id";

                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@Code", code),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@Desc", desc),
                    new SqlParameter("@Discount", discount),
                    new SqlParameter("@MaxDiscount", maxDiscount),
                    new SqlParameter("@ValidUntil", validUntil),
                    new SqlParameter("@Status", status),
                    new SqlParameter("@Id", _offerId)
                });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Offer', 'Offer Updated', @ActivityDesc, 'blue', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@ActivityDesc", "Updated Offer: " + code) });
            }
            else
            {
                string sql = @"INSERT INTO [dbo].[Offers] 
                               ([OfferCode], [Title], [Description], [DiscountPercent], [MaxDiscountAmount], [MinBookingAmount], [ValidUntil], [Status], [CreatedAt])
                               VALUES 
                               (@Code, @Title, @Desc, @Discount, @MaxDiscount, 0, @ValidUntil, @Status, GETDATE())";

                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@Code", code),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@Desc", desc),
                    new SqlParameter("@Discount", discount),
                    new SqlParameter("@MaxDiscount", maxDiscount),
                    new SqlParameter("@ValidUntil", validUntil),
                    new SqlParameter("@Status", status)
                });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Offer', 'New Offer Created', @ActivityDesc, 'green', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@ActivityDesc", "Created Offer: " + code + " (" + discount + "%)") });
            }

            Response.Redirect("~/Admin/Offers.aspx");
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error saving offer: " + ex.Message.Replace("'", "") + "');", true);
        }
    }
}
