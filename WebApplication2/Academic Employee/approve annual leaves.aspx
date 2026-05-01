<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="approve_annual_leaves.aspx.cs" Inherits="WebApplication2.approve_annual_leaves" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Approve Annual Leaves</title>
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

        .modal-message {
            font-size: 18px; 
            color: #333;
            margin-bottom: 20px;
            display: block;
        }

        .modal-btn {
            background: #5568ff;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 16px;
        }
    </style>

    <script>
        function closePopup() {
            document.getElementById('MessageModal').style.display = 'none';
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-card">
            <h2>Approve Annual Leave</h2>
            
            <div class="form-group">
                <asp:TextBox ID="txtRequestID" runat="server" CssClass="inputBox" Placeholder="Request ID"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:TextBox ID="txtReplacementID" runat="server" CssClass="inputBox" Placeholder="Replacement ID"></asp:TextBox>
            </div>
            
            <asp:Button ID="btnApprove" runat="server" Text="Process Leave" CssClass="btn-submit" OnClick="btnApprove_Click" />

            <asp:Button ID="btnBack" runat="server" Text="Back to Home" CssClass="btn-back" PostBackUrl="EmployeeHome.aspx" CausesValidation="false" />
        </div>

        <div id="MessageModal" runat="server" clientidmode="Static" class="modal-overlay">
            <div class="modal-box">
                <h3 style="color: #5568ff;">Request Status</h3>
                <asp:Label ID="lblModalMessage" runat="server" CssClass="modal-message"></asp:Label>
                <button type="button" class="modal-btn" onclick="closePopup()">OK</button>
            </div>
        </div>
    </form>
</body>
</html>
