<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QCGivenWoRpt.aspx.vb" Inherits="QCGivenWoRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QCGivenWoRpt</title>
<script language="javascript" type="text/javascript">
// <!CDATA[

function IMG1_onclick() {

}

// ]]>
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <br />
            <table border="0" style="width: 750px; height: 284px">
                <tr>
                    <td colspan="2" rowspan="3" style="width: 149px">
                        <img src="Image/logo.gif" id="IMG1" onclick="return IMG1_onclick()" /></td>
                    <td colspan="8" style="font-weight: bold; font-size: 20px; vertical-align: middle;
                        color: #ccccff; font-family: Arial; height: 50px; text-align: center" valign="middle">
                        &nbsp;<asp:Label ID="lblCheckPoint" runat="server" BorderColor="White" ForeColor="#0000C0"
                            Height="27px" Width="397px"></asp:Label></td>
                </tr>
                <tr>
                </tr>
                <tr>
                    <td style="width: 47px; color: #0000c0; height: 16px">
                    </td>
                    <td style="width: 47px; color: #0000c0; height: 16px">
                    </td>
                    <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                        From
                    </td>
                    <td style="width: auto; color: #0000c0; height: 16px" valign="middle">
                        <asp:Label ID="lblStart" runat="server" ForeColor="#0000C0" Text="Label" Width="152px"></asp:Label></td>
                    <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                        To
                    </td>
                    <td style="width: auto; color: #ccccff; height: 16px" valign="middle">
                        <asp:Label ID="lblEnd" runat="server" ForeColor="#0000C0" Height="12px" Text="Label"
                            Width="163px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" colspan="10" rowspan="1" style="height: 6px">
                        <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="2px" Width="730px"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan="10" rowspan="3" style="height: 300px">
                        <asp:Image ID="Image1" runat="server" Height="300px" Width="800px" /></td>
                </tr>
                <tr>
                </tr>
                <tr>
                </tr>
                <tr>
                    <td align="center" colspan="10" style="color: #0000c0">
                    </td>
                </tr>
                <tr>
                    <td colspan="10" style="height: 80px" valign="top">
                        &nbsp;<asp:GridView ID="gvQualiySummary" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                            BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                            CellPadding="3" Font-Size="Small" GridLines="Horizontal" Width="804px">
                            <Columns>
                                <asp:TemplateField HeaderText="WO" SortExpression="WO">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="" Text='<%# Eval("WO") %>'></asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ProcessID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pass Qty" SortExpression="Pass Qty">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("[Pass Qty]") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("[Pass Qty]") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Failed Qty" SortExpression="Failed Qty">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("[Failed Qty]") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Failed Qty]") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Assembly NO" SortExpression="AssemblyNO">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Kit Qty">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("KitQty") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("KitQty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer" SortExpression="CustomerName">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Yield" SortExpression="Yield">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Yield") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Yield") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                            <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                            <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                            <AlternatingRowStyle BackColor="#F7F7F7" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    
    </div>
    </form>
</body>
</html>
