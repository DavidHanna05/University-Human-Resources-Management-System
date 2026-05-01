<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Apply for a medical leave.aspx.cs" Inherits="WebApplication2.Apply_for_a_medical_leave" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Apply for Medical Leave</title>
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

        h3 {
            color: #5568ff;
            text-align: left;
            margin-top: 30px;
            border-bottom: 2px solid #eee;
            padding-bottom: 10px;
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
            margin-top: 20px;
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

        .checkbox-group {
            text-align: left;
            margin: 15px 0;
            font-size: 15px;
            color: #555;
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
            <h2>Apply for Medical Leave</h2>

            <div class="form-group">
                <label>Start Date:</label>
                <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="inputBox"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>End Date:</label>
                <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="inputBox"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Medical Type:</label>
                <asp:DropDownList ID="ddlMedicalType" runat="server" CssClass="inputBox">
                    <asp:ListItem Text="Sick Leave" Value="sick"></asp:ListItem>
                    <asp:ListItem Text="Maternity Leave" Value="maternity"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Disability Details:</label>
                <asp:TextBox ID="txtDisability" runat="server" CssClass="inputBox" placeholder="Optional details..."></asp:TextBox>
            </div>

            <div class="checkbox-group">
                <label>Insurance Status:</label>
                <p style="font-size: 12px; color: #777; margin: 0 0 5px 0;">(If you don't have insurance, leave unchecked)</p>
                <asp:CheckBox ID="chkInsurance" runat="server" Text=" Yes, covered by insurance" />
            </div>

            <h3>Medical Document</h3>
            
            <div class="form-group">
                <label>File Name:</label>
                <asp:TextBox ID="txtFileName" runat="server" CssClass="inputBox" placeholder="e.g. DoctorNote.pdf"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Description:</label>
                <asp:TextBox ID="txtDocDesc" runat="server" CssClass="inputBox" placeholder="Brief description..."></asp:TextBox>
            </div>

            <!-- Submit Button -->
            <asp:Button ID="btnSubmitMedical" runat="server" Text="Apply" CssClass="btn-submit" OnClick="submitMedicalLeave" />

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