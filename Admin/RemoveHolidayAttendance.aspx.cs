using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace databasemile3.Admin
{
    public partial class RemoveHolidayAttendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["databasemile3"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Remove_Holiday", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    ResultLabel.Text = "Holiday attendance records removed successfully!";
                }
                catch (Exception ex)
                {
                    ResultLabel.Text = "Could not remove holiday attendance: " + Server.HtmlEncode(ex.Message);
                }
            }
        }
    }
}