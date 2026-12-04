<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmUpdateSnStatusNoDetails.aspx.vb" Inherits="frmUpdateSnStatusNoDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Update Sn Status</title>

</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td colspan="2" style="width: 1px; height: 85px">
                    <img src="Image/logo.gif" /></td>
                <td align="left" colspan="3" style="font-size: 20px; width: 390px; height: 85px">
                    &nbsp;<asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
                <td align="left" colspan="1" style="font-size: 20px; width: 264px; height: 85px">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" Width="217px" />
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 293px" valign="top">
                    <table style="border-right: #0066ff thin dashed; border-top: #0066ff thin dashed;
                        border-left: #0066ff thin dashed; border-bottom: #0066ff thin dashed">
                        <tr>
                            <td style="width: 186px">
                                <asp:Button ID="btnBack" runat="server" Font-Bold="True" Text="<<" ValidationGroup="non"
                                    Width="35px" />SN</td>
                            <td style="width: 332px">
                                <asp:TextBox ID="txtSN" runat="server" Width="301px" AutoPostBack="True"></asp:TextBox></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                Process NAme</td>
                            <td style="width: 332px">
                                <asp:Label ID="LblProcessName" runat="server" Width="288px" Height="20px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                WO</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblWO" runat="server" Height="23px" Width="160px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                    Assembly</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblAssy" runat="server" Height="23px" Width="288px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                    Current SN</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblSN" runat="server" Height="24px" Width="289px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                    Description</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblDescription" runat="server" Height="21px" Width="327px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                    Shift</td>
                            <td style="width: 332px">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                    Station Name</td>
                            <td style="width: 332px">
                                <asp:TextBox ID="txtStation" runat="server" Width="193px" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Missing Station Name" ControlToValidate="txtStation">*</asp:RequiredFieldValidator></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                Status</td>
                            <td style="width: 332px">
                                <asp:RadioButtonList ID="RBStatus" runat="server" RepeatDirection="Horizontal" Width="200px" Height="12px">
                                    <asp:ListItem Value="P">Pass</asp:ListItem>
                                    <asp:ListItem Value="F">Fail</asp:ListItem>
                                    <asp:ListItem Selected="True">N/A</asp:ListItem>
                                </asp:RadioButtonList></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                    user</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblUser" runat="server" Height="27px" Width="152px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                                Kit Qty</td>
                            <td style="width: 332px">
                                <asp:Label ID="lblQty" runat="server" Height="21px" Width="159px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblErr" runat="server" Font-Size="Medium" Height="23px" Width="454px"></asp:Label></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                            </td>
                            <td style="width: 332px">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" Font-Size="Medium"
                                    ForeColor="MidnightBlue" Text="Submit" Width="96px" /></td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 186px">
                            </td>
                            <td style="width: 332px">
                            </td>
                            <td style="width: 37px">
                            </td>
                        </tr>
                    </table>
                </td>
                <td colspan="1" style="width: 264px; height: 293px" valign="top">
                    <asp:GridView ID="GV" runat="server" BackColor="White" BorderColor="White" BorderStyle="Ridge"
                        BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Height="100px"
                        HorizontalAlign="Left" Width="414px">
                        <RowStyle BackColor="#DEDFDE" Font-Size="XX-Small" ForeColor="Black" />
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                        <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" Font-Size="XX-Small" ForeColor="#E7E7FF" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 157px">
                    <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" Width="555px">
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
                                    <asp:DropDownList ID="ddlDefect" runat="server" Width="276px">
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
                    &nbsp;&nbsp;</td>
                <td colspan="1" style="width: 264px; height: 157px">
                </td>
            </tr>
        </table>
    
    </div>
        <br />
        <br />
        <br />
        <br />
    </form>
</body>
</html>
