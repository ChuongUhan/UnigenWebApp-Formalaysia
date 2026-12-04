<%@ Page Language="VB" AutoEventWireup="false" CodeFile="VNFQA.aspx.vb" Inherits="VNFQA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>VN FQA</title>

</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server" >
     <asp:LinkButton ID="LinkButton1" runat="server" Width="49px" CausesValidation="False">Home</asp:LinkButton>
    <div>
        <div>
            <center>
                &nbsp; &nbsp;&nbsp;
                               
                <table style="width: 698px; height: 271px; border-right: royalblue thin outset; border-top: royalblue thin outset; border-left: royalblue thin outset; border-bottom: royalblue thin outset;" id="TABLE1" onclick="return TABLE1_onclick()">
                        <tr>
                            <td align="left" colspan="6" style="height: 14px">
                                   <table style="border-top-style: none; border-right-style: none; border-left-style: none; border-bottom-style: none">
                                    <tr>
                                        <td colspan="2" rowspan="4">
                                <img src="Image/logo.gif" /></td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px">
                                        </td>
                                        <td colspan="4" rowspan="2" style="font-size: 20pt; color: blue; font-style: normal" align="center" valign="bottom">
                                            Final QA Data Collection
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                <asp:Label ID="Label2" runat="server" Text="Label" Width="103px"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                            <td align="center" colspan="1" style="width: 712px; height: 14px" valign="bottom">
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
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Assembly</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblAssy" runat="server" Text="Label" Width="223px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Shift</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                Customer</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="222px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Operator</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblUser" runat="server" Text="Label" Width="100px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                </td>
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
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                PCB Side</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblPCBSide" runat="server" Text="Label" Width="157px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Total Inspected Qty</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblInspectedQty" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 6014px; height: 24px; ">
                                </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                Supervisor</td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="3" style="font-size: 12px; width: 712px; height: 24px;
                                ">
                                <asp:Label ID="lblErr" runat="server" Width="339px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                    Text="Submit" Width="112px" /></td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                            <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                            </td>
                        </tr>
                    </table>
                    <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" BackColor="PowderBlue"
                        Width="697px" BorderStyle="Solid" BorderColor="RoyalBlue" BorderWidth="2px">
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
                                        DataTextField="DefectDescription" DataValueField="DefectID" Width="241px">
                                        <asp:ListItem Value="999999">Select one</asp:ListItem>
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                        SelectMethod="GetFQA" TypeName="QCData">
                                        <SelectParameters>
                                            <asp:Parameter DefaultValue="11" Name="CheckPointID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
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
        <!--   <div style="z-index: 102; left: 741px; width: 219px; position: absolute; top: 1px;
            height: 183px">
            <iframe id="frame1" scrolling="auto", runat="server" style="width: 864px; height: 822px">
            
            
            
            
            </iframe>
            </div> -->
    
    </div>
       
    </form>
</body>
</html>
