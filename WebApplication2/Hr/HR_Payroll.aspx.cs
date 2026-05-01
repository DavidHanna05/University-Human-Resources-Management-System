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
    public partial class WebForm6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnCreatePayroll_Click(object sender, EventArgs e)
        {
            // Get values from form
            if (!int.TryParse(txtEmpID.Text.Trim(), out int empID))
            {
                ShowAlert("Error", "Employee ID must be a valid number.", "error");
                return;
            }

            if (!DateTime.TryParse(txtFromDate.Text.Trim(), out DateTime fromDate) ||
                !DateTime.TryParse(txtToDate.Text.Trim(), out DateTime toDate))
            {
                ShowAlert("Error", "Please enter valid dates.", "error");
                return;
            }



            // Strip time part by converting to Date only
            //fromDate = fromDate.Date;
            //toDate = toDate.Date;

            if (!EmployeeExists(empID))
            {
                ShowAlert("Error", "Employee ID does not exist.", "error");
                return;
            }



            CreatePayroll(empID, fromDate, toDate);


        }

        private void CreatePayroll(int empID, DateTime fromDate, DateTime toDate)
        {
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("Add_Payroll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@employee_ID", SqlDbType.Int).Value = empID;
                    cmd.Parameters.Add("@from", SqlDbType.Date).Value = fromDate;
                    cmd.Parameters.Add("@to", SqlDbType.Date).Value = toDate;

                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        ShowAlert("Success", "Payroll created successfully!", "success");
                    else
                        ShowAlert("Error", "Payroll was not created. Check employee ID or database constraints.", "error");
                }

            }
            catch (Exception ex)
            {
                ShowAlert("Error", "An error occurred: " + ex.Message, "error");
            }
        }

        private bool EmployeeExists(int employeeId)
        {
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT dbo.fn_EmployeeExists(@employee_id)", con))
            {
                cmd.Parameters.Add("@employee_id", SqlDbType.Int).Value = employeeId;
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return false;

                // Convert to int or bool
                return Convert.ToBoolean(result);
            }
        }
        // Helper method to show SweetAlert
        private void ShowAlert(string title, string text, string icon)
        {
            string script = $@"Swal.fire({{
                icon: '{icon}',
                title: '{title}',
                text: '{text}',
                confirmButtonText: 'OK'
            }});";

            ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), script, true);
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("HR_Landing.aspx");
        }

        protected void HR_Acc_An_go(object sender, EventArgs e) { Response.Redirect("HR_Acc_An.aspx"); }
        protected void Unpaid_go(object sender, EventArgs e) { Response.Redirect("HR_Unpaid.aspx"); }
        protected void Compensation_go(object sender, EventArgs e) { Response.Redirect("HR_Compensation.aspx"); }
        protected void hours_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Hour.aspx"); }
        protected void days_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Days.aspx"); }
        protected void unpaid_Leave_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Unpaid.aspx"); }
        protected void payroll_go(object sender, EventArgs e) { Response.Redirect("HR_Payroll.aspx"); }

    }
}