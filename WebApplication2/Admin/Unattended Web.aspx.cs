using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Unattended_Web : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RemU(object sender, EventArgs e)
        {
            // Validate Empty Input
            if (string.IsNullOrWhiteSpace(Unattendedemp.Text))
            {
                ShowPopup("Please enter an Employee ID.");
                return;
            }

            // Validate numeric input
            int id;
            if (!int.TryParse(Unattendedemp.Text.Trim(), out id))
            {
                ShowPopup("Employee ID must be a number.");
                return;
            }

            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("Remove_DayOff", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@employee_ID", id));

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                        ShowPopup("Unattended day-off records removed successfully.");
                    else
                        ShowPopup("No unattended day-off records found for this employee.");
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