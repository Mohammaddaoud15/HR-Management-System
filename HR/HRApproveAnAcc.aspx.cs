using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace databasemile3.HR
{
    public partial class HRApproveAnAcc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["HR_ID"] == null)
            {
                Response.Redirect("~/HR/HRLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            string connStr = ConfigurationManager.ConnectionStrings["databasemile3"].ConnectionString;
            int hrId = Convert.ToInt32(Session["HR_ID"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    l.request_ID,
                    l.date_of_request,
                    l.start_date,
                    l.end_date,
                    l.num_days,
                    CASE 
                        WHEN al.request_ID IS NOT NULL THEN 'Annual'
                        WHEN acc.request_ID IS NOT NULL THEN 'Accidental'
                        ELSE 'Unknown'
                    END AS leave_type,
                    l.final_approval_status
                FROM dbo.Employee_Approve_Leave eal
                INNER JOIN dbo.[Leave] l ON l.request_ID = eal.leave_ID
                LEFT JOIN dbo.Annual_Leave al ON al.request_ID = l.request_ID
                LEFT JOIN dbo.Accidental_Leave acc ON acc.request_ID = l.request_ID
                WHERE eal.Emp1_ID = @hrId
                  AND eal.status = 'Pending'
                  AND (al.request_ID IS NOT NULL OR acc.request_ID IS NOT NULL)
                ORDER BY l.date_of_request DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@hrId", hrId);
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvRequests.DataSource = dt;
                    gvRequests.DataBind();
                }
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            ProcessRequest(true);
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            ProcessRequest(false);
        }

        private void ProcessRequest(bool approve)
        {
            if (!int.TryParse(txtRequestId.Text.Trim(), out int requestId))
            {
                lblResult.Text = "Invalid Request ID.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["databasemile3"].ConnectionString;
            int hrId = Convert.ToInt32(Session["HR_ID"]);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand exists = new SqlCommand("SELECT COUNT(*) FROM dbo.[Leave] WHERE request_ID=@id", conn))
                    {
                        exists.Parameters.AddWithValue("@id", requestId);
                        if ((int)exists.ExecuteScalar() == 0)
                        {
                            lblResult.Text = "No leave request found with this Request ID.";
                            return;
                        }
                    }

                    // Always call the SP — it handles both approve and reject internally
                    using (SqlCommand cmd = new SqlCommand("HR_approval_an_acc", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@request_ID", requestId);
                        cmd.Parameters.AddWithValue("@HR_ID", hrId);
                        cmd.ExecuteNonQuery();
                    }

                    // If the admin clicked Reject, override the final status to Rejected
                    if (!approve)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.Employee_Approve_Leave
                        SET status = 'Rejected'
                    WHERE Emp1_ID = @hr AND leave_ID = @req;

                    UPDATE dbo.[Leave]
                        SET final_approval_status = 'Rejected'
                    WHERE request_ID = @req;", conn))
                        {
                            cmd.Parameters.AddWithValue("@hr", hrId);
                            cmd.Parameters.AddWithValue("@req", requestId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    using (SqlCommand statusCmd = new SqlCommand(
                        "SELECT final_approval_status FROM dbo.[Leave] WHERE request_ID=@id", conn))
                    {
                        statusCmd.Parameters.AddWithValue("@id", requestId);
                        var status = statusCmd.ExecuteScalar();
                        lblResult.Text = "Request processed. Current status: " + (status?.ToString() ?? "Unknown");
                    }
                }

                txtRequestId.Text = "";
                BindGrid();
            }
            catch (Exception ex)
            {
                lblResult.Text = "Error processing request: " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}