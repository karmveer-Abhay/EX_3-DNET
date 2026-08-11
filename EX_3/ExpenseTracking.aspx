<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExpenseTracking.aspx.cs"
    Inherits="ExpenseTracking.ExpenseTracking" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Expense Tracking</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Expense Tracking Module</h2>

        <asp:Label ID="lblName" runat="server" Text="Expense Name: " />
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
        <br /><br />

        <asp:Label ID="lblAmount" runat="server" Text="Expense Amount: " />
        <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnAdd" runat="server"
            Text="Add Expense"
            OnClick="btnAdd_Click" />

        <br /><br />

        <asp:Label ID="lblResult" runat="server"></asp:Label>

    </form>
</body>
</html>