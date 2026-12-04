<%@ Page Language="VB" AutoEventWireup="false" CodeFile="EnterNewWO.aspx.vb" Inherits="EnterNewWO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>New WO </title>
</head>
<body >
    <form id="form1" runat="server">
    <div>
        <div>
            <br />
            <br />
            <br />
            <br />
            <br />
            <center>
                <table style="width: 570px; background-color: #99ccff; font-size: 12px;" border=0>
                    <tr>
                        <td align="center" colspan="3" style="font-weight: bold; font-size: 25px; height: 31px">
                            New WO Entry</td>
                        <td align="center" colspan="1" style="font-weight: bold; font-size: 25px; width: 3px;
                            height: 31px">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; background-color: transparent">
                            Job #</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:TextBox ID="txtWO" runat="server" AutoPostBack="True" Width="211px"></asp:TextBox></td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO" ErrorMessage="Job # required">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; background-color: transparent">
                            Assembly #</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:DropDownList ID="ddlAssy" runat="server" AutoPostBack="True" Width="360px">
                            </asp:DropDownList></td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                        </td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; background-color: transparent; height: 28px;">
                            Assy. Description</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent; height: 28px;">
                            <asp:TextBox ID="txtDescription" runat="server" AutoPostBack="True" Width="351px"></asp:TextBox>
                        </td>
                        <td align="left" colspan="1" style="width: 3px; height: 28px; background-color: transparent">
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtDescription"
                                ErrorMessage="Assembly Description required">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; height: 23px; background-color: transparent">
                            Rev</td>
                        <td align="left" colspan="2" style="width: 276px; height: 23px; background-color: transparent">
                            <asp:Label ID="lblRev" runat="server" Text="Label" Width="222px"></asp:Label></td>
                        <td align="left" colspan="1" style="width: 3px; height: 23px; background-color: transparent">
                        </td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; background-color: transparent">
                            Qty</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:TextBox ID="txtQty" runat="server" AutoPostBack="True" Width="136px"></asp:TextBox>
                        </td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                            <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtQty"
                                ErrorMessage="Qty has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator><asp:RequiredFieldValidator
                                ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtQty" ErrorMessage="Qty required">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; background-color: transparent">
                            Customer</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:DropDownList ID="ddlCustomer" runat="server" Width="360px" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server"
                                ControlToValidate="ddlCustomer" ErrorMessage="Customer name required" InitialValue="0001">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000">
                        <td align="left" style="width: 3875px; background-color: transparent">
                            Class</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:DropDownList ID="ddlClass" runat="server" Width="143px">
                            </asp:DropDownList></td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                                ControlToValidate="ddlClass" ErrorMessage="Class required" InitialValue="8">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; background-color: transparent; height: 34px;">
                            Released &nbsp;Date(mm/dd/yy)</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent; height: 34px;">
                            <asp:TextBox ID="txtSdate" runat="server" AutoPostBack="True" Width="137px"></asp:TextBox>
                        </td>
                        <td align="left" colspan="1" style="width: 3px; height: 34px; background-color: transparent">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtSdate"
                                ErrorMessage="Released date required">*</asp:RequiredFieldValidator><asp:CompareValidator
                                ID="CompareValidator1" runat="server" ControlToValidate="txtSdate" ErrorMessage="Rleased date is in wrong format"
                                Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; height: 26px; background-color: transparent">
                            Due Date(mm/dd/yy)</td>
                        <td align="left" colspan="2" style="width: 276px; height: 26px; background-color: transparent">
                            <asp:TextBox ID="txtDueDate" runat="server" AutoPostBack="True" Width="137px"></asp:TextBox>
                        </td>
                        <td align="left" colspan="1" style="width: 3px; height: 26px; background-color: transparent">
                            <asp:CompareValidator
                                ID="CompareValidator2" runat="server" ControlToValidate="txtDueDate" ErrorMessage="Due date is in wrong format"
                                Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDueDate"
                                ErrorMessage="Due date required">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; background-color: transparent">
                            SN Control</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:DropDownList ID="ddlSnControl" runat="server" Width="140px">
                                <asp:ListItem Value="10">Select One</asp:ListItem>
                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                <asp:ListItem Value="0">No</asp:ListItem>
                            </asp:DropDownList></td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; background-color: transparent">
                            User Name</td>
                        <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                            <asp:TextBox ID="txtUser" runat="server" Width="135px"></asp:TextBox></td>
                        <td align="left" colspan="1" style="width: 3px; background-color: transparent">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 3875px; height: 16px; background-color: transparent">
                        </td>
                        <td align="left" colspan="2" style="width: 276px; height: 16px; background-color: transparent">
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="137px" /></td>
                        <td align="left" colspan="1" style="width: 3px; height: 16px; background-color: transparent">
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="gvToute" runat="server" Width="408px">
                    <PagerStyle Font-Size="XX-Small" HorizontalAlign="Left" VerticalAlign="Middle" />
                    <HeaderStyle Font-Size="XX-Small" />
                    <EditRowStyle Font-Size="XX-Small" />
                    <AlternatingRowStyle Font-Size="XX-Small" />
                </asp:GridView>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode="List" />
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
