<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WMRptSelection.aspx.vb" Inherits="WMRptSelection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Weekly, MonthLY Rept Selection</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <table style="width: 511px">
            <tr>
                <td style="width: 204px">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td rowspan="9" style="width: 204px">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="#999999"
                        CellPadding="4" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                        ForeColor="Black" Height="180px" Width="200px">
                        <SelectedDayStyle BackColor="#666666" Font-Bold="True" ForeColor="White" />
                        <SelectorStyle BackColor="#CCCCCC" />
                        <WeekendDayStyle BackColor="#FFFFCC" />
                        <TodayDayStyle BackColor="#CCCCCC" ForeColor="Black" />
                        <OtherMonthDayStyle ForeColor="#808080" />
                        <NextPrevStyle VerticalAlign="Bottom" />
                        <DayHeaderStyle BackColor="#CCCCCC" Font-Bold="True" Font-Size="7pt" />
                        <TitleStyle BackColor="#999999" BorderColor="Black" Font-Bold="True" />
                    </asp:Calendar>
                </td>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 27px">
                </td>
                <td style="width: 190px; height: 27px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 12px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                <td style="width: 190px; height: 12px">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 55px">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                <td style="width: 190px">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px">
                    <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 22px">
                </td>
                <td style="width: 190px; height: 22px">
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
