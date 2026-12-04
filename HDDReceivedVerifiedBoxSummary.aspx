<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDReceivedVerifiedBoxSummary.aspx.vb" Inherits="HDDReceivedVerifiedBoxSummary" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Hdd Received Verified Box Summary</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;</div>
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <table>
            <tr>
                <td colspan="3">
                    Verified HDD Box&nbsp; Summary</td>
            </tr>
            <tr>
                <td style="width: 100px">
                    MOR#</td>
                <td style="width: 217px">
                    <asp:TextBox ID="txtSO" runat="server" Width="217px"></asp:TextBox></td>
                <td style="width: 98px">
                    <asp:Button ID="btnSHow" runat="server" Text="Summary" Width="99px" /></td>
            </tr>
        </table>
        &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <table>
            <tr>
                <td style="width: 1010px; height: 155px" valign="top">
                    <asp:GridView ID="GVSo" runat="server" AutoGenerateColumns="False" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                        Height="123px" Width="624px" ShowFooter="True">
                        <RowStyle ForeColor="#000066" />
                        <Columns>
                            <asp:BoundField DataField="UPalletID" HeaderText="PalletID" />
                            <asp:BoundField DataField="SO#" HeaderText="MOR#" />
                            <asp:BoundField DataField="Qty" HeaderText="Qty" />
                            <asp:BoundField DataField="MODEL" HeaderText="MODEL" />
                            <asp:BoundField DataField="WO" HeaderText="WO" />
                            <asp:CommandField ButtonType="Button" SelectText="BOX SUMMARY" ShowSelectButton="True" HeaderText="Show Box Summary" />
                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                </td>
                <td rowspan="2" style="width: 910px" valign="top">
                    &nbsp;<asp:GridView ID="GridView1" runat="server" BackColor="#DEBA84" BorderColor="#DEBA84"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Font-Size="Smaller"
                        Width="627px">
                        <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                        <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                        <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 1010px; height: 472px" valign="top">
                   <table>
                        <tr>
                            <td style="width: 618px; font-weight: bold; font-size: 15px; height: 19px;" align="center">
                                </td>
                        </tr>
                        <tr>
                            <td style="width: 618px; height: 221px">
                                <asp:GridView ID="GVSo2" runat="server" AutoGenerateColumns="False" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                        Height="123px" Width="624px" ShowFooter="True">
                    <RowStyle ForeColor="#000066" />
                    <Columns>
                        <asp:BoundField DataField="UPalletID" HeaderText="PalletID" />
                        <asp:BoundField DataField="SO" HeaderText="MOR#" />
                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                        <asp:BoundField DataField="HDDModel" HeaderText="MODEL" />
                        <asp:BoundField DataField="WO" HeaderText="WO" />
                        <asp:CommandField ButtonType="Button" SelectText="BOX SUMMARY" ShowSelectButton="True" HeaderText="Show Box Summary" />
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
