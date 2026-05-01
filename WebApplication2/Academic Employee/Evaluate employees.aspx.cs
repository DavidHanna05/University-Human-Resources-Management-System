using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Evaluate_employees : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["user"] == null)
                {
                    Response.Redirect("AcademicEmployeeLogin.aspx");
                    return;
                }

                if (!IsCurrentUserDean())
                {
                    ShowPopup("Access Denied: Only Deans can submit evaluations.", "error");
                    btnSubmitEvaluation.Enabled = false; // Assuming your submit button ID is btnSubmit
                }
            }
        }

        protected void submitEvaluation(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int currentUserID = Convert.ToInt32(Session["user"]);

            // Check if current user is Dean
            if (!IsCurrentUserDean())
            {
                ShowPopup("Access Denied: Only Deans can submit evaluations.", "error");
                return;
            }

            // Validate input fields
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text) || string.IsNullOrWhiteSpace(txtSemester.Text))
            {
                ShowPopup("Error: Please enter an Employee ID and Semester.", "error");
                return;
            }

            int employeeID;
            if (!int.TryParse(txtEmployeeID.Text, out employeeID))
            {
                ShowPopup("Invalid Employee ID.", "error");
                return;
            }

            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if Dean and Employee belong to the same department
                string deptQuery = @"
                    SELECT COUNT(*) 
                    FROM Employee e
                    JOIN Employee_Role er ON e.employee_id = er.emp_ID
                    WHERE e.employee_id = @employeeID
                      AND e.dept_name = (SELECT dept_name FROM Employee WHERE employee_id = @deanID)
                ";

                using (SqlCommand cmdDept = new SqlCommand(deptQuery, conn))
                {
                    cmdDept.Parameters.AddWithValue("@employeeID", employeeID);
                    cmdDept.Parameters.AddWithValue("@deanID", currentUserID);

                    int count = (int)cmdDept.ExecuteScalar();
                    if (count == 0)
                    {
                        ShowPopup("You can only evaluate employees from your own department.", "error");
                        return;
                    }
                }

                // Call the stored procedure
                using (SqlCommand cmd = new SqlCommand("Dean_andHR_Evaluation", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@employee_ID", employeeID));
                    cmd.Parameters.Add(new SqlParameter("@rating", ddlRating.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@comment", txtComment.Text));
                    cmd.Parameters.Add(new SqlParameter("@semester", txtSemester.Text));

                    try
                    {
                        cmd.ExecuteNonQuery();
                        ShowPopup("Evaluation submitted successfully!", "success");
                    }
                    catch (SqlException ex)
                    {
                        ShowPopup("Database Error: " + ex.Message, "error");
                    }
                }
            }
        }

        private bool IsCurrentUserDean()
        {
            if (Session["user"] == null) return false;
            int currentUserID = Convert.ToInt32(Session["user"]);
            string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT COUNT(*) FROM Employee_Role WHERE emp_ID = @empID AND role_name = 'Dean'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@empID", currentUserID);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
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