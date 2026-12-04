<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestingAssy.aspx.vb" Inherits="RptTestingAssy" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <center style="font-weight: normal; font-size: 14px; text-indent: 14px; letter-spacing: normal" >
                &nbsp;&nbsp;<table>
                    <tr>
                        <td rowspan="2" style="width: 123px">
                            <img src="Image/logo.gif" style="width: 125px; height: 54px" /></td>
                        <td style="width: 124px">
                        </td>
                        <td rowspan="2" style="width: 332px" align="left">
                                        <asp:Label ID="lblRpt" runat="server" Text="Label" Width="539px" Font-Bold="True" Font-Size="Large" ForeColor="RoyalBlue" Height="26px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 124px; height: 16px">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 123px; font-weight: bold; font-size: 13pt; color: #3366ff; letter-spacing: normal;">
                            Assembly #</td>
                        <td align="left" colspan="2" style="height: 21px">
                                        <asp:Label ID="lblAssy" runat="server" Width="578px" Height="19px" Font-Bold="True" Font-Size="Large" ForeColor="RoyalBlue"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left"  style="width: 123px; font-weight: bold; font-size: 13pt; color: #3366ff; letter-spacing: normal; height: 21px;">
                            Process</td>
                        <td colspan="2" align="left" style="height: 21px" >
                            <asp:Label ID="lblControlPoint" runat="server" Width="575px" Font-Bold="True" Font-Size="Large" ForeColor="RoyalBlue"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left"  style="width: 123px; font-weight: bold; font-size: 13pt; color: #3366ff; letter-spacing: normal;">
                            Time Range</td>
                        <td align="left" colspan="2">
                            <asp:Label ID="lblTimeRange" runat="server" Text="Label" Width="577px" Font-Bold="True" Font-Size="Large" ForeColor="RoyalBlue"></asp:Label></td>
                    </tr>
                </table>
             </center>
            <center>
                &nbsp;</center>
            <center>
                         
            <charts:WebChart ID="WebChart1" runat="server" ChartType="Line" Height="412px" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
                Width="1007px" BackColor="Transparent">
                <Colors>
                    <charts:ColorItem Color="Blue" />
                    <charts:ColorItem Color="Yellow" />
                    <charts:ColorItem Color="Orange" />
                    <charts:ColorItem Color="Green" />
                    <charts:ColorItem Color="Purple" />
                    <charts:ColorItem Color="Pink" />
                    <charts:ColorItem Color="Red" />
                    <charts:ColorItem Color="Maroon" />
                </Colors>
                <Axis>
                    <X>
                        <ScaleRange Type="Auto" />
                        <Ticks Type="Auto" />
                    </X>
                    <Y>
                        <ScaleRange Type="Auto" ValueLow="50" />
                        <Ticks Type="Auto" />
                    </Y>
                    <Z>
                        <ScaleRange Type="Auto" />
                        <MinorGridLines Style="dash" />
                        <Ticks Type="Auto" />
                    </Z>
                </Axis>
                <LegendBox Position="Right" BackColor="Transparent">
                </LegendBox>
                <Border Color="Transparent" Size="0" />
                <Titles>
                    <Left Color="Transparent" />
                    <Right Color="Transparent" />
                </Titles>
            </charts:WebChart>
            </center>
            <center>
                <table>
                    <tr>
                        <td style="width: 334px; height: 53px">
                        </td>
                        <td style="width: 525px; height: 53px">
                           <asp:GridView ID="GDV" runat="server" Width="760px" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <Columns>
                                    <asp:BoundField DataField="RDate" HeaderText="Date" />
                                    <asp:BoundField DataField="RcvQty" HeaderText="Received Qty" />
                                    <asp:BoundField DataField="TPass" HeaderText="Pass Qty" />
                                    <asp:BoundField DataField="TFail" HeaderText="Fail Qty" />
                                    <asp:BoundField DataField="DailylYield" DataFormatString="{0:##.00%}" HeaderText="Dailyl Yield" />
                                </Columns>
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <EditRowStyle BackColor="#999999" />
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            </asp:GridView>
                        </td>
                        <td style="width: 462px; height: 53px">
                        </td>
                    </tr>
                </table>
            </center>
    </form>
    
</body>
</html>
