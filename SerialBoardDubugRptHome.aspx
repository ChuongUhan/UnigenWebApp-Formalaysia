<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SerialBoardDubugRptHome.aspx.vb" Inherits="SerialBoardDubugRptHome" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div style="clear: left">
       <h1 style="color: #3333ff"> Search SN Board Debug Info
       </h1>
        <asp:BulletedList ID="BulletedList1" runat="server" BulletStyle="UpperAlpha" DisplayMode="LinkButton" OnClick="BulletedList1_Click" BorderColor="Transparent" BorderWidth="1px">
            <asp:ListItem Value="1">WO</asp:ListItem>
            <asp:ListItem Value="2">BatchID</asp:ListItem>
            <asp:ListItem Value="3">SN</asp:ListItem>
            <asp:ListItem Value="4">Received Date</asp:ListItem>
            <asp:ListItem Value="5">Debug Summary</asp:ListItem>
        </asp:BulletedList>
        </div>
    </form>
</body>
</html>
