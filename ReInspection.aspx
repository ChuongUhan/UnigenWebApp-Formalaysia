<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ReInspection.aspx.vb" Inherits="ReInspection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Re Inspection</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server" >
      
            <center >
               
                    <table style="width: 639px; height: 269px" border="0">
                        <tr>
                            <td align="left" colspan="1" style="width: 6014px; height: 16px">
                                <img src="Image/logo.gif" /></td>
                            <td align="left" colspan="1" style="height: 16px">
                            </td>
                            <td align="left" colspan="6" style="height: 16px; font-size: 20px; text-align: center;">
                                Re-Inspection Data Collection
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; height: 24px; " colspan="3">
                                <asp:Label ID="lblErr" runat="server" Width="395px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="Label2" runat="server" Text="Label" Width="103px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                WO</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblWO" runat="server" Text="Label" Width="224px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Kit Qty</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Assembly</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblAssy" runat="server" Text="Label" Width="174px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Shift</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                            </td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Customer</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="228px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Control Point</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px;  ; color: #ff00cc;">
                                Re-Inspection</td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                                </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Operator</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblUser" runat="server" Text="Label" Width="219px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Line</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:DropDownList ID="ddlLine" runat="server" Width="103px">
                                </asp:DropDownList></td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlLine"
                                    ErrorMessage="Required Line Selection" InitialValue="12">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Pass Brd Qty</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtPassQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Failed Brd Qty</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:TextBox ID="txtFailQty" runat="server" Width="100px"></asp:TextBox>
                            </td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                PCB Side</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblPCBSide" runat="server" Text="Label" Width="112px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Total Inspected Qty</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblInspectedQty" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Supervisoe</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                    Text="Submit" Width="112px" /></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                </td>
                            <td align="left" style="font-size: 12px; height: 24px; ">
                            </td>
                        </tr>
                    </table>
                    <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" BackColor="PowderBlue"
                        Height="157px" Width="661px">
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
                                    &nbsp;<asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                                        DataTextField="DefectDescription" DataValueField="DefectID" Width="215px">
                                        <asp:ListItem Value="999999">Select one</asp:ListItem>
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                        SelectMethod="GetFQA" TypeName="QCData">
                                        <SelectParameters>
                                            <asp:Parameter DefaultValue="48" Name="CheckPointID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Side">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Side") %>' Width="46px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="DropDownList1" runat="server" Width="51px">
                                        <asp:ListItem></asp:ListItem>
                                        <asp:ListItem>T</asp:ListItem>
                                        <asp:ListItem>B</asp:ListItem>
                                    </asp:DropDownList>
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
     
        <br />
         
    </form>
</body>
</html>
