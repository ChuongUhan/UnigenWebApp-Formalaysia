<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestDaily.aspx.vb" Inherits="RptTestDaily" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Daily Test Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <center>
    
        <table border="0" style="width: 722px">
            <tr>
                <td style="width: 93px; height: 115px;" valign="top">
                        <table border="0" style="font-size: 15px">
                        <tr>
                            <td style="width: 90px">
                                <img src="Image/logo.gif" style="width: 91px; height: 43px" /></td>
                            <td align="center" colspan="5" style="font-weight: normal; font-size: 16pt">
                                <asp:Label ID="lblRpt" runat="server" Text="Label" Width="419px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 90px">
                                Customer</td>
                            <td align="left" colspan="2" style="width: 170px">
                                <asp:Label ID="lblCustomer" runat="server" Width="203px"></asp:Label></td>
                            <td align="left" colspan="1" style="width: 109px">
                                WO</td>
                            <td align="left" colspan="2" style="width: 195px">
                                <asp:LinkButton ID="lnkWo" runat="server" Width="117px"></asp:LinkButton></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 90px; height: 21px">
                                Assembly #</td>
                            <td align="left" colspan="2" style="height: 21px; width: 170px;">
                                <asp:Label ID="lblAssy" runat="server" Width="203px"></asp:Label></td>
                            <td align="left" colspan="1" style="height: 21px; width: 109px;">
                                Kit Qty</td>
                            <td colspan="2" style="width: 195px; height: 21px; text-align: left;">
                                <asp:Label ID="lblQty" runat="server" Width="57px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 90px; height: 21px">
                                Time Range</td>
                            <td align="left" colspan="2" style="height: 21px; width: 170px;">
                                <asp:Label ID="lblTimeRange" runat="server" Text="Label" Width="201px"></asp:Label></td>
                            <td align="left" colspan="1" style="height: 21px; width: 109px;">
                                Process</td>
                            <td align="left" colspan="2" style="width: 195px; height: 21px">
                                <asp:Label ID="lblControlPoint" runat="server" Width="92px"></asp:Label></td>
                        </tr>
                    </table>
        </td>
            </tr>
            <tr>
                <td style="width: 93px; height: 267px;">
                    <asp:Image ID="Image1" runat="server" Height="330px" Width="713px" /></td>
            </tr>
            <tr>
                <td style="width: 93px">
                    <asp:GridView ID="GDV" runat="server" BackColor="White" BorderColor="#3366CC" BorderStyle="None"
                        BorderWidth="1px" CellPadding="4" Width="716px" AutoGenerateColumns="False">
                        <RowStyle BackColor="White" ForeColor="#003399" Font-Size="Small" />
                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" Font-Size="X-Small" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" Font-Size="Small" />
                        <Columns>
                            <asp:BoundField DataField="Date1" HeaderText="Date" />
                            <asp:BoundField DataField="TalRevcQty" HeaderText="Received Qty" />
                            <asp:BoundField DataField="TPassQty" HeaderText="Pass Qty" />
                            <asp:BoundField DataField="TfailQty" HeaderText="Fail Qty" />
                            <asp:BoundField DataField="Yield" HeaderText="Daily Test Yield" />
                            <asp:BoundField DataField="AccPassQty" HeaderText="AccPassQty" />
                            <asp:BoundField DataField="AccYield" HeaderText="AccWoYield" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
       </center>
    
    </div>
    </form>
</body>
</html>
