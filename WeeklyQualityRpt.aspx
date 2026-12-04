<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WeeklyQualityRpt.aspx.vb" Inherits="WeeklyQualityRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Week Quality</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <asp:Button ID="btnHome" runat="server" Text="Home" />
                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
                <center>
                    <table border="1" style="width: 750px; height: 284px">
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
                                <asp:Image ID="WeeklyDefectBarImage" runat="server" Height="300px" Width="750px" /></td>
                        </tr>
                        <tr>
                        </tr>
                        <tr>
                        </tr>
                        <tr>
                            <td align="center" colspan="10" style="color: #0000c0">
                                Weekly Defects&nbsp; Distribution</td>
                        </tr>
                        <tr>
                            <td colspan="10" style="height: 80px" valign="top">
                               <asp:GridView ID="GvWeekCrosstab" runat="server" BackColor="White" BorderColor="#CCCCCC"
                                    BorderStyle="None" BorderWidth="1px" CellPadding="3" Height="87px" Width="750px" Font-Size="Small">
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <RowStyle ForeColor="#000066" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
