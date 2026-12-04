<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmFASummaryDetail.aspx.vb" Inherits="frmFASummaryDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA Summary Detail</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;
    
    </div>
        <table border="1" style="width: 928px; height: 258px; font-size: 12px;">
            <tr>
                <td style="width: 1058px; height: 20px; font-weight: bold; font-size: 16pt; color: blue; text-align: center;">
                    FA Debug Received Detail</td>
                
            </tr>
            <tr>
                <td style="width: 1058px">
        <asp:GridView ID="GVFAReceivedDetail" runat="server" Width="1296px" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <RowStyle ForeColor="#003399" BackColor="White" />
            <Columns>
                <asp:BoundField DataField="WO" HeaderText=" WO" />
                <asp:BoundField DataField="AssyName" HeaderText="AssyName" />
                <asp:BoundField DataField="level1SN" HeaderText="level 1 SN" />
                <asp:BoundField DataField="date" HeaderText="Received Date" />
                <asp:TemplateField HeaderText=" BatchID" InsertVisible="False" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("BatchID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Receiced Details">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:GridView ID="GvRecd" runat="server" Height="115px" Width="921px" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                        </asp:GridView>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
                </td>
               
            </tr>
            <tr>
                <td style="height: 20px; font-weight: bold; font-size: 16pt; color: blue; text-align: center; width: 1058px;">
                    FA Return Detail</td>
               
            </tr>
            <tr>
                <td style="width:1058px; height: 4px">
        <asp:GridView ID="GVFAReturnedDetail" runat="server" Width="1296px" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <Columns>
                <asp:TemplateField HeaderText="ReturnID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ReturnLogID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("ReturnLogID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="WO" HeaderText="WO" />
                <asp:BoundField DataField="AssyName" HeaderText="AssyName" />
                <asp:BoundField DataField="level1Sn" HeaderText="level 1 SN" />
                <asp:BoundField DataField="date" HeaderText="Received Date" />
                <asp:TemplateField HeaderText="Return Detail">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:GridView ID="GvRetn" runat="server" OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
                            Width="968px">
                        </asp:GridView>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <RowStyle ForeColor="#003399" BackColor="White" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
                </td>
               
            </tr>
            <tr>
               
            </tr>
        </table>
    </form>
</body>
</html>
