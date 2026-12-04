<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QCGivenAssySummary.aspx.vb" Inherits="QCGivenAssySummary" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QCGivenAssySummary</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <br />
                <table border="0" style="width: 750px; height: 284px">
                    <tr>
                        <td colspan="2" rowspan="3" style="width: 149px">
                            <img src="Image/logo.gif" /></td>
                        <td colspan="8" style="font-weight: bold; font-size: 20px; vertical-align: middle;
                            color: #ccccff; font-family: Arial; height: 50px; text-align: center" valign="middle">
                            <asp:Label ID="lblCheckPoint" runat="server" BorderColor="White" ForeColor="#0000C0"
                                Height="27px" Width="576px"></asp:Label></td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                        <td style="width: 47px; color: #0000c0; height: 16px">
                        </td>
                        <td style="width: 47px; color: #0000c0; height: 16px">
                        </td>
                        <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                            From
                        </td>
                        <td style="width: auto; color: #0000c0; height: 16px" valign="middle">
                            <asp:Label ID="lblStart" runat="server" ForeColor="#0000C0" Text="Label" Width="152px"></asp:Label></td>
                        <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                            To
                        </td>
                        <td style="width: auto; color: #ccccff; height: 16px" valign="middle">
                            <asp:Label ID="lblEnd" runat="server" ForeColor="#0000C0" Height="12px" Text="Label"
                                Width="163px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="10" rowspan="1" style="height: 6px">
                            <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="2px" Width="730px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="10" rowspan="3" style="height: 300px">
                            <asp:ImageButton ID="ImageButton1" runat="server" Height="300px" Width="800px" /></td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                        <td align="center" colspan="10" style="color: #0000c0">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="10" style="height: 80px" valign="top">
                            &nbsp;<asp:GridView ID="gvQualiySummary" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                                BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                                CellPadding="3" Font-Size="Small" GridLines="Horizontal" Width="804px">
                                <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                                <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Assembly NO" SortExpression="AssemblyNO">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("AssemblyNO") %>'
                                                Width="151px"></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Customer" SortExpression="CustomerName">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Yield" SortExpression="Yield">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Yield") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("Yield") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Defec Cnt" SortExpression="DefectCntTotal">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("DefectCntTotal") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("DefectCntTotal") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Pass Cnt" SortExpression="TotalPass">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("TotalPass") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("TotalPass") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Fail Cnt" SortExpression="TotalFail">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("TotalFail") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("TotalFail") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ProcessID" Visible="False">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CustomerCode" Visible="False">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                                <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                                <AlternatingRowStyle BackColor="#F7F7F7" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
