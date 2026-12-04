<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WeeklyQualityRpt1.aspx.vb" Inherits="WeeklyQualityRpt1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Weekly Quality</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <asp:Button ID="btnHome" runat="server" Text="Home" />
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
            <center>
                <table border="0" style="width: 750px; height: 284px">
                    <tr>
                        <td colspan="2" rowspan="3" style="width: 149px">
                            <img src="Image/logo.gif" /></td>
                        <td colspan="8" style="font-weight: bold; font-size: 20px; vertical-align: middle;
                            color: #ccccff; font-family: Arial; height: 50px; text-align: center" valign="middle">
                            &nbsp;<asp:Label ID="lblCheckPoint" runat="server" BorderColor="White" ForeColor="#0000C0"
                                Height="27px" Width="397px"></asp:Label></td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                        <td style="width: 47px; color: #0000c0; height: 16px">
                        </td>
                        <td style="width: 47px; color: #0000c0; height: 16px">
                        </td>
                        <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                            From
                        </td>
                        <td style="width: auto; color: #0000c0; height: 16px" valign="middle">
                            <asp:Label ID="lblStart" runat="server" ForeColor="#0000C0" Text="Label" Width="152px"></asp:Label></td>
                        <td colspan="2" style="width: 47px; color: #0000c0; height: 16px">
                            To
                        </td>
                        <td style="width: auto; color: #ccccff; height: 16px" valign="middle">
                            <asp:Label ID="lblEnd" runat="server" ForeColor="#0000C0" Height="12px" Text="Label"
                                Width="163px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="10" rowspan="1" style="height: 6px">
                            <asp:Label ID="Label1" runat="server" BackColor="#C0C0FF" Height="2px" Width="730px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="10" rowspan="3" style="height: 300px">
                            <asp:ImageButton ID="ImageButton1" runat="server" Height="300px" Width="750px" /></td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                        <td align="center" colspan="10" style="color: #0000c0">
                            Weekly Work Yield&nbsp; Distribution</td>
                    </tr>
                    <tr>
                        <td colspan="10" style="height: 80px" valign="top">
                            <asp:GridView ID="gvQualiySummary" runat="server" AutoGenerateColumns="False"
                                BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px"
                                CellPadding="4" Width="745px" Font-Size="Small">
                                <Columns>
                                    <asp:TemplateField HeaderText="ProcessID" Visible="False">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="WO">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="" Text='<%# Eval("WO") %>'></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="AssemblyNO" HeaderText="Assembly NO" />
                                    <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                                    <asp:BoundField DataField="YWEEK" HeaderText="YWeek" />
                                    <asp:BoundField DataField="KitQty" HeaderText="Kit Qty" />
                                    <asp:TemplateField HeaderText="Yield">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="PassQty" HeaderText="Pass Qty" />
                                    <asp:BoundField DataField="FailQty" HeaderText="Failed Qty" />
                                    <asp:BoundField DataField="SDate" HeaderText="SDate" Visible="False" />
                                    <asp:BoundField DataField="EDate" HeaderText="EDate" Visible="False" />
                                </Columns>
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <RowStyle BackColor="White" ForeColor="#003399" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
