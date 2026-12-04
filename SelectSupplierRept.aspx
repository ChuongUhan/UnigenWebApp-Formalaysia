<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SelectSupplierRept.aspx.vb" Inherits="SelectSupplierRept" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Supplier Rpt Selection</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
       <table  border=1  style="width: 736px; height: 221px;">
            <tr>
                <td style="width: 127px">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="width: 231px">
                </td>
                <td style="width: 218px">
                </td>
                <td style="width: 170px">
                </td>
            </tr>
            <tr>
                <td rowspan="8" style="width: 127px">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="White" Font-Names="Verdana" Font-Size="9pt"
                        ForeColor="Black" Height="84px" Width="171px" BorderWidth="1px" NextPrevFormat="FullMonth">
                        <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                        <TodayDayStyle BackColor="#CCCCCC" />
                        <OtherMonthDayStyle ForeColor="#999999" />
                        <NextPrevStyle VerticalAlign="Bottom" Font-Bold="True" Font-Size="8pt" ForeColor="#333333" />
                        <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
                        <TitleStyle BackColor="White" BorderColor="Black" Font-Bold="True" BorderWidth="4px" Font-Size="12pt" ForeColor="#333399" />
                    </asp:Calendar>
                </td>
                <td colspan="2" style="font-weight: bold; font-size: 20px; height: 8px; text-align: center">
                    Incoming Suppplier/Manufacturer Report Selection
                </td>
                <td colspan="1" style="font-weight: bold; font-size: 20px; width: 170px; height: 8px;
                    text-align: center">
                </td>
            </tr>
            <tr>
                <td style="width: 231px; height: 8px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                <td style="width: 218px; height: 8px">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
                <td style="width: 170px; height: 8px">
                </td>
            </tr>
            <tr>
                <td style="width: 231px; height: 2px">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                <td style="width: 218px; height: 2px">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                <td style="width: 170px; height: 2px">
                </td>
            </tr>
            <tr>
                <td style="width: 231px; height: 12px">
                    <asp:RadioButton ID="RtnSupplier" runat="server" AutoPostBack="True" Checked="True"
                        Text="Supplier" Width="107px" /></td>
                <td style="width: 218px; height: 12px">
                    <asp:DropDownList ID="ddlSupplier" runat="server" Width="306px">
                    </asp:DropDownList></td>
                <td style="width: 170px; height: 12px">
                </td>
            </tr>
            <tr>
                <td style="width: 231px; height: 23px;">
                    <asp:RadioButton ID="RbtnManufacturer" runat="server" AutoPostBack="True" Text="Manufacturer"
                        Width="116px" /></td>
                <td style="width: 218px; height: 23px;">
                    <asp:DropDownList ID="ddlMfger" runat="server" Width="305px">
                    </asp:DropDownList></td>
                <td style="width: 170px; height: 23px;">
                    </td>
            </tr>
           <tr>
               <td style="width: 231px; height: 23px">
               </td>
               <td style="width: 218px; height: 23px">
                    <asp:Button ID="btnGo" runat="server" Text="GO" ValidationGroup="GO" Width="88px" /></td>
               <td style="width: 170px; height: 23px">
               </td>
           </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lblErr" runat="server" Width="426px"></asp:Label></td>
                <td style="width: 170px">
                </td>
            </tr>
            <tr>
                <td style="width: 231px; height: 13px">
                </td>
                <td style="width: 218px; height: 13px">
                </td>
                <td style="width: 170px; height: 13px">
                </td>
            </tr>
        </table>
    
    </div>
        &nbsp;&nbsp;
    </form>
</body>
</html>
