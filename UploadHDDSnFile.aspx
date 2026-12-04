<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UploadHDDSnFile.aspx.vb" Inherits="UploadHDDSnFile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Upload SN File</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        &nbsp;</div>
        &nbsp;&nbsp;
        <table>
            <tr>
                <td style="width: 151px; height: 58px">
                    <img src="Image/logo.gif" /></td>
                <td align="center" colspan="3" style="font-weight: bold; font-size: 20pt; color: royalblue;
                    height: 58px">
                    UPLOAD HDD SN FILE TO SERVER</td>
            </tr>
            <tr>
                <td style="width: 151px">
                    <asp:Label ID="Label1" runat="server" Text="HDD SN File" Width="158px"></asp:Label></td>
                <td colspan="3">
                    <asp:FileUpload ID="FileUpload1" runat="server" Font-Size="Small" Height="22px" Width="697px" /></td>
            </tr>
            <tr>
                <td style="width: 151px">
                </td>
                <td style="width: 100px">
                </td>
                <td style="width: 100px">
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="69px" /></td>
                <td style="width: 388px">
                </td>
            </tr>
        </table>
        <asp:Label ID="lblErr2" runat="server" Width="858px" Height="26px"></asp:Label>
    </form>
</body>
</html>
