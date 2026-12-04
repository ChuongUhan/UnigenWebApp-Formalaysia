<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptTestingWeeklyPick.aspx.vb" Inherits="RptTestingWeeklyPick" %>

<%@ Register Assembly="ExpertComponents.WebChart" Namespace="ExpertChart" TagPrefix="charts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Pick Test Rpt</title>
</head>
<body>
    <form id="form1" runat="server">
    
     
            <table border="1" style="width: 511px">
                <tr>
                    <td style="width: 144px;" rowspan="2">
                        <img src="Image/logo.gif" style="width: 131px; height: 57px" /></td>
                    <td colspan="2" align="center" style="height: 12px">
                        &nbsp;Tesing Report Selection</td>
                </tr>
                <tr>
                    <td align="center" colspan="2" style="height: 10px">
                        <asp:RadioButtonList ID="RBList" runat="server" RepeatDirection="Horizontal"
                            Width="194px">
                            <asp:ListItem Value="1" Selected="True">Daily</asp:ListItem>
                            <asp:ListItem Value="2">Weekly</asp:ListItem>
                            <asp:ListItem Value="3">Monthly</asp:ListItem>
                        </asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td rowspan="6" style="width: 144px" valign="top">
                        <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                            BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                            ForeColor="#663399" Height="115px" ShowGridLines="True" Width="128px">
                            <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                            <SelectorStyle BackColor="#FFCC66" />
                            <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                            <OtherMonthDayStyle ForeColor="#CC9966" />
                            <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                            <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                            <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                        </asp:Calendar>
                    </td>
                    <td align="left" style="width: 108px; height: 30px;">
                        <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="123px" /></td>
                    <td align="left" style="width: 221px; height: 30px;">
                        <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 108px">
                        <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="122px" /></td>
                    <td align="left" style="width: 221px">
                        <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 108px; height: 12px">
                        Test Type</td>
                    <td align="left" style="width: 221px; height: 12px">
                        <asp:DropDownList ID="ddlTestType" runat="server" ValidationGroup="go" Width="130px" BackColor="Thistle">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlTestType"
                            ErrorMessage="Selection Required" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="left" style="width: 108px">
                        Report&nbsp; Type</td>
                    <td align="left" style="width: 221px">
                        <asp:DropDownList ID="ddlRepType" runat="server" Width="129px" BackColor="LightSteelBlue" AutoPostBack="True">
                            <asp:ListItem Value="0">Select One</asp:ListItem>
                            <asp:ListItem Value="1">ByAssy</asp:ListItem>
                            <asp:ListItem Value="2">ByWO</asp:ListItem>
                            <asp:ListItem Value="3">GivenWO</asp:ListItem>
                            <asp:ListItem Value="4">GivenAssyNO</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlRepType"
                            ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="left" style="width: 108px; height: 25px">
                        <asp:Label ID="lblGiven" runat="server" Text="Label" Width="125px"></asp:Label></td>
                    <td align="left" style="width: 221px; height: 25px">
                        <asp:TextBox ID="txtGiven" runat="server" Width="128px"></asp:TextBox><asp:RequiredFieldValidator
                            ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtGiven" ErrorMessage="Selection Required"
                            ValidationGroup="go" Width="1px">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="left" style="width: 108px; height: 25px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" Width="66px" /></td>
                    <td align="left" style="width: 221px; height: 25px">
                        <asp:Button ID="btnGo" runat="server" Height="25px" Text="GO" ValidationGroup="go"
                            Width="74px" /></td>
                </tr>
                <tr>
                    <td colspan="3" rowspan="1" valign="top">
                        <asp:Label ID="lblErr" runat="server" Width="499px"></asp:Label></td>
                </tr>
            </table>
        <br />
        <asp:GridView ID="gvTestingSummaryWO" runat="server" AllowSorting="True" AutoGenerateColumns="False"
            BackColor="LightSteelBlue" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
            CellPadding="2" CellSpacing="2" Width="1152px" Font-Size="Small">
            <RowStyle BackColor="#E7E7FF" Font-Size="Small" ForeColor="#4A3C8C" />
            <Columns>
                <asp:TemplateField HeaderText="WO" SortExpression="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" Text='<%# Bind("WO") %>'>LinkButton</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="AssemblyNO" HeaderText="AssemblyNO" SortExpression="AssemblyNO" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" SortExpression="CustomerName" />
                <asp:BoundField DataField="KitQty" HeaderText="KitQty" />
                <asp:BoundField DataField="TalRevcQty" HeaderText="Total Received Qty" />
                <asp:BoundField DataField="TPassQty" HeaderText="Total Pass Qty" />
                <asp:BoundField DataField="TfailQty" HeaderText="Total Failed Qty " />
                <asp:BoundField DataField="TestType" HeaderText="Testing Station" SortExpression="TestType" />
                <asp:BoundField DataField="Yield" HeaderText="Yield" SortExpression="Yield" />
                <asp:BoundField DataField="ProcessID" HeaderText="ProcessID" Visible="False" />
                <asp:BoundField DataField="AccWoYield" HeaderText="AccWoYield" />
            </Columns>
            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
            <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
            <HeaderStyle BackColor="Blue" Font-Bold="True" ForeColor="#F7F7F7" />
            <AlternatingRowStyle BackColor="#F7F7F7" />
        </asp:GridView>
         <asp:GridView ID="gvTestingSummaryAssy" runat="server" Width="877px" AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Font-Size="Small" AllowSorting="True">
            <Columns>
                <asp:TemplateField HeaderText="Assembly NO" SortExpression="AssemblyNO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TotalKitQty" HeaderText="Total Qty" />
                <asp:BoundField DataField="TalRevcQty" HeaderText="Total Rev Qty" />
                <asp:BoundField DataField="TPassQty" HeaderText="Total Pass Qty" />
                <asp:BoundField DataField="TFailQty" HeaderText="Total Fail Qty" />
                <asp:BoundField DataField="TestType" HeaderText="Test Station" />
                <asp:BoundField DataField="AccWoYield" HeaderText="AccWoYield" />
                <asp:BoundField DataField="Yield" HeaderText="Yield" SortExpression="Yield" />
                <asp:BoundField DataField="ProcessID" HeaderText="ProcessID" Visible="False" />
            </Columns>
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    
 
    </form>
</body>
</html>
