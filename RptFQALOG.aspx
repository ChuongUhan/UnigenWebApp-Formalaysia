<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptFQALOG.aspx.vb" Inherits="RptFQALOG" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FQA LOG RPT</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
        <div style="font-size: 15px">
            <table border="0" style="width: 179px; border-right: #0033cc thin dashed; border-top: #0033cc thin dashed; border-left: #0033cc thin dashed; border-bottom: #0033cc thin dashed;">
                <tr>
                    <td style="width: 81px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                    <td style="width: 55px">
                    </td>
                    <td style="width: 187px">
                    </td>
                </tr>
                <tr>
                    <td rowspan="8" style="width: 81px" valign="top">
                        <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                            BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                            ForeColor="#663399" Height="56px" ShowGridLines="True" Width="113px">
                            <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                            <SelectorStyle BackColor="#FFCC66" />
                            <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                            <OtherMonthDayStyle ForeColor="#CC9966" />
                            <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                            <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                            <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                        </asp:Calendar>
                    </td>
                    <td colspan="2" align="center">
                        FQA/FQC Log
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        Select Start Day and End Day
                    </td>
                </tr>
                <tr>
                    <td style="width: 55px; height: 27px">
                        <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                    <td style="width: 187px; height: 27px">
                        <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 55px; height: 12px">
                        <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                    <td style="width: 187px; height: 12px">
                        <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="height: 21px;" colspan="2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" Width="220px" Height="1px" RepeatDirection="Horizontal">
                        </asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td style="width: 55px; height: 21px">
                        </td>
                    <td style="width: 187px; height: 21px">
                        <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
                </tr>
                <tr>
                    <td style="width: 55px; height: 19px;">
                        WO#</td>
                    <td style="width: 187px; height: 19px;">
                        <asp:TextBox ID="txtWo" runat="server" Width="125px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="width: 55px; height: 20px">
                        </td>
                    <td style="width: 187px; height: 20px">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="90px" /></td>
                </tr>
            </table>
        </div>
        <asp:GridView ID="gvFQALOG" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <RowStyle HorizontalAlign="Center" BackColor="White" Font-Size="Small" ForeColor="#003399" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="FQAdataID" HeaderText="FQAdataID " Visible="False" />
                <asp:BoundField DataField="WO" HeaderText="WO " />
                <asp:BoundField DataField="KitQty" HeaderText="Kit Qty" />
                <asp:BoundField DataField="AssemblyNO" HeaderText="Assembly NO" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="Date" HeaderText="FQA Date" />
                <asp:BoundField DataField="LineName" HeaderText="Line Name" />
                <asp:BoundField DataField="KitNum" HeaderText="Kit Number" />
                <asp:BoundField DataField="ReceivedQty" HeaderText="Received Qty" />
                <asp:BoundField DataField="RejectedQty" HeaderText="Rejected Qty" />
                <asp:BoundField DataField="VisualAQLQty" HeaderText="Visual AQL Qty" />
                <asp:BoundField DataField="VisualQtyAcc" HeaderText="Visual Qty Acc " />
                <asp:BoundField DataField="VisualQtyReject" HeaderText="Visual Qty Reject" />
                <asp:TemplateField HeaderText="Test Option">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("TestOption") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("TestOption") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SPDTestQtyAcc" HeaderText="SPD Test Qty Acc" />
                <asp:BoundField DataField="SPDFailQtyReject" HeaderText="SPD Fail Qty Reject" />
                <asp:TemplateField HeaderText="NCR Number">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("NCRNumber") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        
                      
                        <asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("NCRNumber") %>'>HyperLink </asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SamplingStatus" HeaderText="Sampling Status" />
                <asp:BoundField DataField="Deviation" HeaderText="Deviation" />
                <asp:BoundField DataField="NCRNumber" HeaderText="NCR" Visible="False" />
            </Columns>
            <PagerStyle HorizontalAlign="Left" BackColor="#99CCCC" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" Font-Size="Small" ForeColor="#CCCCFF" />
            <EditRowStyle Font-Size="Small" />
        </asp:GridView>
        &nbsp;<br />
        <br />
        </div>
    </form>
</body>
</html>
