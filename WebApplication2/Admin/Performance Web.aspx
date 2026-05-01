<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Performance Web.aspx.cs" Inherits="WebApplication2.Performance_Web" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Performance Records</title>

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
            width: 900px;
            max-width: 95%;
            background: white;
            padding: 35px;
            border-radius: 18px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }

        h2 {
            text-align: center;
            color: #5568ff;
            margin-bottom: 20px;
        }

        .backBtn {
            padding: 12px 25px;
            background: #5568ff;
            color: white;
            border-radius: 10px;
            border: none;
            cursor: pointer;
            font-size: 16px;
            margin-top: 15px;
            transition: 0.2s;
        }

        .backBtn:hover {
            background: #4457d0;
        }

        /* GridView styling */
        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

        th {
            background: #5568ff;
            color: white;
            padding: 10px;
        }

        td {
            padding: 10px;
            border: 1px solid #ddd;
        }

        tr:nth-child(even) {
            background: #f2f6ff;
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
            <h2>Performance Records</h2>

            <asp:Label ID="lblMessage" runat="server" Font-Size="Large"></asp:Label>
            <br /><br />

            <asp:GridView ID="gvPerformance" runat="server" AutoGenerateColumns="true"></asp:GridView>

            <br />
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