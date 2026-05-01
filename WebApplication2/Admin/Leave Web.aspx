<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Leave Web.aspx.cs" Inherits="WebApplication2.Leave_Web" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Remove Approved Leave</title>

    <style>
        /* BODY STYLING (MATCH LOGIN PAGE) */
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

        /* MAIN CONTAINER */
        .container {
            width: 500px;
            max-width: 90%;
            background: #ffffff;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            text-align: center;
        }

        .container h2 {
            color: #5568ff;
            margin-bottom: 25px;
            font-size: 26px;
        }

        /* INPUT BOX STYLE (MATCH LOGIN) */
        .inputBox {
            width: 100%;
            padding: 12px;
            border: 2px solid #ddd;
            border-radius: 10px;
            font-size: 16px;
            outline: none;
            transition: 0.2s;
        }

        .inputBox:focus {
            border-color: #5568ff;
        }

        /* BUTTONS MATCH LOGIN PAGE */
        .mainBtn {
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

        .mainBtn:hover {
            background: #4457d0;
        }

        .backBtn {
            margin-top: 15px;
            background: #444 !important;
        }

        /* MODAL POPUP (MATCH LOGIN PAGE) */
        .modal {
            display: none;
            position: fixed;
            z-index: 2000;
            left: 0; top: 0;
            width: 100%; height: 100%;
            background: rgba(0,0,0,0.5);
        }

        .modal-content {
            background: #fff;
            margin: 15% auto;
            padding: 20px;
            width: 320px;
            text-align: center;
            border-radius: 12px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.3);
            font-size: 16px;
        }

        .close-btn {
            margin-top: 20px;
            padding: 10px 20px;
            background: #5568ff;
            color: #fff;
            border: none;
            border-radius: 8px;
            cursor: pointer;
        }

        .close-btn:hover {
            background: #4457d0;
        }

    </style>

    <script type="text/javascript">
        function showPopup(message) {
            document.getElementById("popupText").innerText = message;
            document.getElementById("popupModal").style.display = "block";
        }

        function closePopup() {
            document.getElementById("popupModal").style.display = "none";
        }
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container">
            <h2>Remove Approved Leave</h2>

            <asp:TextBox ID="RemoveApp" runat="server" CssClass="inputBox"
                placeholder="Enter Employee ID"></asp:TextBox>

            <asp:Button ID="RAL" runat="server" Text="Remove Leave"
                CssClass="mainBtn" OnClick="RemAL" />

            <asp:Button ID="btnBackToAdmin" runat="server" Text="Back to Admin Home"
                CssClass="mainBtn backBtn" OnClick="btnBackToAdmin_Click" />
        </div>

        <!-- MODAL POPUP -->
        <div id="popupModal" class="modal">
            <div class="modal-content">
                <span id="popupText">Message goes here</span><br />
                <button class="close-btn" onclick="closePopup()">Close</button>
            </div>
        </div>

    </form>
</body>
</html>