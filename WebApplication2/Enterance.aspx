<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Enterance.aspx.cs" Inherits="WebApplication2.Enterance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>University Portal Entrance</title>
    <!-- Using Font Awesome for extra icons if needed, but sticking to your images -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    
    <style>
        /* --- GLOBAL THEME --- */
        body, html {
            height: 100%;
            margin: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #5a8dee, #6ec6bf); /* Your Blue Theme */
            display: flex;
            justify-content: center;
            align-items: center;
            overflow: hidden; /* Prevents scrollbars on full page */
        }

        .main-container {
            text-align: center;
            width: 90%;
            max-width: 1000px;
        }

        h1 {
            color: white;
            font-size: 3rem;
            margin-bottom: 10px;
            text-shadow: 0 2px 10px rgba(0,0,0,0.2);
        }

        p.subtitle {
            color: rgba(255, 255, 255, 0.9);
            font-size: 1.2rem;
            margin-bottom: 50px;
        }

        /* --- CARD CONTAINER --- */
        .role-container {
            display: flex;
            justify-content: center;
            gap: 30px;
            flex-wrap: wrap; /* Wraps on mobile */
        }

        /* --- ROLE CARDS --- */
        .role-card {
            background: white;
            width: 220px;
            padding: 30px 20px;
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            transition: all 0.3s cubic-bezier(0.25, 0.8, 0.25, 1);
            cursor: pointer;
            text-align: center;
            position: relative;
            overflow: hidden;
        }

        .role-card:hover {
            transform: translateY(-15px); /* Lifts up */
            box-shadow: 0 20px 40px rgba(0,0,0,0.3);
        }

        /* Image Styling */
        .role-img {
            width: 100px;
            height: 100px;
            object-fit: contain;
            margin-bottom: 20px;
            transition: transform 0.3s;
        }

        .role-card:hover .role-img {
            transform: scale(1.1); /* Zoom effect */
        }

        /* Label Styling */
        .role-title {
            color: #5568ff;
            font-size: 1.2rem;
            font-weight: bold;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        /* Invisible Button Overlay (The trick to make the whole card clickable) */
        .click-overlay {
            position: absolute;
            top: 0; left: 0;
            width: 100%; height: 100%;
            opacity: 0; /* Invisible */
            cursor: pointer;
            z-index: 10;
        }

        /* --- RESPONSIVE --- */
        @media (max-width: 768px) {
            .role-container {
                flex-direction: column;
                align-items: center;
            }
            .role-card {
                width: 80%;
                margin-bottom: 20px;
            }
            h1 { font-size: 2rem; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        
        <div class="main-container">
            <h1>University Portal</h1>
            <p class="subtitle">Please select your role to continue</p>

            <div class="role-container">
                
                <!-- CARD 1: ACADEMIC (Teacher) -->
                <div class="role-card">
                    <img src="Images/Teacher login.png" alt="Teacher" class="role-img" />
                    <div class="role-title">Academic</div>
                    <!-- The actual ASP button is hidden on top to capture the click -->
                    <asp:ImageButton ID="ImageButton1" runat="server" CssClass="click-overlay" OnClick="ImageButton1_Click" />
                </div>

                <!-- CARD 2: ADMIN -->
                <div class="role-card">
                    <img src="Images/admin_login.png" alt="Admin" class="role-img" />
                    <div class="role-title">Admin</div>
                    <asp:ImageButton ID="ImageButton2" runat="server" CssClass="click-overlay" OnClick="ImageButton2_Click" />
                </div>

                <!-- CARD 3: HR -->
                <div class="role-card">
                    <img src="Images/HR login.png" alt="HR" class="role-img" />
                    <div class="role-title">HR Employee</div>
                    <asp:ImageButton ID="ImageButton3" runat="server" CssClass="click-overlay" OnClick="ImageButton3_Click" />
                </div>

            </div>
        </div>

    </form>
</body>
</html>