using System;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI;

namespace WebApplication2
{
    public partial class AdminHomePage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminLoggedIn"] == null)
            {
                Response.Redirect("AdminLogin.aspx");
            }
        }

        // Small helper to call popup from code-behind
        private void Popup(string message)
        {
            ScriptManager.RegisterStartupScript(
                this, GetType(), "popup",
                $"showPopup('{message}');", true);
        }

        protected void View_Employee(object sender, EventArgs e)
        {
            Response.Redirect("ViewEmployees.aspx");
        }

        protected void NumOfEmployees(object sender, EventArgs e)
        {
            Response.Redirect("NumOfEmployees.aspx");
        }

        protected void allRejectedMedicals(object sender, EventArgs e)
        {
            Response.Redirect("allRejectedMedicals.aspx");
        }

        protected void Remove_deductions_resigned(object sender, EventArgs e)
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("Remove_Deductions", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;


                        conn.Open();


                        int rowsAffected = cmd.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            Popup("Deductions removed successfully for resigned employees.");
                        }
                        else
                        {
                            Popup("No more deductions to be removed for resigned employees.");
                        }

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Popup("Error: Could not remove deductions.");
            }
        }


        protected void Initiate_Attendance(object sender, EventArgs e)
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Check if attendance for today already exists
                    string checkQuery = "SELECT COUNT(1) FROM Attendance WHERE [date] = CAST(GETDATE() AS DATE)";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            Popup("Attendance has already been initiated for today.");
                            return;
                        }
                    }

                    // Call stored procedure to initiate attendance
                    using (SqlCommand cmd = new SqlCommand("Initiate_Attendance", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        int affected = cmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            Popup("Attendance initiated successfully.");
                        }
                        else
                        {
                            // This case is unlikely because we checked already
                            Popup("No new attendance records were added.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Popup("Error initiating attendance: " + ex.Message);
            }
        }

        protected void RemH(object sender, EventArgs e)
        {
            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("Remove_Holiday", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                    {
                        Popup("Holiday removed and attendance records cleared.");
                    }
                    else
                    {
                        Popup("No holiday records were found to delete.");
                    }
                }
            }
            catch (Exception)
            {
                Popup("Error removing holiday.");
            }
        }


        protected void Update_attendance_for_one_Employee(object sender, EventArgs e)
        {
            Response.Redirect("Updated_Attendance.aspx");
        }

        protected void Add_Holiday(object sender, EventArgs e)
        {
            Response.Redirect("Add_H.aspx");
        }

        protected void attend(object sender, EventArgs e)
        {
            Response.Redirect("Attendance Web.aspx");
        }

        protected void Perf(object sender, EventArgs e)
        {
            Response.Redirect("Performance Web.aspx");
        }

        protected void GoU(object sender, EventArgs e)
        {
            Response.Redirect("Unattended Web.aspx");
        }

        protected void GoAL(object sender, EventArgs e)
        {
            Response.Redirect("Leave Web.aspx");
        }

        protected void GoR(object sender, EventArgs e)
        {
            Response.Redirect("Replace.aspx");
        }

        protected void GoD(object sender, EventArgs e)
        {
            Response.Redirect("Daily Web.aspx");
        }
        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            // Redirect to the main entrance page
            Response.Redirect("~/Enterance.aspx");
        }

    }
}
