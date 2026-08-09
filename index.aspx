<%@ Page Language="VB" AutoEventWireup="true" CodeFile="index.aspx.vb" Inherits="uas.index" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>Login</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f0f2f5;
            margin: 0;
            padding: 0;
        }
        .login-container {
            width: 400px;
            margin: 100px auto;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            text-align: center;
        }
        .login-container img {
            width: 50%;
            margin-bottom: 10px;
            object-fit: cover
        }
        h2 {
            margin-bottom: 20px;
            color: #333;
        }
        .form-input {
            width: 95%;
            margin-bottom: 15px;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }
        .btn-login {
            width: 100%;
            padding: 10px;
            background-color: #007BFF;
            border: none;
            color: #fff;
            font-size: 16px;
            border-radius: 5px;
            cursor: pointer;
        }
        .btn-login:hover {
            background-color: #0056b3;
        }
        .error-message {
            color: red;
            font-size: 12px;
        }
        p {
            text-align: center;
            opacity: 30%;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h2>WELCOME TO SURABAYAFEST</h2>
            <img src="images/karnival.png" alt="Logo">
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-input" placeholder="Username"></asp:TextBox>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-input" placeholder="Password" TextMode="Password"></asp:TextBox>
            <asp:Button ID="btnLogin" runat="server" CssClass="btn-login" Text="Login" OnClick="btnLogin_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="error-message"></asp:Label>
            <p>&copy; Kelompok 18 | PBF </p>
        </div>
    </form>
</body>
</html>
