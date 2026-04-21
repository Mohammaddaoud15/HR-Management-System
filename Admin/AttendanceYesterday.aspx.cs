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
    public partial class AttendanceYesterday : System.Web.UI.Page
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
                    // Milestone 2/3 requires using the view `allEmployeeAttendance` (yesterday’s records).
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM allEmployeeAttendance", conn))
                    {
                        conn.Open();
                        GridView1.DataSource = cmd.ExecuteReader();
                        GridView1.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    // Avoid breaking the page; show a clear failure reason.
                    lblResult.Text = "<div style='margin-top:10px; color:#ffb4b4;'>Could not load yesterday attendance: " +
                                     Server.HtmlEncode(ex.Message) + "</div>";
                }
            }
        }
    }
}
