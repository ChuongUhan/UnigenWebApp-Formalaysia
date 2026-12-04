<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RMARepairedReturn.aspx.vb" Inherits="RMARepairedReturn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Rework Return</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <table border="1">
                <tr>
                    <td style="font-weight: bold; font-size: 15px; width: 14px; height: 22px; text-align: right">
                        RMA#</td>
                    <td style="width: 100px; height: 22px">
                        <asp:TextBox ID="txtRMANO" runat="server"></asp:TextBox></td>
                    <td style="width: 98px; height: 22px">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
                    <td style="width: 207px; height: 22px">
                        <asp:Label ID="lblErr1" runat="server" ForeColor="Red" Width="279px"></asp:Label></td>
                    <td style="width: 104px; height: 22px">
                        <asp:Label ID="lblUser" runat="server" Width="102px"></asp:Label></td>
                </tr>
            </table>
            &nbsp;&nbsp;<br />
            <br />
            <asp:GridView ID="GVReturn" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1"
                GridLines="None" Height="135px" Width="1312px">
                <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                <Columns>
                    <asp:TemplateField HeaderText="RMAID">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox11" runat="server" Text='<%# Bind("RMAID") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("RMAID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="RMA#" HeaderText="RMA#" />
                    <asp:BoundField DataField="UGPN" HeaderText="UGPN" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:TemplateField HeaderText="QTY Revc">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("QTYRevc") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("QTYRevc") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="QTY SENT TO FA">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox12" runat="server" Text='<%# Bind("QTY_TO_FA") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("QTY_TO_FA") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total QTY In FA">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("[Total QTYInFA]") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Total QTYInFA]") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Qty Repaired">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("[Total QtyRepaired]") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Total QtyRepaired]") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty Repaired">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("QtyRepaired") %>' Width="75px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                          
                            <asp:TextBox ID="txtQtyRepaired" runat="server" Text='<%# Bind("QtyRepaired") %>' Width="39px"></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtQtyRepaired"
                                ErrorMessage="Invalide  Repaired Qty" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtQtyRepaired"
                                EnableClientScript="False" ErrorMessage="Repaired Qty must be greater than zero!"
                                MaximumValue="0">*</asp:RangeValidator>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Qty Failed Repaired">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("[Total QtyFailedRepaired]") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Total QtyFailedRepaired]") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty Failed  Repaired">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("QtyFailedRepaired") %>' Width="64px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtQtyFail" runat="server" Text='<%# Bind("QtyFailedRepaired") %>' Width="40px"></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtQtyFail"
                                ErrorMessage="Invalid Failed Qty" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ResaonFail">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("ResaonFail") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                        <asp:TextBox ID="txtReason" runat="server" Text='<%# Bind("ResaonFail") %>' Width="146px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="NCR">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("NCR") %>' Width="58px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                           <asp:TextBox ID="txtNCR" runat="server" Text='<%# Bind("NCR") %>' Width="63px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Qty Replaced">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox9" runat="server" Text='<%# Bind("[Total QtyReplaced]") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label9" runat="server" Text='<%# Bind("[Total QtyReplaced]") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty Replaced">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox10" runat="server" Text='<%# Bind("QtyReplaced") %>' Width="62px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            
                            <asp:TextBox ID="txtQtyReplaced" runat="server" Text='<%# Bind("QtyReplaced") %>' Width="40px"></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtQtyReplaced"
                                ErrorMessage="Invalid Replaced Qty" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
            </asp:GridView>
            &nbsp;&nbsp;
            <asp:Button ID="btnSave" runat="server" Text="Save" Width="163px" />
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
        </div>
    
    </div>
    </form>
</body>
</html>
