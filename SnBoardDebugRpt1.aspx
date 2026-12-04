<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SnBoardDebugRpt1.aspx.vb" Inherits="SnBoardDebugRpt1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head >
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div style="z-index: 101; left: 8px; width: 58px; position: absolute; top: 6px; height: 23px">
            <asp:Button ID="btnHome" runat="server" Text="Home" Width="55px" /></div>
        <center>
            &nbsp; &nbsp;
            <table id="TABLE1" border="0">
                <tr>
                    <td align="center" style="width: 100px; height: 149px">
                        <table border="0" style="font-size: 15px">
                            <tr>
                                <td style="width: 135px">
                                    <img src="Image/logo.gif" /></td>
                                <td align="center" colspan="6" style="font-weight: normal; font-size: 20pt">
                                    <asp:Label ID="lblRpt" runat="server" Width="416px"></asp:Label>
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    WO</td>
                                <td align="left" style="width: 2px; height: 21px">
                                    <asp:LinkButton ID="lnkWo" runat="server" Width="99px"></asp:LinkButton></td>
                                <td align="left" colspan="3" style="width: 1012px; height: 21px">
                                    Control Point</td>
                                <td align="left" colspan="2" style="width: 52px; height: 21px">
                                    <asp:Label ID="lblControlPoint" runat="server" Width="165px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Debug Pass Qty</td>
                                <td align="left" style="width: 2px; height: 21px">
                                    <asp:Label ID="lblTotalPass" runat="server" Width="105px"></asp:Label></td>
                                <td align="left" colspan="3" style="width: 1012px; height: 21px">
                                    Total Qty</td>
                                <td align="left" colspan="2" style="width: 52px; height: 21px">
                                    <asp:Label ID="lblQty" runat="server" Width="99px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Debug Failed Qty</td>
                                <td align="left" style="width: 2px; height: 21px">
                                    <asp:Label ID="lblTotalFail" runat="server" Width="103px"></asp:Label></td>
                                <td align="left" colspan="3" style="width: 1012px; height: 21px">
                                    Debug Yield
                                </td>
                                <td align="left" colspan="2" style="width: 52px; height: 21px">
                                    <asp:Label ID="lblAllYield" runat="server" Width="103px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    No Change Qty</td>
                                <td align="left" style="width: 2px; height: 21px">
                                    <asp:Label ID="lblNoChange" runat="server" Width="101px"></asp:Label></td>
                                <td align="left" colspan="3" style="width: 1012px; height: 21px">
                                    No debug Qty</td>
                                <td align="left" colspan="2" style="width: 52px; height: 21px">
                                    <asp:Label ID="lblNodebug" runat="server" Width="100px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Time Range</td>
                                <td align="left" colspan="6" style="height: 21px">
                                    <asp:Label ID="lblTimeRange" runat="server" Text="Label" Width="515px"></asp:Label></td>
                            </tr>
                        </table>
                        <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="1px" Width="673px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 148px">
                        <asp:Image ID="DefectBarImage" runat="server" Height="200px" Width="680px" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px;">
                        <asp:Label ID="Label2" runat="server" BackColor="#C0C0FF" Height="1px" Width="679px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 72px">
                        <asp:Image ID="LocBarImage" runat="server" Height="200px" Width="680px" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 122px" valign="top">
                        <asp:GridView ID="gvCrossTable" runat="server" AllowPaging="True" BackColor="White"
                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                            HorizontalAlign="Center" Width="684px" PageSize="20">
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <RowStyle ForeColor="#000066" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                            <EditRowStyle Font-Size="Medium" HorizontalAlign="Center" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </center>
    
    </div>
    </form>
</body>
</html>
