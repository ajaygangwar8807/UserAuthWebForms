<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html>
<head>
    <title>Login</title>
</head>
<body>
    <form runat="server">
        <h2>Login</h2>

        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox><br />

        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox><br />

        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="LoginUser" /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </form>
</body>
</html>