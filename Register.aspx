<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>

<!DOCTYPE html>
<html>
<head>
    <title>Register</title>
</head>
<body>
    <form runat="server">
        <h2>Register</h2>

        <asp:TextBox ID="txtName" runat="server" Placeholder="Name"></asp:TextBox><br />

        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox><br />

        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox><br />

        <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="RegisterUser" /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </form>
</body>
</html>