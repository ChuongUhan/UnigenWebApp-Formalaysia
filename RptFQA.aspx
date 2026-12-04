<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptFQA.aspx.vb" Inherits="RptFQA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FQA RPT</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp; &nbsp;
        <asp:DetailsView ID="DetailsView1" runat="server" CellPadding="4"
            Height="108px" Width="565px" ForeColor="#333333" GridLines="None" BorderColor="Blue" BorderStyle="Dashed" BorderWidth="1px">
            <FooterStyle BackColor="#1C5E55" ForeColor="White" Font-Bold="True" />
            <RowStyle BackColor="#E3EAEB" />
            <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
            <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <EditRowStyle BackColor="#7C6F57" />
            <CommandRowStyle BackColor="#C5BBAF" Font-Bold="True" />
            <FieldHeaderStyle BackColor="#D0D0D0" Font-Bold="True" />
            <AlternatingRowStyle BackColor="White" />
        </asp:DetailsView>
    
    </div>
        <asp:GridView ID="gvFQACrossTab" runat="server" BackColor="White" BorderColor="Blue"
            BorderStyle="Dashed" BorderWidth="1px" CellPadding="4" Width="565px">
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <RowStyle BackColor="White" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
        </asp:GridView>
    </form>
</body>
</html>
