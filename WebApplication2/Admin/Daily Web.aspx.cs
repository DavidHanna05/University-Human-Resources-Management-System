using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Daily_Web : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // No initialization required
        }

        protected void updates_daily(object sender, EventArgs e)
        {
            // Trim and validate input
            string raw = dailystatustext?.Text?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                ShowPopup("Please enter the Employee ID.");
                return;
            }

            if (!int.TryParse(raw, out int employeeId))
            {
                ShowPopup("Invalid Employee ID. Please enter a numeric value.");
                return;
            }

            // Get connection string
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"]?.ToString();
            if (string.IsNullOrWhiteSpace(connStr))
            {
                ShowPopup("Database connection string is not configured.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Update_Employment_Status", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@Employee_ID", employeeId));

                    conn.Open();
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                        ShowPopup("Employee's daily status has been updated successfully.");
                    else
                        ShowPopup("No employee found with the given ID.");
                }
            }
            catch (SqlException sqlEx)
            {
                ShowPopup("Database error: " + sqlEx.Message);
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

        /// <summary>
        /// Calls the front-end showModal(message) JavaScript function to display messages.
        /// </summary>
        private void ShowPopup(string message)
        {
            string safe = message?.Replace("'", "\\'") ?? "";
            string script = $"showModal('{safe}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowPopup", script, true);
        }
    }
}