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
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGridData();
            }
        }

        // Handle button click in each row
        protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Action")
            {

                if (int.TryParse(e.CommandArgument.ToString(), out int employeeId))
                  
                {
                    int deductionsCount = GetDeductionsCount();
                    // Call the procedure
                    EmployeeDeduction(employeeId);

                    // Reload GridView
                    LoadGridData();

                    int newDeductionsCount = GetDeductionsCount();

                    if (newDeductionsCount > deductionsCount)
                    {
                        // Show SweetAlert
                        string script = @"Swal.fire({
                                icon: 'success',
                                title: 'Done!',
                                text: 'The operation completed successfully.',
                                confirmButtonText: 'OK'
                              });";
                        ClientScript.RegisterStartupScript(this.GetType(), "SuccessAlert", script, true);
                    }
                    else
                    {
                        string errScript = @"Swal.fire({
                                    icon: 'error',
                                    title: 'Error',
                                    text: 'No Deduction should be applied'
                                 });";
                        ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", errScript, true);
                    }

                   
                }
                else
                {
                    string errScript = @"Swal.fire({
                                    icon: 'error',
                                    title: 'Error',
                                    text: 'Invalid row data.'
                                 });";
                    ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", errScript, true);
                }
            }
        }
        private void EmployeeDeduction(int employeeId)
        {
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Deduction_hours", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Pass Employee_ID as input parameter
                    cmd.Parameters.AddWithValue("@employee_ID", employeeId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void LoadGridData()
        {

            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM dbo.Get_Employee_details()";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // username from session
                    //   string HR_Id = Session["ID"].ToString();
                    //  int HR_Id = int.Parse(Session["ID"].ToString());

                   // cmd.Parameters.AddWithValue("@Employee_Id", HR_Id);

                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            gvData.DataSource = dt;
            gvData.DataBind();
        }

        private int GetDeductionsCount()
        {
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT dbo.GetDeductionsCount()";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();

                    // ExecuteScalar returns the single value from the function
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count;
                }
            }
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