<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDEraseStatusbyWO.aspx.vb" Inherits="HDDEraseStatusbyWO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
                <table style="border-top-width: 1px; border-left-width: 1px; border-bottom-width: 1px;
                    width: auto; border-right-width: 1px">
                    <tr>
                        <td colspan="3" style="height: auto">
                            <span style="color: #000000">Search HDD Status by WO#</span></td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 26px">
                            WO#</td>
                        <td style="width: 217px; height: 26px">
                            <asp:TextBox ID="txtWO" runat="server" Width="217px"></asp:TextBox></td>
                        <td style="width: 353px; height: 26px">
                            <asp:Button ID="btnSHow" runat="server" Text="Search" Width="99px" /></td>
                    </tr>
                </table>
                &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp;
                <br />
                <table border="0" style="width: 1077px">
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:GridView ID="DGVNotinMORFILE" runat="server" BackColor="White" BorderColor="#3366CC"
                                BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="1074px">
                                <RowStyle BackColor="White" ForeColor="#003399" />
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
