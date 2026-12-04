<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ReworkLog.aspx.vb" Inherits="ReworkLog" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Rework log</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <div>
                    <div>
                        <center>
                            <div>
                                <div>
                                    <div>
                                        <center>
                                            <table border="1" style="width: 614px">
                                                <tr>
                                                    <td align="left" rowspan="3" style="font-size: 12px; width: 6014px; ">
                                                        <img src="Image/logo.gif" /></td>
                                                    <td align="left" colspan="4" style="font-size: 12px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" colspan="4" style="font-weight: bold; font-size: 24px; height: 24px;
                                                        ">
                                                        Rework Log</td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4" style="font-size: 12px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                                        Received From
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 653px; height: 24px; ">
                                                        <asp:Label ID="lblFrom" runat="server" Width="104px"></asp:Label></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 24px; ">
                                                        <asp:Label ID="lblDate" runat="server" Width="103px"></asp:Label></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                                        User</td>
                                                    <td align="left" style="font-size: 12px; width: 653px; height: 24px; ">
                                                        <asp:Label ID="lblUser" runat="server" Width="182px"></asp:Label></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; height: 24px; ">
                                                        Reveived Date</td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 24px; ">
                                                        <asp:TextBox ID="txtDate" runat="server" Width="100px"></asp:TextBox></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtDate"
                                                            ErrorMessage="Reveived date format incorrect" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator></td>
                                                </tr>
                                                <tr style="color: #000000">
                                                    <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                                        Wo# / RMA#</td>
                                                    <td align="left" style="font-size: 12px; width: 653px; height: 24px; ">
                                                        <asp:TextBox ID="txtWo" runat="server" Width="177px"></asp:TextBox></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 24px; ">
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                                            ErrorMessage="WO#/RMA# Missing">*</asp:RequiredFieldValidator></td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; color: #000000; height: 24px;
                                                        ">
                                                        Shift</td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 24px; ">
                                                        <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                                            <asp:ListItem Value="0">Select one</asp:ListItem>
                                                            <asp:ListItem Value="1">Day</asp:ListItem>
                                                            <asp:ListItem Value="2">Swing</asp:ListItem>
                                                            <asp:ListItem Value="3">Grave</asp:ListItem>
                                                        </asp:DropDownList></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                                            ErrorMessage="Please select your shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                                        Assembly #</td>
                                                    <td align="left" style="font-size: 12px; width: 653px; height: 24px; ">
                                                        <asp:TextBox ID="txtAssy" runat="server" Width="177px"></asp:TextBox></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 24px; ">
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtAssy"
                                                            ErrorMessage="Assembly# Missing">*</asp:RequiredFieldValidator></td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; height: 24px; ">
                                                        Supervisor</td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 24px; ">
                                                        <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="font-size: 12px; width: 6014px; height: 23px; ">
                                                        Received&nbsp; Brd Qty</td>
                                                    <td align="left" style="font-size: 12px; width: 653px; height: 23px; ">
                                                        <asp:TextBox ID="txtReceivingQty" runat="server" Width="90px">0</asp:TextBox>
                                                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtReceivingQty"
                                                            ErrorMessage="Qty has to be Integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 23px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; height: 23px; ">
                                                        SubBatchID</td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 23px; ">
                                                        <asp:TextBox ID="txtBatchID" runat="server" ReadOnly="True" Width="98px"></asp:TextBox></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 23px; ">
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                                                            ErrorMessage="Please Click Get BatchID, and write down ID on the traveler">*</asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="2" style="font-size: 12px; height: 24px; ">
                                                        &nbsp;
                                                        <asp:Label ID="lblErr" runat="server" Width="339px"></asp:Label></td>
                                                    <td align="left" style="font-size: 12px; width: 1108px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 26278px; height: 24px; ">
                                                    </td>
                                                    <td align="left" style="font-size: 12px; width: 1293px; height: 24px; ">
                                                        <asp:Button ID="btnGetSubBatchID" runat="server" Text="Get BatchID" ValidationGroup="batch"
                                                            Width="88px" /></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="5" style="font-size: 12px; height: 24px; ">
                                                        <asp:TextBox ID="txtComments" runat="server" Width="617px"></asp:TextBox></td>
                                                    <td align="left" style="font-size: 12px; width: 679px; height: 24px; ">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" colspan="6" style="font-size: 12px; height: 24px; ">
                                                        <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                                            Text="Submit" Width="112px" />&nbsp;</td>
                                                </tr>
                                            </table>
                                        </center>
                                    </div>
                                    <br />
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                        ShowSummary="False" />
                                </div>
                            </div>
                        </center>
                    </div>
                </div>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
