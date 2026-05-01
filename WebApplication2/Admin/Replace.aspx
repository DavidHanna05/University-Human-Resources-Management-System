<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Replace.aspx.cs" Inherits="WebApplication2.Replace" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Replace Employee</title>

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
            display: flex;
            width: 800px;
            max-width: 90%;
            background: white;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }

        .left-panel, .right-panel {
            width: 50%;
            display: flex;
            justify-content: center;
            align-items: center;
            flex-direction: column;
        }

        .left-panel img {
            width: 80%;
            border-radius: 12px;
        }

        .right-panel h2 {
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
            margin-top: 20px;
        }

        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
            display: none;
            align-items: center;
            justify-content: center;
            z-index: 9999;
        }

        .modal-box {
            background: #ffffff;
            width: 360px;
            padding: 25px;
            border-radius: 20px;
            text-align: center;
            box-shadow: 0 0 25px rgba(0,0,0,0.25);
        }

        .close-btn {
            margin-top: 20px;
            padding: 12px 25px;
            border: none;
            border-radius: 10px;
            background: #5568ff;
            color: white;
            cursor: pointer;
            font-size: 16px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container">
            <div class="left-panel">
                <img src="/images/replacment.jpeg" />
            </div>

            <div class="right-panel">
                <h2>Replace Employee</h2>

                <asp:TextBox ID="emp1" runat="server" CssClass="inputBox" placeholder="EMP1 ID"></asp:TextBox>
                <br />

                <asp:TextBox ID="emp2" runat="server" CssClass="inputBox" placeholder="EMP2 ID"></asp:TextBox>
                <br />

                <label>Start Date:</label>
                <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="inputBox"></asp:TextBox>
                <br />

                <label>End Date:</label>
                <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="inputBox"></asp:TextBox>
                <br />

                <asp:Button ID="replace" runat="server" Text="Enter" CssClass="actionBtn" OnClick="replace_Click" />
                <asp:Button ID="btnBackToAdmin" runat="server" Text="Back to Admin Home" CssClass="actionBtn" OnClick="btnBackToAdmin_Click" />
            </div>
        </div>

        <!-- POPUP MODAL -->
        <div id="customModal" class="modal-overlay">
            <div class="modal-box">
                <h3 id="modalMessage"></h3>
                <button class="close-btn" onclick="closeModal()">OK</button>
            </div>
        </div>

        <script>
            function showModal(msg) {
                document.getElementById("modalMessage").innerText = msg;
                document.getElementById("customModal").style.display = "flex";
            }

            function closeModal() {
                document.getElementById("customModal").style.display = "none";
            }
        </script>

    </form>
</body>
</html>