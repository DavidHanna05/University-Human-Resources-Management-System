<%@ Page Title="HR Payroll" Language="C#" AutoEventWireup="true" CodeBehind="HR_Payroll.aspx.cs" Inherits="WebApplication2.WebForm6" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Create Payroll</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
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
            margin: 0 auto;  
            background: white; width: 90%; max-width: 500px; padding: 40px; border-radius: 20px; box-shadow: 0 10px 25px rgba(0,0,0,0.2);
   
}

        h2 {
            color: #5568ff;
            text-align: center;
            margin-bottom: 30px;
            font-weight: bold;
        }

        /* HEADER BUTTONS */
.header {
    display: flex;
    flex-wrap: wrap;
    gap: 12px;
    justify-content: center;
    background: rgba(85, 104, 255, 0.25);
    padding: 40px 20px 20px 20px; /* ← زوّدنا الـ padding-top */
    border-radius: 15px;
    margin-bottom: 40px;
    backdrop-filter: blur(6px);
    position: relative;
}}

/* HOME BUTTON - FIXED LEFT + HIGHER */
.home-btn {
    position: absolute;
    left: 20px;
    top: -15px; 
    margin: 5px 5px 5px 5px/* يطلع لفوق شوية */
}

.header button,
.header input[type="submit"] {
    background: #5568ff;
    color: white;
    font-size: 15px;
    border: none;
    border-radius: 10px;
    padding: 12px 20px;
    cursor: pointer;
    font-weight: 500;
    transition: 0.25s;
    white-space: nowrap;
}

.header button:hover,
.header input[type="submit"]:hover {
    background: #4457d0;
    transform: translateY(-2px);
}
        /* FORM ELEMENTS */
        .form-label {
            font-weight: bold;
            color: #333;
        }

        .form-control {
            border-radius: 8px;
        }

        .btn-primary {
            background-color: #5568ff;
            border: none;
            border-radius: 8px;
            transition: background 0.3s ease, transform 0.2s ease;
        }

        .btn-primary:hover {
            background-color: #4457d0;
            transform: translateY(-2px);
        }

        @media(max-width: 768px){
            .header {
                flex-direction: column;
                text-align: center;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

     <div class="header">

    <asp:Button ID="btnHome" runat="server" Text="Home" 
        OnClick="btnHome_Click" CssClass="home-btn" />

    <asp:Button ID="btnPage1H" runat="server" Text="Acc_An Leaves" OnClick="HR_Acc_An_go" />
    <asp:Button ID="btnPage2H" runat="server" Text="Unpaid Leaves" OnClick="Unpaid_go" />
    <asp:Button ID="btnPage3H" runat="server" Text="Compensation Leaves" OnClick="Compensation_go" />
    <asp:Button ID="btnPage4H" runat="server" Text="Missing Hours Deduction" OnClick="hours_go" />
    <asp:Button ID="btnPage5H" runat="server" Text="Missing Days Deduction" OnClick="days_go" />
    <asp:Button ID="btnPage6H" runat="server" Text="Unpaid Leave Deduction" OnClick="unpaid_Leave_go" />
    <asp:Button ID="btnPage7H" runat="server" Text="Payroll" OnClick="payroll_go" />
</div>  


        <div class="dashboard-card">

            <!-- HEADER -->
               

            <!-- PAYROLL FORM -->
            <h2>Create Payroll</h2>
            <asp:Panel runat="server" CssClass="p-4 shadow-sm mx-auto">
                <div class="mb-3">
                    <asp:Label ID="lblEmpID" runat="server" Text="Employee ID" AssociatedControlID="txtEmpID" CssClass="form-label" />
                    <asp:TextBox ID="txtEmpID" runat="server" CssClass="form-control" TextMode="Number" />
                </div>
                <div class="mb-3">
                    <asp:Label ID="lblFromDate" runat="server" Text="From Date" AssociatedControlID="txtFromDate" CssClass="form-label" />
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="mb-3">
                    <asp:Label ID="lblToDate" runat="server" Text="To Date" AssociatedControlID="txtToDate" CssClass="form-label" />
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <asp:Button ID="btnCreatePayroll" runat="server" Text="Create Payroll" CssClass="btn btn-primary w-100" OnClick="btnCreatePayroll_Click" />
            </asp:Panel>

        </div>
    </form>
</body>
</html>
