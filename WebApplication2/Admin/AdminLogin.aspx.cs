using System;
using System.Web.UI;

namespace WebApplication2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void login(object sender, EventArgs e)
        {
            string adminId = Username.Text.Trim();
            string password = Password.Text.Trim();

            if (adminId == "admin" && password == "admin123")
            {
                Session["AdminLoggedIn"] = true;
                Response.Redirect("AdminHomePage.aspx");
            }
            else
            {
                // Show the modal popup with a message
                string script = "showModal('Invalid Admin ID or Password');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", script, true);
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            // Redirect back to your main login selection page
            Response.Redirect("~/Enterance.aspx");
        }

    }
}