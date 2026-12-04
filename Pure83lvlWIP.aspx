<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Pure83lvlWIP.aspx.vb" Inherits="Pure83lvlWIP" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <table style="background-image: url(Image/Back07.gif)">
                    <tr>
                        <td colspan="5">
                            <table>
                                <tr>
                                    <td style="width: 106px; height: 7px">
                                        WO#
                                    </td>
                                    <td style="width: 167px; height: 7px">
                                        <asp:TextBox ID="txtWO" runat="server" AutoPostBack="True" Width="163px"></asp:TextBox></td>
                                    <td style="width: 10px; height: 7px">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 106px; height: 7px">
                                        Count:</td>
                                    <td style="width: 167px; height: 7px">
                                        <asp:Label ID="lblCnt" runat="server" Width="124px"></asp:Label></td>
                                    <td style="width: 10px; height: 7px">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5" style="height: 116px">
                            <asp:ListBox ID="lstSN" runat="server" Height="189px" Width="298px"></asp:ListBox></td>
                    </tr>
                    <tr>
                        <td style="width: 36px">
                            <asp:Button ID="btnClear" runat="server" Font-Bold="True" ForeColor="Red" Text="Remove "
                                Width="66px" /></td>
                        <td style="width: 53px">
                            <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                                ValidationGroup="0" Width="76px" /></td>
                        <td style="width: 25px">
                            <asp:Button ID="btnHome" runat="server" Text="Home" Width="65px" /></td>
                        <td style="width: 23px">
                            <asp:Button ID="btnExport" runat="server" BackColor="#FF8000" Text="EXPORT" Width="65px" /></td>
                        <td style="width: 3px">
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    
    </div>
        <asp:GridView ID="GVWIP" runat="server" BackColor="White" BorderColor="#3366CC" BorderStyle="None"
            BorderWidth="1px" CellPadding="4" Width="1136px">
            <RowStyle BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
    </form>
</body>
</html>
