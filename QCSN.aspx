<%@ Page Language="VB" AutoEventWireup="false" CodeFile="QCSN.aspx.vb" Inherits="QCSN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div align="center">
            <div style="z-index: 101; left: 4px; width: 394px; position: absolute; top: 8px;
                height: 281px">
                <table style="width: 650px; height: 271px">
                    <tr>
                        <td align="left" colspan="6" style="height: 16px">
                            <img src="Image/logo.gif" />
                            <div style="font-size: 15pt; z-index: 101; left: 226px; vertical-align: middle; width: 314px;
                                position: absolute; top: 25px; height: 25px; text-align: center">
                                Quality Inspection Data Collection
                            </div>
                        </td>
                        <td align="center" colspan="1" style="width: 94px; height: 16px" valign="bottom">
                            <asp:Label ID="Label2" runat="server" Text="Label" Width="103px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 21px">
                            WO</td>
                        <td align="left" style="width: 40px; height: 21px">
                        </td>
                        <td align="left" style="width: 82px; height: 21px">
                            <asp:Label ID="lblWO" runat="server" Text="Label" Width="240px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 21px">
                        </td>
                        <td align="left" style="width: 164px; height: 21px">
                            Kit Qty</td>
                        <td align="left" style="width: 121px; height: 21px">
                            <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                        <td align="left" style="width: 94px; height: 21px">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 24px">
                            Assembly</td>
                        <td align="left" style="width: 40px; height: 24px">
                        </td>
                        <td align="left" style="width: 82px; height: 24px">
                            <asp:Label ID="lblAssy" runat="server" Text="Label" Width="239px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 24px">
                        </td>
                        <td align="left" style="width: 164px; height: 24px">
                            Shift</td>
                        <td align="left" style="width: 121px; height: 24px">
                            <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem>Day</asp:ListItem>
                                <asp:ListItem>Swing</asp:ListItem>
                                <asp:ListItem>Grave</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" style="width: 94px; height: 24px">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 27px">
                            Customer</td>
                        <td align="left" style="width: 40px; height: 27px">
                        </td>
                        <td align="left" style="width: 82px; height: 27px">
                            <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="238px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 27px">
                        </td>
                        <td align="left" style="width: 164px; height: 27px">
                            Control Point</td>
                        <td align="left" style="width: 121px; height: 27px">
                            <asp:DropDownList ID="ddlProcess" runat="server" Width="104px">
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>3</asp:ListItem>
                            </asp:DropDownList></td>
                        <td align="left" style="width: 94px; height: 27px">
                            <asp:Label ID="lblProcessErr" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 21px">
                            Operator</td>
                        <td align="left" style="width: 40px; height: 21px">
                        </td>
                        <td align="left" style="width: 82px; height: 21px">
                            <asp:Label ID="lblUser" runat="server" Text="Label" Width="237px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 21px">
                        </td>
                        <td align="left" style="width: 164px; height: 21px">
                            Line</td>
                        <td align="left" style="width: 121px; height: 21px">
                            <asp:DropDownList ID="ddlLine" runat="server" Width="103px">
                            </asp:DropDownList></td>
                        <td align="left" style="width: 94px; height: 21px">
                            <asp:Label ID="lblLineErr" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 1px">
                            Pass Brd Qty</td>
                        <td align="left" style="width: 40px; height: 1px">
                        </td>
                        <td align="left" style="width: 82px; height: 1px">
                            <asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtPassQty"
                                ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                        <td align="left" style="width: 13px; height: 1px">
                            </td>
                        <td align="left" style="width: 164px; height: 1px">
                            Failed Brd Qty</td>
                        <td align="left" style="width: 121px; height: 1px">
                            <asp:TextBox ID="txtFailQty" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td align="left" style="width: 94px; height: 1px">
                            <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtFailQty"
                                ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator></td>
                    </tr>
                    <tr>
                        <td align="left" style="width: 253px; height: 12px">
                        </td>
                        <td align="left" style="width: 40px; height: 12px">
                        </td>
                        <td align="left" style="width: 82px; height: 12px">
                            <asp:Button ID="btmMPI" runat="server" Text="MPI" Width="111px" /></td>
                        <td align="left" style="width: 13px; height: 12px">
                        </td>
                        <td align="left" style="width: 164px; height: 12px">
                            Supervisor</td>
                        <td align="left" style="width: 121px; height: 12px">
                            <asp:TextBox ID="lblSupervisor" runat="server" Width="99px"></asp:TextBox></td>
                        <td align="left" style="width: 94px; height: 12px">
                            </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3" style="height: 1px">
                            <asp:Label ID="lblErr" runat="server" Width="339px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 1px">
                        </td>
                        <td align="left" style="width: 164px; height: 1px">
                            SN</td>
                        <td align="left" style="width: 121px; height: 1px">
                        </td>
                        <td align="left" style="width: 94px; height: 1px">
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3" style="height: 1px">
                            <asp:Label ID="lblSN" runat="server" Width="272px"></asp:Label></td>
                        <td align="left" style="width: 13px; height: 1px">
                        </td>
                        <td align="left" style="width: 164px; height: 1px">
                        </td>
                        <td align="left" style="width: 121px; height: 1px">
                            <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                Text="Submit" Width="112px" /></td>
                        <td align="left" style="width: 94px; height: 1px">
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" Width="692px">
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
            </div>
            <div style="z-index: 102; left: 741px; width: 219px; position: absolute; top: 1px;
                height: 183px">
                <iframe id="frame1" runat="server" scrolling="auto" style="width: 864px; height: 822px">
                </iframe>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
