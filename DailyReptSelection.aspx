<%@ Page Language="VB" AutoEventWireup="false" CodeFile="DailyReptSelection.aspx.vb" Inherits="DailyReptSelection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <table border="0"  style="width: 700px">
            <tr>
                <td style="width: 204px">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="width: 80px">
                </td>
                <td style="width: 563px">
                </td>
            </tr>
            <tr>
                <td rowspan="8" style="width: 204px">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="#999999" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                        ForeColor="Black" Height="180px" Width="200px" CellPadding="4">
                        <SelectedDayStyle BackColor="#666666" Font-Bold="True" ForeColor="White" />
                        <SelectorStyle BackColor="#CCCCCC" />
                        <TodayDayStyle BackColor="#CCCCCC" ForeColor="Black" />
                        <OtherMonthDayStyle ForeColor="#808080" />
                        <NextPrevStyle VerticalAlign="Bottom" />
                        <DayHeaderStyle BackColor="#CCCCCC" Font-Bold="True" Font-Size="7pt" />
                        <TitleStyle BackColor="#999999" Font-Bold="True" BorderColor="Black" />
                        <WeekendDayStyle BackColor="#FFFFCC" />
                    </asp:Calendar>
                </td>
                <td style="width: 80px; height: 27px">
                    </td>
                <td style="width: 563px; height: 27px">
                    </td>
            </tr>
            <tr>
                <td style="width: 80px; height: 12px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="133px" /></td>
                <td style="width: 563px; height: 12px">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 80px; height: 28px;">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="131px" /></td>
                <td style="width: 563px; height: 28px;">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 80px">
                    Check Point</td>
                <td style="width: 563px">
                    <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="go" Width="216px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                        ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 80px">
                    <asp:Label ID="Label9" runat="server" Text="Report Type" Width="178px"></asp:Label></td>
                <td style="width: 563px">
                    <asp:DropDownList ID="ddlType" runat="server" Width="136px" AutoPostBack="True">
                        <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                        <asp:ListItem Value="1">WO#</asp:ListItem>
                        <asp:ListItem Value="2">Assembly</asp:ListItem>
                        <asp:ListItem Value="3">Give WO</asp:ListItem>
                        <asp:ListItem Value="4">Given Assembly</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlType"
                        ErrorMessage="Selection Required" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 80px; height: 26px;">
                    <asp:Label ID="lblGiven" runat="server" Text="Label" Width="158px"></asp:Label></td>
                <td style="width: 563px; height: 26px;">
                    <asp:TextBox ID="txtGiven" runat="server" Width="128px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtGiven"
                        ErrorMessage="Selection Required" ValidationGroup="go" Width="1px">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 80px; height: 26px">
                </td>
                <td style="width: 563px; height: 26px">
                    <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" ValidationGroup="go" /></td>
            </tr>
            <tr>
                <td style="width: 80px; height: 22px;">
                </td>
                <td style="width: 563px; height: 22px;">
                    <asp:Label ID="lblErr" runat="server" Width="165px"></asp:Label></td>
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
                <asp:TemplateField HeaderText="ProcessID" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Pass Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("[Pass Qty]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("[Pass Qty]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Failed Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("[Failed Qty]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Failed Qty]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Yield">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Assembly NO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Kit Qty">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("KitQty") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("KitQty") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Customer">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Control Point">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("[Control Point]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Control Point]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
