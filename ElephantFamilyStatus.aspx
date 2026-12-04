<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ElephantFamilyStatus.aspx.vb" Inherits="ElephantFamilyStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Elephant Family </title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-weight: bold; font-size: 14pt">
       <img src="Image/elephant.gif" style="width: 171px; height: 156px" />
        <asp:Button ID="btnHome" runat="server" Text="Home" Width="73px" /><br />
        <br />
        Elephant Sub Assy Latest Status<br />
        <br />
        <asp:Label ID="Label1" runat="server" Text="Enter WO to Seach " Width="250px"></asp:Label>
        &nbsp;
        <br />
        <asp:GridView ID="GVWo" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" />
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                      
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="btnSearch" runat="server" Text="Search " Width="115px" /> 
        <asp:GridView ID="GDVWIP" runat="server" BackColor="#CCCCCC" BorderColor="#999999"
            BorderStyle="Solid" BorderWidth="3px" CellPadding="4" Width="1027px" CellSpacing="2" ForeColor="Black">
            <FooterStyle BackColor="#CCCCCC" />
            <RowStyle BackColor="White" />
            <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
        <br />
    </div>
        <br />
        &nbsp;
        </form>
</body>
</html>
