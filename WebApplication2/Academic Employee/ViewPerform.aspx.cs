using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class ViewPerform : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Performances(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Semester.Text))
            {
                ShowPopup("Please enter a semester code.", "error");
                return;
            }

            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int employeeId = Convert.ToInt32(Session["user"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // Note: Assuming 'MyPerformance' is a Table-Valued Function in your SQL
                string query = "SELECT * FROM dbo.MyPerformance(@employee_ID, @period)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@employee_ID", employeeId));
                cmd.Parameters.Add(new SqlParameter("@period", Semester.Text));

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
                        ShowPopup("No records found for this semester.", "error");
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