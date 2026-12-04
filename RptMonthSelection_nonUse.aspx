<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptMonthSelection_nonUse.aspx.vb" Inherits="RptMonthSelection_nonUse" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table border= "0" style="width: 511px">
            <tr>
                <td style="width: 204px; height: 28px;">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="height: 28px;" colspan="2">
                    Monthly Detail Report Selection</td>
            </tr>
            <tr>
                <td rowspan="9" style="width: 204px">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                        BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                        ForeColor="#663399" Height="200px" ShowGridLines="True" Width="220px">
                        <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                        <SelectorStyle BackColor="#FFCC66" />
                        <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                        <OtherMonthDayStyle ForeColor="#CC9966" />
                        <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                        <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                        <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                    </asp:Calendar>
                </td>
                <td style="width: 55px">
                </td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 21px;">
                </td>
                <td style="width: 190px; height: 21px;">
                </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 27px">
                    </td>
                <td style="width: 190px; height: 27px">
                    </td>
            </tr>
            <tr>
                <td style="width: 55px; height: 12px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                <td style="width: 190px; height: 12px">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 55px">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                <td style="width: 190px">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 55px">
                    </td>
                <td style="width: 190px">
                    </td>
            </tr>
            <tr>
                <td style="width: 55px">
                    <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" ValidationGroup="go" /></td>
                <td style="width: 190px">
                </td>
            </tr>
            <tr>
                <td style="width: 55px">
                    <asp:DropDownList ID="ddlProcess" runat="server" Width="110px" ValidationGroup="go">
                    </asp:DropDownList></td>
                <td style="width: 190px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                        ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 55px; height: 22px;">
                </td>
                <td style="width: 190px; height: 22px;">
                </td>
            </tr>
        </table>
    
    </div>
        <asp:GridView ID="gvQualiySummary" runat="server" Width="968px" AutoGenerateColumns="False">
            <Columns>
                <asp:TemplateField HeaderText="WO">
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="" Text='<%# Eval("WO") %>'></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="AssemblyNO" HeaderText="Assembly NO" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="MONTH" HeaderText="MONTH" />
                <asp:BoundField DataField="KitQty" HeaderText="Kit Qty" />
                <asp:TemplateField HeaderText="Yield">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TotalPass" HeaderText="Pass Qty" />
                <asp:BoundField DataField="TotalFail" HeaderText="Failed Qty" />
                <asp:TemplateField HeaderText="Sdate">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Sdate") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Sdate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edate">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Edate") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Edate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
