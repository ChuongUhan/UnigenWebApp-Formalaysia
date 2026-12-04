<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptMfgerSummary.aspx.vb" Inherits="RptMfgerSummary" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <br />
        <br />
        <table style="font-size: 15px; width: 1040px">
            <tr>
                <td colspan="4" style="font-weight: bold; font-size: 30px; color: #0000cc; height: 1px;
                    background-color: #ffffff; text-align: center">
                    Incoming Manufacturer Report</td>
            </tr>
            <tr>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    Manufacturer Name</td>
                <td colspan="3" style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc;
                    height: 1px; background-color: #ffffff">
                    <asp:Label ID="lblSupplier" runat="server" Width="485px"></asp:Label></td>
            </tr>
            <tr>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    Time Range
                </td>
                <td colspan="3" style="font-weight: normal; font-size: 16px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    &nbsp;<asp:Label ID="lblFrom" runat="server" Width="440px"></asp:Label></td>
            </tr>
            <tr>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    Total received items
                </td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    <asp:Label ID="lblReceived" runat="server" Width="121px"></asp:Label></td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    Manufactuerer'sYield
                </td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    <asp:Label ID="lblSupplierYield" runat="server" Width="120px"></asp:Label></td>
            </tr>
            <tr>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    Total rejected items
                </td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    <asp:Label ID="lblRejected" runat="server" Width="119px"></asp:Label></td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    All Manufacturer's Yield</td>
                <td style="font-weight: normal; font-size: 16px; width: 159px; color: #0000cc; height: 1px;
                    background-color: #ffffff">
                    <asp:Label ID="lblAllSupplierYield" runat="server"></asp:Label></td>
            </tr>
        </table>
        <asp:GridView ID="gvSupplierSummaryInfo" runat="server" AutoGenerateColumns="False"
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px"
            CellPadding="3" Width="1042px">
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <RowStyle ForeColor="#000066" />
            <Columns>
                <asp:BoundField DataField="PO" HeaderText="PO" />
                <asp:BoundField DataField="POQty" HeaderText="Purchasing Qty" />
                <asp:BoundField DataField="UnigenPN" HeaderText="Unigen PN" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="TotalRejectedQty" HeaderText="Total Rejected Qty" />
                <asp:BoundField DataField="RejectReason" HeaderText="Reject Reason" />
                <asp:TemplateField HeaderText="NCR">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[NCR]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("[NCR]") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
