using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace WebApplication2
{
    public partial class HR_login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void login(object sender, EventArgs e)
        {
            string ID = Username.Text;
            string password = Password.Text;

            bool result = false;

            string connectionString = System.Configuration.ConfigurationManager
                                        .ConnectionStrings["University_HR_ManagementSystem"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT dbo.HRLoginValidation(@ID, @password)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@password", password);

                    con.Open();

                    object output = cmd.ExecuteScalar();

                    if (output != null && Convert.ToBoolean(output))
                        result = true;
                }
            }

            if (result)
            {
                // redirect to home page
                Session["ID"] = ID;

                Response.Redirect("HR_landing.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            // Redirect back to your main login selection page
            Response.Redirect("~/Enterance.aspx");
        }

    }
}