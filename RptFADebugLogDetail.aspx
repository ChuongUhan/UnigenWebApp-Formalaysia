<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptFADebugLogDetail.aspx.vb" Inherits="RptFADebugLogDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA Debug Lof Detail</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;<table  style="width: 994px">
            <tr>
                <td colspan="8" style="font-weight: normal; font-size: 30px; height: 23px; background-color: #e7e7ff;
                    text-align: center">
                    &nbsp;Debug Log Detail
                </td>
            </tr>
            <tr>
                <td style="width: 75px; height: 27px; background-color: #e7e7ff;">
                    WO</td>
                <td style="width: 109px">
                    <asp:Label ID="lblWo" runat="server" Width="96px"></asp:Label></td>
                <td style="width: 134px; height: 27px; background-color: #e7e7ff;">
                    AssemblyNumber</td>
                <td style="width: 157px">
                    <asp:Label ID="lblAssy" runat="server" Width="161px"></asp:Label></td>
                <td style="width: 100px; background-color: #e7e7ff;">
                    ReceivedFrom</td>
                <td style="width: 125px">
                    <asp:Label ID="lblReceived" runat="server" Width="125px"></asp:Label></td>
                <td style="width: 100px; height: 27px; background-color: #e7e7ff;">
                    ReceivedDate</td>
                <td style="width: 147px">
                    <asp:Label ID="lblReceivedDate" runat="server" Width="121px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px; height: 31px; background-color: #e7e7ff;">
                    BatchID</td>
                <td style="width: 109px; height: 31px;">
                    <asp:Label ID="lblBatchID" runat="server" Width="97px"></asp:Label></td>
                <td style="width: 134px; height: 31px; background-color: #e7e7ff;">
                    Status</td>
                <td style="width: 157px; height: 31px;">
                    <asp:Label ID="lblStatus" runat="server" Width="161px"></asp:Label></td>
                <td style="width: 100px; background-color: #e7e7ff; height: 31px;">
                    Qty</td>
                <td style="width: 125px; height: 31px;">
                    <asp:Label ID="lblQty" runat="server" Width="131px"></asp:Label></td>
                <td style="width: 100px; height: 31px; background-color: #e7e7ff;">
                    ClosedDate</td>
                <td style="width: 147px; height: 31px;">
                    <asp:Label ID="lblClosedDate" runat="server" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px; height: 27px; background-color: #e7e7ff;">
                    Comments</td>
                <td colspan="7" style="height: 23px">
                    <asp:Label ID="lblComments" runat="server" Width="887px" BorderStyle="Dotted"></asp:Label></td>
            </tr>
        </table>
    
    </div>
        <asp:GridView ID="gvFALogDetail" runat="server" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal" Width="998px">
            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
            <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
            <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
            <AlternatingRowStyle BackColor="#F7F7F7" />
        </asp:GridView>
    </form>
</body>
</html>
