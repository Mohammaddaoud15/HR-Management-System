using System;

namespace databasemile3
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Academic/Login.aspx");
        }
    }
}