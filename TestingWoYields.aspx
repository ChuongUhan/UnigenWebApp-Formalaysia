<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TestingWoYields.aspx.vb" Inherits="TestingWoYields" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <br />
        <br />
        &nbsp;<charts:WebChart ID="WebTestingYildChart" runat="server" Height="650px" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
            Width="960px" ChartType="Line" BackColor="Transparent">
            <Colors>
                <charts:ColorItem Color="Red" />
                <charts:ColorItem Color="Green" />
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
    
    </div>
    </form>
</body>
</html>
