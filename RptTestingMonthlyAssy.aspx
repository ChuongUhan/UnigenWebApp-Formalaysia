<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestingMonthlyAssy.aspx.vb" Inherits="RptTestingMonthlyAssy" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <center>
                       <charts:WebChart ID="WebChart1" runat="server" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe" Width="960px" ChartType="Line" Height="480px">
                           <Colors>
                               <charts:ColorItem Color="Red" />
                               <charts:ColorItem Color="Yellow" />
                               <charts:ColorItem Color="Blue" />
                               <charts:ColorItem Color="Purple" />
                               <charts:ColorItem Color="Orange" />
                               <charts:ColorItem Color="Green" />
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
                           <LegendBox Position="Right" BorderColor="Transparent">
                           </LegendBox>
                        </charts:WebChart>
                            <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999"
                                BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Names="Verdana" Font-Size="Smaller"
                                GridLines="Vertical" ShowFooter="True" Width="872px">
                                <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                <FooterStyle BackColor="#C0C0FF" ForeColor="Black" />
                                <PagerStyle BackColor="#999999" BorderColor="WhiteSmoke" ForeColor="Black" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#000084" Font-Bold="True" Font-Size="Smaller" ForeColor="White" />
                                <AlternatingRowStyle BackColor="Gainsboro" />
                                <Columns>
                                    <asp:CommandField HeaderText="Select to see detail" ShowSelectButton="True" />
                                </Columns>
                            </asp:GridView>
        </center>
    
    </div>
    </form>
</body>
</html>
