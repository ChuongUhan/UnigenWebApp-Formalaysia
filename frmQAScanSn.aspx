<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmQAScanSn.aspx.vb" Inherits="frmQAScanSn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
                <table>
                <tr>
                    <td colspan="2" style="width: 1px; height: 84px">
                        <img src="Image/logo.gif" /></td>
                    <td colspan="3" style="font-size: 20px; width: 390px; height: 84px" align="center">
                        QA Inspection for Serialized Board
                       
                    </td>
                    <td align="center" colspan="1" style="font-size: 20px; width: 390px; height: 84px">
                    </td>
                </tr>
                <tr>
                    <td colspan="5" style="height: 293px">
                        <table id="TABLE1" onclick="return TABLE1_onclick()" style="border-right: mediumpurple thin dashed;
                            border-top: mediumpurple thin dashed; border-left: mediumpurple thin dashed;
                            width: 554px; border-bottom: mediumpurple thin dashed; height: 271px">
                            <tr>
                                <td align="left" colspan="4" style="height: 16px">
                                    <asp:Button ID="btnHome" runat="server" Text="<<" Width="33px" Font-Bold="True" Font-Size="Small" ValidationGroup="non" />
                                    Enter SN &nbsp;<asp:TextBox ID="txtSN" runat="server" AutoPostBack="True" Width="301px"></asp:TextBox>&nbsp;
                                    <asp:LinkButton ID="LnkB" runat="server" ValidationGroup="non" Width="82px">SN History</asp:LinkButton></td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    WO</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:Label ID="lblWO" runat="server" Height="23px" Width="160px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    Kit Qty</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:Label ID="lblQty" runat="server" Height="21px" Width="158px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    Assembly</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:Label ID="lblAssy" runat="server" Height="23px" Width="288px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    Current SN:</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:Label ID="lblSN" runat="server" Height="24px" Width="289px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    Desciption:</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:Label ID="lblDescription" runat="server" Height="21px" Width="327px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    Shift</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                    </asp:DropDownList></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    QA Inspected Status (T&amp;B)</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:RadioButtonList ID="RBLstTB" runat="server" RepeatDirection="Horizontal" Width="195px">
                                        <asp:ListItem Value="P">Pass</asp:ListItem>
                                        <asp:ListItem Value="F">Fail</asp:ListItem>
                                        <asp:ListItem Selected="True">N/A</asp:ListItem>
                                    </asp:RadioButtonList></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    QA Inspected Status (Top)
                                </td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:RadioButtonList ID="RBLstT" runat="server" RepeatDirection="Horizontal" Width="195px">
                                        <asp:ListItem Value="P">Pass</asp:ListItem>
                                        <asp:ListItem Value="F">Fail</asp:ListItem>
                                        <asp:ListItem Selected="True">N/A</asp:ListItem>
                                    </asp:RadioButtonList></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; ">
                                    QA Inspected Status (Bottom)</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; ">
                                    <asp:RadioButtonList ID="RBLstB" runat="server" RepeatDirection="Horizontal" Width="195px">
                                        <asp:ListItem Value="P">Pass</asp:ListItem>
                                        <asp:ListItem Value="F">Fail</asp:ListItem>
                                        <asp:ListItem Selected="True">N/A</asp:ListItem>
                                    </asp:RadioButtonList></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 12870px; height: 24px; " valign="middle">
                                    User:</td>
                                <td align="left" style="font-size: 12px; width: 3px; height: 24px; " valign="middle">
                                </td>
                                <td align="left" style="font-size: 12px; width: 956px; height: 24px; " valign="middle">
                                    <asp:Label ID="lblUser" runat="server" Height="27px" Text="Label" Width="152px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; " valign="middle">
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="3" style="font-size: 12px; width: 712px; height: 24px;
                                    ">
                                    <asp:Label ID="lblErr" runat="server" Font-Size="Medium" Height="23px" Width="514px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="3" style="font-size: 12px; width: 712px; height: 24px;
                                    ">
                                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" Font-Size="Medium"
                                        ForeColor="MidnightBlue" Text="Submit Inspection Results" Width="197px" /></td>
                                <td align="left" style="font-size: 12px; width: 5523px; height: 24px; ">
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td colspan="1" style="height: 293px" valign="top">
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
                    <td colspan="5" style="height: 158px">
                        <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" Width="547px">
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
                                        <asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                                            DataTextField="DefectDescription" DataValueField="DefectID" Width="215px">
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
                                <asp:TemplateField HeaderText="Side">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Side") %>' Width="46px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DropDownList1" runat="server" Width="51px">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>T</asp:ListItem>
                                            <asp:ListItem>B</asp:ListItem>
                                            <asp:ListItem>TB</asp:ListItem>
                                        </asp:DropDownList>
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
                      </td>
                    <td colspan="1" style="height: 158px">
                    </td>
                </tr>
            </table>
         

    </form>
</body>
</html>
