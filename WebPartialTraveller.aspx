<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WebPartialTraveller.aspx.vb" Inherits="WebPartialTraveller" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Partial Traveller View</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
           <table border=1>
            <tr>
                <td style="width: 100px">
        <asp:GridView ID="gvTraveler" runat="server" AutoGenerateColumns="False" Font-Size="X-Small"
            Height="198px" HorizontalAlign="Center" Width="663px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <Columns>
                <asp:TemplateField HeaderText="Step">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Process">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ProcessDescription") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("ProcessDescription") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="1st">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/s.gif" />
                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Instruction">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Instruction") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Instruction") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Int">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comments">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Comments") %>' Width="70px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle Width="100px" />
                </asp:TemplateField>
            </Columns>
            <RowStyle BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
        </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 139px;">
                    <asp:TextBox ID="txtInstruction" runat="server" BorderColor="WhiteSmoke" BorderStyle="Solid"
                        Height="111px" TextMode="MultiLine" Width="657px"></asp:TextBox>
                    <table border="0" style="font-weight: normal; font-size: 12px; width: 646px; color: #3300ff;
                        text-align: left">
                        <tr>
                            <td style="width: 100px; height: 11px">
                                ME:</td>
                            <td colspan="2" style="height: 11px">
                                <asp:TextBox ID="txtME" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                            <td align="right" style="width: 140px; height: 11px">
                                DATE</td>
                            <td colspan="2" style="width: 338px; height: 11px">
                                <asp:TextBox ID="txtDate1" runat="server" Font-Underline="True" Width="197px"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <asp:Button ID="btnClose" runat="server" Text="Close" Width="84px" />
    </form>
</body>
</html>
