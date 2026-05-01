using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Attendancee : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAttendance();
            }
        }

        private void LoadAttendance()
        {
            // Make sure user is logged in
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            if (!int.TryParse(Session["user"].ToString(), out int userId))
            {
                ShowPopup("Invalid user session value.", "error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM dbo.MyAttendance(@employee_ID) AS t";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@employee_ID", SqlDbType.Int).Value = userId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    try
                    {
                        sda.Fill(dt);

                        // Convert datetime to date only
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["date"] != DBNull.Value)
                            {
                                DateTime fullDate = Convert.ToDateTime(row["date"]);
                                row["date"] = fullDate.ToString("yyyy-MM-dd");
                            }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            grid1.DataSource = dt;
                            grid1.DataBind();
                            grid1.Visible = true;
                        }
                        else
                        {
                            grid1.Visible = false;
                            ShowPopup("No Attendance records found for this month.", "error");
                        }
                    }
                    catch (SqlException ex)
                    {
                        ShowPopup("Database Error: " + ex.Message, "error");
                        System.Diagnostics.Debug.WriteLine("LoadAttendance SQL Error: " + ex.ToString());
                    }
                    catch (Exception ex)
                    {
                        ShowPopup("Unexpected Error: " + ex.Message, "error");
                        System.Diagnostics.Debug.WriteLine("LoadAttendance Error: " + ex.ToString());
                    }
                }
            }
        }

        private void ShowPopup(string message, string type)
        {
            string safeMessage = message.Replace("'", "\\'");
            string script = $"showPopup('{safeMessage}', '{type}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
        }
    }
}
