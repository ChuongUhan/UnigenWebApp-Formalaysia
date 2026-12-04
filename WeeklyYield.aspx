<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WeeklyYield.aspx.vb" Inherits="WeeklyYield" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Weekly Yield</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            &nbsp; &nbsp; &nbsp; &nbsp;
            <table border="0" style="width: 762px">
                <tr>
                    <td colspan="2" rowspan="4">
                        <img src="Image/logo.gif" style="width: 196px; height: 80px" /></td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td>
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td style="width: 100px">
                    </td>
                    <td>
                    </td>
                    <td style="width: 42px">
                    </td>
                    <td style="width: 207px">
                    </td>
                    <td style="width: 30px">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="9" rowspan="2" style="font-weight: bold; font-size: 24px">
                        <asp:Label ID="lblYield" runat="server" Width="503px"></asp:Label></td>
                </tr>
                <tr>
                </tr>
                <tr>
                    <td style="width: 100px; height: 21px">
                    </td>
                    <td colspan="2" style="height: 21px">
                        From</td>
                    <td style="width: 100px; height: 21px">
                        <asp:Label ID="lblStart" runat="server" Width="112px"></asp:Label></td>
                    <td colspan="2" style="height: 21px">
                        To</td>
                    <td style="width: 42px; height: 21px">
                        <asp:Label ID="lblEnd" runat="server" Width="108px"></asp:Label></td>
                    <td style="width: 207px; height: 21px">
                    </td>
                    <td style="width: 30px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td colspan="11" style="height: 150px">
                        <asp:Image ID="Image1" runat="server" Height="400px"
                            Width="750px" /></td>
                </tr>
                <tr>
                    <td colspan="11" style="height: 21px">
                        <asp:DataList ID="DataListYield" runat="server" BorderStyle="Dotted" RepeatColumns="8"
                            RepeatDirection="Horizontal">
                            <ItemTemplate>
                                <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Eval("YWeeK") %>' Width="87px"></asp:HyperLink>
                            </ItemTemplate>
                            <ItemStyle ForeColor="#C000C0" />
                        </asp:DataList>
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1"
                            Font-Size="Small" GridLines="None" Width="754px" AllowSorting="True">
                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                            <Columns>
                                <asp:TemplateField HeaderText="AssemblyNo">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("AssemblyNo") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="HyperLink2" runat="server" Text='<%# Bind("AssemblyNo") %>' Width="181px"></asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("CustomerName") %>' Width="143px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pass brd Cnt">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("TPass") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("TPass") %>' Width="47px"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Failed brd Cnt">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("TFail") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("TFail") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Yield">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            &nbsp; &nbsp;&nbsp;
        </div>
        &nbsp; &nbsp;&nbsp;
    
    </div>
    </form>
</body>
</html>
