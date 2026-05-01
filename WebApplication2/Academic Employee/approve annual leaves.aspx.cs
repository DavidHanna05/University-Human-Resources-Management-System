using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class approve_annual_leaves : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            MessageModal.Style.Add("display", "none");

            if (Session["user"] == null)
                Response.Redirect("AcademicEmployeeLogin.aspx");
        }

        private void ShowModal(string message)
        {
            lblModalMessage.Text = message;
            MessageModal.Style.Add("display", "flex");
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Session["user"].ToString(), out int loggedInEmpId))
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            if (!int.TryParse(txtRequestID.Text, out int requestID))
            {
                ShowModal("Error: Please enter a valid numeric Request ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    // 1) Get all roles of logged-in employee
                    string roleQuery = @"
                        SELECT r.role_name 
                        FROM Employee_Role er
                        JOIN Role r ON er.role_name = r.role_name
                        WHERE er.emp_ID = @empId
                    ";

                    bool isDean = false, isViceDean = false, isPresident = false;

                    using (SqlCommand cmd = new SqlCommand(roleQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@empId", loggedInEmpId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string role = reader.GetString(0);
                                if (role == "Dean") isDean = true;
                                if (role == "Vice Dean") isViceDean = true;
                                if (role == "President") isPresident = true;
                            }
                        }
                    }

                    // 2) Check authority
                    if (!isDean && !isViceDean && !isPresident)
                    {
                        ShowModal("Only Dean, Vice Dean, or President can approve this leave.");
                        return;
                    }

                    // 3) Determine role of the employee who requested the leave
                    string requestRoleQuery = @"
                        SELECT r.role_name
                        FROM [Annual_Leave] l
                        JOIN Employee_Role er ON l.emp_ID = er.emp_ID
                        JOIN Role r ON er.role_name = r.role_name
                        WHERE l.emp_ID = (SELECT emp_ID FROM [Annual_Leave] WHERE request_ID = @requestID)
                    ";

                    bool requestIsDean = false;
                    bool requestIsViceDean = false;

                    using (SqlCommand cmd = new SqlCommand(requestRoleQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@requestID", requestID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string role = reader.GetString(0);
                                if (role == "Dean") requestIsDean = true;
                                if (role == "Vice Dean") requestIsViceDean = true;
                            }
                        }
                    }

                    // 4) Check mutual block rule for Annual Leave
                    if (requestIsDean)
                    {
                        string viceDeanOnLeaveQuery = @" 
                            SELECT COUNT(1) 
                            FROM [Annual_Leave] l
                            JOIN Employee_Role er ON l.emp_ID = er.emp_ID
                            JOIN Role r ON er.role_name = r.role_name
                            WHERE r.role_name = 'Vice Dean'
                        ";
                        using (SqlCommand cmd = new SqlCommand(viceDeanOnLeaveQuery, con))
                        {
                            int viceDeanOnLeave = Convert.ToInt32(cmd.ExecuteScalar());
                            if (viceDeanOnLeave > 0)
                            {
                                ShowModal("Cannot approve Dean's leave: Vice Dean is currently on leave.");
                                return;
                            }
                        }
                    }
                    else if (requestIsViceDean)
                    {
                        string deanOnLeaveQuery = @" 
                            SELECT COUNT(1) 
                            FROM [Annual_Leave] l
                            JOIN Employee_Role er ON l.emp_ID = er.emp_ID
                            JOIN Role r ON er.role_name = r.role_name
                            WHERE r.role_name = 'Dean'
                        ";
                        using (SqlCommand cmd = new SqlCommand(deanOnLeaveQuery, con))
                        {
                            int deanOnLeave = Convert.ToInt32(cmd.ExecuteScalar());
                            if (deanOnLeave > 0)
                            {
                                ShowModal("Cannot approve Vice Dean's leave: Dean is currently on leave.");
                                return;
                            }
                        }
                    }

                    // 5) Approve leave via stored procedure
                    // 5) Approve leave via stored procedure
                    using (SqlCommand cmd = new SqlCommand("Upperboard_approve_annual", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@request_ID", SqlDbType.Int) { Value = requestID });
                        cmd.Parameters.Add(new SqlParameter("@Upperboard_ID", SqlDbType.Int) { Value = loggedInEmpId });

                        if (!int.TryParse(txtReplacementID.Text, out int replacementID))
                        {
                            ShowModal("Error: Please enter a valid numeric Replacement ID.");
                            return;
                        }
                        cmd.Parameters.Add(new SqlParameter("@replacement_ID", SqlDbType.Int) { Value = replacementID });

                        cmd.ExecuteNonQuery();
                    }



                    // 6) Get final status
                    string finalStatus = "Unknown";
                    using (SqlCommand cmd = new SqlCommand("SELECT final_approval_status FROM [Leave] WHERE request_ID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", requestID);
                        object o = cmd.ExecuteScalar();
                        if (o != null) finalStatus = o.ToString();
                        else finalStatus = "Request ID not found";
                    }

                    string approverRole = isDean ? "Dean" : isViceDean ? "Vice Dean" : "President";
                    ShowModal("Status: " + finalStatus + " (Approved by " + approverRole + ")");
                }
                catch (Exception ex)
                {
                    ShowModal("Error: " + ex.Message);
                }
            }
        }
    }
}
