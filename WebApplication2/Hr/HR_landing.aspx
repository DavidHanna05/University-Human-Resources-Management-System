<%@ Page Title="HR Landing" Language="C#" AutoEventWireup="true" CodeBehind="HR_Landing.aspx.cs" Inherits="WebApplication2.HR_Landing" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>HR Landing</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>
        /* --- THEME STYLING --- */
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf); /* gradient background */
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .dashboard-card {
            background: white;
            width: 500px;
            max-width: 90%;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            text-align: center;
        }

        h2 {
            color: #5568ff;
            margin-bottom: 30px;
            font-weight: bold;
        }

        /* --- BUTTON STYLING --- */
        .menu-btn {
            width: 100%;
            padding: 12px;
            background: #5568ff; /* all buttons blue */
            color: white;
            font-size: 16px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: background 0.3s ease, transform 0.2s ease;
            margin-bottom: 15px;
            display: block;
        }

        .menu-btn:hover {
            background: #4457d0; /* hover darker blue */
            transform: translateY(-2px);
        }

        .divider {
            height: 1px;
            background-color: #eee;
            margin: 20px 0;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-card">
            <h2>HR Dashboard</h2>

            <!-- HR Buttons -->
            <asp:Button ID="btnAccAnLeaves" runat="server" Text="Annual and Accidental Leaves" OnClick="HR_Acc_An_go" CssClass="menu-btn" />
            <asp:Button ID="btnUnpaidLeaves" runat="server" Text="Unpaid Leaves" OnClick="Unpaid_go" CssClass="menu-btn" />
            <asp:Button ID="btnCompensationLeaves" runat="server" Text="Compensation Leaves" OnClick="Compensation_go" CssClass="menu-btn" />
            <asp:Button ID="btnHoursDeduction" runat="server" Text="Missing Hours Deduction" OnClick="hours_go" CssClass="menu-btn" />
            <asp:Button ID="btnDaysDeduction" runat="server" Text="Missing Days Deduction" OnClick="days_go" CssClass="menu-btn" />
            <asp:Button ID="btnUnpaidDeduction" runat="server" Text="Unpaid Leave Deduction" OnClick="unpaid_Leave_go" CssClass="menu-btn" />
            <asp:Button ID="btnPayroll" runat="server" Text="Payroll" OnClick="payroll_go" CssClass="menu-btn" />
            <!-- SIGN OUT BUTTON -->
<asp:Button ID="btnSignOut" runat="server" Text="Sign Out" CssClass="menu-btn" 
    Style="background: #dc3545; margin-top: 20px;" OnClick="btnSignOut_Click" />


        </div>
    </form>
</body>
</html>
