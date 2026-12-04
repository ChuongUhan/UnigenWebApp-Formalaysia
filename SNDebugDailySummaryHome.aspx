<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugDailySummaryHome.aspx.vb" Inherits="SNDebugDailySummaryHome" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Sn Debug Summary Home</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <table style="width: 511px">
                <tr>
                    <td rowspan="8" style="width: 204px" valign="top">
                        <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                            BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                            ForeColor="#663399" Height="228px" ShowGridLines="True" Width="220px">
                            <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                            <SelectorStyle BackColor="#FFCC66" />
                            <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                            <OtherMonthDayStyle ForeColor="#CC9966" />
                            <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                            <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                            <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                        </asp:Calendar>
                    </td>
                    <td colspan="2" style="height: 21px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                </tr>
                <tr>
                    <td style="height: 10px" align="center" colspan="2">
                        Serial Board Dubug Search by Recvd Date</td>
                </tr>
                <tr>
                    <td style="width: 66px; height: 27px">
                    </td>
                    <td style="width: 190px; height: 27px">
                    </td>
                </tr>
                <tr>
                    <td style="width: 66px; height: 12px">
                        <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                    <td style="width: 190px; height: 12px">
                        <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="134px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 66px; height: 26px">
                        <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                    <td style="width: 190px; height: 26px">
                        <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="135px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 66px; height: 21px">
                    </td>
                    <td style="width: 190px; height: 21px">
                    </td>
                </tr>
                <tr>
                    <td style="width: 66px">
                        <asp:Label ID="lblReceivedFrom" runat="server" Text="Received From " Width="96px"></asp:Label></td>
                    <td style="width: 190px">
                        <asp:DropDownList ID="ddlBoardFrom" runat="server" Width="141px">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td style="width: 66px; height: 20px">
                    </td>
                    <td style="width: 190px; height: 20px">
                        <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
                </tr>
            </table>
        </div>
        <asp:GridView ID="gvQualiySummary" runat="server" BackColor="Bisque" BorderColor="Blue"
            BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="672px" AutoGenerateColumns="False">
            <RowStyle BackColor="White" ForeColor="#330099" />
            <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
            <PagerStyle BackColor="#FFFFCC" Font-Size="Small" ForeColor="#330099" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
            <HeaderStyle BackColor="#990000" Font-Bold="True" Font-Size="Small" ForeColor="#FFFFCC" />
            <Columns>
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;<asp:LinkButton ID="LnkBWO" runat="server" Text='<%# Bind("WO") %>'>LinkButton</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("TotalQty") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("TotalQty") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="BatchCnt" HeaderText="Batch Cnt" />
                <asp:TemplateField HeaderText="Pass Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Pass") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Pass") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fail Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Fail") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Fail") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="No Change Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("[No Change]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("[No Change]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="No Updated Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("[No Updated]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("[No Updated]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Debug Yield">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("[Debug Yield]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Debug Yield]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
