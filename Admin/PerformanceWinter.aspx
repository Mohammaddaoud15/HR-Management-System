<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PerformanceWinter.aspx.cs" Inherits="databasemile3.Admin.PerformanceWinter" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .dark-box {
            padding: 25px;
            border-radius: 12px;
            width: min(980px, 92%);
            margin-top: 30px;
            font-family: 'Segoe UI';
        }

        .dark-btn {
            background: #0A84FF;
            padding: 10px 20px;
            border: none;
            color: white;
            border-radius: 6px;
            cursor: pointer;
            font-weight: bold;
        }

        .dark-btn:hover {
            background: #0066CC;
        }

        .grid-dark {
            border-collapse: collapse;
            width: 100%;
            margin-top: 20px;
        }

        .grid-dark th {
            padding: 10px;
        }

        .grid-dark td {
            padding: 8px;
        }
    </style>

    <div class="dark-box">
        <h2>Winter Performance</h2>

        <asp:Button ID="Button1" runat="server"
            Text="Fetch Winter Performance"
            OnClick="Button1_Click"
            CssClass="dark-btn" />

        <asp:Label ID="lblResult" runat="server" />

        <asp:GridView ID="GridView1" runat="server"
            AutoGenerateColumns="true"
            CssClass="grid-dark"></asp:GridView>
    </div>

</asp:Content>
