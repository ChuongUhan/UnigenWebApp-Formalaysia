<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FailureReceiving.aspx.vb" Inherits="FailureReceiving" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    
</head>
 
<body style="background-image: url(Image/Back07.gif);">

    <form id="form1" runat="server">
   
    <div>
       
           
                                  <table border="0" style="width: 614px; font-size: 16px; color: black; vertical-align: middle; font-style: normal; border-right: #3333cc 1px dashed; border-top: #3333cc 1px dashed; border-left: #3333cc 1px dashed; border-bottom: #3333cc 1px dashed;" >
                        <tr>
                            <td align="left" rowspan="3" style=" width: 161px; ">
                                <img src="Image/logo.gif" style="width: 136px; height: 62px" /></td>
                            <td align="left" colspan="4" style="height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="4" style="font-weight: bold; font-size: 24px; height: 24px;
                                ">
                                <asp:Label ID="lblTransferLog" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" colspan="4" style="height: 7px" >
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 161px; height: 24px; ">
                                Received From
                            </td>
                            <td align="left" style=" height: 24px; " colspan="4">
                                <asp:Label ID="lblFrom" runat="server" Width="319px" Height="21px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 161px; height: 24px; ">
                                Sender</td>
                            <td align="left" style=" height: 24px; " colspan="2">
                                <asp:Label ID="lblSender" runat="server" Width="156px" Height="21px"></asp:Label></td>
                            <td align="left" style=" width: 34688px; height: 24px; ">
                                Received Date</td>
                            <td align="left" style=" width: 1279px; height: 24px; ">
                                <asp:Label ID="lblDate" runat="server" Width="45px"></asp:Label></td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style=" width: 161px; height: 24px; ">
                                Recipient</td>
                            <td align="left" style=" width: 729px; height: 24px; ">
                                <asp:Label ID="lblRecipient" runat="server" Width="115px" Height="21px"></asp:Label></td>
                            <td align="left" style=" width: 18679px; height: 24px; ">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                    ErrorMessage="WO#/RMA# Missing">*</asp:RequiredFieldValidator></td>
                            <td align="left" style=" width: 34688px; height: 24px; ">
                                Assembly #</td>
                            <td align="left" style=" width: 1279px; height: 24px; ">
                                <asp:TextBox ID="txtAssy" runat="server" Width="172px"></asp:TextBox></td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style=" width: 161px; height: 24px">
                                Shift</td>
                            <td align="left" style=" width: 729px; height: 24px">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="115px">
                                </asp:DropDownList></td>
                            <td align="left" style=" width: 18679px; height: 24px">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Please select your shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                            <td align="left" style=" width: 34688px; height: 24px">
                                WO#/RMA</td>
                            <td align="left" style=" width: 1279px; height: 24px">
                                <asp:TextBox ID="txtWo" runat="server" Width="98px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="left" style=" width: 161px; height: 24px; ">
                                BatchID</td>
                            <td align="left" style=" width: 729px; height: 24px; ">
                                <asp:TextBox ID="txtBatchID" runat="server" ReadOnly="True" Width="109px"></asp:TextBox></td>
                            <td align="left" style=" width: 18679px; height: 24px; ">
                                </td>
                            <td align="left" style=" width: 34688px; height: 24px; ">
                                <asp:Button ID="btnGetSubBatchID" runat="server" Text="Get BatchID" Width="88px" ValidationGroup="batch" /></td>
                            <td align="left" style=" width: 1279px; height: 24px; ">
                                </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 161px; height: 17px">
                                Received Qty</td>
                            <td align="left" style="width: 729px; height: 17px">
                                <asp:TextBox ID="txtReceivingQty" runat="server" Width="90px"></asp:TextBox></td>
                            <td align="left" style="width: 18679px; height: 17px">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtReceivingQty"
                                    ErrorMessage="Missing Received Qty">*</asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtReceivingQty"
                                    ErrorMessage="Qty has to be Integer" Operator="DataTypeCheck" Type="Integer" Height="1px" Width="1px">*</asp:CompareValidator></td>
                            <td align="left" style="width: 34688px; height: 17px">
                            </td>
                            <td align="left" style="width: 1279px; height: 17px">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style=" width: 161px; height: 23px">
                                Comments</td>
                            <td align="left" colspan="4" style=" height: 23px">
                                <asp:TextBox ID="txtComments" runat="server" Width="380px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="left" colspan="5" style=" height: 18px; ">
                                &nbsp;
                                <asp:Label ID="lblErr" runat="server" Width="623px" Height="28px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="center" colspan="5" style=" height: 14px; ">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                    Text="Submit" Width="66px" Height="27px" />&nbsp;</td>
                        </tr>
                    </table>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                ShowSummary="False" Height="50px" Width="308px" />
                              
    
    </div>
    </form>
</body>
</html>
