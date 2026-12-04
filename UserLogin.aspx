<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UserLogin.aspx.vb" Inherits="Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Login</title>
</head>
<body  background="Image/Back07.gif">
    <form id="form1" runat="server">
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
                &nbsp;</center>
            <center>
                &nbsp;</center>
            <center>
                &nbsp;</center>
            <center>
                    <table border="0" style="width: 304px; height: 147px; border-right: #0033ff thin dashed; border-top: #0033ff thin dashed; border-left: #0033ff thin dashed; border-bottom: #0033ff thin dashed;">
                        <tr>
                            <td colspan="2" style="height: 15px">
                                <img src="Image/logo.gif" /></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-size: 25px; color: #3366cc; height: 23px">
                                <asp:Label ID="lblUsertype" runat="server" Width="289px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="right" style="width: 268px; height: 22px">
                                UserID</td>
                            <td align="left" style="width: 295px; height: 22px">
                                <asp:TextBox ID="txtUserID" runat="server" Width="112px" TextMode="Password"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 21px">
                                <asp:Label ID="lblErr" runat="server" Font-Size="Medium" ForeColor="Red" Width="270px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2" style="height: 28px">
                                <asp:Button ID="btnlogin" runat="server" Text="login" Width="104px" /></td>
                        </tr>
                    </table>
                &nbsp;<center>
                    &nbsp;</center>
            </center>
        </center>
    
    </div>
    </form>
</body>
</html>
