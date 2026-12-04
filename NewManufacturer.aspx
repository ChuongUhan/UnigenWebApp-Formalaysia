<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NewManufacturer.aspx.vb" Inherits="NewManufacturer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Manufacture List</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <center>
                <table style="width: 538px; height: 5px">
                    <tr>
                        <td style="width: 60px">
                            <asp:Label ID="Label1" runat="server" BackColor="#FFF7E7" Text="Manufacturer  Name"
                                Width="118px"></asp:Label></td>
                        <td style="width: 103px">
                            <asp:TextBox ID="txtMfger" runat="server" Width="241px"></asp:TextBox>
                        </td>
                        <td style="width: 65px; text-align: left">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtMfger"
                                ErrorMessage="Missing Supplier Name">*</asp:RequiredFieldValidator></td>
                        <td style="width: 80px">
                            <asp:Button ID="btnAdd" runat="server" BackColor="#C0C0FF" BorderStyle="Outset" Text="Add"
                                Width="119px" /></td>
                    </tr>
                </table>
                <asp:GridView ID="gvMfger" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px"
                    CellPadding="3" CellSpacing="2" PageSize="20" Width="539px" Height="166px">
                    <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                    <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                    <Columns>
                        <asp:BoundField DataField="MfgerID" HeaderText="ManufacturerID">
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Manufacturer" HeaderText="Manufacturer">
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:BoundField>
                    </Columns>
                    <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ShowSummary="False" />
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
