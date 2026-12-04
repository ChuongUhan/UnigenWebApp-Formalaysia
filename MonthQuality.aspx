<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MonthQuality.aspx.vb" Inherits="MonthQuality" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Monthly Quality</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;<asp:Button ID="btnHome" runat="server" Text="Home" />
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        <center>
        <table border="0" style="width: 757px; height: 284px">
            <tr>
                <td colspan="2" rowspan="3">
                  <img src="Image/logo.gif" /></td>
                <td colspan="8"  valign="middle" style="height: 50px; font-weight: bold; font-size: 20px; vertical-align: middle; font-family: Arial; text-align: center; color: #ccccff;">
                    &nbsp;<asp:Label ID="lblCheckPoint" runat="server" Width="397px" BorderColor="White" ForeColor="#0000C0" Height="27px"></asp:Label></td>
            </tr>
            <tr>
            </tr>
            <tr>
                <td style="width: 47px; color: #0000c0; height: 16px">
                </td>
                <td style="width: 47px; color: #0000c0; height: 16px">
                </td>
                <td style="width: 47px; height: 16px; color: #0000c0;">
                    From
                </td>
                <td style="height: 16px; width: 47px; color: #ccccff;" colspan="2">
                    <asp:Label ID="lblStart" runat="server" Text="Label" Width="105px" ForeColor="#0000C0"></asp:Label></td>
                <td style="width: 47px; height: 16px; color: #0000c0;">
                    To
                </td>
                <td style="width: 47px; height: 16px; color: #ccccff;" colspan="2">
                    <asp:Label ID="lblEnd" runat="server" Text="Label" Width="101px" Height="12px" ForeColor="#0000C0"></asp:Label></td>
            </tr>
            <tr>
                <td align="center" colspan="10" rowspan="1" style="height: 14px">
                    <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="2px" Width="730px"></asp:Label></td>
            </tr>
           
            <tr>
                <td colspan="10" rowspan="3" style="height: 300px">
                    <asp:Image ID="MonthlyDefectBarImage" runat="server" Height="300px" Width="750px" /></td>
            </tr>
            <tr>
            </tr>
            <tr>
            </tr>
            <tr>
                <td align="center" colspan="10" style="color: #0000c0">
                    Monthly Defects&nbsp; Distribution</td>
            </tr>
            <tr>
                <td colspan="10" style="height: 80px">
                    <asp:GridView ID="gvMonthlySummaryCrosstab" runat="server" BackColor="White"
                        BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Small"
                        Width="750px">
                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                        <RowStyle BackColor="White" ForeColor="#003399" HorizontalAlign="Left" />
                        <EmptyDataRowStyle Font-Size="Medium" />
                        <PagerStyle BackColor="#99CCCC" Font-Size="XX-Small" ForeColor="#003399" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                        <EditRowStyle Font-Size="Small" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
        </center>
    
    </div>
    </form>
</body>
</html>
