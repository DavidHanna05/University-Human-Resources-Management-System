using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class EmployeeHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Performance(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("ViewPerform.aspx");
        }
        protected void Payroll(object sender, EventArgs e) {
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("EmployeePayroll.aspx"); }

        

        protected void Attendance(object sender, EventArgs e)
        {

            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("Attendancee.aspx");

        }

        protected void Deductions(object sender, EventArgs e)
        {

            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("Deducts.aspx");



        }
        protected void Apply(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("Submit annual.aspx");

        }
        protected void Status(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            Response.Redirect("Statuses.aspx");
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            // Redirect to the main entrance page
            Response.Redirect("~/Enterance.aspx");
        }

    }
}