using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class ViewEmployees : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
            }
        }

        private void LoadEmployees()
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM allEmployeeProfiles", conn);
                    DataTable dt = new DataTable();
                    conn.Open();
                    dt.Load(cmd.ExecuteReader());
                    conn.Close();

                    if (dt.Rows.Count == 0)
                    {
                        ShowPopup("No employees found.");
                    }
                    else
                    {
                        EmployeeGrid.DataSource = dt;
                        EmployeeGrid.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPopup("Error loading employee data: " + ex.Message);
            }
        }

        private void ShowPopup(string message)
        {
            string script = $"showModal('{message}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", script, true);
        }
    }
}
