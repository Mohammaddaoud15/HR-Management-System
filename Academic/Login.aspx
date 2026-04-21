<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="databasemile3.Academic.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <style>
 body { margin:0; padding:0; font-family:'Segoe UI'; }
 .dark-box{ padding:28px; width:420px; margin:80px auto; text-align:center; }
 .dark-btn{ padding:10px 18px; cursor:pointer; font-weight:700; width:55%; }
 .input-dark{ padding:10px 12px; width:78%; margin-bottom:12px; }
 </style>

 <div class="dark-box">
 <h2>Employee Login</h2>

 <asp:TextBox ID="txtEmpID" runat="server" CssClass="input-dark" placeholder="Employee ID"></asp:TextBox><br />
 <asp:TextBox ID="txtPassword" runat="server" CssClass="input-dark" TextMode="Password" placeholder="Password"></asp:TextBox><br />

 <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="dark-btn" OnClick="btnLogin_Click" /><br /><br />

 <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
 </div>
</asp:Content>
