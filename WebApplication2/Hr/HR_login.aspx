<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="HR_login.aspx.cs" Inherits="WebApplication2.HR_login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Hr Login</title>
    <style>
        /* BODY STYLING */
        .page-wrapper {
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf);
            padding: 20px;
        }

        /* CONTAINER */
        .container {
            display: flex;
            width: 800px;
            max-width: 90%;
            background: white;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }

        /* PANELS */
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

        .right-panel {
            padding: 20px;
        }

        .right-panel h2 {
            text-align: center;
            color: #5568ff;
            margin-bottom: 30px;
        }

        /* INPUTS */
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

        /* LOGIN BUTTON */
        .loginBtn {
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

        .loginBtn:hover {
            background: #4457d0;
        }

        /* MESSAGE LABEL */
        .messageLabel {
            margin-top: 15px;
            text-align: center;
            color: red;
        }

        /* RESPONSIVE */
        @media (max-width: 768px) {
            .container {
                flex-direction: column;
                padding: 30px;
            }
            .left-panel, .right-panel {
                width: 100%;
            }
            .left-panel {
                margin-bottom: 30px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-wrapper">
            <div class="container">

                <!-- LEFT IMAGE PANEL -->
                <div class="left-panel">
                    <img src="/Images/HR login.png" alt="HR Login" />
                </div>

                <!-- RIGHT FORM PANEL -->
                <div class="right-panel">

                    <h2>HR Login</h2>

                    <!-- USERNAME -->
                    <asp:TextBox ID="Username" runat="server"
                        CssClass="inputBox" placeholder="HR Username"></asp:TextBox>

                    <br />

                    <!-- PASSWORD -->
                    <asp:TextBox ID="Password" runat="server"
                        CssClass="inputBox" TextMode="Password" placeholder="Password"></asp:TextBox>

                    <br />

                    <!-- LOGIN BUTTON -->
                    <asp:Button ID="Signin" runat="server"
                        CssClass="loginBtn" Text="Login" OnClick="login" />

                    <br />
                    <!-- BACK BUTTON -->
<asp:Button ID="btnBack" runat="server" 
    CssClass="loginBtn" Text="Back" OnClick="btnBack_Click" 
    Style="background: #aaa; color: white; margin-top: 10px;" />

<br /><br />

                    <!-- ERROR MESSAGE -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="messageLabel"></asp:Label>

                </div>
            </div>
        </div>
    </form>
</body>
</html>
