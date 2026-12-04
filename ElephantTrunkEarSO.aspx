<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ElephantTrunkEarSO.aspx.vb" Inherits="ElephantTrunkEarSO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Elephant/Trunk/Ears/SO by Wo</title>
</head>
<body background="Image/ob02.jpg">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Elephant Home" Width="120px" /><br />
        <asp:Label ID="Label1" runat="server" Text="Trunk WO#:" Width="119px"></asp:Label>
        <asp:TextBox ID="txtWO" runat="server" Width="190px"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="115px" />
        <asp:GridView ID="GDV" runat="server" BackColor="#CCCCCC" BorderColor="Black" BorderStyle="Solid"
            BorderWidth="1px" CellPadding="4" CellSpacing="2" ForeColor="Black" Height="111px"
            Width="1200px">
            <RowStyle BackColor="White" />
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#E0E0E0" ForeColor="Black" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
