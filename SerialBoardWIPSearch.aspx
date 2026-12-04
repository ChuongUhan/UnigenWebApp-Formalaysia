<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SerialBoardWIPSearch.aspx.vb" Inherits="SerialBoardWIPSearch" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Serilized Board WIP</title>
</head >
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <table style="background-image: url(Image/Back07.gif)">
                <tr>
                    <td colspan="5">
        <table>
            <tr>
                <td style="width: 106px; height: 7px">
                    WO#
                </td>
                <td style="width: 167px; height: 7px">
                    <asp:TextBox ID="txtWO" runat="server" AutoPostBack="True" Width="163px"></asp:TextBox></td>
                <td style="width: 10px; height: 7px">
                </td>
            </tr>
            <tr>
                <td style="width: 106px; height: 7px">
                    Count:</td>
                <td style="width: 167px; height: 7px">
                    <asp:Label ID="lblCnt" runat="server" Width="124px"></asp:Label></td>
                <td style="width: 10px; height: 7px">
                </td>
            </tr>
        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="5" style="height: 116px">
        <asp:ListBox ID="lstSN" runat="server" Height="189px" Width="298px"></asp:ListBox></td>
                </tr>
                <tr>
                    <td style="width: 36px">
                        <asp:Button ID="btnClear" runat="server" Font-Bold="True" ForeColor="Red" Text="Remove "
                            Width="66px" /></td>
                    <td style="width: 53px">
                        <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                            ValidationGroup="0" Width="76px" /></td>
                    <td style="width: 25px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" Width="65px" /></td>
                    <td style="width: 23px">
                        </td>
                    <td>
                    </td>
                </tr>
            </table>
        </div>
    
    </div>
        <asp:GridView ID="GVWIP" runat="server" BackColor="White" BorderColor="#999999" BorderStyle="None"
            BorderWidth="1px" CellPadding="3" Width="1280px" AutoGenerateColumns="False" GridLines="Vertical">
            <RowStyle ForeColor="Black" BackColor="#EEEEEE" HorizontalAlign="Center" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
            <Columns>
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Width="99px" Text='<%# Bind("WO") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:BoundField DataField="KitQty" HeaderText="Kit Qty" />
                <asp:BoundField DataField="QC" HeaderText="QC" />
                <asp:BoundField DataField="ENGINEERING TEST" HeaderText="ENGINEERING TEST" />
                <asp:BoundField DataField="PRODUCTION TEST" HeaderText="PRODUCTION TEST" />
                <asp:BoundField DataField="FINAL QA" HeaderText="FINAL QA" />
                <asp:BoundField DataField="REWORK" HeaderText="REWORK" />
                <asp:BoundField DataField="REPAIR CENTER" HeaderText="REPAIR CENTER" />
                <asp:BoundField DataField="ENGINEERING DEBUG" HeaderText="ENGINEERING DEBUG" />
                <asp:BoundField DataField="MRB" HeaderText="MRB" />
                <asp:BoundField DataField="TO CUSTOMER" HeaderText="TO CUSTOMER" />
            </Columns>
            <AlternatingRowStyle BackColor="#DCDCDC" HorizontalAlign="Center" />
            <EditRowStyle HorizontalAlign="Center" />
        </asp:GridView>
    </form>
</body>
</html>
