<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HDDEraseDetail.aspx.vb" Inherits="HDDEraseDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>HDDEraseDetail</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        &nbsp;<asp:LinkButton ID="lbkBtn" runat="server" PostBackUrl="~/HDDHome.aspx">Home</asp:LinkButton>
        <asp:GridView ID="HDDGDVDetail" runat="server" BackColor="White" BorderColor="#CC9966"
            BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Small" Height="110px" Width="1157px">
            <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
            <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
            <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="#FFFFCC" />
            <RowStyle BackColor="White" ForeColor="#330099" />
        </asp:GridView>
    
    </div>
    </form>
</body>
</html>
