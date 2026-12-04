<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SNDebugRpt6.aspx.vb" Inherits="SNDebugRpt6" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>SNDebugRpt6</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <table style="width: 511px">
                    <tr>
                        <td style="width: 204px">
                            <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                        <td style="width: 55px">
                        </td>
                        <td style="width: 190px">
                        </td>
                    </tr>
                    <tr>
                        <td rowspan="9" style="width: 204px">
                            <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="#3366CC"
                                BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana"
                                Font-Size="8pt" ForeColor="#003399" Height="200px" Width="220px">
                                <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                <WeekendDayStyle BackColor="#CCCCFF" />
                                <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                <OtherMonthDayStyle ForeColor="#999999" />
                                <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True"
                                    Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                            </asp:Calendar>
                        </td>
                        <td align="center" colspan="2" style="font-weight: normal; font-size: 12pt; color: #6666cc;
                            height: 21px">
                            Search Debug RPT By Received Date</td>
                    </tr>
                    <tr>
                        <td style="width: 55px">
                        </td>
                        <td style="width: 190px">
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
                        <td style="width: 55px; height: 26px">
                            <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                        <td style="width: 190px; height: 26px">
                            <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 55px; height: 21px">
                        </td>
                        <td style="width: 190px; height: 21px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 55px">
                            <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
                        <td style="width: 190px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 55px; height: 20px">
                        </td>
                        <td style="width: 190px; height: 20px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 55px; height: 22px">
                        </td>
                        <td style="width: 190px; height: 22px">
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <asp:GridView ID="GVDebugBydate" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1"
            GridLines="None" Width="916px">
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
            <Columns>
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HylnkWO" runat="server" Text='<%# Bind("WO") %>'>HyperLink</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="BatchID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkBatchID" runat="server" Text='<%# Bind("BatchID") %>'>inkButton</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Qty" HeaderText="Qty" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="ReceivedDate" />
                <asp:BoundField DataField="ClosedDate" HeaderText="ClosedDate" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:TemplateField HeaderText="WO" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblWO" runat="server" Text='<%# Bind("WO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="BatchID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("BatchID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
