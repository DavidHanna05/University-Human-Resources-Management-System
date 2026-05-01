using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class AcademicEmployeeLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // clear any previous message on initial load
            if (!IsPostBack && Label1 != null) Label1.Text = string.Empty;
        }

        protected void Login(object sender, EventArgs e)
        {
            // Validate inputs first
            if (string.IsNullOrWhiteSpace(Username.Text) || string.IsNullOrWhiteSpace(Password.Text))
            {
                Label1.Text = "Invalid ID or Password";
                return;
            }

            if (!int.TryParse(Username.Text.Trim(), out int id))
            {
                // Non-numeric id -> show the requested message
                Label1.Text = "Invalid ID or Password";
                return;
            }

            string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand loginFunc = new SqlCommand("SELECT dbo.EmployeeLoginValidation(@employee_ID, @password)", conn))
                {
                    loginFunc.Parameters.AddWithValue("@employee_ID", id);
                    loginFunc.Parameters.AddWithValue("@password", Password.Text);

                    conn.Open();
                    object result = loginFunc.ExecuteScalar();
                    bool isValid = (result != null && result != DBNull.Value) && Convert.ToBoolean(result);

                    if (isValid)
                    {
                        Session["user"] = id;
                        Response.Redirect("EmployeeHome.aspx");
                        return;
                    }
                    else
                    {
                        // Show the exact message requested when credentials are invalid
                        Label1.Text = "Invalid ID or Password";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                // Surface unexpected DB errors for debugging; still keep message user-friendly.
                Label1.Text = "Error logging in: " + ex.Message;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            // Redirect back to your main login selection page
            Response.Redirect("~/Enterance.aspx");
        }
    }
}
