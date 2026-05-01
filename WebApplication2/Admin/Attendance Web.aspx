<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Attendance Web.aspx.cs" Inherits="WebApplication2.Attendance_Web" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Attendance</title>

    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .container {
            width: 85%;
            max-width: 1100px;
            background: white;
            padding: 40px;
            border-radius: 18px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            text-align: center;
        }

        h2 {
            color: #5568ff;
            margin-bottom: 15px;
        }

        .message {
            font-size: 20px;
            margin-bottom: 25px;
            color: #333;
        }

        .attendance-table {
            width: 100%;
            border-collapse: collapse;
            margin: 0 auto 30px auto;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 20px rgba(0,0,0,0.1);
        }

        .attendance-table th {
            background: #5568ff;
            color: white;
            padding: 14px;
            font-size: 16px;
            text-align: center;
        }

        .attendance-table td {
            padding: 12px;
            font-size: 15px;
            border-bottom: 1px solid #eee;
        }

        .attendance-table tr:nth-child(even) {
            background: #f8f9ff;
        }

        .attendance-table tr:hover {
            background: #eef0ff;
        }

        .backBtn {
            padding: 12px 25px;
            background: #5568ff;
            color: white;
            border: none;
            border-radius: 10px;
            font-size: 18px;
            cursor: pointer;
            transition: 0.2s;
        }

        .backBtn:hover {
            background: #4457d0;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">

            <h2>Attendance Records</h2>

            <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>

            <!-- AutoGenerateColumns with RowDataBound for date formatting -->
            <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="true"
                CssClass="attendance-table"
                OnRowDataBound="gvAttendance_RowDataBound">
            </asp:GridView>

            <asp:Button ID="btnBackToAdmin" runat="server" CssClass="backBtn"
                        Text="Back to Admin Home" OnClick="btnBackToAdmin_Click" />

        </div>
    </form>
</body>
</html>
