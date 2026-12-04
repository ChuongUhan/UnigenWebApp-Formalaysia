<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RPT1stArticle.aspx.vb" Inherits="RPT1stArticle" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>First Article Report1</title>
<script language="javascript" type="text/javascript">
// <!CDATA[

function Text1_onclick() {

}

// ]]>
</script>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <div style="font-size: 15px">
                <table border="0" style="width: 179px; border-right: #0033ff thin solid; border-top: #0033ff thin solid; border-left: #0033ff thin solid; border-bottom: #0033ff thin solid;">
                    <tr>
                        <td style="width: 106px">
                            <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                        <td style="width: 55px">
                        </td>
                        <td style="width: 235px">
                        </td>
                    </tr>
                    <tr>
                        <td rowspan="7" style="width: 106px" valign="top">
                            <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="Black" Font-Names="Verdana" Font-Size="9pt"
                                ForeColor="Black" Height="250px" Width="330px" BorderStyle="Solid" CellSpacing="1" NextPrevFormat="ShortMonth">
                                <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                                <TodayDayStyle BackColor="#999999" ForeColor="White" />
                                <OtherMonthDayStyle ForeColor="#999999" />
                                <NextPrevStyle Font-Size="8pt" ForeColor="White" Font-Bold="True" />
                                <DayHeaderStyle Font-Bold="True" Height="8pt" Font-Size="8pt" ForeColor="#333333" />
                                <TitleStyle BackColor="#333399" Font-Bold="True" Font-Size="12pt" ForeColor="White" BorderStyle="Solid" Height="12pt" />
                                <DayStyle BackColor="#CCCCCC" />
                            </asp:Calendar>
                        </td>
                        <td align="center" colspan="2" style="height: 19px">
                            First Article Log
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2" style="height: 30px">
                            <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                Width="218px">
                                <asp:ListItem Selected="True" Value="1">WO List</asp:ListItem>
                                <asp:ListItem Value="2">Given WO</asp:ListItem>
                            </asp:RadioButtonList></td>
                    </tr>
                    <tr>
                        <td style="height: 5px" align="center" colspan="2">
                            <input id="TxtMessage" runat="server" readonly="readonly" style="vertical-align: middle;
                                width: 215px; border-top-style: dashed; border-right-style: dashed; border-left-style: dashed;
                                text-align: center; border-bottom-style: dashed" type="text" /></td>
                    </tr>
                    <tr>
                        <td style="width: 55px; height: 12px">
                            <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                        <td style="width: 235px; height: 12px">
                            <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px" Height="22px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 55px">
                            <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                        <td style="width: 235px">
                            <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px" Height="19px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 55px; height: 6px" align="center" valign="middle">
            <input id="Text1" readonly="readonly" type="text" onclick="return Text1_onclick()" style="vertical-align: middle; width: 78px; text-align: center" runat="server" value="WO" /></td>
                        <td style="width: 235px; height: 6px">
                            <asp:TextBox ID="txtWO" runat="server" Height="17px" Width="87px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO"
                                ErrorMessage="Missing WO#">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 55px">
                        </td>
                        <td style="width: 235px">
                            <asp:Button ID="btnGo" runat="server" Text="GO" Width="88px" /></td>
                    </tr>
                </table>
            </div>
            <asp:GridView ID="gvFirstArticleLOG" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="#3366CC" BorderStyle="Dashed" BorderWidth="1px" CellPadding="4" Width="797px" Font-Size="Small" Height="125px">
                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                <RowStyle BackColor="White" ForeColor="#003399" HorizontalAlign="Center" />
                <Columns>
                    <asp:TemplateField HeaderText="WO">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>' Width="68px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("WO") %>' Width="68px"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="AssemblyNO">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="KitQty" HeaderText="KitQty" />
                    <asp:BoundField DataField="InspectionStatus" HeaderText="Status" />
                    <asp:BoundField DataField="CustomerName" HeaderText="CustomerName" />
                    <asp:BoundField DataField="Date" HeaderText="Date" />
                </Columns>
                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
            </asp:GridView>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                ShowSummary="False" />
            <br />
        </div>
    
    </div>
    </form>
</body>
</html>
