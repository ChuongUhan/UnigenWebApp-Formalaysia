<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WIPRoute.aspx.vb" Inherits="WIPRoute" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>WO WIP Route</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
        &nbsp;</div>
        &nbsp;
                <Center>
        <table border="2" style="height: 19%; vertical-align: middle; border-top-style: solid; border-right-style: solid; border-left-style: solid; position: static; text-align: left; border-bottom-style: solid; border-left-color: #6600ff; border-bottom-color: #6600ff; border-top-color: #6600ff; border-right-color: #6600ff;">
            <tr>
                <td style="width: 282px">
                </td>
                <td style="width: 394px">
                    <img src="Image/logo.gif" /></td>
                <td style="width: 435px">
                </td>
            </tr>
            <tr>
                <td style="width: 282px">
                    Customer</td>
                <td style="width: 394px">
                        <asp:DropDownList ID="DDLCustomer" runat="server" Width="350px" DataSourceID="ObjectDataSource1" DataTextField="CustomerName" DataValueField="CustomerCode" AutoPostBack="True">
                        </asp:DropDownList></td>
                <td style="width: 435px">
                </td>
            </tr>
            <tr>
                <td style="width: 282px">
                    Assembly &amp; Rev</td>
                <td style="width: 394px">
                        <asp:DropDownList ID="DDLAssembly" runat="server" Width="349px" AutoPostBack="True">
                        </asp:DropDownList></td>
                <td style="width: 435px">
                </td>
            </tr>
            <tr>
                <td style="width: 282px">
                    Assembly Name &amp; Rev</td>
                <td style="width: 394px">
                    <asp:Label ID="lblAssemblyName" runat="server" Width="346px" Height="13px"></asp:Label></td>
                <td style="width: 435px">
                </td>
            </tr>
            <tr>
                <td style="width: 282px; height: 21px;">
                    WO#/Job#</td>
                <td style="width: 394px; height: 21px;">
                    <asp:TextBox ID="txtWO" runat="server" Width="168px" Height="14px"></asp:TextBox></td>
                <td style="width: 435px; height: 21px;">
                    &nbsp;<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO"
                        ErrorMessage="R"></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 282px; height: 23px">
                    Kit Qty</td>
                <td style="width: 394px; height: 23px">
                    <asp:TextBox ID="txtQty" runat="server" Height="13px" Width="168px"></asp:TextBox></td>
                <td style="width: 435px; height: 23px">
                    &nbsp;<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtQty"
                        ErrorMessage="R"></asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Interger Required"
                        Type="Integer"  Operator="DataTypeCheck" ControlToValidate="txtQty" Display="Dynamic"></asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 282px; height: 104px">
                    Select Process Check Point For Current Order</td>
                 <td style="width: 344px; height: 104px;";>
        <asp:CheckBoxList ID="ChkProcess" runat="server">
        </asp:CheckBoxList></td>
            </tr>
            <tr>
                <td style="width: 282px; height: 18px">
                </td>
                <td align="center" style="width: 344px; height: 18px;">
                    <asp:Button ID="BtnSave" runat="server" Text="Save" Width="82px" /></td>
            </tr>
        </table>
        </Center>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
            SelectMethod="GetActiveCustomer" TypeName="CustomerDB"></asp:ObjectDataSource>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    </form>
</body>
</html>
