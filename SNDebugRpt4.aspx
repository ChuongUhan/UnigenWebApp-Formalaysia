<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugRpt4.aspx.vb" Inherits="SNDebugRpt4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
            <asp:Button ID="btnHome" runat="server" Text="Home" />
        <h3>
            SN:  
            <asp:TextBox ID="txtSN" runat="server" Width="163px"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="71px" />
        </h3>
    </div> 
          <div> 
        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#CCCCCC"
            BorderStyle="None" BorderWidth="1px" CellPadding="3"
            Width="1297px">
            <RowStyle ForeColor="#000066" />
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
            <Columns>
                <asp:CommandField HeaderText="Select" SelectText="Show" ShowSelectButton="True" />
            </Columns>
        </asp:GridView>
    
          <asp:GridView ID="GridView2" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical"
            Width="1297px">
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
        </asp:GridView>
          </div>
    </form>
</body>
</html>
