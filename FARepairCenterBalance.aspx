<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FARepairCenterBalance.aspx.vb" Inherits="FARepairCenterBalance" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Repair Center Balance</title>
</head>
<body style="font-size: 13pt; color: black; background-image: url(Image/Back07.gif);" >
    <form id="form1" runat="server">
    <div>
        <br />
        <a href="DataHome.aspx">Home</a>&nbsp;<br />
        <table style="width: 1114px; height: 77px">
            <tr>
                <td align="center" style="width: 800px; height: 26px;" valign="top">
        <h2> Repair Center Balance List </h2></td>
            </tr>
            <tr>
                <td style="width: 800px; height: 222px;" valign="top">
        <table>
            <tr>
                <td id="TD1" runat="server" style="width: 215px; height: 114px" valign="top">
                    <asp:GridView ID="GVBalance" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                        BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                        CellPadding="3" GridLines="Horizontal" Height="1px" Width="200px">
                        <Columns>
                            <asp:TemplateField HeaderText="WO" SortExpression="WO">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                                                       <asp:LinkButton ID="LinkButton1" runat="server" Text='<%# Bind("WO") %>' OnClick="LinkButtonClick"></ >LinkButton</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RecvQTY" HeaderText="RecvQTY" Visible="False" />
                            <asp:BoundField DataField="ReturnQTY" HeaderText="ReturnQTY" />
                            <asp:BoundField DataField="Balance" HeaderText="Balance" SortExpression="Balance" />
                                                     
                            
                           
                        </Columns>
                        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <AlternatingRowStyle BackColor="#F7F7F7" />
                        <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                    </asp:GridView>
                </td>
                <td style="width: 569px; height: 114px" valign="top">
                    <asp:GridView ID="GVBalanceDetail" runat="server" Height="1px" Width="838px" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical">
                        <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                        <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="Gainsboro" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
