<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestingWeeklyAssy.aspx.vb" Inherits="RptTestingWeeklyAssy" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Test Repoprt by Assembly</title>
</head>
<body>
    <form id="form1" runat="server">
      <center>
                                <charts:WebChart ID="WebChart1" runat="server" ChartType="Line" Height="480px" LicenseKey="OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe" Width="960px">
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
                               <Z LabelsFont="Verdana, 1.5pt">
                                   <ScaleRange Type="Auto" />
                                   <Ticks Type="Auto" />
                               </Z>
                           </Axis>
                           <LegendBox Position="Right">
                           </LegendBox>
                        </charts:WebChart>
          
        </center>
        <center>
            <asp:GridView ID="GridView2" runat="server" BackColor="White" BorderColor="#999999"
                BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Names="Verdana" Font-Size="Smaller"
                GridLines="Vertical" Width="752px">
                <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
                <AlternatingRowStyle BackColor="Gainsboro" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" />
                </Columns>
            </asp:GridView>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
     
                            <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999"
                                BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Names="Verdana" Font-Size="Smaller"
                                GridLines="Vertical" ShowFooter="True" Width="750px">
                                <FooterStyle BackColor="#C0C0FF" ForeColor="Black" />
                                <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#999999" BorderColor="WhiteSmoke" ForeColor="Black" HorizontalAlign="Center" />
                                <HeaderStyle BackColor="#000084" Font-Bold="True" Font-Size="Smaller" ForeColor="White" />
                                <AlternatingRowStyle BackColor="Gainsboro" />
                                <Columns>
                                    <asp:CommandField HeaderText="Select to see detail" ShowSelectButton="True" />
                                </Columns>
                            </asp:GridView>
        </center>
    </form>
</body>
</html>
