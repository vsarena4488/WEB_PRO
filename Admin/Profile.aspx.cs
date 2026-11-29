using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Admin_Profile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminId"] == null)
        {
            Response.Redirect("~/Public/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            pnlAdminSuccess.Visible = false;
            pnlAdminError.Visible = false;
            LoadAdminProfile();
        }
    }

    private int GetCurrentAdminId()
    {
        if (Session["AdminId"] != null)
        {
            int id = 0;
            if (int.TryParse(Session["AdminId"].ToString(), out id)) return id;
        }
        return 1;
    }

    private void LoadAdminProfile()
    {
        try
        {
            int adminId = GetCurrentAdminId();
            DataTable dt = DbHelper.ExecuteDataTable("SELECT * FROM [dbo].[Admins] WHERE [AdminId] = @Id",
                new SqlParameter[] { new SqlParameter("@Id", adminId) });

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                string fullName = r["FullName"].ToString();
                string email = r["Email"].ToString();
                string role = r["Role"] != DBNull.Value ? r["Role"].ToString() : "Administrator";

                lblSidebarFullName.Text = fullName;
                lblSidebarRole.Text = role;
                lblSidebarEmail.Text = email;
                lblSidebarInitials.Text = GetInitials(fullName);

                if (r["CreatedAt"] != DBNull.Value)
                {
                    lblSidebarJoined.Text = Convert.ToDateTime(r["CreatedAt"]).ToString("MMMM yyyy");
                }
                else
                {
                    lblSidebarJoined.Text = "Active";
                }

                string[] nameParts = fullName.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                txtAdminFirstName.Text = nameParts.Length > 0 ? nameParts[0] : fullName;
                txtAdminLastName.Text = nameParts.Length > 1 ? nameParts[1] : "";
                txtAdminEmail.Text = email;
            }
        }
        catch (Exception ex)
        {
            lblErrorMessage.Text = "Error loading profile: " + ex.Message;
            pnlAdminError.Visible = true;
        }
    }

    protected void btnSaveAdminInfo_Click(object sender, EventArgs e)
    {
        Page.Validate("vgAdminProfile");
        if (!Page.IsValid) return;

        try
        {
            int adminId = GetCurrentAdminId();
            string firstName = txtAdminFirstName.Text.Trim();
            string lastName = txtAdminLastName.Text.Trim();
            string fullName = (firstName + " " + lastName).Trim();

            DbHelper.ExecuteNonQuery(@"UPDATE [dbo].[Admins] 
                SET [FullName] = @FullName 
                WHERE [AdminId] = @Id",
                new SqlParameter[] {
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Id", adminId)
                });

            Session["FullName"] = fullName;

            DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                VALUES ('Profile', 'Admin Profile Updated', @Desc, 'blue', GETDATE())",
                new SqlParameter[] { new SqlParameter("@Desc", "Profile updated for admin: " + fullName) });

            lblSuccessMessage.Text = "Administrator profile details updated successfully!";
            pnlAdminSuccess.Visible = true;
            pnlAdminError.Visible = false;

            LoadAdminProfile();
        }
        catch (Exception ex)
        {
            lblErrorMessage.Text = "Could not update profile: " + ex.Message;
            pnlAdminError.Visible = true;
            pnlAdminSuccess.Visible = false;
        }
    }

    protected void btnUpdateAdminPassword_Click(object sender, EventArgs e)
    {
        Page.Validate("vgAdminSecurity");
        if (!Page.IsValid) return;

        try
        {
            int adminId = GetCurrentAdminId();
            string currentPass = txtAdminCurrentPass.Text.Trim();
            string newPass = txtAdminNewPass.Text.Trim();

            // Verify current password
            object match = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM [dbo].[Admins] WHERE [AdminId] = @Id AND [Password] = @Pass",
                new SqlParameter[] {
                    new SqlParameter("@Id", adminId),
                    new SqlParameter("@Pass", currentPass)
                });

            if (match == null || Convert.ToInt32(match) == 0)
            {
                lblErrorMessage.Text = "Current password does not match our records.";
                pnlAdminError.Visible = true;
                pnlAdminSuccess.Visible = false;
                return;
            }

            // Update password
            DbHelper.ExecuteNonQuery("UPDATE [dbo].[Admins] SET [Password] = @NewPass WHERE [AdminId] = @Id",
                new SqlParameter[] {
                    new SqlParameter("@NewPass", newPass),
                    new SqlParameter("@Id", adminId)
                });

            DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                VALUES ('Security', 'Admin Password Changed', @Desc, 'green', GETDATE())",
                new SqlParameter[] { new SqlParameter("@Desc", "Password changed for Admin ID: " + adminId) });

            lblSuccessMessage.Text = "Security password updated successfully!";
            pnlAdminSuccess.Visible = true;
            pnlAdminError.Visible = false;

            txtAdminCurrentPass.Text = "";
            txtAdminNewPass.Text = "";
            txtAdminConfirmPass.Text = "";
        }
        catch (Exception ex)
        {
            lblErrorMessage.Text = "Error updating password: " + ex.Message;
            pnlAdminError.Visible = true;
            pnlAdminSuccess.Visible = false;
        }
    }

    private string GetInitials(string name)
    {
        if (string.IsNullOrEmpty(name)) return "A";
        string[] parts = name.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
        }
        return name.Substring(0, Math.Min(2, name.Length)).ToUpper();
    }
}
