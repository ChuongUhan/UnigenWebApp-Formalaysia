<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TravelerSetup.aspx.vb" Inherits="TravelerSetup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Traveller Setup</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue" Text="Home"
            Width="66px" />
        <br />
        <br />
        <table>
            <tr>
                <td style="width: 100px; height: 21px">
                          Class:&nbsp;</td>
                <td style="width: 220px; height: 21px">
                    <asp:DropDownList ID="ddlClass" runat="server" Width="222px">
                    </asp:DropDownList></td>
                <td style="width: 100px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    Assy:</td>
                <td style="width: 220px">
                    <asp:TextBox ID="txtAssy" runat="server" Width="216px"></asp:TextBox>
                </td>
                <td style="width: 100px">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" Width="100px" /></td>
            </tr>
        </table>
              <table border="0" style="width: 899px">
            <tr>
                <td style="height: 23px; width: 2603px;" colspan="1">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="width: 2603px; height: 23px">
        <asp:GridView ID="GvAssy" runat="server" BackColor="White"
            BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black"
            GridLines="Vertical" Height="1px" Width="1209px" AutoGenerateColumns="False" Font-Size="Small">
            <FooterStyle BackColor="#CCCC99" />
            <RowStyle BackColor="#F7F7DE" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" HeaderText="Select to show " ButtonType="Button" />
                <asp:TemplateField HeaderText="AssemblyNO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("AssemblyNO") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Rev">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyRev") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("AssemblyRev") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Description">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("AssyDescription") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssyDescription") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SideCnt" HeaderText="Side Cnt" />
                <asp:BoundField DataField="ClassName" HeaderText="ClassName" />
                <asp:TemplateField HeaderText="TravellerID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("TravellerID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("TravellerID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="White" />
        </asp:GridView>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
