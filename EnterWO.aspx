<%@ Page Language="VB" AutoEventWireup="false" CodeFile="EnterWO.aspx.vb" Inherits="EnterWO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>New Order Entery</title>
     <script  type="text/jscript" >
if(window.history.forward(1)!=null)
{window.history.forward(1);}>
if(window.history.forward(1)!=null)
{window.history.forward(1);}




</script>
</head>
<body   style="background" background="Image/Back07.gif">
    <form id="form1" runat="server" defaultbutton="Button1" >
    <div>
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" Enabled="False" Height="1px" Width="1px" /><br />
        <br />
        <br />
        <br />
        <br />
                        <br />
        <br />
        <center>
           <table style="width: 471px; border-right: #0033ff thin dashed; border-top: #0033ff thin dashed; border-left: #0033ff thin dashed; border-bottom: #0033ff thin dashed;">
                <tr>
                    <td align="center" colspan="3" style="font-weight: bold; font-size: 25px; height: 31px;">
                        New WO Entry</td>
                </tr>
            <tr>
                <td style="width: 184px; background-color: transparent;" align="left">
                    WO #</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                    <asp:TextBox ID="txtWO" runat="server" Width="211px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO"
                        ErrorMessage="WO# Required">*</asp:RequiredFieldValidator></td>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent">
                        Rev</td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                        <asp:TextBox ID="txtRev" runat="server" Width="71px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtRev"
                            ErrorMessage="Rev Required">*</asp:RequiredFieldValidator></td>
                </tr>
               
            <tr>
                <td style="width: 184px; background-color: transparent; height: 26px;" align="left">
                    Assembly #</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent; height: 26px;">
                    <asp:TextBox ID="txtAssemblyNO" runat="server" Width="210px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtAssemblyNO"
                        ErrorMessage="Assembly # required">*</asp:RequiredFieldValidator></td>
            </tr>
               <tr>
                   <td align="left" style="width: 184px; height: 26px; background-color: transparent">
                       PCBA Config.</td>
                   <td align="left" colspan="2" style="width: 278px; height: 26px; background-color: transparent">
                       <asp:RadioButtonList ID="RBPCBA" runat="server" RepeatDirection="Horizontal"
                           Width="216px">
                           <asp:ListItem>T</asp:ListItem>
                           <asp:ListItem Selected="True">B</asp:ListItem>
                           <asp:ListItem>T&amp;B</asp:ListItem>
                           <asp:ListItem>N/A</asp:ListItem>
                       </asp:RadioButtonList></td>
               </tr>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent">
                        Assy. Description</td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                        <asp:TextBox ID="txtDescription" runat="server" Width="209px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtDescription"
                            ErrorMessage="Assembly Description required">*</asp:RequiredFieldValidator></td>
                </tr>
            <tr>
                <td style="width: 184px; background-color: transparent;" align="left">
                    Qty</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                    <asp:TextBox ID="txtQty" runat="server" Width="136px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtQty"
                        ErrorMessage="Qty required">*</asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtQty"
                        ErrorMessage="Qty has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 184px; background-color: transparent;" align="left">
                    Customer</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent;">
                    <asp:DropDownList ID="ddlCustomer" runat="server" Width="216px">
                    </asp:DropDownList><asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server"
                        ControlToValidate="ddlCustomer" ErrorMessage="Customer name required" InitialValue="0">*</asp:RequiredFieldValidator></td>
            </tr>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent;">
                        Class</td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                        <asp:DropDownList ID="ddlClass" runat="server" Width="143px">
                        </asp:DropDownList><asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="ddlClass"
                            ErrorMessage="Class required" InitialValue="0">*</asp:RequiredFieldValidator></td>
                </tr>
            <tr>
                <td style="width: 184px; background-color: transparent;" align="left">
                    Released &nbsp;Date(mm/dd/yy)</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                    <asp:TextBox ID="txtSdate" runat="server" Width="137px"></asp:TextBox><asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtSdate"
                        ErrorMessage="Rleased date is in wrong format" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtSdate"
                        ErrorMessage="Released date required">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 184px; background-color: transparent; height: 26px;" align="left">
                    Due Date(mm/dd/yy)</td>
                <td align="left" colspan="2" style="width: 278px; background-color: transparent; height: 26px;">
                    <asp:TextBox ID="txtDueDate" runat="server" Width="137px"></asp:TextBox><asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtDueDate"
                        ErrorMessage="Due date is in wrong format" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDueDate"
                        ErrorMessage="Due date required">*</asp:RequiredFieldValidator></td>
            </tr>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent;">
                        SN Control</td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                        <asp:DropDownList ID="ddlSnControl" runat="server" Width="140px">
                            <asp:ListItem Value="0">Select One</asp:ListItem>
                            <asp:ListItem Value="1">Yes</asp:ListItem>
                            <asp:ListItem Value="2">No</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="ddlSnControl"
                            ErrorMessage="Please indicated sn is used or not" InitialValue="0">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent;">
                        User Name</td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent">
                        <asp:TextBox ID="txtUser" runat="server" Width="135px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td align="left" style="width: 184px; background-color: transparent; height: 16px;">
                    </td>
                    <td align="left" colspan="2" style="width: 278px; background-color: transparent; height: 16px;">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="137px" /></td>
                </tr>
                
        </table>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode="List" />
    </center>
    </div>
    </form>
</body>
</html>
