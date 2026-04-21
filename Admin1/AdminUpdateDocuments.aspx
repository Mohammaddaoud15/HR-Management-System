<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminUpdateDocuments.aspx.cs" Inherits="databasemile3.Admin1.AdminUpdateDocuments" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Expired Documents</title>
    <link runat="server" href="~/Content/AppTheme.css" rel="stylesheet" />
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background: linear-gradient(to bottom right, #f2f4f8, #e6e9ef);
        }
        .wrap {
            max-width: 720px;
            margin: 60px auto;
            background: #fff;
            border-radius: 14px;
            padding: 28px 30px;
            box-shadow: 0 8px 30px rgba(0,0,0,0.10);
            border: 1px solid #e6e9ef;
        }
        h2 { margin: 0 0 8px; color: #2F3A4A; }
        .sub { color: #5f6c7b; margin-bottom: 18px; font-size: 14px; }
        .btn {
            padding: 11px 18px;
            background: #3A6DFF;
            color: #fff;
            border: none;
            border-radius: 8px;
            font-weight: 700;
            cursor: pointer;
        }
        .btn:hover { background: #264dcc; }
        .msg { margin-top: 14px; font-weight: 600; }
        .back {
            display: inline-block;
            margin-top: 18px;
            color: #3A6DFF;
            text-decoration: none;
            font-weight: 600;
        }
        .back:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrap">
            <h2>Update Expired Documents Status</h2>
            <div class="sub">
                Runs the Milestone stored procedure <b>Update_Status_Doc</b> to mark documents as valid/expired based on expiry date.
            </div>

            <asp:Button ID="btnRun" runat="server" Text="Run Update_Status_Doc" CssClass="btn" OnClick="btnRun_Click" />

            <div class="msg">
                <asp:Label ID="lblMsg" runat="server" />
            </div>

            <a class="back" href="AdminHome.aspx">← Back to Admin Home</a>
        </div>
    </form>
</body>
</html>
