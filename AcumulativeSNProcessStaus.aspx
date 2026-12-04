<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AcumulativeSNProcessStaus.aspx.vb" Inherits="AcumulativeSNProcessStaus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>SN Process Status</title>
</head>
<body>
    <form id="form1" runat="server">
    
        <table style="">
            <tr>
                <td align="center" colspan="3" style="height: 15px">
                    <asp:Label ID="Label1" runat="server" Text="Cumulative SN Count At Each Process Station" Font-Size="Large"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 100px">
                    WO#</td>
                <td style="width: 100px">
                    <asp:TextBox ID="txtWO" runat="server"></asp:TextBox></td>
                <td style="width: 165px">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" Width="118px" /></td>
            </tr>
        </table>
            
    
  
        <table>
            <tr>
                <td style="width: 503px; height: 21px" valign="top" align="center">
                    </td>
            </tr>
            <tr>
                <td style="width: 503px; height: 21px" valign="top">
                    <asp:GridView ID="GDVSNCrossTable" runat="server" BackColor="#DEBA84" BorderColor="#DEBA84"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Height="52px"
                        Width="509px">
                        <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" HorizontalAlign="Center" />
                        <Columns>
                            <asp:CommandField ButtonType="Button" ShowSelectButton="True" SelectText="Current Moving Status" HeaderText="Click to Show" >
                                <ControlStyle BackColor="LightSteelBlue" />
                            </asp:CommandField>
                        </Columns>
                        <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                        <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
