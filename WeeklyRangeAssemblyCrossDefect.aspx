<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WeeklyRangeAssemblyCrossDefect.aspx.vb" Inherits="WeeklyRangeAssemblyCrossDefect" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Week Range Assemly Cross Defect</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;<br />
        &nbsp;
        <center>
            <table style="font-size: 15px; width: 757px; text-align: left">
                <tr>
                    <td align="center" colspan="3" rowspan="3">
                        <img id="IMG1" src="Image/logo.gif" /></td>
                    <td style="width: 91px; height: 19px">
                    </td>
                    <td colspan="4" style="height: 19px">
                    </td>
                    <td style="width: 133px; height: 19px">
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
                    <td colspan="2" style="font-size: 15px; height: 21px">
                        Assembly
                    </td>
                    <td colspan="2" style="font-size: 15px; width: 149px; height: 21px">
                        <asp:Label ID="lblAssy" runat="server" Text="Label" Width="283px"></asp:Label></td>
                    <td colspan="2" style="font-size: 15px; width: 888px; height: 21px">
                        Failed Brd Cnt.</td>
                    <td colspan="3" style="font-size: 15px; height: 21px">
                        <asp:Label ID="lblFail" runat="server" Width="85px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="font-size: 15px; height: 21px">
                        Customer</td>
                    <td colspan="2" style="font-size: 15px; width: 149px; height: 21px">
                        <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="284px"></asp:Label></td>
                    <td colspan="2" style="font-size: 15px; width: 888px; height: 21px">
                        Pass Brd&nbsp; Cnt.</td>
                    <td colspan="3" style="font-size: 15px; height: 21px">
                        <asp:Label ID="lblPass" runat="server" Width="86px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="font-size: 15px; height: 21px">
                        Time Range</td>
                    <td colspan="2" style="font-size: 15px; width: 149px; height: 21px">
                        <asp:Label ID="lblRange" runat="server" Width="282px"></asp:Label></td>
                    <td colspan="2" style="font-size: 15px; width: 888px; height: 21px">
                        Yield</td>
                    <td colspan="3" style="font-size: 15px; height: 21px">
                        <asp:Label ID="lblYield" runat="server" Width="84px"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan="12" style="width: 753px">
                        <asp:Image ID="Image1" runat="server" Height="400px" Width="750px" /></td>
                </tr>
                <tr>
                    <td colspan="12" style="width: 753px; height: 176px">
                        <asp:GridView ID="GvAssemblyCrossDefect" runat="server" BackColor="White" BorderColor="#3366CC"
                            BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="749px">
                            <RowStyle BackColor="White" ForeColor="#003399" HorizontalAlign="Center" />
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </center>
    
    </div>
    </form>
</body>
</html>
