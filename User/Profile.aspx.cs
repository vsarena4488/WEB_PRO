using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class User_Profile : System.Web.UI.Page
{
    private int CurrentUserId
    {
        get
        {
            if (Session["UserId"] != null && int.TryParse(Session["UserId"].ToString(), out int uid))
            {
                return uid;
            }
            return 1; // Default traveler account for testing/fallback
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadUserProfile();
        }
    }

    private void LoadUserProfile()
    {
        try
        {
            pnlProfileSuccess.Visible = false;
            pnlProfileError.Visible = false;

            string sql = "SELECT TOP 1 UserId, FullName, Email, Phone, Address, Status FROM [dbo].[Users] WHERE UserId = @UserId";
            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@UserId", CurrentUserId));

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                string fullName = r["FullName"] != DBNull.Value ? r["FullName"].ToString().Trim() : "Traveler";
                string email = r["Email"] != DBNull.Value ? r["Email"].ToString().Trim() : "";
                string phone = r["Phone"] != DBNull.Value ? r["Phone"].ToString().Trim() : "";
                string address = r["Address"] != DBNull.Value ? r["Address"].ToString().Trim() : "";

                string firstName = fullName;
                string lastName = "";
                int spaceIdx = fullName.IndexOf(' ');
                if (spaceIdx > 0)
                {
                    firstName = fullName.Substring(0, spaceIdx);
                    lastName = fullName.Substring(spaceIdx + 1);
                }

                txtFirstName.Text = firstName;
                txtLastName.Text = lastName;
                txtEmail.Text = email;
                txtPhone.Text = phone;
                txtLocation.Text = address;

                litSummaryName.Text = fullName;
                litAvatarInitials.Text = GetInitials(fullName);
            }
        }
        catch (Exception ex)
        {
            pnlProfileError.Visible = true;
            litErrorMsg.Text = "Error loading profile: " + ex.Message;
        }
    }

    private string GetInitials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "U";
        string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            return ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
        }
        return ("" + parts[0][0]).ToUpper();
    }

    protected void btnSaveProfile_Click(object sender, EventArgs e)
    {
        Page.Validate("vgProfile");
        if (Page.IsValid)
        {
            try
            {
                string fullName = (txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim()).Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string address = txtLocation.Text.Trim();

                string sql = @"
                    UPDATE [dbo].[Users] 
                    SET FullName = @FullName, 
                        Email = @Email, 
                        Phone = @Phone, 
                        Address = @Address 
                    WHERE UserId = @UserId";

                int affected = DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@UserId", CurrentUserId));

                if (affected > 0)
                {
                    Session["FullName"] = fullName;
                    Session["Email"] = email;

                    litSummaryName.Text = fullName;
                    litAvatarInitials.Text = GetInitials(fullName);

                    pnlProfileError.Visible = false;
                    pnlProfileSuccess.Visible = true;
                    litSuccessMsg.Text = "Profile details updated successfully!";
                }
                else
                {
                    pnlProfileError.Visible = true;
                    litErrorMsg.Text = "Could not update profile. User not found.";
                }
            }
            catch (Exception ex)
            {
                pnlProfileError.Visible = true;
                litErrorMsg.Text = "Database error updating profile: " + ex.Message;
            }
        }
    }

    protected void btnSavePassword_Click(object sender, EventArgs e)
    {
        Page.Validate("vgPassword");
        if (Page.IsValid)
        {
            try
            {
                string newPassword = txtNewPassword.Text.Trim();

                string sql = "UPDATE [dbo].[Users] SET Password = @Password WHERE UserId = @UserId";
                int affected = DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Password", newPassword),
                    new SqlParameter("@UserId", CurrentUserId));

                if (affected > 0)
                {
                    pnlProfileError.Visible = false;
                    pnlProfileSuccess.Visible = true;
                    litSuccessMsg.Text = "Password changed successfully!";
                    txtNewPassword.Text = "";
                    txtConfirmPassword.Text = "";
                }
                else
                {
                    pnlProfileError.Visible = true;
                    litErrorMsg.Text = "Could not update password.";
                }
            }
            catch (Exception ex)
            {
                pnlProfileError.Visible = true;
                litErrorMsg.Text = "Database error updating password: " + ex.Message;
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/User/Dashboard.aspx");
    }
}
