using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class EmployeePayroll : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPayroll();
            }
        }

        private void LoadPayroll()
        {
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["user"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // This calls the Table-Valued Function provided in the SQL script
                string query = "SELECT * FROM dbo.Last_month_payroll(@employee_ID)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@employee_ID", userId));

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        grid1.DataSource = dt;
                        grid1.DataBind();
                        grid1.Visible = true;
                    }
                    else
                    {
                        grid1.Visible = false;
                        // Use the popup instead of the label
                        ShowPopup("No Payroll records found for this Month.", "error");
                    }
                }
                catch (SqlException ex)
                {
                    ShowPopup("Database Error: " + ex.Message, "error");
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