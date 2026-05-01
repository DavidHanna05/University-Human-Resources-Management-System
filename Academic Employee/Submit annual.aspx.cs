using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Submit_annual : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Submit_Annual(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            // Validate replacement id input
            if (string.IsNullOrWhiteSpace(replacement.Text))
            {
                ShowPopup("Please enter a Replacement ID.", "error");
                return;
            }
            if (!int.TryParse(replacement.Text.Trim(), out int replacementId))
            {
                ShowPopup("Replacement ID must be a number.", "error");
                return;
            }

            // Validate date inputs
            if (string.IsNullOrWhiteSpace(from.Text) || string.IsNullOrWhiteSpace(to.Text))
            {
                ShowPopup("Please select both Start and End dates.", "error");
                return;
            }

            if (!DateTime.TryParse(from.Text.Trim(), out DateTime startDate))
            {
                ShowPopup("Start date format is invalid.", "error");
                return;
            }
            if (!DateTime.TryParse(to.Text.Trim(), out DateTime endDate))
            {
                ShowPopup("End date format is invalid.", "error");
                return;
            }

            // Business rule: start cannot be after end
            if (startDate > endDate)
            {
                ShowPopup("Start date must be earlier than or equal to End date.", "error");
                return;
            }

            int employeeId;
            try
            {
                employeeId = Convert.ToInt32(Session["user"]);
            }
            catch
            {
                Session.Clear();
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    // Optional: verify replacement employee exists
                    using (SqlCommand checkRep = new SqlCommand("SELECT COUNT(1) FROM Employee WHERE employee_id = @repId", conn))
                    {
                        checkRep.Parameters.Add("@repId", SqlDbType.Int).Value = replacementId;
                        int exists = Convert.ToInt32(checkRep.ExecuteScalar());
                        if (exists == 0)
                        {
                            ShowPopup("Replacement ID does not exist.", "error");
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand("Submit_annual", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@employee_ID", SqlDbType.Int) { Value = employeeId });
                        cmd.Parameters.Add(new SqlParameter("@replacement_emp", SqlDbType.Int) { Value = replacementId });
                        cmd.Parameters.Add(new SqlParameter("@start_date", SqlDbType.Date) { Value = startDate.Date });
                        cmd.Parameters.Add(new SqlParameter("@end_date", SqlDbType.Date) { Value = endDate.Date });

                        cmd.ExecuteNonQuery();
                    }

                    // Show success popup immediately after successful execution
                    ShowPopup("Your annual leave request was submitted.", "success");

                    // Clear inputs on success
                    replacement.Text = "";
                    from.Text = "";
                    to.Text = "";
                }
                catch (SqlException ex)
                {
                    ShowPopup("Database Error: " + ex.Message, "error");
                }
                catch (Exception ex)
                {
                    ShowPopup("Unexpected error: " + ex.Message, "error");
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                        conn.Close();
                }
            }
        }

        // Use ScriptManager.RegisterStartupScript so popup works with full/partial postbacks.
        private void ShowPopup(string message, string type)
        {
            string safe = (message ?? string.Empty).Replace("'", "\\'");
            string script = $"if (typeof showPopup === 'function') {{ showPopup('{safe}', '{type}'); }} else {{ alert('{safe}'); }}";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup_" + Guid.NewGuid().ToString("N"), script, true);
        }
    }
}