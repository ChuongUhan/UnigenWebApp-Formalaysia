<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Testinglogin.aspx.vb" Inherits="Testinglogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Test User Login</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
                <center>
                    &nbsp;</center>
        <center>
            <asp:Button ID="btnHome" runat="server" Text="Home" /></center>
        <center>
            &nbsp;&nbsp;&nbsp;&nbsp;
            <table border="0" style="width: 323px; height: 352px; border-right: #0066cc thin dashed; border-top: #0066cc thin dashed; border-left: #0066cc thin dashed; border-bottom: #0066cc thin dashed;">
                <tr>
                    <td colspan="4" style="height: 41px" align="center">
                        &nbsp;<img src="Image/logo.gif" /></td>
                </tr>
                <tr>
                    <td colspan="4" style="font-size: 20px; color: #3366cc; height: 14px">
                        <asp:Label ID="lblUsetype" runat="server" Width="225px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="right" style="width: 603px; height: 22px">
                        <asp:Label ID="lblUser" runat="server" Text="UserID"></asp:Label></td>
                    <td align="left" style="width: 323px; height: 22px">
                        <asp:TextBox ID="txtUserID" runat="server" Width="111px" TextMode="Password"></asp:TextBox></td>
                    <td align="left" style="width: 269px; height: 22px">
                        <asp:Button ID="btnlogin" runat="server" Text="login" Width="101px" /></td>
                    <td align="left" style="width: 461px; height: 22px">
                        </td>
                </tr>
                <tr>
                    <td colspan="3" style="height: 12px" align="center">
                        <asp:Label ID="lblErr" runat="server" Font-Size="Medium" ForeColor="Red" Width="186px"></asp:Label></td>
                    <td colspan="1" style="width: 461px; height: 12px">
                        </td>
                </tr>
                <tr>
                    <td align="center" colspan="1" style="height: 6px">
                        <asp:Label ID="lblWo" runat="server" Text="WO" Width="84px"></asp:Label></td>
                    <td align="left" colspan="2" style="height: 6px">
                        <asp:TextBox ID="txtWo" runat="server" Width="108px" AutoCompleteType="Disabled"></asp:TextBox></td>
                    <td align="left" style="width: 461px; height: 6px">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="1" style="height: 6px">
                        <asp:Label ID="lblReceivedFrom" runat="server" Text="Received From " Width="96px"></asp:Label></td>
                    <td align="left" style="height: 6px" colspan="2">
                        <asp:DropDownList ID="ddlBoardFrom" runat="server" AutoPostBack="True" Width="114px">
                            <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                            <asp:ListItem Value="1">QC</asp:ListItem>
                            <asp:ListItem Value="2">FA lab</asp:ListItem>
                            <asp:ListItem Value="3">Rework</asp:ListItem>
                            <asp:ListItem Value="4">Engineer</asp:ListItem>
                        </asp:DropDownList>
                        </td>
                    <td align="left" style="width: 461px; height: 6px">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlBoardFrom"
                            ErrorMessage="RequiredFieldValidator" InitialValue="0">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="center" colspan="1" style="height: 6px">
                        <asp:Label ID="lblTestType" runat="server" Text="Testing Type" Width="95px"></asp:Label></td>
                    <td align="left" colspan="2" style="height: 6px">
                        <asp:DropDownList ID="ddlTestType" runat="server" Width="114px">
                        </asp:DropDownList></td>
                    <td align="left" style="width: 461px; height: 6px">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlTestType"
                            ErrorMessage="RequiredFieldValidator" InitialValue="0">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="center" colspan="1" style="height: 6px">
                        <asp:Label ID="lblSubBatchID" runat="server" Text="SubBatch ID" Width="96px"></asp:Label></td>
                    <td align="left" colspan="2" style="height: 6px">
                        <asp:TextBox ID="txtSubBatchID" runat="server" Width="111px"></asp:TextBox>
                        </td>
                    <td align="left" style="width: 461px; height: 6px">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtSubBatchID"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="center" style="height: 28px" colspan="4">
                        <asp:Label ID="lblErr2" runat="server" Width="216px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" style="height: 7px" colspan="4">
                        &nbsp;<asp:Button ID="btnSubmit" runat="server" Text="GO" Width="106px" />&nbsp;</td>
                </tr>
            </table>
        </center>
    
    </div>
    </form>
</body>
</html>
