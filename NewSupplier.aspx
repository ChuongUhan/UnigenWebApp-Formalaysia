<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NewSupplier.aspx.vb" Inherits="NewSupplier" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Supplier</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
        <div>
            <center>
                <table style="width: 700px;">
                    <tr>
                        <td style="width: 140px">
                            <asp:Label ID="Label1" runat="server" Text="Supplier Name" Width="118px" BackColor="#FFF7E7"></asp:Label>
                        </td>
                        <td style="width: 260px">
                            <asp:TextBox ID="txtSupplier" runat="server" Width="241px"></asp:TextBox>
                        </td>
                        <td style="width: 120px; text-align: left;">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                ControlToValidate="txtSupplier"
                                ErrorMessage="Missing Supplier Name"
                                ValidationGroup="AddGroup">*</asp:RequiredFieldValidator>
                        </td>
                        <td style="width: 140px">
                            <asp:Button ID="btnAdd" runat="server" Text="Add" Width="119px"
                                BackColor="#C0C0FF" BorderStyle="Outset"
                                ValidationGroup="AddGroup" />
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 140px">
                            <asp:Label ID="Label2" runat="server" Text="Search" Width="118px" BackColor="#FFF7E7"></asp:Label>
                        </td>
                        <td style="width: 260px">
                            <asp:TextBox ID="txtSearch" runat="server" Width="241px"></asp:TextBox>
                        </td>
                        <td style="width: 120px;">
                            &nbsp;
                        </td>
                        <td style="width: 140px">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" Width="119px"
                                BackColor="#C0FFC0" BorderStyle="Outset"
                                CausesValidation="False" />
                        </td>
                    </tr>
                </table>

                <br />

                <asp:GridView ID="gvSupplier" runat="server"
                    AllowPaging="True"
                    AutoGenerateColumns="False"
                    PageSize="20"
                    Width="700px"
                    DataKeyNames="SupplierID"
                    CellPadding="3"
                    BackColor="#DEBA84"
                    BorderColor="#DEBA84"
                    BorderStyle="None"
                    BorderWidth="1px"
                    CellSpacing="2">

                    <Columns>
                        <asp:BoundField DataField="SupplierID" HeaderText="SupplierID">
                            <ItemStyle HorizontalAlign="Left" Width="90px" />
                        </asp:BoundField>

                        <asp:BoundField DataField="Supplier" HeaderText="Supplier">
                            <ItemStyle HorizontalAlign="Left" Width="420px" />
                        </asp:BoundField>

                        <asp:BoundField DataField="ShowOrder" HeaderText="ShowOrder">
                            <ItemStyle HorizontalAlign="Left" Width="80px" />
                        </asp:BoundField>

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server"
                                    CommandName="Delete"
                                    Text="Delete"
                                    CausesValidation="False"
                                    OnClientClick="return confirm('Delete this supplier?');">
                                </asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                    </Columns>

                    <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                    <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                    <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                </asp:GridView>

                <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                    ShowMessageBox="True"
                    ShowSummary="False"
                    ValidationGroup="AddGroup" />
            </center>
        </div>
    </form>
</body>
</html>