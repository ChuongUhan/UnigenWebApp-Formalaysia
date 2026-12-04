<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QcUserLogin.aspx.vb" Inherits="WoDataEnter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QC login</title>
    
  

    
    
</head>
<body background="Image/Back07.gif" > 
    <form id="form1" runat="server">
   
    
    
    
    
    
   <center>
       &nbsp;</center>
        <center>
            &nbsp;
            <div style="z-index: 101; left: 12px; width: 57px; position: absolute; top: 20px;
                height: 18px">
                <asp:Button ID="btnHome" runat="server" Text="Home" ValidationGroup="home" /></div>
        </center>
        <center>
            &nbsp;</center>
        <center>
      
        <table border="0" style="width: 323px; height: 352px; border-right: #0066cc thin dashed; border-top: #0066cc thin dashed; border-left: #0066cc thin dashed; border-bottom: #0066cc thin dashed;">
            <tr>
                <td colspan="2">
                    <img src="Image/logo.gif" /></td>
            </tr>
            <tr>
                <td colspan="2" style="font-size: 20px; color: #3366cc; height: 14px">
                    <asp:Label ID="lblUsetype" runat="server" Width="225px"></asp:Label></td>
            </tr>
            <tr>
                <td style="height: 22px; width: 268px;" align="right">
                    UserID</td>
                <td style="width: 269px; height: 22px;" align="left">
                <asp:TextBox ID="txtUserID" runat="server" Width="104px" TextMode="Password"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2" style="height: 12px">
                <asp:Label ID="lblErr" runat="server" Width="270px" ForeColor="Red" Font-Size="Medium"></asp:Label></td>
            </tr>
            <tr>
                <td align="right" style="width: 268px; height: 6px">
                </td>
                <td align="left" style="width: 269px; height: 6px">
                    <asp:Button ID="btnlogin" runat="server" Text="login" Width="112px" /></td>
            </tr>
            <tr>
                <td style="width: 268px; height: 28px;" align="right">
                    <asp:Label ID="lblWo" runat="server" Text="WO" Width="84px"></asp:Label></td>
                <td style="width: 269px; height: 28px;" align="left">
                    <asp:TextBox ID="txtWo" runat="server" Width="105px"  AutoCompleteType="Disabled"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right" style="width: 268px; height: 7px">
                    <asp:Label ID="lblPCBSide" runat="server" Text="PCB Side" Width="88px"></asp:Label></td>
                <td align="left" style="width: 269px; height: 7px">
                    <asp:DropDownList ID="ddlSide" runat="server" Width="112px" AutoPostBack="True">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlSide"
                        ErrorMessage="RequiredFieldValidator" InitialValue="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td align="right" style="width: 268px; height: 7px">
                </td>
                <td align="left" style="width: 269px; height: 7px">
                    <asp:Button ID="btnSubmit" runat="server" Text="GO" Width="111px" /></td>
            </tr>
            <tr>
                <td colspan="2" style="height: 6px">
                    <asp:Label ID="lblErr2" runat="server" Width="272px"></asp:Label></td>
            </tr>
        </table>
         </center>
    </form>
</body>
</html>
