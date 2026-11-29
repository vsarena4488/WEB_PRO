using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_Wishlist : System.Web.UI.Page
{
    private int CurrentUserId
    {
        get
        {
            if (Session["UserId"] != null && int.TryParse(Session["UserId"].ToString(), out int uid))
            {
                return uid;
            }
            return 0;
        }
    }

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
            LoadWishlist();
        }
    }

    private void LoadWishlist()
    {
        int uid = CurrentUserId;
        if (uid <= 0) return;

        try
        {
            string query = @"SELECT w.[WishlistId], w.[TourId], w.[AddedAt],
                                    t.[TourName], t.[Location], t.[Duration], t.[BasePrice],
                                    ISNULL(t.[CoverImage], '~/Assets/images/goa.jpg') as [CoverImage]
                             FROM [dbo].[Wishlist] w
                             JOIN [dbo].[Tours] t ON w.[TourId] = t.[TourId]
                             WHERE w.[UserId] = @UserId
                             ORDER BY w.[WishlistId] DESC";

            SqlParameter[] p = { new SqlParameter("@UserId", SqlDbType.Int) { Value = uid } };
            DataTable dt = DbHelper.ExecuteDataTable(query, p);

            if (dt.Rows.Count > 0)
            {
                rptWishlist.DataSource = dt;
                rptWishlist.DataBind();
                lblItemCount.Text = "(" + dt.Rows.Count + " item" + (dt.Rows.Count > 1 ? "s" : "") + ")";
                pnlEmptyWishlist.Visible = false;
            }
            else
            {
                rptWishlist.DataSource = null;
                rptWishlist.DataBind();
                lblItemCount.Text = "(0 items)";
                pnlEmptyWishlist.Visible = true;
            }
        }
        catch
        {
            rptWishlist.DataSource = null;
            rptWishlist.DataBind();
            lblItemCount.Text = "(0 items)";
            pnlEmptyWishlist.Visible = true;
        }
    }

    protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "RemoveWishlist")
        {
            int wishlistId = Convert.ToInt32(e.CommandArgument);
            int uid = CurrentUserId;
            if (uid <= 0) return;

            try
            {
                // Strict user isolation on delete
                string query = "DELETE FROM [dbo].[Wishlist] WHERE [WishlistId] = @WishlistId AND [UserId] = @UserId";
                SqlParameter[] p = {
                    new SqlParameter("@WishlistId", SqlDbType.Int) { Value = wishlistId },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = uid }
                };
                DbHelper.ExecuteNonQuery(query, p);

                LoadWishlist();
            }
            catch
            {
            }
        }
    }
}
