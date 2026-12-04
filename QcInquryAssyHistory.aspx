<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QcInquryAssyHistory.aspx.vb" Inherits="QcInquryAssyHistory" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Assy History</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;
        <charts:WebChart ID="WebChartTB" runat="server" ChartType="Line" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
            Width="858px">
            <Colors>
                <charts:ColorItem Color="Red" />
                <charts:ColorItem Color="Yellow" />
                <charts:ColorItem Color="Blue" />
                <charts:ColorItem Color="Orange" />
                <charts:ColorItem Color="Green" />
                <charts:ColorItem Color="Purple" />
                <charts:ColorItem Color="Pink" />
                <charts:ColorItem Color="Maroon" />
            </Colors>
            <Axis>
                <X>
                    <ScaleRange Type="Auto" />
                    <Ticks Type="Auto" />
                </X>
                <Y>
                    <ScaleRange Type="Auto" />
                    <Ticks Type="Auto" />
                </Y>
                <Z>
                    <ScaleRange Type="Auto" />
                    <Ticks Type="Auto" />
                </Z>
            </Axis>
            <LegendBox Position="Right">
            </LegendBox>
        </charts:WebChart>
        <br />
        <asp:GridView ID="GVCrosstab" runat="server" Width="533px" BackColor="#DEBA84" BorderColor="#DEBA84" BorderWidth="1px" CellPadding="3" CellSpacing="2" ShowFooter="True">
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
