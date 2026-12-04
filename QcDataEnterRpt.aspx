<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QcDataEnterRpt.aspx.vb" Inherits="QcDataEnterRpt" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Yield Charts</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="z-index: 101; left: 8px; width: 58px; position: absolute; top: 6px; height: 23px">
            <asp:Button ID="btnHome" runat="server" Text="Home" Width="55px" /></div>
        <center>
            <br />
       <br />
        <br />
        <charts:WebChart ID="WebChartTB" runat="server" ChartType="Line" Height="600px"
            LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
            Width="960px">
            <Colors>
                <charts:ColorItem Color="Red" />
                <charts:ColorItem Color="ForestGreen" />
                <charts:ColorItem Color="Blue" />
                <charts:ColorItem Color="Orange" />
                <charts:ColorItem Color="SaddleBrown" />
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
            <Labels XAxisLabelsColumn="0">
            </Labels>
        </charts:WebChart>
        <br />
        <br />
        <charts:WebChart ID="WebChartT" runat="server" Width="960px" ChartType="Line" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe" Height="600px">
            <Colors>
                <charts:ColorItem Color="Red" />
                <charts:ColorItem Color="ForestGreen" />
                <charts:ColorItem Color="Blue" />
                <charts:ColorItem Color="Orange" />
                <charts:ColorItem Color="SaddleBrown" />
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
        <charts:WebChart ID="WebChartB" runat="server" Width="960px" ChartType="Line" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe" Height="600px">
            <Colors>
                <charts:ColorItem Color="Red" />
                <charts:ColorItem Color="ForestGreen" />
                <charts:ColorItem Color="Blue" />
                <charts:ColorItem Color="Orange" />
                <charts:ColorItem Color="SaddleBrown" />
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
        </center>
    
    </div>
    </form>
</body>
</html>
