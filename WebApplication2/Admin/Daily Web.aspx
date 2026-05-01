<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Daily Web.aspx.cs" Inherits="WebApplication2.Daily_Web" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Daily Status</title>
    <style>
        /* BODY STYLING */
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

        /* CONTAINER */
        .container {
            display: flex;
            flex-direction: column;
            width: 400px;
            max-width: 90%;
            background: white;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            align-items: center;
        }

        .container h2 {
            text-align: center;
            color: #5568ff;
            margin-bottom: 30px;
        }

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
            margin-top: 20px;
        }

        .actionBtn:hover {
            background: #4457d0;
        }

        /* MODAL STYLES */
        .modal {
            display: none; 
            position: fixed;
            z-index: 1000; 
            left: 0;
            top: 0;
            width: 100%; 
            height: 100%; 
            overflow: auto;
            background-color: rgba(0,0,0,0.5);
        }

        .modal-content {
            background-color: #fff;
            margin: 15% auto;
            padding: 20px;
            border-radius: 12px;
            width: 300px;
            text-align: center;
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
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container">
            <h2>Update Employee Daily Status</h2>

            <asp:TextBox ID="dailystatustext" runat="server" CssClass="inputBox" placeholder="Enter Employee ID"></asp:TextBox>
            <br /><br />
            <asp:Button ID="dailystatus" runat="server" CssClass="actionBtn" Text="Enter" OnClick="updates_daily" />
            <asp:Button ID="btnBackToAdmin" runat="server" CssClass="actionBtn" Text="Back to Admin Home" OnClick="btnBackToAdmin_Click" />
        </div>

        <!-- MODAL POPUP -->
        <div id="errorModal" class="modal">
            <div class="modal-content">
                <span id="modalMessage"></span><br/>
                <button class="close-btn" onclick="closeModal()">Close</button>
            </div>
        </div>

        <script type="text/javascript">
            function showModal(message) {
                document.getElementById('modalMessage').innerText = message;
                document.getElementById('errorModal').style.display = 'block';
            }

            function closeModal() {
                document.getElementById('errorModal').style.display = 'none';
            }
        </script>
    </form>
</body>
</html>