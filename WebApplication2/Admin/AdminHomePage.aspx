<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="AdminHomePage.aspx.cs" Inherits="WebApplication2.AdminHomePage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>

    <style>
        /* === GLOBAL PAGE BACKGROUND === */
        body {
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', sans-serif;
            background: linear-gradient(135deg, #6ec6bf, #5a8dee);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        /* === MAIN CARD === */
        .home-container {
            background: white;
            padding: 40px;
            border-radius: 25px;
            box-shadow: 0px 10px 25px rgba(0,0,0,0.25);
            animation: fadeIn 0.8s ease;
            display: inline-block;  /* container grows with content */
            width: auto;            /* automatically fits all buttons */
            min-width: 1000px;      /* ensures enough width for 7 columns */
            box-sizing: border-box;
            text-align: center;     /* center the content */
        }

        /* TITLE */
        .title {
            font-size: 32px;
            font-weight: bold;
            color: #5568ff;
            margin-bottom: 30px;
        }

        /* === BUTTON GRID === */
        .btn-grid {
            display: grid;
            grid-template-columns: repeat(7, 1fr); /* 7 buttons per row */
            grid-auto-rows: minmax(60px, auto);
            grid-gap: 15px;
            justify-items: stretch;
        }

        /* === BUTTONS === */
        .menu-btn {
            padding: 15px;
            background: linear-gradient(135deg, #5568ff, #4457d0);
            color: white;
            border: none;
            border-radius: 15px;
            font-size: 16px;
            cursor: pointer;
            transition: 0.3s ease;
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
            text-align: center;
            white-space: normal; /* text wraps if needed */
        }

        .menu-btn:hover {
            transform: translateY(-5px) scale(1.05);
            background: linear-gradient(135deg, #f093fb, #f5576c);
        }

        .menu-btn:active {
            transform: scale(0.95);
            box-shadow: 0 3px 10px rgba(0,0,0,0.2);
        }

        /* === MODAL POPUP === */
        .modal {
            display: none; 
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%; 
            height: 100%; 
            background-color: rgba(0,0,0,0.45);
        }

        .modal-content {
            background-color: #fff;
            margin: 12% auto;
            padding: 25px;
            border-radius: 16px;
            width: 320px;
            text-align: center;
            box-shadow: 0px 5px 20px rgba(0,0,0,0.3);
            animation: popIn 0.35s ease;
        }

        .close-btn {
            margin-top: 20px;
            padding: 10px 20px;
            background: #5568ff;
            color: white;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: 0.25s;
        }

        .close-btn:hover {
            background: #4457d0;
        }

        /* === ANIMATIONS === */
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(15px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @keyframes popIn {
            0% { transform: scale(0.8); opacity: 0; }
            100% { transform: scale(1); opacity: 1; }
        }

        /* horizontal scroll if screen is smaller */
        @media (max-width: 1200px) {
            body {
                overflow-x: auto;
            }
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="home-container">
            <div class="title">Admin Dashboard</div>

            <div class="btn-grid">
                <!-- First row of 7 buttons -->
                <asp:Button ID="Signin" runat="server" Text="View Employees" CssClass="menu-btn" OnClick="View_Employee" />
                <asp:Button ID="btnNumEmp" runat="server" Text="Number of Employees" CssClass="menu-btn" OnClick="NumOfEmployees" />
                <asp:Button ID="Button2" runat="server" Text="Rejected Medical Leaves" CssClass="menu-btn" OnClick="allRejectedMedicals" />
                <asp:Button ID="Button3" runat="server" Text="Remove Deductions" CssClass="menu-btn" OnClick="Remove_deductions_resigned" />
                <asp:Button ID="Button4" runat="server" Text="Update Attendance" CssClass="menu-btn" OnClick="Update_attendance_for_one_Employee" />
                <asp:Button ID="Button5" runat="server" Text="Add Holiday" CssClass="menu-btn" OnClick="Add_Holiday" />
                <asp:Button ID="Button6" runat="server" Text="Start Attendance" CssClass="menu-btn" OnClick="Initiate_Attendance" />

                <!-- Second row of 7 buttons -->
                <asp:Button ID="Yesterday" runat="server" Text="Yesterday Attendance" CssClass="menu-btn" OnClick="attend" />
                <asp:Button ID="Winter" runat="server" Text="Winter Performance" CssClass="menu-btn" OnClick="Perf" />
                <asp:Button ID="Holiday" runat="server" Text="Remove Holiday" CssClass="menu-btn" OnClick="RemH" />
                <asp:Button ID="S_unattended" runat="server" Text="Unattended Day Off" CssClass="menu-btn" OnClick="GoU" />
                <asp:Button ID="RAL" runat="server" Text="Approved Leaves" CssClass="menu-btn" OnClick="GoAL" />
                <asp:Button ID="replace" runat="server" Text="Replace Employee" CssClass="menu-btn" OnClick="GoR" />
                <asp:Button ID="dailystatus" runat="server" Text="Daily Status" CssClass="menu-btn" OnClick="GoD" />
            </div>
           <asp:Button ID="btnSignOut" runat="server" Text="Sign Out" CssClass="menu-btn" 
    Style="margin-top: 20px; background: linear-gradient(135deg, #888888, #aaaaaa);" 
    OnClick="btnSignOut_Click" />




        </div>

        <!-- MODAL POPUP -->
        <div id="modalBackground" class="modal">
            <div class="modal-content">
                <span id="popupMessage">Message</span><br />
                <button class="close-btn" type="button" onclick="closePopup()">OK</button>
            </div>
        </div>

        <script>
            function showPopup(message) {
                document.getElementById("popupMessage").innerText = message;
                document.getElementById("modalBackground").style.display = "block";
            }

            function closePopup() {
                document.getElementById("modalBackground").style.display = "none";
            }
        </script>
    </form>
</body>
</html>
