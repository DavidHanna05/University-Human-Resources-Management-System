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
    public partial class Apply_for_unpaid_leave : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void submitUnpaidLeave(object sender, EventArgs e)
        {
            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 1. Check Session
                if (Session["user"] == null)
                {
                    Response.Redirect("AcademicEmployeeLogin.aspx");
                    return;
                }

                int empID = Convert.ToInt32(Session["user"]);

                // 2. Validate Inputs (Empty Check)
                if (string.IsNullOrWhiteSpace(txtStartDate.Text) || string.IsNullOrWhiteSpace(txtEndDate.Text))
                {
                    ShowPopup("Error: Please select both start and end dates.", "error");
                    return;
                }

                // ---------------------------------------------------
                // NEW LOGIC: Validate Date Range & Duration
                // ---------------------------------------------------
                if (DateTime.TryParse(txtStartDate.Text, out DateTime dtStart) && DateTime.TryParse(txtEndDate.Text, out DateTime dtEnd))
                {
                    // Check order
                    if (dtEnd < dtStart)
                    {
                        ShowPopup("Error: End date cannot be before start date.", "error");
                        return;
                    }

                    // Check Duration (Inclusive of start day, so +1)
                    double totalDays = (dtEnd - dtStart).TotalDays + 1;

                    if (totalDays > 30)
                    {
                        ShowPopup("Error: The leave cannot exceed 30 days.", "error");
                        return;
                    }
                }
                else
                {
                    ShowPopup("Error: Invalid date format.", "error");
                    return;
                }
                // ---------------------------------------------------

                if (string.IsNullOrWhiteSpace(txtFileName.Text))
                {
                    ShowPopup("Error: A memo file name is required.", "error");
                    return;
                }

                // 3. Prepare Command
                SqlCommand cmd = new SqlCommand("Submit_unpaid", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@employee_ID", empID));
                cmd.Parameters.Add(new SqlParameter("@start_date", txtStartDate.Text));
                cmd.Parameters.Add(new SqlParameter("@end_date", txtEndDate.Text));
                cmd.Parameters.Add(new SqlParameter("@file_name", txtFileName.Text));
                cmd.Parameters.Add(new SqlParameter("@document_description", txtDocDesc.Text));

                // 4. Execute
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Success Popup
                    ShowPopup("Unpaid Leave request submitted successfully!", "success");
                }
                catch (SqlException ex)
                {
                    // Error Popup
                    ShowPopup("Database Error: " + ex.Message, "error");
                }
            }
        }

        // Helper function to trigger the JS popup
        private void ShowPopup(string message, string type)
        {
            string script = $"showPopup('{message.Replace("'", "\\'")}', '{type}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
        }
    }
}