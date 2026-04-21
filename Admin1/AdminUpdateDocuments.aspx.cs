using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace databasemile3.Admin1
{
    public partial class AdminUpdateDocuments : System.Web.UI.Page
    {
        protected void btnRun_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["HRConn"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("Update_Status_Doc", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMsg.Text = "<span style='color:green;'>✔ Document statuses updated successfully.</span>";
            }
            catch (Exception ex)
            {
                lblMsg.Text = "<span style='color:red;'>Could not update document statuses: " +
                              Server.HtmlEncode(ex.Message) + "</span>";
            }
        }
    }
}

