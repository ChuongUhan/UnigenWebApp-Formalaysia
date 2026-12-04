<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RMATransfer.aspx.vb" Inherits="RMATransfer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>RMA Transfer</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <table border="1">
            <tr>
                <td style="font-weight: bold; font-size: 15px; width: 14px; text-align: right; height: 22px;">
                    RMA#</td>
                <td style="width: 100px; height: 22px;">
                    <asp:TextBox ID="txtRMANO" runat="server"></asp:TextBox></td>
                <td style="width: 98px; height: 22px;">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
                <td style="width: 207px; height: 22px;">
                    <asp:Label ID="lblErr1" runat="server" ForeColor="Red" Width="279px"></asp:Label></td>
                <td style="width: 104px; height: 22px;">
                    <asp:Label ID="lblUser" runat="server" Width="102px"></asp:Label></td>
            </tr>
        </table>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
        <br />
        <br />
        <asp:GridView ID="gvRMATransfer" runat="server" AutoGenerateColumns="False" Width="754px" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Height="176px">
            <Columns>
                <asp:TemplateField HeaderText="RMAID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("RMAID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("RMAID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="RMA#" HeaderText="RMA#" />
                <asp:BoundField DataField="SALE#" HeaderText="SALE#" />
                <asp:BoundField DataField="UG_PN" HeaderText="UG_P/N" />
                <asp:BoundField DataField="DESCRIPTION" HeaderText="DESCRIPTION" />
                <asp:TemplateField HeaderText="QTY_REVC">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("QtyRevc") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblRevcQty" runat="server" Text='<%# Bind("QtyRevc") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="QTY_IN_FG">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("QTY_IN_FG") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblQtyInFG" runat="server" Text='<%# Bind("QTY_IN_FG") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="QTY_TO_FG">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("QTY_TO_FG") %>' Width="57px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtQtytoFG" runat="server" Text='<%# Bind("QTY_TO_FG") %>' Width="62px"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtQtytoFG"
                            ErrorMessage="Invalide Numner" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="QTY_IN_FA">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("QTY_IN_FA") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblQtyInFA" runat="server" Text='<%# Bind("QTY_IN_FA") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="QTY_TO_FA">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("QTY_TO_FA") %>' Width="68px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtQtytoFA" runat="server" Text='<%# Bind("QTY_TO_FA") %>' Width="56px"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtQtytoFA"
                            ErrorMessage="Invalide Number" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="NOTE ">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[NOTE ]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtNOTE" runat="server" Text='<%# Bind("[NOTE ]") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
        <asp:Button ID="btnSave" runat="server" Text="Save" Width="71px" /></div>
    </form>
</body>
</html>
