using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class Deducts : System.Web.UI.Page
    {
        string connStr = @"server=(localdb)\MSSQLLocalDB; Initial Catalog=University_HR_ManagementSystem; Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Wire up the RowDataBound event programmatically to ensure the formatting logic runs
            grid1.RowDataBound += new GridViewRowEventHandler(grid1_RowDataBound);
        }

        // NEW: This method runs for every row to format the Date columns
        protected void grid1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Loop through all cells in the row to find dates
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string cellText = e.Row.Cells[i].Text;

                    // If the cell contains a valid Date/Time string, format it
                    if (DateTime.TryParse(cellText, out DateTime dateValue))
                    {
                        // Check if it's not the default min value
                        if (dateValue != DateTime.MinValue)
                        {
                            // Format: yyyy-MM-dd (e.g., 2025-12-05)
                            // You can change this to "MM/dd/yyyy" if you prefer
                            e.Row.Cells[i].Text = dateValue.ToString("yyyy-MM-dd");
                        }
                    }
                }
            }
        }

        protected void Generate(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(month.Text))
            {
                ShowPopup("Please enter a month number.", "error");
                return;
            }

            if (Session["user"] == null)
            {
                Response.Redirect("AcademicEmployeeLogin.aspx");
                return;
            }

            int employeeId = Convert.ToInt32(Session["user"]);

            // Use TryParse to safely handle non-numeric input
            if (!int.TryParse(month.Text, out int monthNum))
            {
                ShowPopup("Invalid month format.", "error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // This calls the SQL function Deductions_Attendance(@employee_ID, @month)
                string query = "SELECT * FROM dbo.Deductions_Attendance(@employee_ID, @month)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@employee_ID", employeeId));
                cmd.Parameters.Add(new SqlParameter("@month", monthNum));

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        grid1.DataSource = dt;
                        grid1.DataBind();
                        grid1.Visible = true;
                    }
                    else
                    {
                        grid1.Visible = false;
                        ShowPopup("No Deductions found for this month.", "error");
                    }
                }
                catch (SqlException ex)
                {
                    ShowPopup("Database Error: " + ex.Message, "error");
                }
            }
        }

        private void ShowPopup(string message, string type)
        {
            // Sanitize message to prevent JS errors
            string cleanMessage = message.Replace("'", "\\'").Replace("\r", "").Replace("\n", "");
            string script = $"showPopup('{cleanMessage}', '{type}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
        }
    }
}