using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace databasemile3.Academic
{
    public partial class MyPerformance : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["databasemile3"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["EmpID"] == null)
                Response.Redirect("~/Academic/Login.aspx");

            lblEmp.Text = "Logged in as Employee ID: " + Session["EmpID"].ToString();
        }

        protected void btnLoadPerf_Click(object sender, EventArgs e)
        {
            gvPerf.DataSource = null;
            gvPerf.DataBind();
            lblPerfMsg.Text = "";

            int empId = (int)Session["EmpID"];
            if (!string.IsNullOrWhiteSpace(txtEmpId.Text))
            {
                if (!int.TryParse(txtEmpId.Text.Trim(), out empId))
                {
                    lblPerfMsg.Text = "Employee ID must be numeric.";
                    return;
                }
            }

            string semester = (txtSemester.Text ?? "").Trim().ToUpperInvariant();
            if (semester.Length != 3)
            {
                lblPerfMsg.Text = "Please enter a semester code of 3 characters (e.g., W25 or S24).";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.MyPerformance(@emp, @sem)", conn))
            {
                cmd.Parameters.AddWithValue("@emp", empId);
                cmd.Parameters.AddWithValue("@sem", semester);

                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvPerf.DataSource = dt;
                    gvPerf.DataBind();

                    lblPerfMsg.Text = dt.Rows.Count == 0
                        ? "No performance records found."
                        : $"{dt.Rows.Count} record(s) loaded.";
                }
                catch (Exception ex)
                {
                    lblPerfMsg.Text = "Error loading performance: " + Server.HtmlEncode(ex.Message);
                }
            }
        }
    }
}
