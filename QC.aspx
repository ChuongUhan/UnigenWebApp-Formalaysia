<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QC.aspx.vb" Inherits="QC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QC Data Collection</title>
    <script  type="text/jscript" >
if(window.history.forward(1)!=null)
{window.history.forward(1);}
</script>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
                              
     
        <center >
            &nbsp;<table  style="width: 698px; height: 271px; ">
                <tr>
                    <td align="left" colspan="6" style="height: 16px">
                        <table style="border-top-style: none; border-right-style: none; border-left-style: none;
                            border-bottom-style: none;">
                            <tr>
                                <td colspan="2" rowspan="4" valign="middle">
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/logo.gif" PostBackUrl="~/DataHome.aspx" /></td>
                                <td style="width: 100px">
                                </td>
                                <td align="center" colspan="4" rowspan="3" style="font-size: 20pt; color: blue; font-style: normal"
                                    valign="bottom">
                                    SMT QC Data Collection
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
                                <td style="width: 100px; height: 21px;">
                                </td>
                                <td style="width: 100px; height: 21px;">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100px; height: 6px;">
                                </td>
                                <td style="width: 100px; height: 6px;">
                                </td>
                                <td style="width: 100px; height: 6px;">
                                </td>
                                <td style="width: 100px; height: 6px;">
                                </td>
                                <td style="width: 100px; height: 6px;">
                                </td>
                                <td style="width: 100px; height: 6px;">
                                    <asp:Label ID="Label2" runat="server" Text="Label" Width="103px"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                    <td align="center" colspan="1" style="width: 712px; height: 16px" valign="bottom">
                    </td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                        WO</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:Label ID="lblWO" runat="server" Text="Label" Width="224px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Kit Qty</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        </td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                        Assembly</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:Label ID="lblAssy" runat="server" Text="Label" Width="223px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Shift</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                        </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                            ErrorMessage="Required Shift" InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                        Customer</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="222px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Control Point</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        SMT QC</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        </td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                                Operator</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:Label ID="lblUser" runat="server" Text="Label" Width="219px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Line</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:TextBox ID="txtLine" runat="server" Width="104px"></asp:TextBox></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        </td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                                Pass Brd Qty</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                                </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtPassQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Failed Brd Qty</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:TextBox ID="txtFailQty" runat="server" Width="100px"></asp:TextBox>
                                </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit"></asp:CompareValidator></td>
                </tr>
                <tr>
                    <td style="height: 24px;  font-size: 12px; width: 6014px;" align="left">
                        PCB Side</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:Label ID="lblPCBSide" runat="server" Text="Label" Width="112px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        Total Inspected Qty</td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                        <asp:Label ID="lblInspectedQty" runat="server" Width="104px"></asp:Label></td>
                    <td style="height: 24px;  font-size: 12px; width: 712px;" align="left">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="font-size: 12px; width: 6014px; height: 24px;">
                        Batch</td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                    </td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px; ">
                        <asp:TextBox ID="txtBatch" runat="server" Width="104px"></asp:TextBox></td>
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
                    <td align="left" colspan="3" style="font-size: 12px; height: 24px">
                        <asp:Label ID="lblErr" runat="server" Width="422px"></asp:Label></td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                    </td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px">
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="112px" BorderColor="ControlLightLight" ForeColor="Blue" ValidationGroup="Submit" /></td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                        <asp:Button ID="btmMPI" runat="server" Text="MPI" Width="111px" /></td>
                    <td align="left" style="font-size: 12px; width: 712px; height: 24px">
                    </td>
                </tr>
            </table>
        <asp:GridView ID="GvDefecDetail" runat="server" Width="696px" AutoGenerateColumns="False" BackColor="Transparent" BorderColor="#C0C0FF">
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
                        &nbsp;<asp:TextBox ID="TextBox9" runat="server" Width="75px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Defect Description">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Defect") %>' Width="273px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;<asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                            DataTextField="DefectDescription" DataValueField="DefectID" Width="265px">
                            <asp:ListItem Value="999999">Select one</asp:ListItem>
                            <asp:ListItem></asp:ListItem>
                        </asp:DropDownList>
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetFQA"
                            TypeName="QCData" OldValuesParameterFormatString="original_{0}" OnSelecting="ObjectDataSource1_Selecting" >
                            <SelectParameters>
                                <asp:Parameter DefaultValue="48" Name="CheckPointID" Type="Int32" />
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
                            ErrorMessage="*" Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit"></asp:CompareValidator>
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
    <!--   <div style="z-index: 102; left: 741px; width: 219px; position: absolute; top: 1px;
            height: 183px">
            <iframe id="frame1" scrolling="auto", runat="server" style="width: 864px; height: 822px">
            
            
            
            
            </iframe>
            </div> -->
            
       
    </form>
</body>
</html>
