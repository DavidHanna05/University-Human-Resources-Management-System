using System;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Enterance : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // any code you need on page load
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            // Teacher login logic
            Response.Redirect("/Academic Employee/AcademicEmployeeLogin.aspx");
        }

        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            // Admin login logic
            Response.Redirect("/Admin/AdminLogin.aspx");
        }

        protected void ImageButton3_Click(object sender, ImageClickEventArgs e)
        {
            // HR login logic
            Response.Redirect("/Hr/HR_login.aspx");
        }
    }
}
