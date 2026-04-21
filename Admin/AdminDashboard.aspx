<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="databasemile3.Admin.AdminDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .dashboard-header {
            font-family: 'Segoe UI';
            margin-bottom: 25px;
        }

        .dashboard-container {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 25px;
            padding: 20px;
        }

        .card {
            padding: 25px;
            border-radius: 12px;
            text-align: center;
            font-family: 'Segoe UI';
            transition: transform 0.2s ease, box-shadow 0.2s ease;
        }

        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 0 16px rgba(0, 138, 255, 0.4);
        }

        .card h3 {
            margin-bottom: 10px;
        }

        .card p {
            font-size: 14px;
        }

        .dark-btn {
            display: inline-block;
            margin-top: 12px;
            padding: 10px 18px;
            border-radius: 6px;
            text-decoration: none;
            font-weight: bold;
        }

        .dark-btn:hover {
        }
    </style>

    <h2 class="dashboard-header">Admin Dashboard</h2>

    <div class="dashboard-container">

        <div class="card">
            <h3>Attendance Yesterday</h3>
            <p>Fetch attendance records for yesterday</p>
            <a href="AttendanceYesterday.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Winter Performance</h3>
            <p>Performance of all employees in Winter semesters</p>
            <a href="PerformanceWinter.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Holiday Attendance</h3>
            <p>Remove attendance during official holidays</p>
            <a href="RemoveHolidayAttendance.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Day-Off Attendance</h3>
            <p>Remove unattended day-off records</p>
            <a href="RemoveDayOff.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Approved Leaves</h3>
            <p>Remove attendance for approved leaves</p>
            <a href="RemoveApprovedLeaves.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Replace Employee</h3>
            <p>Record employee replacements</p>
            <a href="ReplaceEmployee.aspx" class="dark-btn">Open</a>
        </div>

        <div class="card">
            <h3>Update Status</h3>
            <p>Update employment status (active/onleave)</p>
            <a href="UpdateEmploymentStatus.aspx" class="dark-btn">Open</a>
        </div>

    </div>

</asp:Content>
