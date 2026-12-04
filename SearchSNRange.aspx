<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SearchSNRange.aspx.vb" Inherits="SearchSNRange" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Sn Range</title>
</head >
<body  style="background-image: url(Image/Back07.gif)" >
    <form id="form1" runat="server">
    <div>
        &nbsp;WO: &nbsp;<input id="TxtWO" runat="server" type="text" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" Width="106px" />
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp; SN: &nbsp;&nbsp;
        <input id="TextSN" runat="server" type="text"  />
        <asp:Button ID="Button1" runat="server" Text="Search SN" Width="98px" /><br />
        <br />
        <asp:GridView ID="GridView1" runat="server" Height="1px" Width="791px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <RowStyle BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView><asp:GridView ID="GridView2" runat="server" Height="1px" Width="791px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <RowStyle BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
