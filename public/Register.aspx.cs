using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Public_Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var authMaster = Master as MasterPages_Auth;
        if (authMaster != null)
        {
            authMaster.BackUrl = ResolveUrl("~/Public/Home.aspx");
        }
    }

    protected void cvTerms_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = chkTerms.Checked;
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string fullName = (firstName + " " + lastName).Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();

            pnlRegisterError.Visible = false;

            try
            {
                // 1. Check if account with this email already exists
                string checkQuery = "SELECT COUNT(*) FROM [dbo].[Users] WHERE [Email] = @Email";
                SqlParameter[] checkParams = {
                    new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email }
                };

                int existingCount = Convert.ToInt32(DbHelper.ExecuteScalar(checkQuery, checkParams));
                if (existingCount > 0)
                {
                    pnlRegisterError.Visible = true;
                    litRegisterError.Text = "An account with this email already exists. Please <a href='Login.aspx' style='color:#1d4ed8; text-decoration:underline; font-weight:600;'>log in here</a>.";
                    return;
                }

                // 2. Insert new user into Users table
                string insertQuery = @"INSERT INTO [dbo].[Users] 
                    ([FullName], [Email], [Password], [Phone], [Status], [CreatedAt]) 
                    VALUES (@FullName, @Email, @Password, @Phone, 'Active', GETDATE());";

                SqlParameter[] insertParams = {
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = email },
                    new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone }
                };

                DbHelper.ExecuteNonQuery(insertQuery, insertParams);

                // 3. Clear session so the user must log in with their credentials
                Session.Clear();

                // 4. Redirect to Login page with registered=1 parameter
                Response.Redirect("~/Public/Login.aspx?registered=1", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Normal redirect exception in ASP.NET - ignore
            }
            catch (Exception ex)
            {
                pnlRegisterError.Visible = true;
                litRegisterError.Text = "Registration could not be completed: " + ex.Message;
            }
        }
    }
}
