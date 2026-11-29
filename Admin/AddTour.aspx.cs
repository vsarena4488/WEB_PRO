using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

public partial class Admin_AddTour : System.Web.UI.Page
{
    private int EditTourId
    {
        get
        {
            string idStr = Request.QueryString["id"] ?? Request.QueryString["tourId"];
            if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int id) && id > 0)
            {
                return id;
            }
            return 0;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCategories();
            if (EditTourId > 0)
            {
                LoadTourForEdit(EditTourId);
            }
        }
    }

    private void LoadCategories()
    {
        try
        {
            DataTable dt = DbHelper.ExecuteDataTable("SELECT CategoryId, CategoryName FROM [dbo].[Categories] ORDER BY CategoryName");
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem("Select a category...", ""));
            foreach (DataRow r in dt.Rows)
            {
                ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem(r["CategoryName"].ToString(), r["CategoryId"].ToString()));
            }
        }
        catch
        {
        }
    }

    private void LoadTourForEdit(int tourId)
    {
        try
        {
            string sql = "SELECT TourId, CategoryId, TourName, Location, Duration, BasePrice, Description, CoverImage, Status FROM [dbo].[Tours] WHERE TourId = @TourId";
            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@TourId", tourId));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtTourName.Text = r["TourName"].ToString();
                txtLocation.Text = r["Location"].ToString();
                if (ddlCategory.Items.FindByValue(r["CategoryId"].ToString()) != null)
                {
                    ddlCategory.SelectedValue = r["CategoryId"].ToString();
                }
                txtDuration.Text = r["Duration"].ToString();
                txtBasePrice.Text = Convert.ToDecimal(r["BasePrice"]).ToString("0.##");
                if (ddlStatus.Items.FindByValue(r["Status"].ToString()) != null)
                {
                    ddlStatus.SelectedValue = r["Status"].ToString();
                }
                txtDescription.Text = r["Description"] != DBNull.Value ? r["Description"].ToString() : "";
                btnCreateTour.Text = "Update Tour Package";
            }
        }
        catch
        {
        }
    }

    protected void btnCreateTour_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (Page.IsValid)
        {
            string tourName = txtTourName.Text.Trim();
            string location = txtLocation.Text.Trim();
            int categoryId = 1;
            int.TryParse(ddlCategory.SelectedValue, out categoryId);
            if (categoryId <= 0) categoryId = 1;

            string duration = txtDuration.Text.Trim();
            decimal basePrice = 0;
            decimal.TryParse(txtBasePrice.Text.Trim(), out basePrice);
            string status = ddlStatus.SelectedValue;
            string description = txtDescription.Text.Trim();
            string coverImagePath = null;

            // Handle Cover Image Upload
            if (fuCoverImage.HasFile)
            {
                try
                {
                    string ext = Path.GetExtension(fuCoverImage.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                    {
                        string fileName = Guid.NewGuid().ToString("N") + ext;
                        string saveFolder = Server.MapPath("~/Assets/images/");
                        if (!Directory.Exists(saveFolder))
                        {
                            Directory.CreateDirectory(saveFolder);
                        }
                        string fullPath = Path.Combine(saveFolder, fileName);
                        fuCoverImage.SaveAs(fullPath);
                        coverImagePath = "~/Assets/images/" + fileName;
                    }
                }
                catch
                {
                }
            }

            try
            {
                if (EditTourId > 0)
                {
                    // UPDATE Existing Tour
                    string updateSql = @"UPDATE [dbo].[Tours] 
                        SET [CategoryId] = @CategoryId,
                            [TourName] = @TourName,
                            [Location] = @Location,
                            [Duration] = @Duration,
                            [BasePrice] = @BasePrice,
                            [Description] = @Description,
                            [Status] = @Status" +
                            (!string.IsNullOrEmpty(coverImagePath) ? ", [CoverImage] = @CoverImage " : " ") +
                        "WHERE [TourId] = @TourId";

                    SqlParameter[] p = {
                        new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId },
                        new SqlParameter("@TourName", SqlDbType.NVarChar, 150) { Value = tourName },
                        new SqlParameter("@Location", SqlDbType.NVarChar, 150) { Value = location },
                        new SqlParameter("@Duration", SqlDbType.NVarChar, 50) { Value = duration },
                        new SqlParameter("@BasePrice", SqlDbType.Decimal) { Value = basePrice },
                        new SqlParameter("@Description", SqlDbType.NVarChar, -1) { Value = string.IsNullOrEmpty(description) ? (object)DBNull.Value : description },
                        new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status },
                        new SqlParameter("@TourId", SqlDbType.Int) { Value = EditTourId }
                    };

                    if (!string.IsNullOrEmpty(coverImagePath))
                    {
                        Array.Resize(ref p, p.Length + 1);
                        p[p.Length - 1] = new SqlParameter("@CoverImage", SqlDbType.NVarChar, 250) { Value = coverImagePath };
                    }

                    DbHelper.ExecuteNonQuery(updateSql, p);

                    // Audit Log
                    DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                        VALUES ('Tour', 'Tour Updated', @Desc, 'blue', GETDATE())",
                        new SqlParameter[] { new SqlParameter("@Desc", "Updated package: " + tourName) });
                }
                else
                {
                    // INSERT New Tour
                    if (string.IsNullOrEmpty(coverImagePath))
                    {
                        coverImagePath = "~/Assets/images/goa.jpg";
                    }

                    string insertTourQuery = @"INSERT INTO [dbo].[Tours] 
                        ([CategoryId], [TourName], [Location], [Duration], [BasePrice], [Description], [CoverImage], [Status], [CreatedAt])
                        VALUES (@CategoryId, @TourName, @Location, @Duration, @BasePrice, @Description, @CoverImage, @Status, GETDATE());";

                    SqlParameter[] tourParams = {
                        new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId },
                        new SqlParameter("@TourName", SqlDbType.NVarChar, 150) { Value = tourName },
                        new SqlParameter("@Location", SqlDbType.NVarChar, 150) { Value = location },
                        new SqlParameter("@Duration", SqlDbType.NVarChar, 50) { Value = duration },
                        new SqlParameter("@BasePrice", SqlDbType.Decimal) { Value = basePrice },
                        new SqlParameter("@Description", SqlDbType.NVarChar, -1) { Value = string.IsNullOrEmpty(description) ? (object)DBNull.Value : description },
                        new SqlParameter("@CoverImage", SqlDbType.NVarChar, 250) { Value = coverImagePath },
                        new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status }
                    };

                    DbHelper.ExecuteNonQuery(insertTourQuery, tourParams);

                    // Audit Log
                    DbHelper.ExecuteNonQuery(@"INSERT INTO [dbo].[AdminActivities] ([ActivityType], [Title], [Description], [BadgeColor], [CreatedAt])
                        VALUES ('Tour', 'New Tour Created', @Desc, 'blue', GETDATE())",
                        new SqlParameter[] { new SqlParameter("@Desc", "Created package: " + tourName + " (" + location + ")") });
                }

                Response.Redirect("~/Admin/Tours.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                vsAddTour.HeaderText = "Failed to save tour: " + ex.Message;
            }
        }
    }
}
