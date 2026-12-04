<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CloseSerialBoardDebug.aspx.vb" Inherits="CloseSerialBoardDebug" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <table style="background-color: #eeeeee">
            <tr>
                <td colspan="1" style="height: 2px">
                   <a href="DataHome.aspx">Home</a></td>
                <td colspan="3" style="height: 2px">
               <center style="font-weight: bold; font-size: 14pt; color: #3333ff">   Update Batch Status</center></td>
                <td style="width: 100px; height: 2px;">
                </td>
                <td style="height: 2px">
                </td>
            </tr>
            <tr>
                <td style="width: 126px">
                    User</td>
                <td style="width: 100px">
                    <asp:Label ID="lbluser" runat="server" Width="123px"></asp:Label></td>
                <td style="width: 3px">
                </td>
                <td style="width: 100px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 126px">
                    BatchID</td>
                <td style="width: 100px">
                    <asp:TextBox ID="txtBatchID" runat="server" Width="118px"></asp:TextBox></td>
                <td style="width: 3px">
                </td>
                <td style="width: 100px">
                    </td>
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 66px">
                        <asp:RadioButtonList ID="RBUpdate" runat="server" BackColor="#EEEEEE" Width="361px" AutoPostBack="True" Height="34px"><asp:ListItem Value="1" Selected="True">Update SN Only</asp:ListItem>
                        <asp:ListItem Value="2">Close Debuging Batch</asp:ListItem>
                            <asp:ListItem Value="3">Update SN And Close Debuging Batch</asp:ListItem>
                    </asp:RadioButtonList></td>
                <td style="height: 66px">
                </td>
            </tr>
            <tr>
                <td style="width: 126px">
                   <a href="DataHome.aspx"></a></td>
                <td style="width: 100px">
                    <asp:Button ID="btnGet" runat="server" Text="Get" Width="125px" ValidationGroup="0" /></td>
                <td style="width: 3px">
                </td>
                <td style="width: 100px">
                    </td>
                <td>
                </td>
            </tr>
        </table>
        &nbsp;&nbsp;&nbsp;
        <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999"
            BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" Width="1407px">
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
    
    </div>
        <asp:GridView ID="GVReceivedDetails" runat="server" AutoGenerateColumns="False"
                        Width="1409px" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical">
                        <Columns>
                            <asp:TemplateField HeaderText="SN">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                        <asp:HyperLink ID="HyperLinkSN" runat="server" Text='<%# Bind("SN") %>' Width="136px">HyperLink</asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BatchID">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblBatchID" runat="server" Text='<%# Bind("BatchID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Failure Description">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("FailureDescription") %>'
                                        Width="284px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("FailureDescription") %>' Width="291px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Last Status">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("LastStatus") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("LastStatus") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Last UpdateDate">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("LastUpdateDate") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Bind("LastUpdateDate") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Return To">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlReTurn" runat="server" DataSourceID="ObjectDataSource1"
                                        DataTextField="ProcessName" DataValueField="ProcessID" Width="213px">
                                    </asp:DropDownList>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                        SelectMethod="dsFABatchReturnTo" TypeName="FALabDB"></asp:ObjectDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NCR#">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("NCR") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtNCR" runat="server" Text='<%# Bind("NCR") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Return Comments">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ReturnComments") %>' Width="241px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtReturnComments" runat="server" Text='<%# Bind("ReturnComments") %>'
                                        Width="242px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SN" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox9" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblSN" runat="server" Text='<%# Bind("SN") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="Gainsboro" />
                    </asp:GridView>
        <asp:Button ID="btnUpdate" runat="server" Text="Submit" Width="93px" />
    </form>
</body>
</html>
