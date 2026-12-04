<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNQTYMovingStatus.aspx.vb" Inherits="SNQTYMovingStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Sn Qty Moving Status</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
  
        <table>
            <tr>
                <td align="center" colspan="6" style="height: 22px; background-color: #66cccc" valign="top">
                    <asp:Label ID="Label1" runat="server" Font-Size="Large" Text="Moving Qty At Each Process Station"
                        Width="461px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="6" style="height: 101px" valign="top">
        <asp:GridView ID="GDVSNPFSummary" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black"
            GridLines="Vertical" Width="997px" ShowFooter="True">
            <Columns>
                <asp:CommandField ButtonType="Button" HeaderText="Show " SelectText="SN List" ShowSelectButton="True" />
                <asp:BoundField DataField="WO" HeaderText="WO" />
                <asp:TemplateField HeaderText="ProcessName">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("ProcessName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("ProcessName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="cnt" HeaderText="Qty" />
                <asp:TemplateField HeaderText="Status">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("CurrentStatus") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("CurrentStatus") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProcessID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("CurrentProcessID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("CurrentProcessID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterStyle Width="0px" />
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCCCC" HorizontalAlign="Center" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
            <RowStyle HorizontalAlign="Center" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="center" rowspan="1" style="width: 10px; background-color: #00ccff" valign="top">
                    <asp:Label ID="Label2" runat="server" Font-Size="Large" Text="SN List Detail" Width="291px"></asp:Label></td>
                <td align="center" colspan="5" rowspan="1" style="background-color: #cc99ff" valign="top">
                    <asp:Label ID="Label6" runat="server" Font-Size="Large" Text="Serial Number Detail"
                        Width="198px"></asp:Label></td>
            </tr>
            <tr>
                <td rowspan="4" style="width: 10px" valign="top">
                    <asp:GridView ID="GDVSNList" runat="server" AutoGenerateColumns="False" BackColor="LightGoldenrodYellow"
                        BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None"
                        Height="3px" Width="408px">
                        <Columns>
                            <asp:CommandField ButtonType="Button" HeaderText="Show" SelectText="SN Detail" ShowSelectButton="True" />
                            <asp:BoundField DataField="SN" HeaderText="SN" />
                            <asp:BoundField DataField="ProcessName" HeaderText="ProcessName" />
                            <asp:BoundField DataField="CurrentStatus" HeaderText="Status" />
                            <asp:BoundField DataField="WO" HeaderText="WO" />
                        </Columns>
                        <FooterStyle BackColor="Tan" />
                        <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                        <HeaderStyle BackColor="Tan" Font-Bold="True" HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="PaleGoldenrod" />
                    </asp:GridView>
                </td>
                <td colspan="5" rowspan="4" align="left" valign="top">
                    <asp:GridView ID="gdvsnlOG" runat="server" Width="586px" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Height="162px">
                        <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                        <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" HorizontalAlign="Center" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
            </tr>
            <tr>
            </tr>
            <tr>
            </tr>
        </table>
   
        </form>
</body>
</html>
