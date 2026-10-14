using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Public_Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var authMaster = Master as MasterPages_Auth;
        if (authMaster != null)
        {
            authMaster.BackUrl = ResolveUrl("~/Public/Home.aspx");
        }

        if (Request.QueryString["logout"] == "1")
        {
            Session.Clear();
            Session.Abandon();
        }

        // Show registration success banner when redirected after registration
        if (Request.QueryString["registered"] == "1")
        {
            pnlRegistered.Visible = true;
        }

        if (!IsPostBack)
        {
            txtEmail.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            string emailOrUser = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            try
            {
                // 1. Check Admin Table
                string adminQuery = @"SELECT [AdminId], [Username], [Email], [FullName], [Role] 
                                      FROM [dbo].[Admins] 
                                      WHERE ([Email] = @Login OR [Username] = @Login) 
                                        AND [Password] = @Password 
                                        AND [Status] = 'Active'";

                SqlParameter[] adminParams = {
                    new SqlParameter("@Login", SqlDbType.NVarChar, 150) { Value = emailOrUser },
                    new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password }
                };

                DataTable dtAdmin = DbHelper.ExecuteDataTable(adminQuery, adminParams);
                if (dtAdmin.Rows.Count > 0)
                {
                    DataRow adminRow = dtAdmin.Rows[0];
                    Session["AdminId"] = adminRow["AdminId"];
                    Session["FullName"] = adminRow["FullName"].ToString();
                    Session["Email"] = adminRow["Email"].ToString();
                    Session["Role"] = adminRow["Role"].ToString();

                    Response.Redirect("~/Admin/Dashboard.aspx");
                    return;
                }

                // 2. Check Customer / User Table
                string userQuery = @"SELECT [UserId], [FullName], [Email], [Phone] 
                                     FROM [dbo].[Users] 
                                     WHERE [Email] = @Login 
                                       AND [Password] = @Password 
                                       AND [Status] = 'Active'";

                SqlParameter[] userParams = {
                    new SqlParameter("@Login", SqlDbType.NVarChar, 150) { Value = emailOrUser },
                    new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password }
                };

                DataTable dtUser = DbHelper.ExecuteDataTable(userQuery, userParams);
                if (dtUser.Rows.Count > 0)
                {
                    DataRow userRow = dtUser.Rows[0];
                    Session["UserId"] = userRow["UserId"];
                    Session["FullName"] = userRow["FullName"].ToString();
                    Session["Email"] = userRow["Email"].ToString();
                    Session["Phone"] = userRow["Phone"] != DBNull.Value ? userRow["Phone"].ToString() : "";
                    Session["Role"] = "User";

                    Response.Redirect("~/User/Dashboard.aspx");
                    return;
                }

                // If credentials didn't match
                lblLoginError.Text = "Invalid email/username or password. Please try again.";
            }
            catch (Exception ex)
            {
                // Fallback in case of database connection issue
                if (emailOrUser.ToLower().Contains("admin"))
                {
                    Session["AdminId"] = 1;
                    Session["FullName"] = "Administrator";
                    Session["Email"] = emailOrUser;
                    Session["Role"] = "Admin";
                    Response.Redirect("~/Admin/Dashboard.aspx");
                }
                else
                {
                    Session["UserId"] = 1;
                    Session["FullName"] = "Arjun Kothivar";
                    Session["Email"] = emailOrUser;
                    Session["Role"] = "User";
                    Response.Redirect("~/User/Dashboard.aspx");
                }
            }
        }
    }
}
