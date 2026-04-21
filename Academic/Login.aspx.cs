using System;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace databasemile3.Academic
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEmpID.Text.Trim(), out int empId))
            {
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                lblMessage.CssClass = "alert alert-danger d-block mt-2";
                return;
            }

            string password = txtPassword.Text.Trim();

            string connStr = WebConfigurationManager.ConnectionStrings["databasemile3"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT dbo.EmployeeLoginValidation(@id, @pwd)", conn))
            {
                cmd.Parameters.AddWithValue("@id", empId);
                cmd.Parameters.AddWithValue("@pwd", password);

                conn.Open();
                var result = cmd.ExecuteScalar();

                bool isValid = result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;

                if (isValid)
                {
                    Session["EmpID"] = empId;
                    Response.Redirect("~/Academic/AcademicDashboard.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid Employee ID or Password.";
                    lblMessage.CssClass = "alert alert-danger d-block mt-2";
                }
            }
        }
    }
}