<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FATransactionReturn.aspx.vb" Inherits="FATransactionReturn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA Return</title>
</head>
<body style="font-size: 13pt; color: black; background-image: url(Image/Back07.gif);" >
    <form id="form1" runat="server">
    <div>
        <br />
             
          <a href="DataHome.aspx">Home</a>
        <table border="0" style="border-right: #3333cc 1px dashed; border-top: #3333cc 1px dashed;
            font-size: 16px; vertical-align: middle; border-left: #3333cc 1px dashed; width: 614px;
            color: black; border-bottom: #3333cc 1px dashed; font-style: normal">
            <tr>
                <td align="left" rowspan="3" style="width: 161px">
                    <img src="Image/logo.gif" style="width: 136px; height: 62px" /></td>
                <td align="left" colspan="4" style="height: 24px">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4" style="font-weight: bold; font-size: 24px; height: 24px">
                    <asp:Label ID="lblTransferLog" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="4" style="height: 7px">
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 161px; height: 24px">
                    Return To</td>
                <td align="left" colspan="4" style="height: 24px">
                    <asp:Label ID="lblTo" runat="server" Height="21px" Width="319px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" style="width: 161px; height: 24px">
                    Sender</td>
                <td align="left" colspan="2" style="height: 24px">
                    <asp:Label ID="lblSender" runat="server" Height="21px" Width="156px"></asp:Label></td>
                <td align="left" style="width: 34688px; height: 24px">
                    Received Date</td>
                <td align="left" style="width: 1279px; height: 24px">
                    <asp:Label ID="lblDate" runat="server" Width="45px"></asp:Label></td>
            </tr>
            <tr style="color: #000000">
                <td align="left" style="width: 161px; height: 24px">
                    Recipient</td>
                <td align="left" style="width: 729px; height: 24px">
                    <asp:Label ID="lblRecipient" runat="server" Height="21px" Width="115px"></asp:Label></td>
                <td align="left" style="width: 18679px; height: 24px">
                </td>
                <td align="left" style="width: 34688px; height: 24px">
                    Assembly #</td>
                <td align="left" style="width: 1279px; height: 24px">
                    <asp:TextBox ID="txtAssy" runat="server" Width="172px"></asp:TextBox></td>
            </tr>
            <tr style="color: #000000">
                <td align="left" style="width: 161px; height: 24px">
                    Shift</td>
                <td align="left" style="width: 729px; height: 24px">
                    <asp:DropDownList ID="ddlShift" runat="server" Width="115px">
                    </asp:DropDownList></td>
                <td align="left" style="width: 18679px; height: 24px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                        ErrorMessage="Please select your shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                <td align="left" style="width: 34688px; height: 24px">
                    WO#/RMA</td>
                <td align="left" style="width: 1279px; height: 24px">
                    <asp:TextBox ID="txtWo" runat="server" Width="98px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                        ErrorMessage="WO#/RMA# Missing">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td align="left" style="width: 161px; height: 24px">
                    Original BatchID</td>
                <td align="left" style="width: 729px; height: 24px">
                    <asp:TextBox ID="txtBatchID" runat="server" Width="109px"></asp:TextBox></td>
                <td align="left" style="width: 18679px; height: 24px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                        ErrorMessage="Missing Original BatchID">*</asp:RequiredFieldValidator></td>
                <td align="left" style="width: 34688px; height: 24px">
                </td>
                <td align="left" style="width: 1279px; height: 24px">
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 161px; height: 17px">
                    Return Qty</td>
                <td align="left" style="width: 729px; height: 17px">
                    <asp:TextBox ID="txtReturnQty" runat="server" Width="90px"></asp:TextBox></td>
                <td align="left" style="width: 18679px; height: 17px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtReturnQty"
                        ErrorMessage="Missing Received Qty">*</asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtReturnQty"
                        ErrorMessage="Qty has to be Integer" Height="1px" Operator="DataTypeCheck" Type="Integer"
                        Width="1px">*</asp:CompareValidator></td>
                <td align="left" style="width: 34688px; height: 17px">
                </td>
                <td align="left" style="width: 1279px; height: 17px">
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 161px; height: 23px">
                    Comments</td>
                <td align="left" colspan="4" style="height: 23px">
                    <asp:TextBox ID="txtComments" runat="server" Width="380px"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="left" colspan="5" style="height: 18px">
                                        <asp:Label ID="lblErr" runat="server" ForeColor="Red" Height="28px" Width="623px"></asp:Label></td>
            </tr>
            <tr>
                <td align="center" colspan="5" style="height: 14px">
                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                        Height="27px" Text="Submit" Width="89px" />&nbsp;</td>
            </tr>
        </table>
    
    </div>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" Height="45px" ShowMessageBox="True"
            ShowSummary="False" Width="308px" />
    </form>
</body>
</html>
