<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDSNDiscrpency.aspx.vb" Inherits="HDDSNDiscrpency" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>HDD Sn Discrpency bwtween MOR File and Received confirmation</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <table style="border: 1px; width: auto">
            <tr>
                <td colspan="3" style="height: auto">
                    <span style="color: #003366">HDD SN Discrepancy between MOR File and Received Confirmation</span>
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 26px">
                    MOR#</td>
                <td style="width: 217px; height: 26px">
                    <asp:TextBox ID="txtSO" runat="server" Width="217px"></asp:TextBox></td>
                <td style="width: 353px; height: 26px">
                    <asp:Button ID="btnSHow" runat="server" Text="Search" Width="99px" /></td>
            </tr>
        </table>
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp;
        <br />
        <table border="0" style="width: 1077px">
            <tr>
                <td>
                    Received, Not in MOR File</td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="DGVNotinMORFILE" runat="server" BackColor="White" BorderColor="#3366CC"
                        BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="1074px">
                        <RowStyle ForeColor="#003399" BackColor="White" />
                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    In MOR File, Not Received</td>
            </tr>
            <tr>
                <td style="width: 100px">
                    <asp:GridView ID="GVDNotReceived" runat="server" BackColor="White" BorderColor="#CC9966"
                        BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="1073px">
                        <RowStyle ForeColor="#330099" BackColor="White" />
                        <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
                        <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
                        <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="#FFFFCC" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
           
    </form>
</body>
</html>
