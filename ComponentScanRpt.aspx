<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ComponentScanRpt.aspx.vb" Inherits="ComponentScanRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Wo Component Scne Rept</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table >
            <tr>
                <td style="width: 1561px; font-weight: bold; font-size: 14pt; color: #339933; text-align: center;">
                    Matched
                </td>
            </tr>
            <tr>
                <td style="width: 1561px; height: 175px;">
        <asp:GridView ID="GVSMatched" runat="server" BackColor="Transparent" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="1" Width="1637px" ForeColor="Black" GridLines="Vertical" CellSpacing="1">
            <RowStyle Font-Size="Small" />
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle ForeColor="Black" HorizontalAlign="Center" BackColor="Khaki" BorderColor="Black" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="OliveDrab" Font-Bold="True" ForeColor="White" Font-Size="Small" />
            <AlternatingRowStyle BackColor="Khaki" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 1561px; font-weight: bold; font-size: 14pt; color: salmon; text-align: center;">
                    Missed Matched PN</td>
            </tr>
            <tr>
                <td style="width: 1561px; height: 21px">
        <asp:GridView ID="GVSMissedScanned" runat="server" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="1" CellSpacing="1" ForeColor="Black" Width="1641px">
            <RowStyle BackColor="White" Font-Size="Small" />
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Salmon" Font-Bold="True" ForeColor="Black" Font-Size="Small" />
            <AlternatingRowStyle BackColor="PeachPuff" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 1561px; font-weight: bold; font-size: 14pt; color: salmon; text-align: center; height: 24px;">
                    Extra Scanned PN</td>
            </tr>
            <tr>
                <td style="width: 1561px; height: 170px;" valign="top">
        <asp:GridView ID="GVSExtrascanned" runat="server" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="1" CellSpacing="1" ForeColor="Black" Width="1641px">
            <RowStyle BackColor="White" Font-Size="Small" />
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Salmon" Font-Bold="True" ForeColor="White" Font-Size="Small" />
            <AlternatingRowStyle BackColor="Bisque" />
        </asp:GridView>
                </td>
            </tr>
        </table>
        <br />
        <br />
        <br />
        <br />
        <br />
        </div>
          </form>
</body>
</html>
