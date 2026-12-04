<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptReceivinglog.aspx.vb" Inherits="RptReceivinglog" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div style="font-size: 15px">
                <table>
                    <tr>
                        <td style="width: 469px">
                            <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                        <td style="width: 465px">
                            &nbsp;</td>
                    </tr>
                </table>
            </div>
            <asp:GridView ID="gvReceivinglog" runat="server" BackColor="White" BorderColor="#CC9966"
                BorderStyle="None" BorderWidth="1px" CellPadding="4" Height="13px" Width="711px" AutoGenerateColumns="False" AllowSorting="True">
                <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
                <RowStyle BackColor="White" Font-Size="Small" ForeColor="#330099" />
                <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" Font-Size="X-Small" />
                <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
                <HeaderStyle BackColor="DarkRed" Font-Bold="True" Font-Size="Small" ForeColor="#FFFFCC" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" />
                    <asp:BoundField DataField="ReceivingID" HeaderText="ReceivingID" Visible="False" />
                    <asp:TemplateField>
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ReceivingID") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                           <input id="Hidden1" runat="server" style="width: 48px" value='<%# Bind("ReceivingID") %>'  type="hidden" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="PO" HeaderText="PO#" />
                    <asp:BoundField DataField="POQty" HeaderText="PO Qty" />
                    <asp:BoundField DataField="UnigenPN" HeaderText="Unigen PN" />
                    <asp:BoundField DataField="Rev" HeaderText="Rev" Visible="False" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:BoundField DataField="Value" HeaderText="Value" />
                    <asp:BoundField DataField="ReceivedQty" HeaderText="Received Qty" />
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
                    <asp:BoundField DataField="DateCode" HeaderText="DateCode" />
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
                    <asp:BoundField DataField="InspectedDate" HeaderText="Inspected Date" />
                    <asp:BoundField DataField="Purchasetype" HeaderText="Purchase Type" />
                </Columns>
            </asp:GridView>
            &nbsp;
        </div>
    
    </div>
    </form>
</body>
</html>
