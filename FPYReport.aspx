<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FPYReport.aspx.vb" Inherits="FPYReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        Assembly #:
        <asp:DropDownList ID="ddlCustomer" runat="server" Width="296px">
        </asp:DropDownList>&nbsp;
        WO:<asp:TextBox ID="TextBox1" runat="server" Width="128px"></asp:TextBox>
        <asp:Calendar ID="Calendar1" style="position:absolute; left: 920px; top: 8px;" runat="server" DayNameFormat="Shortest" Height="72px" ShowGridLines="True"></asp:Calendar><asp:Calendar ID="Calendar2" style="position:absolute; left: 1200px; top: 8px;" runat="server" DayNameFormat="Shortest" Height="72px" ShowGridLines="True" Width="200px">
        </asp:Calendar>
        <asp:DropDownList ID="DropDownList1" runat="server" Width="128px">
        </asp:DropDownList></div>
     
    </form>
</body>
</html>
