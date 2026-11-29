using System;
using System.IO;
using System.Linq;
using System.Web.UI;

public partial class MasterPages_Admin : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Must have AdminId in session
        if (Session["AdminId"] == null)
        {
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        // Ensure user is not an ordinary customer/traveler
        string role = Session["Role"]?.ToString() ?? "";
        if (string.Equals(role, "User", StringComparison.OrdinalIgnoreCase))
        {
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
    }

    public string GetAdminGreeting()
    {
        if (Session["FullName"] != null)
        {
            string fullName = Session["FullName"].ToString().Trim();
            string[] parts = fullName.Split(' ');
            return parts.Length > 0 ? parts[0] : fullName;
        }
        return "Administrator";
    }

    public string IsActive(params string[] pageNames)
    {
        string currentPage = Path.GetFileName(Request.Path);
        return pageNames.Any(p => string.Equals(currentPage, p, StringComparison.OrdinalIgnoreCase)) ? "active" : "";
    }
}
