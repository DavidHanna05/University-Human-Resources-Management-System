using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class Apply_for_a_compensation_leave : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void submitCompensationLeave(object sender, EventArgs e)
        {
            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 1. Validate Login Session
                if (Session["user"] == null)
                {
                    Response.Redirect("AcademicEmployeeLogin.aspx");
                    return;
                }
                int empID = Convert.ToInt32(Session["user"]);

                // 2. Validate Empty Inputs
                if (string.IsNullOrWhiteSpace(txtCompensationDate.Text) ||
                    string.IsNullOrWhiteSpace(txtOriginalWorkDate.Text))
                {
                    ShowPopup("Error: Please select both dates.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReplacementID.Text))
                {
                    ShowPopup("Error: You must provide a replacement employee ID.", "error");
                    return;
                }

                // ---------------------------------------------------------
                // NEW LOGIC: Date Comparison
                // Compensation Date (End/Leave Date) cannot be before Original Work Date (Start/Earned Date)
                // ---------------------------------------------------------
                if (DateTime.TryParse(txtCompensationDate.Text, out DateTime compDate) &&
                    DateTime.TryParse(txtOriginalWorkDate.Text, out DateTime workDate))
                {
                    if (compDate < workDate)
                    {
                        ShowPopup("Error: Compensation date cannot be before the original work date.", "error");
                        return; // Stop execution
                    }
                }
                else
                {
                    ShowPopup("Error: Invalid date format.", "error");
                    return;
                }
                // ---------------------------------------------------------

                SqlCommand cmd = new SqlCommand("Submit_compensation", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@employee_ID", empID));
                cmd.Parameters.Add(new SqlParameter("@compensation_date", txtCompensationDate.Text));
                cmd.Parameters.Add(new SqlParameter("@date_of_original_workday", txtOriginalWorkDate.Text));
                cmd.Parameters.Add(new SqlParameter("@reason", txtReason.Text));
                cmd.Parameters.Add(new SqlParameter("@rep_emp_id", txtReplacementID.Text));

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Success Popup
                    ShowPopup("Compensation Leave request submitted successfully!", "success");
                }
                catch (SqlException ex)
                {
                    // Database Error Popup
                    ShowPopup("Database Error: " + ex.Message, "error");
                }
            }
        }

        // Helper function to show the popup
        private void ShowPopup(string message, string type)
        {
            string script = $"showPopup('{message.Replace("'", "\\'")}', '{type}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
        }
    }
}