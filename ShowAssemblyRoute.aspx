<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ShowAssemblyRoute.aspx.vb" Inherits="ShowAssemblyRoute" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Show Assembly Route</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <br />
            <asp:GridView ID="GVRoute" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1"
                Font-Size="Small" Width="853px" GridLines="None">
                <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                <Columns>
                    <asp:TemplateField HeaderText="Route">
                        <EditItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("AssyRoute") %>' Width="20px"></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssyRoute") %>' Width="20px"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Process Name">
                        <EditItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("ProcessName") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("ProcessName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Process Instruction">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" AutoPostBack="True" Text='<%# Bind("DocumentName") %>'
                                Width="376px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("DocumentName") %>' Width="382px"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                <PagerStyle ForeColor="Black" HorizontalAlign="Right" BackColor="#C6C3C6" />
                <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
            </asp:GridView>
            <table>
                <tr>
                    <td style="width: 664px; height: 21px">
                        Instruction:</td>
                </tr>
                <tr>
                    <td style="width: 664px; height: 21px">
                        <asp:TextBox ID="txtInstruction" runat="server" BorderColor="LightGray" BorderStyle="Solid"
                            Height="129px" ReadOnly="True" TextMode="MultiLine" Width="657px" Font-Size="Small"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="width: 664px; height: 17px">
                        <table border="0" style="font-weight: normal; font-size: 12px; color: #3300ff; text-align: left">
                            <tr>
                                <td style="width: 217px; height: 11px">
                                    Proovel by ME:</td>
                                <td style="height: 11px">
                                </td>
                                <td style="width: 92px; height: 11px">
                                </td>
                                <td colspan="2" style="height: 11px">
                                    <asp:TextBox ID="txtME" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                                <td style="width: 104px; height: 11px">
                                </td>
                                <td align="right" style="height: 11px">
                                    Date:</td>
                                <td colspan="2" style="width: 275px; height: 11px">
                                    <asp:TextBox ID="txtDate1" runat="server" Font-Underline="True" Width="203px"></asp:TextBox></td>
                            </tr>
                        </table>
        <asp:Button ID="btnClose" runat="server" Text="Close" Width="66px" /></td>
                </tr>
            </table>
        </div>
    
    </div>
    </form>
</body>
</html>
