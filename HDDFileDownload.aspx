<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDFileDownload.aspx.vb" Inherits="HDDFileDownload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div >
        <asp:Button ID="btnHome" runat="server" Text="Home" />
        <table style="width: 613px; background-color: #99CCFF;">
            <tr>
                <td align="center" colspan="3" style="height: 21px; font-weight: bold;">
                    HDD SO# Data File</td>
            </tr>
            <tr>
                <td style="width: 10px">
                    SO#</td>
                <td colspan="2" style="width: 575px">
        <asp:TextBox ID="txtSO" runat="server" Width="363px"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="91px" /></td>
            </tr>
        </table>
        <asp:GridView ID="GVSo" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="#CC9966" BorderStyle="None" BorderWidth="1px" CellPadding="1" Width="613px">
            <RowStyle BackColor="White" ForeColor="#330099" />
            <Columns>
                <asp:TemplateField HeaderText="SO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[SO#]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("[SO#]") %>' Width="151px"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="FileName" HeaderText="FileName" />
                <asp:BoundField DataField="StoreDirectory" HeaderText="Path" Visible="False" />
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="Button1" runat="server" CausesValidation="false" CommandArgument="<%# CType(Container,GridViewRow).RowIndex %>"
                            CommandName="Download" Text="Download" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
            <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
            <HeaderStyle BackColor="#99CCFF" Font-Bold="True" ForeColor="Navy" />
        </asp:GridView>
        &nbsp; &nbsp;
    
    </div>
    </form>
</body>
</html>
