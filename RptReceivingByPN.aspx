<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptReceivingByPN.aspx.vb" Inherits="RptReceivingByPN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Receiving Search By PN</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" />
        <asp:Label ID="Label1" runat="server" Text="Unigen PN:" Width="94px"></asp:Label>
        <input id="Text1" type="text" style="width: 190px" runat="server" />
        <asp:Button ID="Button1" runat="server" Text="Search" Width="82px" />&nbsp;<asp:GridView
            ID="gvReceivinglog" runat="server" AllowSorting="True" AutoGenerateColumns="False"
            BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3"
            CellSpacing="1" GridLines="None" Height="1px" Width="1800px">
            <RowStyle BackColor="#DEDFDE" Font-Size="Small" ForeColor="Black" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="ReceivingID" HeaderText="ReceivingID" Visible="False" />
                <asp:TemplateField>
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ReceivingID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <input id="Hidden1" runat="server" style="width: 48px" type="hidden" value='<%# Bind("ReceivingID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="PO" HeaderText="PO#" SortExpression="PO" />
                <asp:BoundField DataField="POQty" HeaderText="PO Qty" />
                <asp:BoundField DataField="UnigenPN" HeaderText="Unigen PN" />
                <asp:BoundField DataField="Rev" HeaderText="Rev" Visible="False" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="Value" HeaderText="Value" />
                <asp:BoundField DataField="ReceivedQty" HeaderText="Received Qty" SortExpression="ReceivedQty" />
                <asp:BoundField DataField="AQLQty" HeaderText="AQL Qty" />
                <asp:TemplateField HeaderText="Pass/Fail" SortExpression="PassFail">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("PassFail") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("PassFail") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Supplier" HeaderText="Vendor (Supplier)" SortExpression="Supplier" />
                <asp:BoundField DataField="Manufacturer" HeaderText="Manufacturer" SortExpression="Manufacturer" />
                <asp:BoundField DataField="MfgerPN" HeaderText="Manufacturer PN" />
                <asp:BoundField DataField="Package" HeaderText="Package" />
                <asp:BoundField DataField="DateCode" HeaderText="DateCode" SortExpression="DateCode" />
                <asp:BoundField DataField="RoHS" HeaderText="RoHS" />
                <asp:TemplateField HeaderText="NCR">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("NCR") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("NCR") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="NCRComments" HeaderText="NCR Comments" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="Received Date" />
            </Columns>
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" Font-Size="X-Small" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" Font-Size="Small" ForeColor="#E7E7FF" />
        </asp:GridView>
    </div>
    </form>
</body>
</html>
