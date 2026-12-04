<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FirstArtical.aspx.vb" Inherits="FirstArtical" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-size: 12px">
              <br />
        <br />
        <br />
    </div>
        <asp:GridView ID="gvKittinig" runat="server" AutoGenerateColumns="False" CssClass="myStyleSheet" Width="251px" CaptionAlign="Top" BorderColor="#CCCCCC" BorderStyle="None" ForeColor="Black" ShowFooter="True" BackColor="White" BorderWidth="1px" CellPadding="4" GridLines="Horizontal">
            <Columns>
                <asp:TemplateField HeaderText="FirstArticleChecklistItemID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("FirstArticleChecklistItemID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("FirstArticleChecklistItemID") %>' Width="143px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Kitting">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Kitting") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="Label3" runat="server" Text="Comments" Width="114px"></asp:Label>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Font-Size="Small" Text='<%# Bind("Kitting") %>'
                            Width="125px"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle BackColor="BlanchedAlmond" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Inspection Status">
                    <FooterTemplate>
                      <asp:TextBox ID="TextBox1" runat="server" Width="185px" TextMode="MultiLine"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate >
                           <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Font-Size="Small" Height="1px" Width="189px" RepeatLayout="Table" >
                            <asp:ListItem Value="1">Accept</asp:ListItem>
                            <asp:ListItem Value="2">Reject</asp:ListItem>
                            <asp:ListItem Value="3" Selected="True">N/A</asp:ListItem>
                        </asp:RadioButtonList>
                    </ItemTemplate>
                    <ItemStyle Width="400px" />
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
            <RowStyle Font-Size="Small" VerticalAlign="Middle" Wrap="False" />
            <PagerStyle ForeColor="Black" HorizontalAlign="Right" BackColor="White" />
            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="LightSteelBlue" Font-Bold="True" ForeColor="White" />
            <EditRowStyle Font-Size="Small" />
        </asp:GridView>
         <br />
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="184px" /><br />
          </form>
</body>

</html>
