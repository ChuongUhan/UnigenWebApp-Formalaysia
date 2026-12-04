<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TracebilitybySN.aspx.vb" Inherits="TracebilitybySN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Full Tracebility By SN</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">   
        <table style="width:100%;">  
          <tr>
            <td>
                 <asp:Button ID="btnHome" runat="server" Text="Home" />
            </td>
          </tr>
          <tr>
            <td>
                <div style="margin-left:144px;">
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="SN:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtSN" Width="200px" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="btnGo" runat="server" Height="25px" Text="GO" ValidationGroup="go" Width="50px" />
                        </td>
                    </tr>
                </table>
                </div>
            </td>           
          </tr>                 
          <tr>
            <td>
                <asp:GridView ID="GridView1" runat="server" BackColor="#DEBA84" BorderColor="#DEBA84"
                BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Height="136px"
                HorizontalAlign="Center" Style="margin-left: 144px; "
                Width="1224px">
                <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                </asp:GridView>  
            </td>           
          </tr>
          <tr>
            <td >
                 <asp:GridView ID="GridView2" runat="server" BackColor="#DEBA84" BorderColor="#DEBA84"
                BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Height="136px"
                HorizontalAlign="Center" Style="margin-left: 144px; "
                Width="1224px">
                <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
            </td>          
          </tr>
        </table>                                  
    </form>
</body>
</html>
