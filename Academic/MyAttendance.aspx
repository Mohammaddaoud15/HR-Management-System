<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyAttendance.aspx.cs" Inherits="databasemile3.Academic.MyAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <style>
 body{ font-family:'Segoe UI'; margin:0; padding:0; }
 .dark-box{ padding:28px; width:min(960px, 92%); margin:24px auto; }
 .dark-btn{ padding:10px 18px; cursor:pointer; font-weight:700; }
 .grid-dark{ width:100%; margin-top:16px; }
 </style>

 <div class="dark-box">
 <h2>Monthly Attendance</h2>

 <asp:Button ID="btnLoadAttendance" runat="server" Text="Load Attendance" CssClass="dark-btn" OnClick="btnLoadAttendance_Click" />
 <br /><br />

 <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="true" CssClass="grid-dark"></asp:GridView>

 <asp:Label ID="lblAttendanceMsg" runat="server" ForeColor="LightGray"></asp:Label>
 </div>
</asp:Content>
