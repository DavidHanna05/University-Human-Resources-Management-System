<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeHome.aspx.cs" Inherits="WebApplication2.EmployeeHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Home</title>
    <style>
        /* --- THEME STYLING --- */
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
            padding: 12px; /* Slightly smaller padding than login for compactness */
            background: #5568ff;
            color: white;
            font-size: 16px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: background 0.3s ease;
            margin-bottom: 15px; /* Spacing between buttons */
            display: block; /* Ensures they stack */
        }

        .menu-btn:hover {
            background: #4457d0;
            transform: translateY(-2px); /* Slight lift effect */
        }

        /* Optional: Make the "Apply" buttons a slightly different shade to group them */
        .apply-btn {
            background: #28a745; /* Green for Apply actions */
        }
        .apply-btn:hover {
            background: #218838;
        }

        /* Optional: Make the "Approve" button distinct */
        .approve-btn {
            background: #ffc107; /* Yellow/Orange for Admin actions */
            color: #333; /* Dark text for contrast */
        }
        .approve-btn:hover {
            background: #e0a800;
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
            <h2>Welcome, Employee</h2>

            <asp:Button ID="Button6" runat="server" OnClick="Status" Text="View Status of submitted annual/accidental leaves" CssClass="menu-btn" />
            <asp:Button ID="Button1" runat="server" OnClick="Performance" Text="My semester Performance" CssClass="menu-btn" />
            <asp:Button ID="Button2" runat="server" OnClick="Attendance" Text="My Attendance" CssClass="menu-btn" />
            <asp:Button ID="Button3" runat="server" OnClick="Payroll" Text="Last month’s payroll details " CssClass="menu-btn" />
            <asp:Button ID="Button4" runat="server" OnClick="Deductions" Text="Deductions" CssClass="menu-btn" />

            <div class="divider"></div>
            <h3 style="color: #666; font-size: 16px; margin-bottom: 15px;">Leave Applications</h3>

            <asp:Button ID="Button5" runat="server" OnClick="Apply" Text="Apply for Annual Leave" CssClass="menu-btn apply-btn" />
            
            <asp:Button ID="Button7" runat="server" Text="Apply for Accidental Leave" 
                PostBackUrl="Apply for an accidental leave.aspx" CssClass="menu-btn apply-btn" />
            
            <asp:Button ID="Button8" runat="server" Text="Apply for Medical Leave" 
                 PostBackUrl="Apply for a medical leave.aspx" CssClass="menu-btn apply-btn" />
            
            <asp:Button ID="Button9" runat="server" Text="Apply for Unpaid Leave" 
                PostBackUrl="Apply for unpaid leave.aspx" CssClass="menu-btn apply-btn" />
            
            <asp:Button ID="Button10" runat="server" Text="Apply for Compensation Leave" 
                PostBackUrl="Apply for a compensation leave.aspx" CssClass="menu-btn apply-btn" />

            <div class="divider"></div>
            <h3 style="color: #666; font-size: 16px; margin-bottom: 15px;">Management</h3>

            <asp:Button ID="Button11" runat="server" Text="Approve/Reject Unpaid Leaves" 
                PostBackUrl="approve unpaid leaves.aspx" CssClass="menu-btn approve-btn" />
            
            <asp:Button ID="Button12" runat="server" Text="Accept/Reject Annual Leave" 
                 PostBackUrl="approve annual leaves.aspx" CssClass="menu-btn approve-btn" />
            <asp:Button ID="Button13" runat="server" Text="Evaluate Employees" 
                 PostBackUrl="Evaluate employees.aspx" CssClass="menu-btn approve-btn" />
            <!-- SIGN OUT BUTTON -->
<asp:Button ID="btnSignOut" runat="server" Text="Sign Out" CssClass="menu-btn" 
    Style="background: #dc3545; margin-top: 20px;" OnClick="btnSignOut_Click" />


        </div>

    </form>
</body>
</html>