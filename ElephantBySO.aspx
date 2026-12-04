<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ElephantBySO.aspx.vb" Inherits="ElephantBySO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Elephant by SO</title>
<script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
</script>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp;
        <table style="width: 920px; height: 150px">
            <tr>
                <td rowspan="2" style="width: 464px" valign="top">
        <table id="TABLE1" onclick="return TABLE1_onclick()">
            <tr>
                <td colspan="1" rowspan="8" style="width: 140px" valign="top">
                                      <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="Black" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="101px"
                        NextPrevFormat="ShortMonth" Width="165px" BorderStyle="Solid" CellSpacing="1">
                        <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                        <TodayDayStyle BackColor="#999999" ForeColor="White" />
                        <OtherMonthDayStyle ForeColor="#999999" />
                        <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="White" />
                        <DayHeaderStyle Font-Bold="True" Font-Size="8pt" ForeColor="#A55129" Height="8pt" />
                        <TitleStyle BackColor="#A55129" Font-Bold="True"
                            Font-Size="12pt" ForeColor="White" BorderStyle="Solid" Height="12pt" />
                        <DayStyle BackColor="#CCCCCC" />
                    </asp:Calendar>
                </td>
                <td style="width: 60px; height: 21px">
                </td>
                <td style="width: 148px; height: 21px">
                    <asp:Button ID="btnHome" runat="server" Text="Elephant Home" Width="143px" /></td>
            </tr>
            <tr>
                <td style="width: 60px">
                </td>
                <td style="width: 148px">
                </td>
            </tr>
            <tr>
                <td style="width: 60px">
                </td>
                <td style="width: 148px">
                </td>
            </tr>
            <tr>
                <td style="width: 60px">
                </td>
                <td style="width: 148px">
                </td>
            </tr>
            <tr>
                <td style="width: 60px; height: 21px">
                </td>
                <td style="width: 148px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 60px">
                    <asp:Button ID="btnStart" runat="server" Text="Start Date" Width="78px" /></td>
                <td style="width: 148px">
                    <asp:Label ID="lblSDate" runat="server" Text="Label" Width="161px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 60px">
                    <asp:Button ID="btnEnd" runat="server" Text="End Date" Width="77px" /></td>
                <td style="width: 100px">
                    <asp:Label ID="lblEDate" runat="server" Text="Label" Width="162px"></asp:Label></td>
            </tr>
            <tr>
                <td id="TD1" style="width: 60px; height: 38px;">
                </td>
                <td style="width: 100px; height: 38px;">
                </td>
            </tr>
        </table>
           SO#:  <asp:TextBox ID="txtSO" runat="server" Width="165px"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="79px" />
                    <br />
                    <asp:GridView ID="GDVSummary" runat="server" BackColor="#DEBA84" BorderColor="#DEBA84"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" ShowFooter="True"
                        Width="514px">
                        <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
                        <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                        <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
        <br />
                   <asp:GridView ID="GDV" runat="server" AutoGenerateColumns="False" BackColor="#DEBA84"
            BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2"
            Height="8px" Width="518px" ShowFooter="True">
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <Columns>
                <asp:BoundField DataField="SalesNo" HeaderText="SalesNo" />
                <asp:TemplateField HeaderText="Box #">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("PackBox") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("PackBox") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Qty" HeaderText="Qty" />
                <asp:CommandField ButtonType="Button" ShowSelectButton="True" />
            </Columns>
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
                </td>
                <td style="width: 19595700px; height: 445px" valign="top">
                </td>
                <td style="width: 460px;" valign="top" rowspan="2">
        <asp:GridView ID="GridView1" runat="server" Width="484px" AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2">
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" />
            <Columns>
                <asp:BoundField DataField="PackBox" HeaderText="Box #" />
                <asp:BoundField DataField="ElephantSN" HeaderText="Elephant SN" />
            </Columns>
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 19595700px; height: 532px">
                </td>
            </tr>
        </table>
       </div>
    </form>
</body>
</html>
