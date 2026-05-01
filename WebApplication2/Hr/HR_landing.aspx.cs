using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


  



namespace WebApplication2
{
        public partial class HR_Landing : Page
        {
            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                {
                    string username = Session["ID"] as string;


                }
        

            }

            // LEFT HOME BUTTON
            protected void btnHome_Click(object sender, EventArgs e)
            {
                Response.Redirect("HR_Landing.aspx");
            }

        // HORIZONTAL HEADER BUTTONS AND VERTICAL BUTTONS
        protected void HR_Acc_An_go(object sender, EventArgs e) { Response.Redirect("HR_Acc_An.aspx"); }
        protected void Unpaid_go(object sender, EventArgs e) { Response.Redirect("HR_Unpaid.aspx"); }
        protected void Compensation_go(object sender, EventArgs e) { Response.Redirect("HR_Compensation.aspx"); }
        protected void hours_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Hour.aspx"); }
        protected void days_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Days.aspx"); }
        protected void unpaid_Leave_go(object sender, EventArgs e) { Response.Redirect("HR_Deduction_Unpaid.aspx"); }
        protected void payroll_go(object sender, EventArgs e) { Response.Redirect("HR_Payroll.aspx"); }
        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            // Redirect to the main entrance page
            Response.Redirect("~/Enterance.aspx");
        }

    }
}


