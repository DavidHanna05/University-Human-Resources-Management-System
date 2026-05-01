using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class TablePage : Page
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
                string[] args = e.CommandArgument.ToString().Split(',');

                if (args.Length == 2 &&
                    int.TryParse(args[0], out int employeeId) &&
                    int.TryParse(args[1], out int leaveRequestId))
                {
                    // Call the procedure
                    ApproveOrRejectEmployee(employeeId, leaveRequestId);

                    int? status = GetLeaveApprovalStatus(leaveRequestId);

                    string script = "";

                    if (status == 1)
                    {
                        script = @"Swal.fire({
                        icon: 'success',
                        title: 'Approved',
                        text: 'Leave request has been approved.',
                        confirmButtonText: 'OK'
                    });";
                    }
                    else if (status == 0)
                    {
                        script = @"Swal.fire({
                        icon: 'error',
                        title: 'Rejected',
                        text: 'Leave request has been rejected.',
                        confirmButtonText: 'OK'
                    });";
                    }
                    else
                    {
                        script = @"Swal.fire({
                        icon: 'info',
                        title: 'Pending',
                        text: 'Leave request is still pending.',
                        confirmButtonText: 'OK'
                    });";
                    }

                    // Inject JS
                    ClientScript.RegisterStartupScript(this.GetType(), "StatusAlert", script, true);

                    // Reload GridView
                    LoadGridData();

                    // Show SweetAlert
                 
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
        private void ApproveOrRejectEmployee(int employeeId, int leaveRequestId)
        {
            int HR_Id = int.Parse(Session["ID"].ToString());
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("HR_approval_an_acc", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Pass Employee_ID as input parameter
                    cmd.Parameters.AddWithValue("@HR_ID", HR_Id);
                    cmd.Parameters.AddWithValue("@request_ID", leaveRequestId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void LoadGridData()
        {
            if (!int.TryParse(Session["ID"]?.ToString(), out int HR_Id))
                return;

            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM dbo.Get_An_Acc_details(@HR_Id)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // username from session
                 //   string HR_Id = Session["ID"].ToString();
                  //  int HR_Id = int.Parse(Session["ID"].ToString());

                    cmd.Parameters.AddWithValue("@HR_Id", HR_Id);

                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            gvData.DataSource = dt;
            gvData.DataBind();
        }

        private int? GetLeaveApprovalStatus(int leaveRequestId)
        {
            string connectionString = System.Configuration.ConfigurationManager
                                      .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT dbo.check_leave_status(@reqId)", con))
                {
                    cmd.Parameters.AddWithValue("@reqId", leaveRequestId);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    // SQL function returns NULL → result = DBNull
                    if (result == DBNull.Value || result == null)
                        return null;

                    return Convert.ToInt32(result);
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
