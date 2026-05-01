<%@ Page Title="Annual and Accidental Leaves" Language="C#" AutoEventWireup="true" CodeBehind="HR_Acc_An.aspx.cs" Inherits="WebApplication2.TablePage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Annual and Accidental Leaves</title>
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
             margin: 0 auto; 
            background: white;
            width: 90%;
            max-width: 1000px;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }

        h2 {
            color: #5568ff;
            margin-bottom: 30px;
            font-weight: bold;
            text-align: center;
        }

        /* --- HEADER BUTTONS --- */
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

        /* --- GRIDVIEW STYLE --- */
        .table {
            background-color: white;
            border-radius: 10px;
            box-shadow: 0 6px 15px rgba(0,0,0,0.1);
        }

        .btn-sm {
            padding: 6px 12px;
            font-size: 0.875rem;
            background-color: #5568ff;
            border: none;
            border-radius: 6px;
            color: white;
            cursor: pointer;
            transition: background 0.3s ease, transform 0.2s ease;
        }

        .btn-sm:hover {
            background-color: #4457d0;
            transform: translateY(-2px);
        }

        /* RESPONSIVE */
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
                <asp:Button ID="btnHome" runat="server" Text="Home" OnClick="btnHome_Click" />

                <asp:Button ID="btnPage1H" runat="server" Text="Acc_An Leaves" OnClick="HR_Acc_An_go" />
                <asp:Button ID="btnPage2H" runat="server" Text="Unpaid Leaves" OnClick="Unpaid_go" />
                <asp:Button ID="btnPage3H" runat="server" Text="Compensation Leaves" OnClick="Compensation_go" />
                <asp:Button ID="btnPage4H" runat="server" Text="Missing Hours Deduction" OnClick="hours_go" />
                <asp:Button ID="btnPage5H" runat="server" Text="Missing Days Deduction" OnClick="days_go" />
                <asp:Button ID="btnPage6H" runat="server" Text="Unpaid Leave Deduction" OnClick="unpaid_Leave_go" />
                <asp:Button ID="btnPage7H" runat="server" Text="Payroll" OnClick="payroll_go" />
            </div>



        <div class="dashboard-card">

            <!-- HEADER BUTTONS -->
            <!-- PAGE CONTENT -->
            <h2>Annual and Accidental Leaves</h2>
            <asp:GridView ID="gvData" runat="server" CssClass="table table-striped table-hover"
                AutoGenerateColumns="False" OnRowCommand="gvData_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" />
                    <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                    <asp:BoundField DataField="Leave_request_ID" HeaderText="Leave Request ID" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:Button ID="btnAction" runat="server" Text="Approve or Reject" 
                                CssClass="btn-sm"
                                CommandName="Action" CommandArgument='<%# Eval("Employee_ID") + "," + Eval("Leave_request_ID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>
