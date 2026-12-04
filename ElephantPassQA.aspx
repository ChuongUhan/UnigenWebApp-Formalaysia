<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ElephantPassQA.aspx.vb" Inherits="ElephantPassQA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>ElephantPassQA</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-weight: bold; font-size: 20px">
        <img src="Image/elephant.gif" style="width: 192px; height: 176px" />&nbsp;
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <br />
        Elephant Pass QA Status<br />
        <br />
        <asp:Label ID="Label1" runat="server" Text="WO #" Width="76px"></asp:Label>
        <asp:TextBox ID="txtWO" runat="server"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" /><br />   </div> 
        &nbsp;<asp:GridView ID="GVElephantPassQA" runat="server" BackColor="White" BorderColor="White"
            BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None"
            Width="699px">
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
        </asp:GridView>
    
  
  
    
  
    </form>
</body>
</html>
