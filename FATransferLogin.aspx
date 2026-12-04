<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FATransferLogin.aspx.vb" Inherits="FATransferLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FATransfer log longin</title>
</head>
<body style="font-size: 13pt; color: black; background-image: url(Image/Back07.gif);" >
    <form id="form1" runat="server">
    <div >
        <br />
        <br />
        &nbsp;<a href="DataHome.aspx">Home</a>&nbsp;<br />
    </div>
                    <table style="width: 447px; border-right: #330033 1px dashed; border-top: #330033 1px dashed; border-left: #330033 1px dashed; border-bottom: #330033 1px dashed;">
                        <tr>
                            <td colspan="3" style="width: 400px; height: 26px">
                Repair Center Receive and Return</td>
                        </tr>
                        <tr>
                            <td style="width: 222px; height: 26px">
                                Transaction Type</td>
                            <td colspan="2" style="font-size: 16pt; height: 26px">
                <asp:RadioButtonList ID="RadioButtonListTransactionType" runat="server" BorderColor="#8080FF" RepeatDirection="Horizontal"
                    Width="215px" AutoPostBack="True" Font-Bold="True" Font-Size="Large">
                    <asp:ListItem Value="1" Selected="True">Receive</asp:ListItem>
                    <asp:ListItem Value="2">Return</asp:ListItem>
                </asp:RadioButtonList></td>
                        </tr>
                        <tr>
                            <td style="width: 222px; height: 26px">
                                PCBA Ctrl</td>
                            <td colspan="2" style="font-size: 16pt; height: 26px">
                                <asp:RadioButtonList ID="RadioButtonList2" runat="server" Font-Bold="True" Font-Size="Large"
                                    RepeatDirection="Horizontal" Width="218px" AutoPostBack="True">
                                    <asp:ListItem Value="1">With SN</asp:ListItem>
                                    <asp:ListItem Selected="True" Value="0">Without SN</asp:ListItem>
                                </asp:RadioButtonList></td>
                        </tr>
                        <tr>
                            <td style="width: 222px; height: 26px;">
                                <p class="MsoNormal" style="margin: 0in 0in 0pt">
                                    Sender ID</p>
                            </td>
                            <td style="width: 148px; font-size: 16pt; height: 26px;">
                                <input id="Password1"  type="password" runat="server" /></td>
                            <td style="width: 103px; font-size: 16pt; height: 26px;">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 222px; height: 26px;">
                                Recipient ID</td>
                            <td style="width: 148px; height: 26px; font-size: 16pt;">
                                <input id="Password2"  type="password" runat="server" /></td>
                            <td style="width: 103px; height: 26px; font-size: 16pt;">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 222px; font-size: 16pt; height: 26px;">
                              </td>
                            <td style="width: 148px; font-size: 16pt; height: 26px;">
                                <asp:Button ID="btnlogin" runat="server" CausesValidation="False" Text="login" ValidationGroup="0"
                                    Width="90px" /></td>
                            <td style="width: 103px; font-size: 16pt; height: 26px;">
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: 16pt; width: 222px; height: 26px">
                                <asp:Label id="lblFromProcess" runat="server" Text="From" /></td>
                            <td colspan="2" style="font-size: 16pt; height: 26px">
                                <asp:DropDownList ID="ddlFrom" runat="server" Width="217px">
                                </asp:DropDownList></td>
                            <td style="font-size: 16pt; width: 148px; height: 26px">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlFrom"
                                    ErrorMessage='Please select one from "From" list' InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td style="font-size: 16pt; width: 222px; height: 26px">
                                <asp:Label ID="lblToProcess" runat="server" Text="To"></asp:Label></td>
                            <td colspan="2" style="font-size: 16pt; height: 26px">
                                <asp:DropDownList ID="ddlTo" runat="server" Width="217px">
                                </asp:DropDownList></td>
                            <td style="font-size: 16pt; width: 148px; height: 26px">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlTo"
                                    ErrorMessage='Please select one from "TO" list' InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td style="font-size: 16pt; width: 222px; height: 26px">
                            </td>
                            <td colspan="2" style="font-size: 16pt; height: 26px">
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="93px" ValidationGroup="Submit" /></td>
                            <td style="font-size: 16pt; width: 148px; height: 26px">
                            </td>
                        </tr>
                    </table>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Submit" />
    </form>
</body>
</html>
