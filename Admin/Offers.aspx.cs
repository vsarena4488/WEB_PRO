using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Offers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadOffers();
        }
    }

    public void LoadOffers()
    {
        try
        {
            string search = txtOfferSearch.Text.Trim();
            string status = ddlOfferStatus.SelectedValue;

            string query = @"SELECT [OfferId], [OfferCode], [Title], [Description], [DiscountPercent],
                                    [MaxDiscountAmount], [MinBookingAmount], [ValidUntil], [Status], [CreatedAt]
                             FROM [dbo].[Offers]
                             WHERE 1=1 ";

            List<SqlParameter> pList = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND ([OfferCode] LIKE '%' + @Search + '%' OR [Title] LIKE '%' + @Search + '%' OR [Description] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status.ToLower() == "expired")
                {
                    query += " AND ([ValidUntil] < GETDATE() OR [Status] = 'Expired') ";
                }
                else
                {
                    query += " AND [Status] = @Status ";
                    pList.Add(new SqlParameter("@Status", status));
                }
            }

            query += " ORDER BY [CreatedAt] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptOffers.DataSource = dt;
                rptOffers.DataBind();
                pnlNoOffers.Visible = false;
                lblOfferCount.Text = "Showing " + dt.Rows.Count + " offer" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptOffers.DataSource = null;
                rptOffers.DataBind();
                pnlNoOffers.Visible = true;
                lblOfferCount.Text = "Showing 0 offers";
            }
        }
        catch (Exception ex)
        {
            pnlNoOffers.Visible = true;
            lblOfferCount.Text = "Error: " + ex.Message;
        }
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadOffers();
    }

    protected void rptOffers_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int offerId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ToggleStatus")
        {
            try
            {
                string sql = @"UPDATE [dbo].[Offers] 
                               SET [Status] = CASE WHEN [Status] = 'Active' THEN 'Inactive' ELSE 'Active' END 
                               WHERE [OfferId] = @Id";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@Id", offerId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Offer', 'Offer Status Updated', @Desc, 'blue', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Toggled status for Offer ID: " + offerId) });

                LoadOffers();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not update offer: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "DeleteOffer")
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Offers] WHERE [OfferId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", offerId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('Offer', 'Offer Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted Offer ID: " + offerId) });

                LoadOffers();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete offer: " + ex.Message.Replace("'", "") + "');", true);
            }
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
            return "₹" + maxAmt.ToString("N0") + " Flat";
        }
        return "Special Offer";
    }

    public string GetStatusClass(object statusObj, object validUntilObj)
    {
        if (validUntilObj != null && validUntilObj != DBNull.Value)
        {
            DateTime validUntil = Convert.ToDateTime(validUntilObj);
            if (validUntil < DateTime.Today) return "status-badge-expired";
        }

        string s = statusObj != null ? statusObj.ToString().ToLower() : "";
        if (s == "active") return "status-active";
        if (s == "inactive") return "status-inactive";
        return "status-badge-expired";
    }

    public string GetEffectiveStatus(object statusObj, object validUntilObj)
    {
        if (validUntilObj != null && validUntilObj != DBNull.Value)
        {
            DateTime validUntil = Convert.ToDateTime(validUntilObj);
            if (validUntil < DateTime.Today) return "Expired";
        }
        return statusObj != null ? statusObj.ToString() : "Inactive";
    }
}
