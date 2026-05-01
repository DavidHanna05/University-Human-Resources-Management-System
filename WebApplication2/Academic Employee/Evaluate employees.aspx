<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Evaluate employees.aspx.cs" Inherits="WebApplication2.Evaluate_employees" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dean Evaluation</title>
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
        }

        .form-group {
            margin-bottom: 20px;
            text-align: left;
        }

        label {
            display: block;
            margin-bottom: 8px;
            color: #333;
            font-weight: bold;
        }

        .inputBox {
            width: 100%;
            padding: 12px;
            border: 2px solid #ddd;
            border-radius: 10px;
            font-size: 16px;
            outline: none;
            transition: 0.2s;
            box-sizing: border-box; 
        }

        .inputBox:focus {
            border-color: #5568ff;
        }

        /* Submit Button (Blue) */
        .btn-submit {
            width: 100%;
            padding: 14px;
            background: #5568ff;
            color: white;
            font-size: 18px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.2s;
            margin-top: 10px;
        }

        .btn-submit:hover {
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
            margin-top: 10px;
        }

        .btn-back:hover {
            background: #5a6268;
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
            <h2>Evaluate Employee</h2>

            <div class="form-group">
                <label>Employee ID (to evaluate):</label>
                <asp:TextBox ID="txtEmployeeID" runat="server" CssClass="inputBox" placeholder="Enter ID" TextMode="Number"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Semester (e.g. W23):</label>
                <asp:TextBox ID="txtSemester" runat="server" CssClass="inputBox" placeholder="Semester Code"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Rating (1-5):</label>
                <asp:DropDownList ID="ddlRating" runat="server" CssClass="inputBox">
                    <asp:ListItem Value="1">1 - Poor</asp:ListItem>
                    <asp:ListItem Value="2">2 - Fair</asp:ListItem>
                    <asp:ListItem Value="3">3 - Good</asp:ListItem>
                    <asp:ListItem Value="4">4 - Very Good</asp:ListItem>
                    <asp:ListItem Value="5">5 - Excellent</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Comments:</label>
                <asp:TextBox ID="txtComment" runat="server" CssClass="inputBox" TextMode="MultiLine" Rows="3" placeholder="Enter feedback..."></asp:TextBox>
            </div>

            <!-- Submit Button -->
            <asp:Button ID="btnSubmitEvaluation" runat="server" Text="Submit Evaluation" CssClass="btn-submit" OnClick="submitEvaluation" />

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