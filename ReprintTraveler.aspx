<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ReprintTraveler.aspx.vb" Inherits="ReprintTraveler" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label1" runat="server" Text="WO#" Width="43px"></asp:Label>
        <asp:TextBox ID="txtWO" runat="server"></asp:TextBox>
        <asp:Button ID="btnget" runat="server" Text="Get Traveler" Width="129px" /></div>
    </form>
</body>
</html>
