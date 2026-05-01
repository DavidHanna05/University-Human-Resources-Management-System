using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Add_H : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Add_Holiday(object sender, EventArgs e)
        {
            string Holi_Name = Holiday_Name.Text.Trim();
            string fromText = From_date.Text.Trim();
            string toText = To_date.Text.Trim();

            // Validate inputs
            if (string.IsNullOrEmpty(Holi_Name))
            {
                ShowPopup("Please enter Holiday Name.");
                return;
            }
            if (string.IsNullOrEmpty(fromText))
            {
                ShowPopup("Please enter From Date.");
                return;
            }
            if (string.IsNullOrEmpty(toText))
            {
                ShowPopup("Please enter To Date.");
                return;
            }

            if (!DateTime.TryParse(fromText, out DateTime FromDate))
            {
                ShowPopup("From Date is invalid. Use format YYYY-MM-DD.");
                return;
            }
            if (!DateTime.TryParse(toText, out DateTime ToDate))
            {
                ShowPopup("To Date is invalid. Use format YYYY-MM-DD.");
                return;
            }

            // Validate date range
            if (FromDate > ToDate)
            {
                ShowPopup("From Date must be earlier than or equal to To Date.");
                return;
            }

            try
            {
                string connStr = WebConfigurationManager.ConnectionStrings["University_HR_ManagementSystem"].ToString();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Check for existing holiday with the same name and overlapping dates
                    string checkQuery = @"
                SELECT COUNT(1) 
                FROM Holiday
                WHERE holiday_name = @holiday_name
                  AND NOT (to_date < @from_date OR from_date > @to_date)";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@holiday_name", Holi_Name);
                        checkCmd.Parameters.AddWithValue("@from_date", FromDate);
                        checkCmd.Parameters.AddWithValue("@to_date", ToDate);

                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            ShowPopup("Holiday already exists or overlaps with an existing holiday.");
                            return;
                        }
                    }

                    // Insert the holiday
                    using (SqlCommand insertCmd = new SqlCommand("Add_Holiday", conn))
                    {
                        insertCmd.CommandType = CommandType.StoredProcedure;
                        insertCmd.Parameters.AddWithValue("@holiday_name", Holi_Name);
                        insertCmd.Parameters.AddWithValue("@from_date", FromDate);
                        insertCmd.Parameters.AddWithValue("@to_date", ToDate);

                        insertCmd.ExecuteNonQuery();
                    }
                }

                ShowPopup("Holiday added successfully!");
                Holiday_Name.Text = "";
                From_date.Text = "";
                To_date.Text = "";
            }
            catch (Exception ex)
            {
                ShowPopup("Error adding holiday: " + ex.Message);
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