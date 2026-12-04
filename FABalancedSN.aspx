<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FABalancedSN.aspx.vb" Inherits="FABalancedSN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA Balance</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;<br />
        <br />
        <br />
    
    </div>
        <table style="font-size: 12px; width: 920px; background-color: #ccffff; text-align: center">
            <tr>
                <td style="width: 100px">
                    Top level SN</td>
            </tr>
            <tr>
                <td style="width: 100px">
        <asp:GridView ID="GVlevelSN" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="Solid" BorderWidth="1px" CellPadding="3" Width="1064px" ForeColor="Black" GridLines="Vertical">
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    Sub level SN</td>
            </tr>
            <tr>
                <td style="width: 100px">
        <asp:GridView ID="GvSubLevelSN" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical"
            Height="105px" Width="1063px">
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
        </asp:GridView>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
