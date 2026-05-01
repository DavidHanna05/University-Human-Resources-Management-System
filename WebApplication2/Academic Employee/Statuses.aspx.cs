using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Statuses : Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStatuses();
            }
        }

        private void LoadStatuses()
        {
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["user"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM dbo.status_leaves(@employee_ID)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employee_ID", userId);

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
                        // Optionally show a message instead
                        // Response.Write("<script>alert('No statuses available');</script>");
                    }
                }
                catch (SqlException ex)
                {
                    Response.Write("<script>alert('Database error: " + ex.Message + "');</script>");
                }
            }
        }
    }
}
