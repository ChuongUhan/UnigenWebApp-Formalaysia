<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugRpt7.aspx.vb" Inherits="SNDebugRpt7" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="z-index: 101; left: 8px; width: 58px; position: absolute; top: 6px; height: 23px">
            <asp:Button ID="btnHome" runat="server" Text="Home" Width="55px" /></div>
        <center>
            &nbsp;<table id="TABLE1" border="0">
                <tr>
                    <td align="center" style="width: 100px; height: 250px">
                        <table border="0" style="font-size: 15px">
                            <tr>
                                <td style="width: 135px">
                                    <img src="Image/logo.gif" /></td>
                                <td align="center" colspan="4" style="font-weight: normal; font-size: 20pt">
                                    <asp:Label ID="lblRpt" runat="server" Width="433px"></asp:Label>
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Customer</td>
                                <td align="left" colspan="2" style="height: 21px">
                                    <asp:Label ID="lblCustomer" runat="server" Width="328px"></asp:Label></td>
                                <td align="left" colspan="2" style="width: 205px; height: 21px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Assembly #</td>
                                <td align="left" colspan="2" style="height: 21px">
                                    <asp:Label ID="lblAssy" runat="server" Width="329px"></asp:Label></td>
                                <td colspan="2" style="width: 205px; height: 21px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    WO</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:LinkButton ID="lnkWo" runat="server" Width="138px"></asp:LinkButton></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    Control Point</td>
                                <td align="left" colspan="2" style="width: 205px; height: 21px">
                                    <asp:Label ID="lblControlPoint" runat="server" Width="92px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Debug Pass Brd Qty</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:Label ID="lblPassQty" runat="server" Width="105px"></asp:Label></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    Kit Qty</td>
                                <td align="left" colspan="2" style="width: 205px; height: 21px">
                                    <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Debug Failed Brd Qty</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:Label ID="lblFailQty" runat="server" Width="103px"></asp:Label></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    Non Change</td>
                                <td align="left" colspan="2" style="width: 205px; height: 21px">
                                    <asp:Label ID="lblNoChangeQty" runat="server" Width="103px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Time Range</td>
                                <td align="left" colspan="2" style="height: 21px">
                                    <asp:Label ID="lblTimeRange" runat="server" Text="Label" Width="282px"></asp:Label></td>
                                <td align="left" colspan="2" style="width: 205px; height: 21px">
                                </td>
                            </tr>
                        </table>
                        <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="1px" Width="673px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 133px">
                        <asp:Image ID="DefectBarImage" runat="server" Height="120px" Width="685px" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 25px">
                        <asp:Label ID="Label2" runat="server" BackColor="#C0C0FF" Height="1px" Width="679px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 72px">
                        <asp:Image ID="LocBarImage" runat="server" Height="120px" Width="684px" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 130px" valign="top">
                        <asp:GridView ID="gvCrossTable" runat="server" AllowPaging="True" BackColor="White"
                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                            HorizontalAlign="Center" Width="684px">
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <RowStyle ForeColor="#000066" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                            <EditRowStyle Font-Size="Medium" HorizontalAlign="Center" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100px; height: 1px">
                    </td>
                </tr>
            </table>
        </center>
    
    </div>
    </form>
</body>
</html>
