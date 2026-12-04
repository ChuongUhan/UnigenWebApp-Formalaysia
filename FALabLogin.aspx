<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FALabLogin.aspx.vb" Inherits="FALabLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <center>
                <div style="z-index: 101; left: 12px; width: 57px; position: absolute; top: 20px;
                    height: 18px">
                <asp:Button ID="btnHome" runat="server" Text="Home" /></div>
            </center>
            <center>
                &nbsp;</center>
            <center>
                &nbsp; &nbsp;&nbsp;
                <table border="0" style="width: 289px; height: 133px; border-right: #0066cc thin dashed; border-top: #0066cc thin dashed; border-left: #0066cc thin dashed; border-bottom: #0066cc thin dashed;">
                    <tr>
                        <td colspan="4" style="font-size: 20px; color: #3366cc; height: 12px" align="center">
                            <img src="Image/logo.gif" /></td>
                    </tr>
                    <tr>
                        <td colspan="4" style="font-size: 20px; color: #3366cc; height: 6px">
                            <asp:Label ID="lblUsetype" runat="server" Width="225px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 603px; height: 22px">
                            <asp:Label ID="lblUser" runat="server" Text="UserID"></asp:Label></td>
                        <td align="left" style="width: 323px; height: 22px">
                            <asp:TextBox ID="txtUserID" runat="server" Width="111px" TextMode="Password"></asp:TextBox></td>
                        <td align="left" style="width: 269px; height: 22px">
                            <asp:Button ID="btnlogin" runat="server" Text="login" Width="101px" /></td>
                        <td align="left" style="width: 461px; height: 22px">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="3" style="height: 12px">
                            <asp:Label ID="lblErr" runat="server" Font-Size="Medium" ForeColor="Red" Width="186px"></asp:Label></td>
                        <td colspan="1" style="width: 461px; height: 12px">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="1" style="height: 6px">
                            <asp:Label ID="lblReceivedFrom" runat="server" Text="Received From " Width="96px"></asp:Label></td>
                        <td align="left" colspan="2" style="height: 6px">
                            <asp:DropDownList ID="ddlBoardFrom" runat="server" Width="197px">
                            </asp:DropDownList>
                        </td>
                        <td align="left" style="width: 461px; height: 6px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlBoardFrom"
                                ErrorMessage="RequiredFieldValidator" InitialValue="0">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4" style="height: 4px">
                            &nbsp;<asp:Button ID="btnSubmit" runat="server" Text="GO" Width="106px" />&nbsp;</td>
                    </tr>
                </table>
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
