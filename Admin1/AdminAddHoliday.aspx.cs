using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace databasemile3.Admin1
{
    public partial class AdminAddHoliday : System.Web.UI.Page
    {
        protected void btnAddHoliday_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";

            if (string.IsNullOrWhiteSpace(txtHolidayName.Text) ||
                string.IsNullOrWhiteSpace(txtHolidayDate.Text) ||
                string.IsNullOrWhiteSpace(txtToDate.Text))
            {
                lblMsg.Text = "<span class='error'>Please enter the holiday name, start date, and end date.</span>";
                return;
            }

            if (!DateTime.TryParse(txtHolidayDate.Text, out DateTime fromDate))
            {
                lblMsg.Text = "<span class='error'>Invalid start date. Use YYYY-MM-DD.</span>";
                return;
            }

            if (!DateTime.TryParse(txtToDate.Text, out DateTime toDate))
            {
                lblMsg.Text = "<span class='error'>Invalid end date. Use YYYY-MM-DD.</span>";
                return;
            }

            if (toDate < fromDate)
            {
                lblMsg.Text = "<span class='error'>End date cannot be before start date.</span>";
                return;
            }

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["HRConn"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand ensure = new SqlCommand("Create_Holiday", conn))
                    {
                        ensure.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        ensure.ExecuteNonQuery();
                        conn.Close();
                    }

                    SqlCommand cmd = new SqlCommand("Add_Holiday", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@holiday_name", txtHolidayName.Text);
                    cmd.Parameters.AddWithValue("@from_date", fromDate);
                    cmd.Parameters.AddWithValue("@to_date", toDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                lblMsg.Text = "<span class='success'>✔ Holiday added successfully!</span>";
            }
            catch (Exception ex)
            {
                lblMsg.Text = "<span class='error'>Error: " + ex.Message + "</span>";
            }
        }
    }
}
