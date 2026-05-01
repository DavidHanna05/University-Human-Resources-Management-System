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
    public partial class Apply_for_a_medical_leave : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void submitMedicalLeave(object sender, EventArgs e)
        {
            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            // 1. Check Session First
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int empID = Convert.ToInt32(Session["user"]);

            // 2. Validate Inputs
            if (string.IsNullOrWhiteSpace(txtStartDate.Text) || string.IsNullOrWhiteSpace(txtEndDate.Text))
            {
                ShowPopup("Error: Please select both start and end dates.", "error");
                return;
            }

            if (DateTime.TryParse(txtStartDate.Text, out DateTime dtStart) && DateTime.TryParse(txtEndDate.Text, out DateTime dtEnd))
            {
                if (dtEnd < dtStart)
                {
                    ShowPopup("Error: End date cannot be before start date.", "error");
                    return;
                }
            }
            else
            {
                ShowPopup("Error: Invalid date format.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                ShowPopup("Error: You must provide a file name.", "error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string selectedType = ddlMedicalType.SelectedValue;

                // ------------------------------------------------------------------
                // LOGIC 1: Check Part-Time Eligibility (Only applies to Maternity)
                // ------------------------------------------------------------------
                // Rule: "Part-time employees are not eligible for maternity leaves."

                if (selectedType.Equals("maternity", StringComparison.OrdinalIgnoreCase))
                {
                    string contractQuery = "SELECT type_of_contract FROM Employee WHERE employee_id = @id";
                    using (SqlCommand checkCmd = new SqlCommand(contractQuery, conn))
                    {
                        checkCmd.Parameters.Add(new SqlParameter("@id", empID));
                        object result = checkCmd.ExecuteScalar();

                        if (result != null)
                        {
                            string contractType = result.ToString().Trim().ToLower();
                            if (contractType == "part_time")
                            {
                                ShowPopup("Part-time employees are not eligible for Maternity Leave.", "error");
                                return; // Block request
                            }
                        }
                    }
                }
                // ------------------------------------------------------------------

                // ------------------------------------------------------------------
                // LOGIC 2: Check Gender Eligibility (Only applies to Maternity)
                // ------------------------------------------------------------------
                if (selectedType.Equals("maternity", StringComparison.OrdinalIgnoreCase))
                {
                    string genderQuery = "SELECT gender FROM Employee WHERE employee_id = @id";

                    using (SqlCommand checkCmd = new SqlCommand(genderQuery, conn))
                    {
                        checkCmd.Parameters.Add(new SqlParameter("@id", empID));
                        object result = checkCmd.ExecuteScalar();

                        if (result != null)
                        {
                            string gender = result.ToString().Trim().ToUpper();
                            // If gender is Male ('M'), block request
                            if (gender == "M")
                            {
                                ShowPopup("He is not eligible for Maternity Leave.", "error");
                                return;
                            }
                        }
                    }
                }
                // ------------------------------------------------------------------

                // 4. Proceed to Submit Leave
                using (SqlCommand cmd = new SqlCommand("Submit_medical", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@employee_ID", empID));
                    cmd.Parameters.Add(new SqlParameter("@start_date", txtStartDate.Text));
                    cmd.Parameters.Add(new SqlParameter("@end_date", txtEndDate.Text));
                    cmd.Parameters.Add(new SqlParameter("@medical_type", ddlMedicalType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@insurance_status", chkInsurance.Checked));
                    cmd.Parameters.Add(new SqlParameter("@disability_details", txtDisability.Text));
                    cmd.Parameters.Add(new SqlParameter("@file_name", txtFileName.Text));
                    cmd.Parameters.Add(new SqlParameter("@document_description", txtDocDesc.Text));

                    try
                    {
                        cmd.ExecuteNonQuery();
                        ShowPopup("Medical Leave applied successfully!", "success");
                    }
                    catch (SqlException ex)
                    {
                        ShowPopup("Database Error: " + ex.Message, "error");
                    }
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