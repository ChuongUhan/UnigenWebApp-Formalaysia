<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptSearch.aspx.vb" Inherits="RptRearch" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="Button1" runat="server" Text="Button" /><br />
        <br />
        <div>
            <table border="0" style="width: 511px">
                <tr>
                    <td style="width: 204px; height: 28px">
                        <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                    <td colspan="2" style="height: 28px">
                        Yield Report Selection</td>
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
                    <td style="width: 55px; height: 21px">
                    </td>
                    <td style="width: 190px; height: 21px">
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
                    <td style="width: 55px; height: 21px;">
                    </td>
                    <td style="width: 190px; height: 21px;">
                    </td>
                </tr>
                <tr>
                    <td style="width: 55px">
                        <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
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
                    <td style="width: 55px; height: 22px">
                    </td>
                    <td style="width: 190px; height: 22px">
                    </td>
                </tr>
            </table>
            <table border="1">
                <tr>
                    <td style="width: 122px">
                        Over All Yield
                    </td>
                    <td style="width: 174px">
                        Yield At Check Point</td>
                </tr>
                <tr>
                    <td style="width: 122px">
                    <asp:GridView ID="gvAllYield" runat="server">
                    </asp:GridView>
                    </td>
                    <td style="width: 174px">
                    <asp:GridView ID="gvAllProcessYield" runat="server">
                    </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <table border="1">
            <tr>
                <td style="width: 132px; height: 23px;">
                    Over All Defects</td>
                <td style="width: 265px; height: 23px;">
                    Defect At&nbsp; Check Point</td>
            </tr>
            <tr>
                <td style="width: 132px; height: 89px" valign="top">
                    <asp:GridView ID="gvAllDefect" runat="server">
                    </asp:GridView>
                </td>
                <td style="width: 265px; height: 89px" valign="top">
                    <asp:GridView ID="GvProcessDefect" runat="server" AutoGenerateColumns="False" AllowPaging="True" >
                        <Columns>
                            <asp:BoundField DataField="DefectDescription" HeaderText="Description" SortExpression="DefectDescription"  />
                            <asp:BoundField DataField="SubTotal" HeaderText="Total Defect Qty" />
                            <asp:BoundField DataField="DefectID" HeaderText="DefectID" />
                            <asp:BoundField DataField="ProcessID" HeaderText="ProcessID" />
                            <asp:BoundField DataField="QcCheckPint" HeaderText="Check Point" />
                            <asp:ButtonField CommandName="Select" DataTextField="DefectDescription" Text="DefectDescription" ButtonType="Button" />
                           
                          
                        </Columns>
                        <PagerSettings PageButtonCount="5" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 132px" valign="top">
                </td>
                <td style="width: 265px" valign="top">
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
