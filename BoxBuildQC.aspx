<%@ Page Language="VB" AutoEventWireup="false" CodeFile="BoxBuildQC.aspx.vb" Inherits="BoxBuildQC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Box Build QC</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <div>
                    <center>
                        <table style="width: 705px; height: 270px">
                            <tr>
                                <td align="left" colspan="2" rowspan="3" style="font-size: 12px">
                                    <img src="Image/logo.gif" style="width: 175px" /></td>
                                <td align="left" style="font-size: 12px; width: 740px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" colspan="4" style="font-weight: bold; font-size: 20px; height: 24px;
                                    text-align: center">
                                    BOX BUILD INSPECTION DATA COLLECTION</td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 740px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    WO</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblWO" runat="server" Text="Label" Width="224px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Kit Qty</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Assembly</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblAssy" runat="server" Text="Label" Width="223px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Shift</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                    </asp:DropDownList>
                                </td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr style="color: #000000">
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Customer</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="222px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Control Point</td>
                                <td align="left" style="font-weight: bold; font-size: 16px; color: #3366ff; height: 24px">
                                    BoxBuild QC</td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Operator</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblUser" runat="server" Text="Label" Width="219px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Line</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:DropDownList ID="ddlLine" runat="server" Width="103px">
                                    </asp:DropDownList></td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlLine"
                                        ErrorMessage="Required Line Selection" InitialValue="12">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Pass Brd Qty</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtPassQty"
                                        ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Failed Brd Qty</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:TextBox ID="txtFailQty" runat="server" Width="100px"></asp:TextBox>
                                </td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                        ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    PCB Side</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblPCBSide" runat="server" Text="Label" Width="112px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    Total Inspected Qty</td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblInspectedQty" runat="server" Width="104px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" colspan="3" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lblErr" runat="server" Width="401px"></asp:Label></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                        Height="29px" Text="Submit" Width="112px" /></td>
                                <td align="left" style="font-size: 14px; height: 24px">
                                    <asp:Label ID="lbldate" runat="server" Width="107px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 1246px; height: 24px">
                                </td>
                            </tr>
                        </table>
                        <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" BackColor="PowderBlue"
                            Width="704px">
                            <Columns>
                                <asp:TemplateField HeaderText="DefectDetailID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" Location">
                                    <EditItemTemplate>
                                        &nbsp;
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        &nbsp;<asp:TextBox ID="TextBox9" runat="server" Width="45px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Defect Description">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Defect") %>' Width="211px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        &nbsp;<asp:DropDownList ID="ddlDefect" runat="server" Width="311px">
                                        </asp:DropDownList>&nbsp;
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Count">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("DefectQty") %>' Width="13px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        &nbsp;<asp:TextBox ID="TextBox10" runat="server" Width="36px"></asp:TextBox>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="TextBox10"
                                            ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comments">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Comments") %>' Width="215px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:TextBox ID="TextBox11" runat="server" Width="212px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </center>
                </div>
                <br />
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
