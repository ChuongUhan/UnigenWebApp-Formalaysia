<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestingWeeklyWO.aspx.vb" Inherits="RptTestingWeeklyWO" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <center>
        <charts:WebChart ID="WebChart1" runat="server" ChartType="Line3D" Height="480px" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
                        Width="960px">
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
                            <Z>
                                <ScaleRange Type="Auto" />
                                <Ticks Type="Auto" />
                            </Z>
                            <X>
                                <ScaleRange Type="Auto" />
                                <Ticks Type="Auto" />
                            </X>
                            <Y>
                                <ScaleRange Type="Auto" />
                                <Ticks Interval="5" Type="Auto" />
                            </Y>
                        </Axis>
                        <LegendBox Position="Right">
                        </LegendBox>
                    </charts:WebChart>
        &nbsp; &nbsp; &nbsp;
        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" Width="730px" Font-Size="Smaller" ShowFooter="True" Font-Names="Verdana">
            <FooterStyle BackColor="#C0C0FF" ForeColor="Black" />
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" BorderColor="WhiteSmoke" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" Font-Size="Smaller" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
        
    
    </center>
    </form>
</body>
</html>
