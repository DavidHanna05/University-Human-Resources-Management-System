<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewPerform.aspx.cs" Inherits="WebApplication2.ViewPerform" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>My Performance</title>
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

        .form-card {
            background: white;
            width: 800px; /* Wider for the table */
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

        .inputBox {
            width: 70%;
            padding: 12px;
            border: 2px solid #ddd;
            border-radius: 10px;
            font-size: 16px;
            outline: none;
            transition: 0.2s;
            margin-right: 10px;
        }

        .inputBox:focus {
            border-color: #5568ff;
        }

        /* Search Button (Blue) */
        .btn-search {
            padding: 12px 25px;
            background: #5568ff;
            color: white;
            font-size: 16px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.2s;
        }

        .btn-search:hover {
            background: #4457d0;
        }

        /* Back Button (Grey) */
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

        /* --- GRIDVIEW TABLE STYLING --- */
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

        /* --- POPUP MODAL STYLING --- */
        .modal-overlay {
            display: none;
            position: fixed;
            top: 0; left: 0;
            width: 100%; height: 100%;
            background: rgba(0,0,0,0.5);
            justify-content: center;
            align-items: center;
            z-index: 1000;
        }

        .modal-box {
            background: white;
            padding: 30px;
            border-radius: 15px;
            text-align: center;
            width: 350px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.3);
            animation: popupAnim 0.3s ease-out;
        }

        @keyframes popupAnim {
            from {transform: scale(0.8); opacity: 0;}
            to {transform: scale(1); opacity: 1;}
        }

        .modal-icon {
            font-size: 40px;
            margin-bottom: 10px;
        }

        .modal-btn {
            background: #5568ff;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 8px;
            cursor: pointer;
            margin-top: 20px;
            font-size: 16px;
        }
    </style>

    <script type="text/javascript">
        function showPopup(message, type) {
            var modal = document.getElementById("customModal");
            var msgText = document.getElementById("modalMessage");
            var icon = document.getElementById("modalIcon");

            msgText.innerText = message;

            if (type === "success") {
                icon.innerHTML = "✔️"; 
                icon.style.color = "green";
            } else {
                icon.innerHTML = "❌"; 
                icon.style.color = "red";
            }

            modal.style.display = "flex";
        }

        function closePopup() {
            document.getElementById("customModal").style.display = "none";
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        
        <div class="form-card">
            <h2>View Performance</h2>

            <!-- Search Section -->
            <div style="margin-bottom: 20px;">
                <asp:TextBox ID="Semester" runat="server" CssClass="inputBox" placeholder="Enter Semester (e.g. W23)"></asp:TextBox>
                <asp:Button ID="Button1" runat="server" OnClick="Performances" Text="Search" CssClass="btn-search" />
            </div>

            <!-- GridView Table -->
            <asp:GridView ID="grid1" runat="server" AutoGenerateColumns="True" 
                CssClass="styled-table" Visible="false" EmptyDataText="No performance records found.">
            </asp:GridView>

            <!-- Back Button -->
            <asp:Button ID="btnBack" runat="server" Text="Back to Home" 
                CssClass="btn-back" PostBackUrl="EmployeeHome.aspx" CausesValidation="false" />

        </div>

        <!-- HIDDEN POPUP MODAL -->
        <div id="customModal" class="modal-overlay">
            <div class="modal-box">
                <div id="modalIcon" class="modal-icon"></div>
                <p id="modalMessage" style="font-size: 18px; color: #333;"></p>
                <button type="button" class="modal-btn" onclick="closePopup()">OK</button>
            </div>
        </div>

    </form>
</body>
</html>