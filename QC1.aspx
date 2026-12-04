<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QC1.aspx.vb" Inherits="QC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>QC Data Collection</title>
</head>
<body>
    <form id="form1" runat="server">
    <div align=center>
       
        <div style="left: 11px; width: 394px; 
            height: 281px">
            <table border =1 style="width: 650px; height: 271px;">
                <tr>
                    <td align="left" colspan="6" style="height: 16px">
                    <img src="Image/logo.gif" />&nbsp;</td>
                    <td align="center" colspan="1" style="height: 16px; width: 94px;" valign="bottom">
                        <asp:Label ID="Label2" runat="server" Text="Label" Width="103px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 21px" align="left">
                        WO</td>
                    <td style="width: 40px; height: 21px" align="left">
                    </td>
                    <td style="width: 82px; height: 21px" align="left">
                                <asp:Label ID="lblWO" runat="server" Text="Label" Width="240px"></asp:Label></td>
                    <td style="width: 13px; height: 21px" align="left">
                    </td>
                    <td style="width: 164px; height: 21px" align="left">
                        Kit Qty</td>
                    <td style="width: 138px; height: 21px" align="left">
                        <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                    <td style="width: 94px; height: 21px" align="left">
                        </td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 24px;" align="left">
                        Assembly</td>
                    <td style="width: 40px; height: 24px" align="left">
                    </td>
                    <td style="width: 82px; height: 24px;" align="left">
                                <asp:Label ID="lblAssy" runat="server" Text="Label" Width="239px"></asp:Label></td>
                    <td style="width: 13px; height: 24px;" align="left">
                    </td>
                    <td style="width: 164px; height: 24px;" align="left">
                        Shift</td>
                    <td style="width: 138px; height: 24px;" align="left">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                        </td>
                    <td style="width: 94px; height: 24px" align="left">
                        </td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 27px;" align="left">
                        Customer</td>
                    <td style="width: 40px; height: 27px" align="left">
                    </td>
                    <td style="width: 82px; height: 27px;" align="left">
                                <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="238px"></asp:Label></td>
                    <td style="width: 13px; height: 27px;" align="left">
                    </td>
                    <td style="width: 164px; height: 27px;" align="left">
                        Control Point</td>
                    <td style="width: 138px; height: 27px;" align="left"><asp:DropDownList ID="ddlProcess" runat="server" Width="104px">
                    </asp:DropDownList></td>
                    <td style="width: 94px; height: 27px" align="left">
                        <asp:Label ID="lblProcessErr" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 21px;" align="left">
                                Operator</td>
                    <td style="width: 40px; height: 21px" align="left">
                    </td>
                    <td style="width: 82px; height: 21px;" align="left">
                        <asp:Label ID="lblUser" runat="server" Text="Label" Width="237px"></asp:Label></td>
                    <td style="width: 13px; height: 21px;" align="left">
                    </td>
                    <td style="width: 164px; height: 21px;" align="left">
                        Line</td>
                    <td style="width: 138px; height: 21px;" align="left">
                        <asp:DropDownList ID="ddlLine" runat="server" Width="103px">
                    </asp:DropDownList></td>
                    <td style="width: 94px; height: 21px" align="left">
                        <asp:Label ID="lblLineErr" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 1px" align="left">
                                Pass Brd Qty</td>
                    <td style="width: 40px; height: 1px" align="left">
                    </td>
                    <td style="width: 82px; height: 1px" align="left">
                                <asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                                </td>
                    <td style="width: 13px; height: 1px" align="left">
                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtPassQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                    <td style="width: 164px; height: 1px" align="left">
                        Failed Brd Qty</td>
                    <td style="width: 138px; height: 1px" align="left">
                                <asp:TextBox ID="txtFailQty" runat="server" Width="100px"></asp:TextBox>
                                </td>
                    <td style="width: 94px; height: 1px" align="left">
                                <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                </tr>
                <tr>
                    <td style="width: 253px; height: 12px" align="left">
                                </td>
                    <td style="width: 40px; height: 12px" align="left">
                    </td>
                    <td style="width: 82px; height: 12px" align="left">
                        <asp:Button ID="btmMPI" runat="server" Text="MPI" Width="111px" /></td>
                    <td style="width: 13px; height: 12px" align="left">
                    </td>
                    <td style="width: 164px; height: 12px" align="left">
                                Supervisor</td>
                    <td style="width: 138px; height: 12px" align="left">
                                <asp:TextBox ID="lblSupervisor" runat="server" Width="99px"></asp:TextBox></td>
                    <td style="width: 94px; height: 12px" align="left">
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="3" style="height: 1px">
                        <asp:Label ID="lblErr" runat="server" Width="339px"></asp:Label></td>
                    <td style="width: 13px; height: 1px" align="left">
                    </td>
                    <td style="width: 164px; height: 1px" align="left">
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="112px" BorderColor="ControlLightLight" ForeColor="Blue" /></td>
                    <td style="width: 138px; height: 1px" align="left">
                    </td>
                    <td style="width: 94px; height: 1px" align="left">
                    </td>
                </tr>
            </table>
        <asp:GridView ID="GvDefecDetail" runat="server" Width="708px" AutoGenerateColumns="False">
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
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetFQA"
                            TypeName="QCData" OldValuesParameterFormatString="original_{0}" >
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
                            <asp:ListItem>Select One</asp:ListItem>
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
                     <asp:TextBox ID="TextBox10" runat="server" Width="36px"></asp:TextBox>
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
         
         
           </div>
       
    </form>
</body>
</html>
