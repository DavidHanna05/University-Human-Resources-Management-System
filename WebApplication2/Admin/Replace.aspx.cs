using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Replace : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void replace_Click(object sender, EventArgs e)
        {
            // EMP1
            if (string.IsNullOrWhiteSpace(emp1.Text) || !int.TryParse(emp1.Text, out int id1))
            {
                ShowPopup("Please enter a valid numeric EMP1 ID.");
                return;
            }

            // EMP2
            if (string.IsNullOrWhiteSpace(emp2.Text) || !int.TryParse(emp2.Text, out int id2))
            {
                ShowPopup("Please enter a valid numeric EMP2 ID.");
                return;
            }

            // START DATE
            if (!DateTime.TryParse(txtStartDate.Text, out DateTime fromDate))
            {
                ShowPopup("Enter a valid Start Date.");
                return;
            }

            // END DATE
            if (!DateTime.TryParse(txtEndDate.Text, out DateTime toDate))
            {
                ShowPopup("Enter a valid End Date.");
                return;
            }

            if (fromDate > toDate)
            {
                ShowPopup("Start Date cannot be later than End Date.");
                return;
            }

            // Connection string
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"]?.ToString();
            if (string.IsNullOrWhiteSpace(connStr))
            {
                ShowPopup("Database connection is missing.");
                return;
            }

            // ➤ CHECK IF EMP2 ALREADY HAS AN OVERLAPPING REPLACEMENT
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 1
                    FROM Employee_Replace_Employee
                    WHERE Emp2_ID = @Emp2_ID
                      AND NOT (to_date < @from_date OR from_date > @to_date)
                ", conn))
                {
                    cmd.Parameters.AddWithValue("@Emp2_ID", id2);
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    conn.Open();
                    var exists = cmd.ExecuteScalar();

                    if (exists != null)
                    {
                        ShowPopup("This employee (Emp2) already has an overlapping replacement period.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPopup("Error checking Emp2 assignment: " + ex.Message);
                return;
            }

            // ➤ IF SAFE → CALL STORED PROCEDURE
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("Replace_employee", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Emp1_ID", id1);
                    cmd.Parameters.AddWithValue("@Emp2_ID", id2);
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowPopup("Employee 1 has successfully replaced Employee 2.");
            }
            catch (Exception ex)
            {
                ShowPopup("Error: " + ex.Message);
            }
        }

        protected void btnBackToAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminHomePage.aspx");
        }

        private void ShowPopup(string message)
        {
            string safe = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", $"showModal('{safe}');", true);
        }
    }
}