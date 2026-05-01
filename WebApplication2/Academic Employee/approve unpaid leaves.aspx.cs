using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class approve_unpaid_leaves : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Hide modal initially
            MessageModal.Style.Add("display", "none");

            // Redirect if not logged in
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

                    // --- 1) Get all roles of logged-in employee ---
                    string roleQuery = @"
                        SELECT r.role_name
                        FROM Employee_Role er
                        JOIN Role r ON er.role_name = r.role_name
                        WHERE er.emp_ID = @empId";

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

                    // --- 2) Check if approver has authority ---
                    if (!isDean && !isViceDean && !isPresident)
                    {
                        ShowModal("Only Dean, Vice Dean, or President can approve this leave.");
                        return;
                    }

                    // --- 3) Get employee who requested this leave ---
                    string requestEmpQuery = @"
                        SELECT emp_ID FROM Unpaid_Leave WHERE request_ID = @requestID";
                    int requestEmpId;
                    using (SqlCommand cmd = new SqlCommand(requestEmpQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@requestID", requestID);
                        object o = cmd.ExecuteScalar();
                        if (o == null)
                        {
                            ShowModal("Request not found.");
                            return;
                        }
                        requestEmpId = Convert.ToInt32(o);
                    }

                    // --- 4) Check the role of the requester ---
                    string requesterRoleQuery = @"
                        SELECT r.role_name
                        FROM Employee_Role er
                        JOIN Role r ON er.role_name = r.role_name
                        WHERE er.emp_ID = @empId";

                    bool requestIsDean = false;
                    bool requestIsViceDean = false;

                    using (SqlCommand cmd = new SqlCommand(requesterRoleQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@empId", requestEmpId);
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

                    // --- 5) Enforce mutual block rule ---
                    if (requestIsDean)
                    {
                        string viceDeanOnLeaveQuery = @"
                            SELECT COUNT(1)
                            FROM Unpaid_Leave l
                            JOIN Employee_Role er ON l.Emp_ID = er.emp_ID
                            JOIN Role r ON er.role_name = r.role_name
                            WHERE r.role_name = 'Vice Dean' AND final_approval_status = 'Approved'";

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
                            FROM Unpaid_Leave l
                            JOIN Employee_Role er ON l.Emp_ID = er.emp_ID
                            JOIN Role r ON er.role_name = r.role_name
                            WHERE r.role_name = 'Dean' AND final_approval_status = 'Approved'";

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

                    // --- 6) Check one approved unpaid leave per year & max 30 days ---
                    string yearCheckQuery = @"
                        SELECT COUNT(1)
                        FROM Unpaid_Leave ul
                        JOIN Leave l ON ul.request_ID = l.request_ID
                        WHERE ul.emp_ID = @empId
                          AND YEAR(l.start_date) = YEAR(GETDATE())
                          AND l.final_approval_status = 'Approved'";

                    using (SqlCommand cmd = new SqlCommand(yearCheckQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@empId", requestEmpId);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            ShowModal("Cannot approve: Employee already has an approved unpaid leave this year.");
                            return;
                        }
                    }

                    // Check leave duration <= 30 days
                    string durationQuery = "SELECT num_days FROM Leave WHERE request_ID = @requestID";
                    using (SqlCommand cmd = new SqlCommand(durationQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@requestID", requestID);
                        int numDays = Convert.ToInt32(cmd.ExecuteScalar());
                        if (numDays > 30)
                        {
                            ShowModal("Cannot approve: Unpaid leave exceeds 30 days maximum.");
                            return;
                        }
                    }

                    // --- 7) Approve leave ---
                    using (SqlCommand cmd = new SqlCommand("Upperboard_approve_unpaids", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@request_ID", SqlDbType.Int) { Value = requestID });
                        cmd.Parameters.Add(new SqlParameter("@upperboard_ID", SqlDbType.Int) { Value = loggedInEmpId });
                        cmd.ExecuteNonQuery();
                    }

                    // --- 8) Get final status ---
                    string finalStatus = "Unknown";
                    using (SqlCommand cmd = new SqlCommand("SELECT final_approval_status FROM [Leave] WHERE request_ID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", requestID);
                        object o = cmd.ExecuteScalar();
                        if (o != null) finalStatus = o.ToString();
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
