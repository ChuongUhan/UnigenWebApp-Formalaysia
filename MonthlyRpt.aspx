<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MonthlyRpt.aspx.vb" Inherits="MonthlyRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Monthly Detail Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            &nbsp;</div>
        <center>
            <table border=0 >
                <tr>
                    <td style="width: 127px">
                        <img src="Image/logo.gif" /></td>
                    <td align="center" colspan="3" style="font-weight: normal; font-size: 20pt">
                        <asp:Label ID="lblRpt" runat="server" Width="433px"></asp:Label></td>
                    <td style="width: 23px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        Customer</td>
                    <td align="left" colspan="2" style="height: 21px">
                        <asp:Label ID="lblCustomer" runat="server" Width="328px"></asp:Label></td>
                    <td align="left" style="width: 100px; height: 21px">
                    </td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px">
                        Assembly #</td>
                    <td align="left" colspan="2">
                        <asp:Label ID="lblAssy" runat="server" Width="329px"></asp:Label></td>
                    <td align="left" style="width: 100px">
                    </td>
                    <td style="width: 23px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        WO</td>
                    <td align="left" style="width: 99px; height: 21px">
                        <asp:Label ID="lblWO" runat="server" Width="138px"></asp:Label></td>
                    <td align="left" style="width: 116px; height: 21px">
                        Control Point</td>
                    <td align="left" style="width: 100px; height: 21px">
                        <asp:Label ID="lblControlPoint" runat="server" Width="92px"></asp:Label></td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        Total Pass Brd Qty</td>
                    <td align="left" style="width: 99px; height: 21px">
                        <asp:Label ID="lblTotalPass" runat="server" Width="105px"></asp:Label></td>
                    <td align="left" style="width: 116px; height: 21px">
                        Kit Qty</td>
                    <td align="left" style="width: 100px; height: 21px">
                        <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        Total Failed Brd Qty</td>
                    <td align="left" style="width: 99px; height: 21px">
                        <asp:Label ID="lblTotalFail" runat="server" Width="103px"></asp:Label></td>
                    <td align="left" style="width: 116px; height: 21px">
                    </td>
                    <td align="left" style="width: 100px; height: 21px">
                    </td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        1st Inspection Yield
                    </td>
                    <td align="left" style="width: 99px; height: 21px">
                        <asp:Label ID="lblAllYield" runat="server" Width="103px"></asp:Label></td>
                    <td align="left" style="width: 116px; height: 21px">
                    </td>
                    <td align="left" style="width: 100px; height: 21px">
                    </td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 127px; height: 21px">
                        Time Range</td>
                    <td align="left" colspan="2" style="height: 21px">
                        <asp:Label ID="lblTimeRange" runat="server" Text="Label" Width="282px"></asp:Label></td>
                    <td align="left" style="width: 100px; height: 21px">
                    </td>
                    <td style="width: 23px; height: 21px">
                    </td>
                </tr>
            </table>
            <asp:GridView ID="gvCrossTable" runat="server" BackColor="White" BorderColor="#CCCCCC"
                BorderStyle="None" BorderWidth="1px" CellPadding="3" HorizontalAlign="Center"
                Width="687px">
                <FooterStyle BackColor="White" ForeColor="#000066" />
                <RowStyle ForeColor="#000066" />
                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
            </asp:GridView>
            <div style="z-index: 101; left: 8px; width: 58px; position: absolute; top: 6px; height: 23px">
                <asp:Button ID="btnHome" runat="server" Text="Home" Width="55px" /></div>
        </center>
    
    </div>
    </form>
</body>
</html>
