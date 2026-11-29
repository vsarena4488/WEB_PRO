using System;
using System.Data;
using System.Web.UI;

public partial class User_Offers : System.Web.UI.Page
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
            LoadOffers();
        }
    }

    private void LoadOffers()
    {
        try
        {
            string query = @"SELECT [OfferId], [OfferCode], [Title], [Description], [DiscountPercent],
                                    [MaxDiscountAmount], [ValidUntil], [Status]
                             FROM [dbo].[Offers]
                             WHERE [Status] = 'Active' 
                               AND ([ValidUntil] IS NULL OR [ValidUntil] >= CAST(GETDATE() AS DATE))
                             ORDER BY [OfferId] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query);

            if (dt.Rows.Count > 0)
            {
                rptOffers.DataSource = dt;
                rptOffers.DataBind();
                pnlNoOffers.Visible = false;
            }
            else
            {
                rptOffers.DataSource = null;
                rptOffers.DataBind();
                pnlNoOffers.Visible = true;
            }
        }
        catch
        {
            rptOffers.DataSource = null;
            rptOffers.DataBind();
            pnlNoOffers.Visible = true;
        }
    }

    public string FormatDiscount(object percentObj, object maxAmountObj)
    {
        decimal pct = percentObj != null && percentObj != DBNull.Value ? Convert.ToDecimal(percentObj) : 0;
        decimal maxAmt = maxAmountObj != null && maxAmountObj != DBNull.Value ? Convert.ToDecimal(maxAmountObj) : 0;

        if (pct > 0)
        {
            return pct.ToString("0.##") + "% OFF";
        }
        if (maxAmt > 0)
        {
            return "₹" + maxAmt.ToString("N0") + " FLAT OFF";
        }
        return "SPECIAL DISCOUNT";
    }

    public string FormatValidUntil(object validObj)
    {
        if (validObj != null && validObj != DBNull.Value)
        {
            return "Valid till " + Convert.ToDateTime(validObj).ToString("dd MMM yyyy");
        }
        return "Limited Period Offer";
    }
}
