using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Leave_Web : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // No initialization required right now
        }

        protected void RemAL(object sender, EventArgs e)
        {
            // Trim and validate input
            string raw = RemoveApp?.Text?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                ShowPopup("Please enter an employee ID.");
                return;
            }

            if (!int.TryParse(raw, out int employeeId))
            {
                ShowPopup("Invalid ID. Please enter a numeric employee ID.");
                return;
            }

            // Get connection string safely
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"]?.ToString();
            if (string.IsNullOrWhiteSpace(connStr))
            {
                ShowPopup("Database connection string is not configured.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Remove_Approved_Leaves", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@employee_id", employeeId));

                    conn.Open();
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                        ShowPopup("Approved leaves removed successfully.");
                    else
                        ShowPopup("No approved leaves found for this employee.");
                }
            }
            catch (SqlException sqlEx)
            {
                // Consider logging sqlEx somewhere (file/db) in production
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
        /// Calls the front-end showPopup(message) JavaScript function to display messages.
        /// The front-end must have a JS function named showPopup(msg).
        /// </summary>
        private void ShowPopup(string message)
        {
            // Escape single quotes to avoid breaking the JS string literal
            string safe = message?.Replace("'", "\\'") ?? "";
            string script = $"showPopup('{safe}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowPopup", script, true);
        }
    }
}