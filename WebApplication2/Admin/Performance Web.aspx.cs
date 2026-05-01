using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Performance_Web : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadPerformance();
        }

        private void LoadPerformance()
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"]?.ToString();

                if (string.IsNullOrWhiteSpace(connStr))
                {
                    ShowPopup("Database connection string is missing.");
                    return;
                }

                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT * FROM allPerformance", conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Text = "Displaying winter's performance records";
                        gvPerformance.DataSource = dt;
                        gvPerformance.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "No performance records available.";
                        gvPerformance.DataSource = null;
                        gvPerformance.DataBind();
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowPopup("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                ShowPopup("Unexpected error: " + ex.Message);
            }
        }

        protected void btnBackToAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminHomePage.aspx");
        }

        private void ShowPopup(string message)
        {
            string script = $"showPopup('{message.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", script, true);
        }
    }
}