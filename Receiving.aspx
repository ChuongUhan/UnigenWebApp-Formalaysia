<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Receiving.aspx.vb" Inherits="Receiving" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Receiving</title>
<script language="javascript">
    if(window.history.forward(1)!=null)
    {window.history.forward(1);}
</script>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <table >
            <tr>
                <td style="width: 100px">
        <table   style="width:771px">
            <tr>
                <td rowspan="3" style="width: 168px">
                    <img src="Image/logo.gif" style="width: 133px" /></td>
                <td style="width: 242px">
                </td>
                <td style="width: 363px">
                </td>
                <td align="right" style="width: 290px">
                    </td>
            </tr>
            <tr>
                <td align="center" colspan="3" style="font-size: 25px" valign="middle">
                    Receiving Inspection Form</td>
            </tr>
            <tr>
                <td style="width: 242px; height: 23px">
                </td>
                <td style="width: 363px; height: 23px" align="right">
                </td>
                <td style="height: 23px; width: 290px;">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="84px" /></td>
            </tr>
            <tr>
                <td style="width: 168px" align="right">
                    User Name</td>
                <td style="width: 242px" align="left" valign="middle">
                    <asp:Label ID="lblUser" runat="server" Width="152px"></asp:Label></td>
                <td style="width: 363px" align="right">
                    Date Received&nbsp; (mm/dd/yy)</td>
                <td style="width: 290px" align="left" valign="middle">
                    <asp:TextBox ID="txtDateReceived" runat="server" Width="88px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtDateReceived"
                        ErrorMessage="Invalide Received Date" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 168px; height: 28px;" align="right">
                    PO#</td>
                <td style="width: 242px; height: 28px;" align="left" valign="middle">
                    <asp:TextBox ID="txtPO" runat="server" Width="142px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPO"
                        ErrorMessage="PO# missing">*</asp:RequiredFieldValidator></td>
                <td style="width: 363px; height: 28px;" align="right">
                    Date Inspected&nbsp; (mm/dd/yy)</td>
                <td style="height: 28px; width: 290px;" align="left" valign="middle">
                    <asp:TextBox ID="txtDeteInspected" runat="server" Width="88px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtDeteInspected"
                        ErrorMessage="Invalide Inspectd Date" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 168px" align="right">
                    PO Qty</td>
                <td style="width: 242px" align="left" valign="middle">
                    <asp:TextBox ID="txtPOQTY" runat="server" Width="80px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="txtPOQTY"
                        ErrorMessage="PO Qty has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                <td style="width: 363px; color: #000000;" align="right">
                    Unigen Part Number</td>
                <td style="width: 290px" align="left" valign="middle">
                    <asp:TextBox ID="txtUnigenPN" runat="server" Width="118px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUnigenPN"
                        ErrorMessage="Missing Unigen Part Number" Width="1px">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 168px;" align="right">
                    Qty Received</td>
                <td style="width: 242px;" align="left" valign="middle">
                    <asp:TextBox ID="txtQtyReceived" runat="server" Width="80px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="txtQtyReceived"
                        ErrorMessage="Qty Received has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                <td style="width: 363px; color: #000000;" align="right">
                    Supplyer Part#</td>
                <td style="width: 290px;" align="left" valign="middle">
                    <asp:TextBox ID="txtSupplierPN" runat="server" Width="118px"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="width: 168px; height: 23px" align="right">
                    AQL Qty:</td>
                <td style="width: 242px; height: 23px" align="left" valign="middle">
                    <asp:TextBox ID="txtAQLQty" runat="server" Width="80px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtAQLQty"
                        ErrorMessage="AQL Qty has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                <td style="width: 363px; height: 23px; color: #000000;" align="right">
                    Supplier</td>
                <td style="height: 23px; width: 290px;" align="left" valign="middle">
                    <asp:TextBox ID="txtSupplier" runat="server" Width="118px"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="width: 168px" align="right">
                    Date Code</td>
                <td style="width: 242px" align="left" valign="middle">
                    <asp:TextBox ID="txtDateCode" runat="server" Width="151px"></asp:TextBox></td>
                <td style="width: 363px" align="right">
                    Vendor</td>
                <td style="width: 290px" align="left" valign="middle">
                    <asp:TextBox ID="txtVendor" runat="server" Width="118px"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right" style="width: 168px; height: 25px">
                    Lot&nbsp; Code</td>
                <td align="left" style="width: 242px; height: 25px" valign="middle">
                    <asp:TextBox ID="txtLotCode" runat="server" Width="152px"></asp:TextBox></td>
                <td align="left" colspan="2" style="height: 25px">
                    <asp:FileUpload ID="FileUpload1" runat="server" Width="295px" /></td>
            </tr>
            <tr>
                <td style="width: 168px; height: 26px;" align="right">
                    RoHS</td>
                <td style="width: 242px; height: 26px;" align="left" valign="middle">
                    <asp:DropDownList ID="ddlROHS" runat="server" Width="96px">
                        <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                        <asp:ListItem Value="1">Yes</asp:ListItem>
                        <asp:ListItem Value="2">NO</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlROHS"
                        ErrorMessage="Rohs Selection" InitialValue="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 363px; height: 26px;" align="right">
                    Description</td>
                <td style="width: 290px; height: 26px;" align="left" valign="middle">
                    <asp:TextBox ID="txtDescription" runat="server" Width="118px"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="width: 168px" align="right">
                    Pass or Fail</td>
                <td style="width: 242px" align="left" valign="middle">
                    <asp:DropDownList ID="ddlPf" runat="server" Width="96px">
                        <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                        <asp:ListItem Value="1">Pass</asp:ListItem>
                        <asp:ListItem Value="2">Fail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlPf"
                        ErrorMessage="Missing Pass/Fail Selection" InitialValue="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 363px" align="right">
                    Value</td>
                <td style="width: 290px" align="left" valign="middle">
                    <asp:TextBox ID="txtValue" runat="server" Width="118px"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="width: 168px; height: 2px;" align="right">
                    Rev</td>
                <td style="width: 242px; height: 2px;" align="left" valign="middle">
                    <asp:TextBox ID="txtRev" runat="server" Width="80px"></asp:TextBox></td>
                <td style="width: 363px; height: 2px;" align="right">
                    Package Type</td>
                <td style="width: 290px; height: 2px;" align="left" valign="middle">
                    <asp:DropDownList ID="ddlPackage" runat="server" Width="119px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlPackage"
                        ErrorMessage="Package Required" InitialValue="1">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 168px; height: 18px" align="right">
                    NCR#</td>
                <td style="width: 242px; height: 18px" align="left" valign="middle">
                    <asp:TextBox ID="txtNCR" runat="server" Width="80px"></asp:TextBox></td>
                <td style="width: 363px; height: 18px" align="right">
                    Total # Rejected</td>
                <td style="height: 18px; width: 290px;" align="left" valign="middle">
                    <asp:TextBox ID="txtTotalRejected" runat="server" Width="80px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator6" runat="server" ControlToValidate="txtTotalRejected"
                        ErrorMessage="Total # rejects has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 168px;" align="right">
                    Comments</td>
                <td colspan="3" align="left">
                    <asp:TextBox ID="txtComments" runat="server" Width="427px" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
        </table>
                </td>
                <td style="width: 100px">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" Height="208px" Width="182px" />
                    <asp:Label ID="lblError" runat="server" Width="179px" Height="122px"></asp:Label></td>
            </tr>
        </table>
       
                    <asp:GridView ID="gvReceiving" runat="server" AutoGenerateColumns="False" BackColor="White"
                        BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal"
                        Width="969px">
                        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                        <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                        <Columns>
                            <asp:TemplateField HeaderText="Case">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CaseName") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("CaseName") %>' Width="26px"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Dimension.Notes">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Demension") %>' Width="163px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    &nbsp;<asp:TextBox ID="txtDimension" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tol +">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("TolPlus") %>' Width="62px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTolPlus" runat="server" Width="61px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tol -">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("TolMinus") %>' Width="64px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTolMinus" runat="server" Width="57px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample#1">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("sample1") %>' Width="128px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSample1" runat="server" Width="135px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample#2">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("sample2") %>' Width="141px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSample2" runat="server" Width="140px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample#3">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("sample3") %>' Width="137px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSample3" runat="server" Width="130px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Accept/Reject">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("AcceptOrReject") %>' Width="80px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlAcc" runat="server" Width="95px">
                                        <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                        <asp:ListItem Value="1">Accept</asp:ListItem>
                                        <asp:ListItem Value="2">Reject</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <AlternatingRowStyle BackColor="#F7F7F7" />
                    </asp:GridView>
    
    </div>
    </form>
</body>
</html>
