<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptMonthSelection.aspx.vb" Inherits="RptMonthSelection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>MONTHLY DEFECTS DISTRIBUTION</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
                <br />
      <table border="0" style="border-right: #0033cc thin dashed; border-top: #0033cc thin dashed; border-left: #0033cc thin dashed; border-bottom: #0033cc thin dashed">
            <tr>
                <td style="width: 100px">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="width: 62px">
                </td>
                <td colspan="3" align="center">
                    Monthly Detail Report Selection</td>
            </tr>
            <tr>
                <td colspan="2" rowspan="8">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                        ForeColor="#663399" Height="200px" Width="220px" BorderWidth="1px" ShowGridLines="True">
                        <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                        <SelectorStyle BackColor="#FFCC66" />
                        <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                        <OtherMonthDayStyle ForeColor="#CC9966" />
                        <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                        <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                        <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                    </asp:Calendar>
                </td>
                <td colspan="3">
                    <asp:Label ID="lblErr" runat="server" Width="256px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 100px">
                </td>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                <td colspan="2">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 100px">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                <td colspan="2">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 100px">
                </td>
                <td style="width: 122px">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 26px;">
                    Check Point</td>
                <td colspan="2" style="height: 26px">
                    <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="go" Width="135px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                        ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 100px">
                    Report Type</td>
                <td colspan="2">
                    <asp:DropDownList ID="ddlRepType" runat="server" Width="138px">
                        <asp:ListItem Value="0">Select One</asp:ListItem>
                        <asp:ListItem Value="1">Yield </asp:ListItem>
                        <asp:ListItem Value="2">Defect</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlRepType"
                        ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 100px; height: 3px;">
                    </td>
                <td style="width: 122px; height: 3px;">
                    <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" ValidationGroup="go" /></td>
                <td style="width: 100px; height: 3px;">
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
