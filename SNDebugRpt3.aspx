<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugRpt3.aspx.vb" Inherits="SNDebugRpt3" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        &nbsp;<asp:Button ID="btnHome" runat="server" Text="Home" />
        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Width="1365px">
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" Font-Size="Smaller" />
            <Columns>
                <asp:TemplateField HeaderText="SN">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("SN") %>' Visible="False"></asp:Label>
                        <asp:HyperLink ID="HlnkSN" runat="server" Text='<%# Bind("SN") %>' Width="128px">HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="WO" HeaderText="WO" />
                <asp:BoundField DataField="BatchID" HeaderText="BatchID" />
                <asp:BoundField DataField="ReceivedFrom" HeaderText="ReceivedFrom" />
                <asp:BoundField DataField="FailureDescription" HeaderText="Failure Description" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="Received Date" />
                <asp:BoundField DataField="ReceivingUser" HeaderText="Receiving User" />
                <asp:BoundField DataField="RecvComments" HeaderText="Receiving Comments" />
                <asp:BoundField DataField="ClosedDate" HeaderText="Close Date" />
                <asp:BoundField DataField="ClosingUser" HeaderText="Closing User" />
                <asp:BoundField DataField="LastUpdateDate" HeaderText="Latest Debug Date" />
                <asp:BoundField DataField="ReturnTo" HeaderText="Return To" />
                <asp:BoundField DataField="NCR" HeaderText="NCR#" />
                <asp:BoundField DataField="ReturnDate" HeaderText="Return Date" />
                <asp:BoundField DataField="ReturnUser" HeaderText="Return User" />
                <asp:BoundField DataField="LastStatus" HeaderText="Latest Debug Status" />
                <asp:BoundField DataField="ReturnComments" HeaderText="Return Comments" />
            </Columns>
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" Font-Size="Smaller" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
