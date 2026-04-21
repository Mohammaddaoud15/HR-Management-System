<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyPerformance.aspx.cs" Inherits="databasemile3.Academic.MyPerformance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <style>
 body{ font-family:'Segoe UI'; margin:0; padding:0; }
 .dark-box{ padding:28px; width:min(960px, 92%); margin:24px auto; }
 .dark-btn{ padding:10px 18px; cursor:pointer; font-weight:700; margin-top:10px; }
 .input-dark{ padding:10px 12px; width:min(520px, 100%); margin-bottom:10px; }
 .grid-dark{ width:100%; margin-top:16px; }
 </style>

 <div class="dark-box">
 <h2>Performance</h2>

 <asp:Label ID="lblEmp" runat="server"></asp:Label><br /><br />

 <asp:TextBox ID="txtEmpId" runat="server" CssClass="input-dark" Placeholder="Employee ID (leave empty to use your login)" /><br />

 <asp:TextBox ID="txtSemester" runat="server" CssClass="input-dark" Placeholder="Semester code (e.g., W25 or S24)" MaxLength="3" /><br />

 <asp:Button ID="btnLoadPerf" runat="server" CssClass="dark-btn" Text="Load Performance" OnClick="btnLoadPerf_Click" /><br /><br />

 <asp:GridView ID="gvPerf" runat="server" AutoGenerateColumns="true" CssClass="grid-dark"></asp:GridView>

 <asp:Label ID="lblPerfMsg" runat="server" ForeColor="LightGray"></asp:Label>
 </div>
</asp:Content>
