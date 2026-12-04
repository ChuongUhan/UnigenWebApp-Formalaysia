<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmFunctionTestScanSn.aspx.vb" Inherits="frmFunctionTestScanSn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Function Test Scan Sn</title>

</head>
<body  >
    <form id="form1" runat="server" >
    <div>
        <table>
            <tr>
                <td colspan="2" style="width: 1px; height: 84px">
                    <img src="Image/logo.gif" /></td>
                <td align="center" colspan="3" style="font-size: 20px; width: 390px; height: 84px">
                    Serialized Board Testing Info Collection</td>
                <td align="center" colspan="1" style="font-size: 20px; width: 613px; height: 84px">
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <table id="TABLE1" onclick="return TABLE1_onclick()" style="width: 554px; height: 271px; background-color: transparent; border-top-width: thin; border-left-width: thin; border-left-color: mediumpurple; border-bottom-width: thin; border-bottom-color: mediumpurple; border-top-color: mediumpurple; border-right-width: thin; border-right-color: mediumpurple;">
                        <tr>
                            <td align="left" colspan="3" style="height: 24px; font-size: 12px; width: 1188px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Button ID="Btnback" runat="server" Font-Bold="True" Font-Size="Medium" Text="<<"
                                    Width="36px" Height="23px" ValidationGroup="non" />
                                &nbsp;
                                &nbsp;Enter&nbsp; SN
                                <asp:TextBox ID="txtSN" runat="server" AutoPostBack="True" Width="301px"></asp:TextBox>&nbsp;
                                <asp:LinkButton ID="LnkB" runat="server" ValidationGroup="non" Width="63px" Height="18px">SN History</asp:LinkButton>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                WO</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblWO" runat="server" Height="23px" Width="160px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Kit Qty</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblQty" runat="server" Height="21px" Width="157px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Assembly</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblAssy" runat="server" Height="23px" Width="288px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Current SN:</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblSN" runat="server" Height="24px" Width="289px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Desciption:</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblDescription" runat="server" Height="21px" Width="327px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Shift</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="111px">
                                </asp:DropDownList></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Test Type</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:DropDownList ID="DDlLine" runat="server" Width="206px">
                                </asp:DropDownList></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlLine"
                                    ErrorMessage="Required Line Selection" InitialValue="0">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                Test Status (TB)</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:RadioButtonList ID="RBLstTB" runat="server" RepeatDirection="Horizontal" Width="195px">
                                    <asp:ListItem Value="P">Pass</asp:ListItem>
                                    <asp:ListItem Value="F">Fail</asp:ListItem>
                                    <asp:ListItem Selected="True">N/A</asp:ListItem>
                                </asp:RadioButtonList></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2950px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                User:</td>
                            <td align="left" style="font-size: 12px; width: 1011px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblUser" runat="server" Height="27px" Text="Label" Width="152px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2" style="font-size: 12px; width: 1188px; height: 24px;
                                background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Label ID="lblErr" runat="server" Font-Size="Medium" Height="23px" Width="514px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2" style="font-size: 12px; width: 1188px; height: 23px;
                                background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid;">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" Font-Size="Medium"
                                    ForeColor="MidnightBlue" Text="Submit Inspection Results" Width="197px" /></td>
                            <td align="left" style="font-size: 12px; height: 23px; background-color: #ccffff; border-right: blue 1px solid; border-top: blue 1px solid; border-left: blue 1px solid; border-bottom: blue 1px solid; width: 11px;">
                                &nbsp;</td>
                        </tr>
                    </table>
                </td>
                <td colspan="1" valign="top" style="width: 613px">
                    <asp:GridView ID="GV" runat="server" BackColor="White" BorderColor="White" BorderStyle="Ridge"
                        BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Height="100px"
                        HorizontalAlign="Left" Width="578px">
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
                    <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False"
                        Width="554px">
                        <Columns>
                            <asp:TemplateField HeaderText="DefectDetailID" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Item">
                                <EditItemTemplate>
                                    &nbsp;
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="TextBox9" runat="server" Width="82px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Failure Mode">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Defect") %>' Width="211px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlDefect" runat="server" Width="215px">
                                    </asp:DropDownList>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                        SelectMethod="GetdsFailureMode" TypeName="TestingBD">
                                    </asp:ObjectDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Comments">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Comments") %>' Width="215px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="TextBox11" runat="server" Width="221px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EditRowStyle BorderStyle="Solid" BorderWidth="1px" ForeColor="Blue" />
                    </asp:GridView>
                </td>
                <td colspan="1" style="height: 157px; width: 613px;">
                </td>
            </tr>
        </table>
       </div>
        &nbsp;
    </form>
</body>
</html>
