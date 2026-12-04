<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AssemblyYieldInAWeek.aspx.vb" Inherits="AssemblyYieldInAWeek" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Week Assembly Yield</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <br />
            <br />
            <br />
            <table style="width: 1000px">
                <tr>
                    <td colspan="3" rowspan="3" valign="bottom">
                        <img src="Image/logo.gif" /></td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 116px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 309px">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="11" style="font-size: 24px; height: 24px">
                        <asp:Label ID="Label1" runat="server" Width="561px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 116px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 100px; height: 23px">
                    </td>
                    <td style="width: 309px; height: 23px">
                    </td>
                </tr>
                <tr>
                    <td colspan="14" rowspan="2" style="height: 130px" valign="top">
                        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#CCCCCC"
                            BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small" HorizontalAlign="Center"
                            Width="999px">
                            <RowStyle ForeColor="#000066" HorizontalAlign="Center" Wrap="False" />
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                </tr>
            </table>
        </div>
    
    </div>
    </form>
</body>
</html>
