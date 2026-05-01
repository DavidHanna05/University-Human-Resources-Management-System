<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Statuses.aspx.cs" Inherits="WebApplication2.Statuses" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>My Leave Statuses</title>
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .form-card {
            background: white;
            width: 800px;
            max-width: 95%;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            text-align: center;
        }

        h2 {
            color: #5568ff;
            margin-bottom: 30px;
        }

        .styled-table {
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
            font-size: 16px;
            text-align: left;
            border-radius: 10px;
            overflow: hidden;
        }

        .styled-table th {
            background-color: #5568ff;
            color: #ffffff;
            padding: 12px 15px;
        }

        .styled-table td {
            padding: 12px 15px;
            border-bottom: 1px solid #dddddd;
            color: #333;
        }

        .styled-table tr:nth-of-type(even) {
            background-color: #f3f3f3;
        }

        .styled-table tr:last-of-type {
            border-bottom: 2px solid #5568ff;
        }

        .btn-back {
            width: 100%;
            padding: 14px;
            background: #6c757d;
            color: white;
            font-size: 18px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.2s;
            margin-top: 20px;
        }

        .btn-back:hover {
            background: #5a6268;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-card">
            <h2>Leave Request Statuses</h2>

            <asp:GridView ID="grid1" runat="server" AutoGenerateColumns="False" CssClass="styled-table" Visible="false">
                <Columns>
                    <asp:BoundField DataField="request_ID" HeaderText="Request ID" />
                    <asp:BoundField DataField="date_of_request" HeaderText="Date of Request" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="final_approval_status" HeaderText="Status" />
                </Columns>
            </asp:GridView>

            <!-- Back Button -->
            <asp:Button ID="btnBack" runat="server" Text="Back to Home" CssClass="btn-back" PostBackUrl="EmployeeHome.aspx" CausesValidation="false" />
        </div>
    </form>
</body>
</html>
