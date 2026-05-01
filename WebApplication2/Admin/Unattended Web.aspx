<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Unattended Web.aspx.cs" Inherits="WebApplication2.Unattended_Web" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Remove Unattended Day-Off</title>

    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .container {
            width: 450px;
            background: white;
            padding: 35px;
            border-radius: 18px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);a
            text-align: center;
        }

        h2 {
            color: #5568ff;
            margin-bottom: 20px;
        }

        .inputBox {
            width: 100%;
            padding: 14px;
            margin-top: 10px;
            margin-bottom: 20px;
            border: 2px solid #ddd;
            border-radius: 10px;
            font-size: 16px;
            outline: none;
            transition: 0.2s;
        }

        .inputBox:focus {
            border-color: #5568ff;
        }

        .actionBtn {
            width: 100%;
            padding: 14px;
            background: #5568ff;
            color: white;
            font-size: 18px;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.2s;
            margin-bottom: 15px;
        }

        .actionBtn:hover {
            background: #4457d0;
        }

        .backBtn {
            padding: 10px 20px;
            background: #5568ff;
            color: white;
            border-radius: 10px;
            border: none;
            cursor: pointer;
            font-size: 16px;
        }

        .backBtn:hover {
            background: #4457d0;
        }

        /* MODAL */
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0; top: 0;
            width: 100%; height: 100%;
            background: rgba(0,0,0,0.5);
        }

        .modal-content {
            background: white;
            margin: 15% auto;
            padding: 20px;
            width: 350px;
            border-radius: 12px;
            text-align: center;
            box-shadow: 0 5px 15px rgba(0,0,0,.3);
            font-size: 16px;
        }

        .close-btn {
            margin-top: 15px;
            padding: 10px 24px;
            background: #5568ff;
            color: white;
            border: none;
            border-radius: 8px;
            cursor: pointer;
        }

        .close-btn:hover {
            background: #4457d0;
        }
    </style>
</head>
<body>

<form id="form1" runat="server">
    <div class="container">
        <h2>Remove Unattended Day-Off</h2>

        <asp:TextBox ID="Unattendedemp" runat="server" CssClass="inputBox"
                     placeholder="Enter Employee ID"></asp:TextBox>

        <asp:Button ID="S_unattended" runat="server" Text="Remove Day-Off"
                    CssClass="actionBtn" OnClick="RemU" />

        <asp:Button ID="btnBackToAdmin" runat="server" Text="Back to Admin Home"
                    CssClass="backBtn" OnClick="btnBackToAdmin_Click" />
    </div>

    <!-- MODAL POPUP -->
    <div id="popupModal" class="modal">
        <div class="modal-content">
            <span id="popupMessage"></span><br />
            <button class="close-btn" onclick="closePopup()">Close</button>
        </div>
    </div>

    <script type="text/javascript">
        function showPopup(msg) {
            document.getElementById('popupMessage').innerText = msg;
            document.getElementById('popupModal').style.display = 'block';
        }
        function closePopup() {
            document.getElementById('popupModal').style.display = 'none';
        }
    </script>

</form>

</body>
</html>