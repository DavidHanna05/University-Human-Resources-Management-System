using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Updated_Attendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Update_attendance_for_one_Employee(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(EmpID.Text))
            {
                ShowPopup("Please enter Employee ID.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Check_in_time.Text))
            {
                ShowPopup("Please enter Check-in Time.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Check_out_time.Text))
            {
                ShowPopup("Please enter Check-out Time.");
                return;
            }

            if (!int.TryParse(EmpID.Text.Trim(), out int empId))
            {
                ShowPopup("Employee ID must be a number.");
                return;
            }

            if (!TimeSpan.TryParse(Check_in_time.Text.Trim(), out TimeSpan checkIn))
            {
                ShowPopup("Check-in Time format is invalid. Use HH:mm.");
                return;
            }
            if (!TimeSpan.TryParse(Check_out_time.Text.Trim(), out TimeSpan checkOut))
            {
                ShowPopup("Check-out Time format is invalid. Use HH:mm.");
                return;
            }

            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Verify employee exists
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM Employee WHERE employee_id = @empId", conn))
                    {
                        checkCmd.Parameters.Add("@empId", SqlDbType.Int).Value = empId;
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            ShowPopup("Employee ID not found.");
                            return;
                        }
                    }

                    // Check if attendance record exists for today
                    using (SqlCommand checkAttendance = new SqlCommand(
                        "SELECT check_in_time, check_out_time FROM Attendance WHERE emp_ID = @empId AND [date] = CAST(GETDATE() AS DATE)", conn))
                    {
                        checkAttendance.Parameters.Add("@empId", SqlDbType.Int).Value = empId;
                        using (SqlDataReader reader = checkAttendance.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                ShowPopup("No attendance record found for this employee today.");
                                return;
                            }

                            reader.Read();
                            TimeSpan? currentCheckIn = reader["check_in_time"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)reader["check_in_time"];
                            TimeSpan? currentCheckOut = reader["check_out_time"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)reader["check_out_time"];

                            // If values are the same, don't update
                            if (currentCheckIn == checkIn && currentCheckOut == checkOut)
                            {
                                ShowPopup("Attendance has already been updated with the same values.");
                                return;
                            }
                        }
                    }

                    // Call stored procedure to update attendance
                    using (SqlCommand update = new SqlCommand("Update_Attendance", conn))
                    {
                        update.CommandType = CommandType.StoredProcedure;
                        update.Parameters.Add("@Employee_id", SqlDbType.Int).Value = empId;
                        update.Parameters.Add("@check_in_time", SqlDbType.Time).Value = checkIn;
                        update.Parameters.Add("@check_out_time", SqlDbType.Time).Value = checkOut;

                        int affected = update.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            ShowPopup("Attendance updated successfully!");
                            EmpID.Text = "";
                            Check_in_time.Text = "";
                            Check_out_time.Text = "";
                        }
                        else
                        {
                            // This case is unlikely because we already checked attendance exists
                            ShowPopup("No changes were made to attendance.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowPopup("Error updating attendance: " + ex.Message);
            }
        }

        private void ShowPopup(string message)
        {
            string safe = (message ?? string.Empty).Replace("'", "\\'");
            string script = $"showModal('{safe}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", script, true);
        }

    }
}