using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Users : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadUsers();
        }
    }

    public void LoadUsers()
    {
        try
        {
            string search = txtUserSearch.Text.Trim();
            string status = ddlUserStatus.SelectedValue;

            string query = @"SELECT [UserId], [FullName], [Email], [Phone], [Address], [Status], [CreatedAt],
                                    (SELECT COUNT(*) FROM [dbo].[Bookings] b WHERE b.[UserId] = u.[UserId]) AS [BookingCount]
                             FROM [dbo].[Users] u
                             WHERE 1=1 ";

            List<SqlParameter> pList = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(search))
            {
                query += @" AND ([FullName] LIKE '%' + @Search + '%' 
                             OR [Email] LIKE '%' + @Search + '%' 
                             OR [Phone] LIKE '%' + @Search + '%' 
                             OR [Address] LIKE '%' + @Search + '%') ";
                pList.Add(new SqlParameter("@Search", search));
            }
            if (!string.IsNullOrEmpty(status))
            {
                query += " AND [Status] = @Status ";
                pList.Add(new SqlParameter("@Status", status));
            }

            query += " ORDER BY [CreatedAt] DESC";

            DataTable dt = DbHelper.ExecuteDataTable(query, pList.ToArray());

            if (dt.Rows.Count > 0)
            {
                rptUsers.DataSource = dt;
                rptUsers.DataBind();
                pnlNoUsers.Visible = false;
                lblUserCount.Text = "Showing " + dt.Rows.Count + " user account" + (dt.Rows.Count > 1 ? "s" : "");
            }
            else
            {
                rptUsers.DataSource = null;
                rptUsers.DataBind();
                pnlNoUsers.Visible = true;
                lblUserCount.Text = "Showing 0 users";
            }
        }
        catch (Exception ex)
        {
            pnlNoUsers.Visible = true;
            lblUserCount.Text = "Error: " + ex.Message;
        }
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        LoadUsers();
    }

    protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int userId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ToggleStatus")
        {
            try
            {
                string sql = @"UPDATE [dbo].[Users] 
                               SET [Status] = CASE WHEN [Status] = 'Active' THEN 'Inactive' ELSE 'Active' END 
                               WHERE [UserId] = @Id";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@Id", userId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('User', 'User Status Updated', @Desc, 'blue', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Toggled status for User ID: " + userId) });

                LoadUsers();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not update user: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
        else if (e.CommandName == "DeleteUser")
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Wishlist] WHERE [UserId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", userId) });
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Reviews] WHERE [UserId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", userId) });
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Bookings] WHERE [UserId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", userId) });
                DbHelper.ExecuteNonQuery("DELETE FROM [dbo].[Users] WHERE [UserId] = @Id",
                    new SqlParameter[] { new SqlParameter("@Id", userId) });

                DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                    VALUES ('User', 'User Deleted', @Desc, 'red', GETDATE())",
                    new SqlParameter[] { new SqlParameter("@Desc", "Deleted User ID: " + userId) });

                LoadUsers();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Could not delete user: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }

    public string GetInitials(object nameObj)
    {
        if (nameObj == null) return "U";
        string name = nameObj.ToString().Trim();
        if (string.IsNullOrEmpty(name)) return "U";

        string[] parts = name.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
        }
        return name.Substring(0, Math.Min(2, name.Length)).ToUpper();
    }
}
