<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NCRupload.aspx.vb" Inherits="NCRupload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Upload NCR</title>
</head>
<body background="Image/ob02.jpg">
    <form id="form1" runat="server">
        <asp:FileUpload ID="FileUpload2" runat="server" /><br />
        <asp:FileUpload ID="FileUpload3" runat="server" /><br />
        <asp:FileUpload ID="FileUpload4" runat="server" /><br />
        <asp:FileUpload ID="FileUpload5" runat="server" Width="237px" /><br />
        <asp:Button ID="btmUpload" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="Blue"
            Text="Upload" Width="74px" />
    </form>
</body>
</html>
