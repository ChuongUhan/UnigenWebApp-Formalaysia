<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptWeekSelection.aspx.vb" Inherits="RptWeekSelection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
         
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
       
            <table border="0" style="width: 511px; border-right: #0033cc thin dashed; border-top: #0033cc thin dashed; border-left: #0033cc thin dashed; border-bottom: #0033cc thin dashed;">
                <tr>
                    <td style="width: 204px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                    <td style="width: 117px">
                    </td>
                    <td style="width: 222px">
                    </td>
                </tr>
                <tr>
                    <td rowspan="9" style="width: 204px">
                        <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                            BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                            ForeColor="#663399" Height="200px" ShowGridLines="True" Width="220px">
                            <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                            <SelectorStyle BackColor="#FFCC66" />
                            <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                            <OtherMonthDayStyle ForeColor="#CC9966" />
                            <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                            <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                            <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                        </asp:Calendar>
                    </td>
                    <td colspan="2" style="font-size: 20px">
                        Weekly Report Selection</td>
                </tr>
                <tr>
                    <td style="width: 117px" align="left">
                    </td>
                    <td style="width: 222px" align="left">
                    </td>
                </tr>
                <tr>
                    <td style="width: 117px;" align="left">
                        <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                    <td style="width: 222px;" align="left">
                        <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 117px; height: 12px" align="left">
                        <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                    <td style="width: 222px; height: 12px" align="left">
                        <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 117px" align="left">
                        Check point</td>
                    <td style="width: 222px" align="left">
                        <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="go" Width="110px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                            ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td style="width: 117px; height: 25px;" align="left">
                        Report&nbsp; Type</td>
                    <td style="width: 222px; height: 25px;" align="left">
                        <asp:DropDownList ID="ddlRepType" runat="server" Width="112px">
                            <asp:ListItem Value="0">Select One</asp:ListItem>
                            <asp:ListItem Value="1">Yield </asp:ListItem>
                            <asp:ListItem Value="2">Defect</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlRepType"
                            ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td style="width: 117px; height: 14px;">
                        </td>
                    <td style="width: 222px; height: 14px;">
                        <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" ValidationGroup="go" Height="25px" />&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblErr" runat="server" Width="251px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="height: 2px" colspan="2">
                        </td>
                </tr>
            </table>
        </center>
                  
    
  
    </form>
</body>
</html>
