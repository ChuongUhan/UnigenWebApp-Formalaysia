<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WeeklyReceivingRpt.aspx.vb" Inherits="WeeklyReceivingRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Weeklty Receiving Rept</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
        <table>
            <tr>
                <td style="width: 17px; height: 23px">
                </td>
                <td style="font-weight: bold; font-size: 20px; height: 23px; text-align: center;" colspan="6">
                    Incomming Weekly Summary Report</td>
                <td style="height: 23px;">
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px; height: 23px">
                </td>
                <td style="width: 338px; height: 23px;" colspan="3">
                    Number of Inspected Item (#Consign+#Turnkey)</td>
                <td style="height: 23px;" colspan="2">
                        <asp:Label ID="lblPass" runat="server" Width="139px"></asp:Label></td>
                <td style="height: 23px;">
                </td>
                <td style="height: 23px;">
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px">
                </td>
                <td style="width: 338px" colspan="3">
                    Number of&nbsp; rejection</td>
                <td colspan="2">
                        <asp:Label ID="lblFail" runat="server" Width="144px"></asp:Label></td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px">
                </td>
                <td style="width: 338px" colspan="3">
                    Yield</td>
                <td colspan="2">
                        <asp:Label ID="lblYield" runat="server" Width="153px"></asp:Label></td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px">
                </td>
                <td colspan="6">
                    <asp:Image ID="Image1" runat="server" Height="300px" Width="700px" /></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 17px; height: 23px">
                </td>
                <td colspan="6" style="font-weight: bold; font-size: 20px; height: 23px; text-align: center">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
            <tr>
                <td style="width: 17px; height: 23px">
                </td>
                <td style="font-weight: bold; font-size: 20px; height: 23px; text-align: center;" colspan="6">
                    Weekly Inspection Datails</td>
                <td style="height: 23px;">
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px; height: 23px">
                </td>
                <td style="height: 23px;" colspan="6">
        <asp:GridView ID="GVSummary" runat="server" Width="701px" AutoGenerateColumns="False" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <RowStyle ForeColor="Black" BackColor="#DEDFDE" />
            <Columns>
                <asp:BoundField DataField="YWEEK" HeaderText="Week" />
                <asp:BoundField DataField="SDate" HeaderText="From" />
                <asp:BoundField DataField="EDate" HeaderText="To" />
                <asp:BoundField DataField="PCount" HeaderText="Total Pass Items">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="FCount" HeaderText="Total Failed Items">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
            </Columns>
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
        </asp:GridView>
                </td>
                <td style="height: 23px;">
                </td>
            </tr>
            <tr>
                <td style="width: 17px; height: 23px">
                </td>
                <td colspan="6" style="font-weight: bold; font-size: 20px; height: 23px; text-align: center">
                    Rejection Summary</td>
                <td style="height: 23px">
                </td>
            </tr>
            <tr>
                <td colspan="1" style="width: 17px">
                </td>
                <td colspan="6">
        <asp:GridView ID="RVReject" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1"
            GridLines="None" Width="702px">
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
            <Columns>
                <asp:TemplateField HeaderText=" ReceivingID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[ ReceivingID]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("[ ReceivingID]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="PO" HeaderText="PO" />
                <asp:BoundField DataField="POQty" HeaderText="QTY" />
                <asp:BoundField DataField="UnigenPN" HeaderText="Unigen PN" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="RejectReason" HeaderText="Reject Reason" />
                <asp:TemplateField HeaderText="NCR ">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("NCR") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("NCR") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Supplier" HeaderText="Supplier" />
                <asp:BoundField DataField="Manufacturer" HeaderText="Manufacturer" />
            </Columns>
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
        </asp:GridView>
                </td>
                <td>
                </td>
            </tr>
        </table>
        <br />
        <br />
    </form>
</body>
</html>
