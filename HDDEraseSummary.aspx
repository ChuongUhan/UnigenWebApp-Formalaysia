<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDEraseSummary.aspx.vb" Inherits="HDDEraseSummary" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
        &nbsp; &nbsp;&nbsp;
        <asp:Button ID="btnHome" runat="server" Text="Home" />
        <table cellpadding="1" cellspacing="1">
            <tr>
                <td style="width: 398px; height: 301px">
        <table cellpadding="1" cellspacing="1" style="width: 288px; height: 388px">
            <tr>
                <td style="width: 100px; background-color: #ccccff; height: 123px;" valign="top">
        <table style="font-weight: bold; font-size: 14px; background-color: #ccccff">
            <tr>
                <td align="center" colspan="3" style="font-weight: bold; font-size: 14px">
                    HDD Erase Summary</td>
            </tr>
            <tr>
                <td style="width: 37px; height: 2px;">
                    SO#</td>
                <td style="width: 100px; height: 2px;">
                    <asp:TextBox ID="txtSO" runat="server"></asp:TextBox></td>
                <td style="width: 95px; height: 2px;">
                    <asp:Button ID="btnSearch" runat="server" Text="SEARCH" Width="92px" /></td>
            </tr>
        </table>
        <asp:GridView ID="GVSo" runat="server" Height="101px" Width="290px" AutoGenerateColumns="False" BorderColor="Silver">
            <Columns>
                <asp:TemplateField HeaderText="SO#">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[SO#]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("[SO#]") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#C0C0FF" />
                </asp:TemplateField>
                <asp:CommandField ButtonType="Button" SelectText="Summary" ShowSelectButton="True">
                    <HeaderStyle BackColor="#C0C0FF" />
                </asp:CommandField>
            </Columns>
        </asp:GridView>
                </td>
            </tr>
        </table>
                </td>
                <td style="width: 740px; height: 301px" valign="top">
                    <asp:GridView ID="GridView1" runat="server" Width="751px" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2">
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
