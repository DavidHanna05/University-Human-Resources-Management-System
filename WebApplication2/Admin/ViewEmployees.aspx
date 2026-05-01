<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="ViewEmployees.aspx.cs" Inherits="WebApplication2.ViewEmployees" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employees List</title>
    <style>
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

        .container {
            width: 95%;              /* full width */
            max-width: none;          /* no fixed max-width */
            background: white;
            padding: 30px 20px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            display: flex;
            flex-direction: column;
            overflow-x: auto;        /* horizontal scroll if content is too wide */
        }

        h2 {
            text-align: center;
            color: #5568ff;
            margin-bottom: 30px;
        }

        .table {
            width: 100%;
            margin-bottom: 20px;
            border-collapse: collapse;
            table-layout: auto;       /* columns resize based on content */
        }

        .table th, .table td {
            padding: 12px;
            border: 1px solid #ddd;
            text-align: left;
        }

        .table th {
            background-color: #5568ff;
            color: white;
        }

        .btn-back {
            display: inline-block;
            padding: 10px 20px;
            background: #aaa;
            color: white;
            text-decoration: none;
            border-radius: 8px;
            text-align: center;
            transition: 0.2s;
        }

        .btn-back:hover {
            background: #888;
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

        @media (max-width: 768px) {
            .container {
                padding: 20px 10px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container">
            <h2>Employees List</h2>

            <asp:GridView ID="EmployeeGrid" runat="server" CssClass="table" AutoGenerateColumns="true"></asp:GridView>

            <a href="AdminHomePage.aspx" class="btn-back">Back</a>
        </div>

        <!-- MODAL POPUP -->
        <div id="errorModal" class="modal">
            <div class="modal-content">
                <span id="modalMessage">Message</span><br/>
                <button class="close-btn" type="button" onclick="closeModal()">Close</button>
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

            window.onclick = function (event) {
                var modal = document.getElementById('errorModal');
                if (event.target == modal) {
                    modal.style.display = "none";
                }
            }
        </script>
    </form>
</body>
</html>
