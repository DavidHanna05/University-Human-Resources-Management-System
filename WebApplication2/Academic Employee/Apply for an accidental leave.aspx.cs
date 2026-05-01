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
    public partial class Apply_for_an_accidental_leave : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void submitAccidentalLeave(object sender, EventArgs e)
        {
            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 1. Check Session First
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
                // Validate Duration (Max 1 Day)
                // ---------------------------------------------------
                if (DateTime.TryParse(txtStartDate.Text, out DateTime dtStart) && DateTime.TryParse(txtEndDate.Text, out DateTime dtEnd))
                {
                    // Check if End Date is before Start Date
                    if (dtEnd < dtStart)
                    {
                        ShowPopup("Error: End date cannot be before start date.", "error");
                        return;
                    }

                    // Check if Start Date is different from End Date (Duration > 1 day)
                    // Accidental leave is strictly 1 day, so Start must equal End
                    if (dtStart.Date != dtEnd.Date)
                    {
                        ShowPopup("Error: Accidental leaves are strictly for 1 day only.", "error");
                        return;
                    }
                }
                else
                {
                    ShowPopup("Error: Invalid date format.", "error");
                    return;
                }

                // 3. Proceed to Submit (Part-time check removed)
                using (SqlCommand cmd = new SqlCommand("Submit_accidental", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@employee_ID", empID));
                    cmd.Parameters.Add(new SqlParameter("@start_date", txtStartDate.Text));
                    cmd.Parameters.Add(new SqlParameter("@end_date", txtEndDate.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();http://localhost:61496/Academic Employee/Submit annual.aspx.cs

                        // Success Popup
                        ShowPopup("Accidental Leave submitted successfully!", "success");
                    }
                    catch (SqlException ex)
                    {
                        // Error Popup
                        ShowPopup("Database Error: " + ex.Message, "error");
                    }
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