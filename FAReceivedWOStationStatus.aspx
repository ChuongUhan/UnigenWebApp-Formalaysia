<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FAReceivedWOStationStatus.aspx.vb" Inherits="FAReceivedWOStationStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        <br />
        <br />
        <asp:GridView ID="GVFAReceived" runat="server" Width="1031px" AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2">
            <Columns>
                <asp:BoundField DataField="WO" HeaderText="WO" />
                <asp:TemplateField HeaderText="SN">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                      
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("SN") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="From Process" HeaderText="From Process" />
                <asp:BoundField DataField="ProblemDescription" HeaderText="ProblemDescription" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="ReceivedDate" />
                <asp:BoundField DataField="OnGoingStatus" HeaderText="OnGoingStatus" />
                <asp:TemplateField HeaderText="BatchID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("BatchID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ActionTaken" HeaderText="ActionTaken" />
            </Columns>
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
