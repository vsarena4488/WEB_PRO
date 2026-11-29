using System;
using System.IO;
using System.Linq;
using System.Web.UI;

public partial class MasterPages_User : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
    }

    public string GetUserGreeting()
    {
        if (Session["FullName"] != null)
        {
            string fullName = Session["FullName"].ToString().Trim();
            string[] parts = fullName.Split(' ');
            return parts.Length > 0 ? parts[0] : fullName;
        }
        return "Traveler";
    }

    public string GetUserInitial()
    {
        if (Session["FullName"] != null)
        {
            string fullName = Session["FullName"].ToString().Trim();
            return !string.IsNullOrEmpty(fullName) ? fullName.Substring(0, 1).ToUpper() : "U";
        }
        return "U";
    }

    public string IsActive(params string[] pageNames)
    {
        string currentPage = Path.GetFileName(Request.Path);
        return pageNames.Any(p => string.Equals(currentPage, p, StringComparison.OrdinalIgnoreCase)) ? "active" : "";
    }
}
