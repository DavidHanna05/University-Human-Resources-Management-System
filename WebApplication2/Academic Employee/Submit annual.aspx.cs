using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class Submit_annual : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Submit_Annual(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            // 1. Validate Inputs
            if (string.IsNullOrWhiteSpace(replacement.Text))
            {
                ShowPopup("Please enter a Replacement ID.", "error");
                return;
            }
            if (string.IsNullOrWhiteSpace(from.Text) || string.IsNullOrWhiteSpace(to.Text))
            {
                ShowPopup("Please select both Start and End dates.", "error");
                return;
            }

            // ---------------------------------------------------
            // Optional: Validate Date Logic (End < Start)
            // ---------------------------------------------------
            if (DateTime.TryParse(from.Text, out DateTime dtStart) && DateTime.TryParse(to.Text, out DateTime dtEnd))
            {
                if (dtEnd < dtStart)
                {
                    ShowPopup("Error: End date cannot be before start date.", "error");
                    return;
                }
            }

            int employeeId = Convert.ToInt32(Session["user"]);

            // Parse Replacement ID safely
            if (!int.TryParse(replacement.Text, out int replacementId))
            {
                ShowPopup("Invalid Replacement ID format.", "error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // ---------------------------------------------------------
                // NEW LOGIC: Check Part-Time Eligibility
                // ---------------------------------------------------------
                string checkContractQuery = "SELECT type_of_contract FROM Employee WHERE employee_id = @id";
                using (SqlCommand checkCmd = new SqlCommand(checkContractQuery, conn))
                {
                    checkCmd.Parameters.Add(new SqlParameter("@id", employeeId));
                    object result = checkCmd.ExecuteScalar();

                    if (result != null)
                    {
                        string contractType = result.ToString().Trim().ToLower();

                        // Check against 'part_time'
                        if (contractType == "part_time")
                        {
                            ShowPopup("Part-time employees are not eligible for Annual Leave.", "error");
                            return; // Stop execution
                        }
                    }
                }
                // ---------------------------------------------------------

                // 2. Submit Leave if Eligible
                SqlCommand cmd = new SqlCommand("Submit_annual", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@employee_ID", employeeId));
                cmd.Parameters.Add(new SqlParameter("@replacement_emp", replacementId));
                cmd.Parameters.Add(new SqlParameter("@start_date", from.Text));
                cmd.Parameters.Add(new SqlParameter("@end_date", to.Text));

                try
                {
                    // Connection is already open
                    cmd.ExecuteNonQuery();
                    ShowPopup("Annual Leave submitted successfully!", "success");
                }
                catch (SqlException ex)
                {
                    // This handles errors like "Replacement ID does not exist"
                    ShowPopup("Database Error: " + ex.Message, "error");
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void ShowPopup(string message, string type)
        {
            string script = $"showPopup('{message.Replace("'", "\\'")}', '{type}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
        }
    }
}