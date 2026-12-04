<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MonthRangeAssemblyCrossDefect.aspx.vb" Inherits="MonthRangeAssemblyCrossDefect" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Assemly Defect in Month Range</title>
</head>
<body>
    <form id="form1" runat="server">
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp;
        &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<br />
        &nbsp;
        <center>
        <table style="width: 757px; text-align: left; font-size: 15px;">
            <tr>
                <td align="center" colspan="3" rowspan="3">
                    <img src="Image/logo.gif" id="IMG1"  /></td>
                <td style="width: 91px; height: 19px;">
                </td>
                <td style="height: 19px;" colspan="4">
                </td>
                <td style="width: 133px; height: 19px;">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="6" style="font-size: 24px; height: 20px">
                    <asp:Label ID="lblDefect" runat="server" Width="411px"></asp:Label>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td style="width: 91px; height: 22px">
                </td>
                <td colspan="4" style="height: 22px">
                </td>
                <td style="width: 133px; height: 22px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; font-size: 15px;" colspan="2">
                    Assembly </td>
                <td style="height: 21px; font-size: 15px; width: 149px;" colspan="2">
                    <asp:Label ID="lblAssy" runat="server" Text="Label" Width="283px"></asp:Label></td>
                <td style="height: 21px; font-size: 15px; width: 888px;" colspan="2">
                    Failed Brd Cnt.</td>
                <td colspan="3" style="height: 21px; font-size: 15px;">
        <asp:Label ID="lblFail" runat="server" Width="85px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="height: 21px; font-size: 15px;" colspan="2">
                    Customer</td>
                <td style="height: 21px; font-size: 15px; width: 149px;" colspan="2">
                    <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="284px"></asp:Label></td>
                <td style="width: 888px; height: 21px; font-size: 15px;" colspan="2">
                    Pass Brd&nbsp; Cnt.</td>
                <td style="height: 21px; font-size: 15px;" colspan="3">
                <asp:Label ID="lblPass"
            runat="server" Width="86px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="height: 21px; font-size: 15px;">
                    Time Range</td>
                <td colspan="2" style="height: 21px; font-size: 15px; width: 149px;">
                    <asp:Label ID="lblRange" runat="server" Width="282px"></asp:Label></td>
                <td colspan="2" style="height: 21px; font-size: 15px; width: 888px;">
                    Yield</td>
                <td colspan="3" style="height: 21px; font-size: 15px;">
                    <asp:Label ID="lblYield" runat="server" Width="84px"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="12">
        <asp:Image ID="Image1" runat="server" Height="400px" Width="750px" /></td>
            </tr>
            <tr>
                <td colspan="12" style="height: 176px">
        <asp:GridView ID="GvAssemblyCrossDefect" runat="server" Width="749px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <RowStyle HorizontalAlign="Center" BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
                </td>
            </tr>
        </table>
        </center>
        </form>
</body>
</html>
