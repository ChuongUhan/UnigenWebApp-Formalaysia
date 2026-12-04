<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptWeeklySelection1.aspx.vb" Inherits="RptWeeklySelection1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            &nbsp;</center>
        <center>
            <table border="1" style="width: 511px">
                <tr>
                    <td style="width: 204px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                    <td style="width: 117px">
                    </td>
                    <td style="width: 222px">
                    </td>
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
                    <td colspan="2" style="font-size: 20px">
                        Weekly Report Selection</td>
                </tr>
                <tr>
                    <td align="left" style="width: 117px">
                    </td>
                    <td align="left" style="width: 222px">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 117px">
                        <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                    <td align="left" style="width: 222px">
                        <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 117px; height: 12px">
                        <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                    <td align="left" style="width: 222px; height: 12px">
                        <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 117px">
                        Check point</td>
                    <td align="left" style="width: 222px">
                        <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="go" Width="110px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                            ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="left" style="width: 117px; height: 25px">
                        Report&nbsp; Type</td>
                    <td align="left" style="width: 222px; height: 25px">
                        <asp:DropDownList ID="ddlRepType" runat="server" Width="112px">
                            <asp:ListItem Value="0">Select One</asp:ListItem>
                            <asp:ListItem Value="1">Yield </asp:ListItem>
                            <asp:ListItem Value="2">Defect</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlRepType"
                            ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td style="width: 117px; height: 14px">
                    </td>
                    <td style="width: 222px; height: 14px">
                        <asp:Button ID="btnGo" runat="server" Height="25px" Text="GO" ValidationGroup="go"
                            Width="88px" />&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblErr" runat="server" Width="251px"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan="2" style="height: 2px">
                    </td>
                </tr>
            </table>
        </center>
    
    </div>
        <asp:GridView ID="gvWeeklySummaryTotal" runat="server" AutoGenerateColumns="False" Width="918px" AllowSorting="True">
            <Columns>
                <asp:TemplateField HeaderText="TotalPass" SortExpression="TotalPass">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("TotalPass") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("TotalPass") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="TotalFail" SortExpression="TotalFail">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("TotalFail") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("TotalFail") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProcessID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("ProcessID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DefectCntTotal" SortExpression="DefectCntTotal">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("DefectCntTotal") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("DefectCntTotal") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="AssemblyNO" SortExpression="AssemblyNO">
                    <EditItemTemplate>
                        &nbsp;
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;
                        <asp:HyperLink ID="HyperLink1"  runat="server"  Text='<%# Bind("AssemblyNO") %>' Width="404px"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CustomerName">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CustomerCode">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField FooterText="Yield" HeaderText="Yield" SortExpression="Yield">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Yield") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Yield") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
