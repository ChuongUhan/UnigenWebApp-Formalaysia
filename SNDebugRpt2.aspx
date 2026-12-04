<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugRpt2.aspx.vb" Inherits="SNDebugRpt2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical"
            Width="1723px" AutoGenerateColumns="False">
            <RowStyle Font-Size="Smaller" />
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" Font-Size="Smaller" ForeColor="White" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
            <Columns>
                <asp:TemplateField HeaderText="SN">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblSN" runat="server" Text='<%# Bind("SN") %>' Visible="False"></asp:Label>
                        <asp:HyperLink ID="HlnkSN" runat="server"  Text='<%# Bind("SN") %>' Width="118px"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="WO" HeaderText="WO" />
                <asp:BoundField DataField="BatchID" HeaderText="BatchID" />
                <asp:BoundField DataField="ReceivedFrom" HeaderText="Received From" />
                <asp:BoundField DataField="FailureDescription" HeaderText="Failure Description" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="Received Date" />
                <asp:BoundField DataField="ReceivingUser" HeaderText="Receiving User" />
                <asp:BoundField DataField="RecvComments" HeaderText="Receiving Comments" />
                <asp:BoundField DataField="LastStatus" HeaderText="Latest Debug Status" />
                <asp:BoundField DataField="LastUpdateDate" HeaderText="Latest Updated Date" />
                <asp:BoundField />
                <asp:BoundField DataField="ClosedDate" HeaderText="Close Date" />
                <asp:BoundField DataField="ClosingUser" HeaderText="Closing User" />
                <asp:BoundField DataField="ReturnTo" HeaderText="Return To" />
                <asp:BoundField DataField="NCR" HeaderText="NCR#" />
                <asp:BoundField DataField="ReturnDate" HeaderText="Return Date" />
                <asp:BoundField DataField="ReturnUser" HeaderText="Return User" />
                <asp:BoundField DataField="ReturnComments" HeaderText="Return Comments" />
            </Columns>
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
