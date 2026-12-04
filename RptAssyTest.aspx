<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptAssyTest.aspx.vb" Inherits="RptAssyTest" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <center>
                <table border="0" style="width: 722px">
                    <tr>
                        <td style="width: 93px; height: 267px">
                            <charts:webchart id="WebChart1" runat="server" charttype="Line" licensekey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
                                width="750px"><Colors>
<charts:ColorItem Color="Purple"></charts:ColorItem>
<charts:ColorItem Color="Yellow"></charts:ColorItem>
<charts:ColorItem Color="Blue"></charts:ColorItem>
<charts:ColorItem Color="Orange"></charts:ColorItem>
<charts:ColorItem Color="Green"></charts:ColorItem>
<charts:ColorItem Color="Purple"></charts:ColorItem>
<charts:ColorItem Color="Pink"></charts:ColorItem>
<charts:ColorItem Color="Maroon"></charts:ColorItem>
</Colors>

<Axis>
<X>
<ScaleRange Type="Auto"></ScaleRange>

<Ticks Type="Auto"></Ticks>
    <MinorGridLines Visible="True" />
</X>

<Y>
<ScaleRange Type="Auto"></ScaleRange>

<Ticks Type="Auto"></Ticks>
</Y>

<Z>
<ScaleRange Type="Auto"></ScaleRange>

<Ticks Type="Auto"></Ticks>
</Z>
</Axis>

<LegendBox Position="Right"></LegendBox>
</charts:webchart>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 93px">
                            <asp:GridView ID="GV" runat="server" Width="747px" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Font-Names="Arial" Font-Size="Small">
                                <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                                <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                                <PagerStyle Font-Size="Smaller" ForeColor="#8C4510" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                            </asp:GridView>
                            &nbsp;</td>
                    </tr>
                </table>
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
