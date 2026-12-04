<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QcInquryWORpt.aspx.vb" Inherits="QcInquryWORpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QC Inqury Wo Rpt</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="z-index: 101; left: 8px; width: 58px; position: absolute; top: 6px; height: 23px">
            <asp:Button ID="btnHome" runat="server" Text="Home" Width="55px" /></div>
        <center>
            &nbsp;<table id="TABLE1" border="0">
                <tr>
                    <td align="center" style="width: 100px; height: 203px" valign="top">
                        <table border="0" style="font-size: 15px">
                            <tr>
                                <td style="width: 135px">
                                    <img src="Image/logo.gif" style="width: 130px; height: 48px" /></td>
                                <td align="center" colspan="4" style="font-weight: normal; font-size: 20pt">
                                    <asp:Label ID="lblRpt" runat="server" Width="433px"></asp:Label>
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Customer</td>
                                <td align="left" colspan="2" style="height: 21px">
                                    <asp:Label ID="lblCustomer" runat="server" Width="328px"></asp:Label></td>
                                <td align="left" colspan="2" style="width: 593px; height: 21px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Assembly #</td>
                                <td align="left" colspan="2" style="height: 21px">
                                    <asp:Label ID="lblAssy" runat="server" Width="329px"></asp:Label></td>
                                <td colspan="2" style="width: 593px; height: 21px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Assy Description</td>
                                <td align="left" colspan="4" style="height: 21px">
                                    <asp:Label ID="lblDescription" runat="server" Width="482px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    WO</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:LinkButton ID="lnkWo" runat="server" Width="138px"></asp:LinkButton></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    Control Point</td>
                                <td align="left" colspan="2" style="width: 593px; height: 21px">
                                    <asp:Label ID="lblControlPoint" runat="server" Width="92px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Total Pass Brd Qty</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:Label ID="lblTotalPass" runat="server" Width="105px"></asp:Label></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    Kit Qty</td>
                                <td align="left" colspan="2" style="width: 593px; height: 21px">
                                    <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 135px; height: 21px">
                                    Total Failed Brd Qty</td>
                                <td align="left" style="width: 97px; height: 21px">
                                    <asp:Label ID="lblTotalFail" runat="server" Width="103px"></asp:Label></td>
                                <td align="left" style="width: 151px; height: 21px">
                                    1st Inspection Yield
                                </td>
                                <td align="left" colspan="2" style="width: 593px; height: 21px">
                                    <asp:Label ID="lblAllYield" runat="server" Width="103px"></asp:Label></td>
                            </tr>
                        </table>
                        <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="1px" Width="682px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 146px">
                        <asp:Image ID="DefectBarImage" runat="server" Height="170px" Width="685px" ImageUrl="~/BarChartByGivenWO.aspx" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 1px">
                        <asp:Label ID="Label2" runat="server" BackColor="#C0C0FF" Height="1px" Width="679px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 167px">
                        <asp:Image ID="LocBarImage" runat="server" Height="170px" Width="685px" /></td>
                </tr>
                <tr>
                    <td align="center" style="width: 100px; height: 130px" valign="top">
                        <asp:GridView ID="gvCrossTable" runat="server" BackColor="White"
                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                            HorizontalAlign="Center" Width="684px" ShowFooter="True">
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
