<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NCRDownload.aspx.vb" Inherits="NCRDownload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>NCR Download</title>
</head>
<body background="Image/ob02.jpg">
    <form id="form1" runat="server">
      <asp:GridView ID="GVSo" runat="server" AutoGenerateColumns="False" Width="613px" GridLines="Horizontal" ShowHeader="False">
            <Columns>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:Button ID="Button1" runat="server" CausesValidation="false" CommandArgument="<%# CType(Container,GridViewRow).RowIndex %>"
                            CommandName="Download" Text="Download" Font-Bold="True" ForeColor="Blue" Width="73px" />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" Width="40px" />
                </asp:TemplateField>
                <asp:BoundField DataField="FileName" HeaderText="FileName" />
            </Columns>
            <HeaderStyle HorizontalAlign="Left" />
        </asp:GridView>
                 </form>
</body>
</html>
