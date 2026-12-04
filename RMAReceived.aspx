<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RMAReceived.aspx.vb" Inherits="RMAReceived" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>RMAe</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
       
        <table border=1>
            <tr>
                <td style="width: 100px; font-weight: bold; font-size: 15px; text-align: right;">
                    RMA#</td>
                <td style="width: 100px">
        <asp:TextBox ID="txtRMANO" runat="server"></asp:TextBox></td>
                <td style="width: 98px">
        <asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
                <td style="width: 207px">
                    <asp:Label ID="lblErr1" runat="server" ForeColor="Red" Width="279px"></asp:Label></td>
                <td style="width: 104px">
                    <asp:Label ID="lblUser" runat="server" Width="102px"></asp:Label></td>
            </tr>
        </table>
    
    </div>
      <table >
            <tr>
                <td style="width: 736px; font-size: 20px; background-color: #006699; color: #ffffff; text-align: center;">
                    RMA# Issued
                </td>
            </tr>
            <tr>
                <td style="width: 736px">
        <asp:GridView ID="GVRMAISSUED" runat="server" Width="769px" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <RowStyle ForeColor="#000066" />
            <Columns>
                <asp:BoundField DataField="RMAID" HeaderText="RMAID" Visible="False" />
                <asp:BoundField DataField="RMA#" HeaderText="RMA#" />
                <asp:BoundField DataField="SALE#" HeaderText="SALE#" />
                <asp:BoundField DataField="SALES MAN" HeaderText="SALES" />
                <asp:BoundField DataField="RMAType" HeaderText="RMA Type" />
                <asp:BoundField DataField="ReturnReason" HeaderText="ReturnReason" />
                <asp:BoundField DataField="DateIssued" DataFormatString="{0:d}" HeaderText="DateIssued" />
            </Columns>
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 736px; height: 23px; font-size: 20px; background-color: tan; text-align: center;">
                    Received RMA
                </td>
            </tr>
            <tr>
                <td style="width: 736px; text-align: center;">
        <asp:GridView ID="GVRMAReceived" runat="server" AutoGenerateColumns="False" Width="772px" Height="107px" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None">
            <Columns>
                <asp:TemplateField HeaderText="RMAID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("RMAID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("RMAID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RMA#">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("[RMA#]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("[RMA#]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SALE#">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("[SALE#]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("[SALE#]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="UG PN">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("UG_PN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtUGPN" runat="server" Text='<%# Bind("UG_PN") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DESCRIPTION">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("DESCRIPTION") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtDes" runat="server" Text='<%# Bind("DESCRIPTION") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="QtyRevc" HeaderText="Total Qty Revc" />
                <asp:TemplateField HeaderText="QtyRevc">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("QtyRevc") %>' Width="59px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtQty" runat="server"  Width="68px"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtQty"
                            ErrorMessage="Invalide number" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="Tan" />
            <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
            <HeaderStyle BackColor="Tan" Font-Bold="True" />
            <AlternatingRowStyle BackColor="PaleGoldenrod" />
        </asp:GridView>
                    <asp:Button ID="btnSave" runat="server" Text="Save" Width="146px" /></td>
            </tr>
        </table>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    </form>
</body>
</html>
