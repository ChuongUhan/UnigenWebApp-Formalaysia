<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default6.aspx.vb" Inherits="_Default6" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div >
        <asp:Menu ID="Menu1" runat="server" DataSourceID="SiteMapDataSource1" Orientation="Horizontal"
            StaticDisplayLevels="3" BackColor="#FFFBD6" DynamicHorizontalOffset="2" DynamicTopSeparatorImageUrl="~/Image/MR_spacer[1].png" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#990000" StaticSubMenuIndent="10px" DynamicVerticalOffset="2" MaximumDynamicDisplayLevels="2">
            <StaticSelectedStyle BackColor="White" Font-Bold="True" Font-Italic="False" ForeColor="DarkOrchid" />
            <StaticMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" Font-Size="Medium" />
            <DynamicHoverStyle BackColor="#990000" ForeColor="MediumBlue" />
            <DynamicMenuStyle BackColor="#FFFBD6" />
            <DynamicSelectedStyle BackColor="#FFCC66" />
            <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" Font-Size="Medium" />
            <StaticHoverStyle BackColor="#990000" ForeColor="Blue" />
        </asp:Menu>
           <asp:SiteMapDataSource ID="SiteMapDataSource1" runat="server" />
       </div>
    </form>
</body>
</html>
