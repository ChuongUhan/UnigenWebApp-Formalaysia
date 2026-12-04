<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QcUserLoginSN.aspx.vb" Inherits="QcUserLoginSN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div style="z-index: 102; left: 12px; width: 57px; position: absolute; top: 20px;
                height: 18px">
                <asp:Button ID="btnHome" runat="server" Text="Home" />
            </div>
            <center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    <asp:Label ID="lblUsetype" runat="server" Text="Label" Width="184px"></asp:Label>&nbsp;</center>
                <center>
                    &nbsp;<center>
                        <table border="0" style="width: 323px; height: 352px; background-color: #99ccff">
                            <tr>
                                <td colspan="2">
                                    <img src="Image/logo.gif" /></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="font-size: 30px; color: #3366cc; height: 15px">
                                    <asp:Label ID="lblUsertype" runat="server" Width="289px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 268px; height: 22px">
                                    UserID</td>
                                <td align="left" style="width: 295px; height: 22px">
                                    <asp:TextBox ID="txtUserID" runat="server" Width="94px"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblErr" runat="server" Font-Size="Medium" ForeColor="Red" Width="270px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 268px; height: 9px">
                                </td>
                                <td align="left" style="width: 295px; height: 9px">
                                    <asp:Button ID="btnlogin" runat="server" Text="login" Width="104px" /></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 268px; height: 28px">
                                    <asp:Label ID="lblWo" runat="server" Text="WO" Width="84px"></asp:Label></td>
                                <td align="left" style="width: 295px; height: 28px">
                                    <asp:TextBox ID="txtSN" runat="server" Width="95px" AutoCompleteType="Disabled"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 268px; height: 28px">
                                </td>
                                <td align="left" style="width: 295px; height: 28px">
                                    <asp:Button ID="btnSubmit" runat="server" Text="GO" Width="101px" /></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="height: 25px">
                                    <asp:Label ID="lblErr2" runat="server" Width="272px"></asp:Label></td>
                            </tr>
                        </table>
                    </center>
                </center>
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
