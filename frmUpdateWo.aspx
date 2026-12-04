<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmUpdateWo.aspx.vb" Inherits="frmUpdateWo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Update Wo Qty</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        &nbsp;
    
        <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" Text="Home" />
    
    </div>
    <center>
   
        <table border="0" style="width: 262px; height: 96px; border-right: #3366ff thin dashed; border-top: #3366ff thin dashed; border-left: #3366ff thin dashed; border-bottom: #3366ff thin dashed;" >
            <tr>
                <td colspan="3">
                    Update QTY for given WO#</td>
            </tr>
            <tr>
                <td style="width: 64px">
                    <asp:Label ID="Label1" runat="server" Height="21px" Text="WO" Width="110px"></asp:Label></td>
                <td style="width: 92px">
                    <asp:TextBox ID="txtWO" runat="server" Width="129px"></asp:TextBox></td>
                <td style="width: 5720px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO"
                        ErrorMessage="Missing WO#" ValidationGroup="update">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 64px; height: 26px">
                    <asp:Label ID="lblQTY" runat="server" Height="23px" Text="QTY" Width="108px"></asp:Label></td>
                <td style="width: 92px; height: 26px">
                    <asp:TextBox ID="txtQty" runat="server" Height="16px" Width="130px"></asp:TextBox></td>
                <td style="width: 5720px; height: 26px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtQty"
                        ErrorMessage="Missing Qty" ValidationGroup="update">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 64px; height: 13px">
                </td>
                <td style="width: 92px; height: 13px">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" Width="120px" ValidationGroup="update" /></td>
                <td style="width: 5720px; height: 13px">
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtQty"
                        ErrorMessage="Interger required" Operator="DataTypeCheck" Type="Integer" ValidationGroup="update">*</asp:CompareValidator></td>
            </tr>
        </table>
       
     
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="update" />
          </center>
    </form>
</body>
</html>
