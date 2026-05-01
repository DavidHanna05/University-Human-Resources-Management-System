using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class Attendance_Web : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAttendance();
            }
        }

        private void LoadAttendance()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM allEmployeeAttendance", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                conn.Close();

                if (dt.Rows.Count > 0)
                {
                    lblMessage.Text = "Displaying yesterday's attendance records";
                    gvAttendance.DataSource = dt;
                    gvAttendance.DataBind();
                }
                else
                {
                    lblMessage.Text = "No attendance records for yesterday";
                    gvAttendance.DataSource = null;
                    gvAttendance.DataBind();
                }
            }
        }

        // Format any date column as yyyy-MM-dd
        protected void gvAttendance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    DateTime parsedDate;
                    if (DateTime.TryParse(e.Row.Cells[i].Text, out parsedDate))
                    {
                        e.Row.Cells[i].Text = parsedDate.ToString("yyyy-MM-dd");
                    }
                }
            }
        }

        protected void btnBackToAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminHomePage.aspx");
        }
    }
}
