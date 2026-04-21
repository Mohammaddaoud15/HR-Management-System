using System;

namespace databasemile3.Academic
{
    public partial class AcademicDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["EmpID"] == null)
                Response.Redirect("~/Academic/Login.aspx");

            // Optional: Welcome message with EmpID
            // lblWelcome.Text = $"Welcome, Employee #{Session["EmpID"]}";
        }
    }
}