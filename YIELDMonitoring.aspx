<%@ Page Language="VB" AutoEventWireup="false" CodeFile="YIELDMonitoring.aspx.vb" Inherits="YIELDMonitoring" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Online Test Yield Monitoring</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
     
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="X-Large" Text="ICT" style="position:absolute; left: 344px; top: 32px;" Width="120px"></asp:Label>
        <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Size="X-Large" Style="left: 480px;
            position: absolute; top: 0px" Text="Online Test Yield Monitoring" Width="376px"></asp:Label>
        <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="X-Large" Style="left: 944px;
            position: absolute; top: 32px" Text="FCT" Width="120px"></asp:Label>
  
     <table style="width: 1200px; height: 208px; left: 72px; position: absolute; top: 48px;">
      
        <tr>
           
            <td style="width: 597px; height: 204px;">
              <asp:GridView ID="GridView1" runat="server" BackColor="Black" BorderColor="Black" style="position:absolute; left: 8px; top: 16px;"
            BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" HorizontalAlign="Center"
            OnRowDataBound="GridView1_RowDataBound" Font-Bold="True" Font-Size="Large" Width="576px">
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
        
            </td>
            
            <td style="height: 204px">
             <asp:GridView ID="GridView2" runat="server" BackColor="Black" BorderColor="Black" style="position:absolute; left: 608px; top: 16px;"
            BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" HorizontalAlign="Center"
            OnRowDataBound="GridView2_RowDataBound" Font-Bold="True" Font-Size="Large" Width="568px">
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
            </td>
        </tr>
     
    </table>
      </div>
    </form>
</body>
</html>
