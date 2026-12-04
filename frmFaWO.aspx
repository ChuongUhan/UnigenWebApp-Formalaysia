<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmFaWO.aspx.vb" Inherits="frmFaWO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA WO Query</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="vertical-align: middle; text-align: left">
        &nbsp;&nbsp;
        <br />
        <br />
            <table>
                <tr>
                    <td style="width: 100px; text-align: center;">
                        WO#</td>
                    <td style="width: 153px">
                        <asp:TextBox ID="txtWO" runat="server"></asp:TextBox></td>
                    <td style="width: 88px">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="93px" /></td>
                </tr>
            </table>
       <asp:GridView ID="GVFaSummary" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Width="480px" Height="73px">
                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField HeaderText="WO">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("WO") %>' > HyperLink</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TotalReceived" HeaderText="Total Received" />
                                <asp:BoundField DataField="TotalReturned" HeaderText="Total Returned" />
                                <asp:TemplateField HeaderText="Balance">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Balance") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                          
                                        <asp:HyperLink ID="HyperLink2" runat="server" Text='<%# Bind("Balance") %>'>HyperLink</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" HorizontalAlign="Center" />
            </asp:GridView>
    
    </div>
    </form>
</body>
</html>
