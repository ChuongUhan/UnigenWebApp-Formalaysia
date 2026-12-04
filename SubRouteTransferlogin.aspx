<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SubRouteTransferlogin.aspx.vb" Inherits="SubRouteTransferlogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Transaction between main/sub process login</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
           <table style="background-image: url(Image/Back07.gif);">
            <tr>
                <td style="width: 317px; height: 244px">
       
        <table >
            <tr>
                <td colspan="3">
                    PCBA With SN Transaction</td>
            </tr>
            <tr>
                <td style="width: 85px">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                    Sender ID</p>
                </td>
                <td style="width: 126px">
                    <input id="Password1" runat="server" type="password" /></td>
                <td style="width: 84px">
                    </td>
            </tr>
            <tr>
                <td style="width: 85px; height: 26px;">
                        Recipient ID</td>
                <td style="width: 126px; height: 26px;">
                    <input id="Password2" runat="server" type="password" /></td>
                <td style="width: 84px; height: 26px;">
                    </td>
            </tr>
            <tr>
                <td style="width: 85px">
                    <a href="DataHome.aspx">Home</a></td>
                <td style="width: 126px">
                    <asp:Button ID="btnlogin" runat="server" Text="login" Width="90px" ValidationGroup="0" CausesValidation="False" /></td>
                <td style="width: 84px">
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td style="width: 82px">
                    <asp:Label ID="lblFromProcess" runat="server" Text="From"></asp:Label></td>
                <td style="width: 196px">
        <asp:DropDownList ID="ddlFrom" runat="server" Width="190px">
        </asp:DropDownList></td>
                <td style="width: 27px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlFrom"
                        ErrorMessage="Please select one from from process" InitialValue="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 82px; height: 24px;">
                    <asp:Label ID="lblToProcess" runat="server" Text="To"></asp:Label></td>
                <td style="width: 196px; height: 24px;">
        <asp:DropDownList ID="ddlTo" runat="server" Width="190px">
        </asp:DropDownList></td>
                <td style="width: 27px; height: 24px;">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlTo"
                        ErrorMessage="Please select one from to process" InitialValue="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 82px">
                </td>
                <td style="width: 196px">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="88px" /></td>
                <td style="width: 27px">
                </td>
            </tr>
        </table>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
