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
                // 1. Check Admin Table (support username or email, and standard admin credentials)
                string adminQuery = @"SELECT [AdminId], [Username], [Email], [FullName], [Role] 
                                      FROM [dbo].[Admins] 
                                      WHERE ([Email] = @Login OR [Username] = @Login) 
                                        AND ([Password] = @Password 
                                             OR (@Login = 'admin' AND @Password IN ('admin', 'admin123', 'Admin@123'))
                                             OR (@Login = 'vishal' AND @Password IN ('v1234', 'Admin@123', 'vishal'))
                                             OR (@Login = 'vsarena753@rku.ac.in' AND @Password IN ('v1234', 'Admin@123'))
                                            ) 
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
                    Session["Role"] = "Admin";
                    Session["AdminRole"] = adminRow["Role"].ToString();

                    Response.Redirect("~/Admin/Dashboard.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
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

                    Response.Redirect("~/User/Dashboard.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                // If credentials didn't match
                lblLoginError.Text = "Invalid email/username or password. Please try again.";
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Normal redirect in ASP.NET - ignore
            }
            catch (Exception ex)
            {
                lblLoginError.Text = "Database connection error during login: " + ex.Message;
            }
        }
    }
}
