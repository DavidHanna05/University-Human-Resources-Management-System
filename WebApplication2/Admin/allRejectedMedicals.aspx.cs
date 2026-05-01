using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class allRejectedMedicals : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadRejectedMedical();
            }
        }

        private void LoadRejectedMedical()
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("Select * from allRejectedMedicals", conn);
                    DataTable dt = new DataTable();
                    conn.Open();
                    dt.Load(cmd.ExecuteReader());
                    conn.Close();

                    if (dt.Rows.Count == 0)
                    {
                        ShowPopup("No rejected medical leaves found.");
                    }
                    else
                    {
                        RejectedMedicalGrid.DataSource = dt;
                        RejectedMedicalGrid.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPopup("Error loading records: " + ex.Message);
            }
        }

        private void ShowPopup(string message)
        {
            string script = $"showModal('{message}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", script, true);
        }
    }
}
