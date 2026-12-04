<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDMORSummary.aspx.vb" Inherits="HDDMORSummary" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>HDD MOR File Summary</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <table>
            <tr>
                <td align="center" colspan="3">
                    MOR Data File Summary</td>
            </tr>
            <tr>
                <td style="width: 100px; height: 26px">
                    MOR#</td>
                <td style="width: 217px; height: 26px">
                    <asp:TextBox ID="txtSO" runat="server" Width="217px"></asp:TextBox></td>
                <td style="width: 98px; height: 26px">
                    <asp:Button ID="btnSHow" runat="server" Text="Summary" Width="99px" /></td>
            </tr>
        </table>
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
        <table style="font-size: 12pt; width: 602px; color: blue; font-weight: bold;">
            <tr>
                <td style="width: 602px; height: 21px" align="center">
                    MOR Model SUMMARY</td>
            </tr>
            <tr>
                <td style="width: 602px">
                    <asp:GridView ID="DGVModel" runat="server" CellPadding="3"
                        Width="698px" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px">
                        <RowStyle ForeColor="#000066" />
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 602px" align="center">
                    MOR MODEL /BOX SUMMARY</td>
            </tr>
            <tr>
                <td style="width: 602px">
                         <asp:GridView ID="DGV" runat="server" BackColor="White" BorderColor="White" BorderStyle="Ridge"
                        BorderWidth="2px" CellPadding="3" Width="699px" CellSpacing="1" GridLines="None">
                        <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                        <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
        &nbsp;
    </form>
</body>
</html>
