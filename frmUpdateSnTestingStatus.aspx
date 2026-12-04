<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmUpdateSnTestingStatus.aspx.vb" Inherits="frmUpdateSnTestingStatus" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Update Sn Tesing Status</title>
<script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
</script>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <table style="width: 580px;">
                <tr>
                    <td colspan="1" style="width: 323px; height: 14px">
                    </td>
                    <td colspan="2" style="width: 19px; height: 14px">
                        <img src="Image/logo.gif" style="width: 146px; height: 80px" /></td>
                    <td align="center" colspan="1" style="font-size: 20px; height: 14px">
                    </td>
                    <td align="left" colspan="3" style="font-size: 20px; width: 390px; height: 14px">
                        &nbsp;<asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
                    <td align="left" colspan="1" style="font-size: 20px; width: 264px; height: 14px">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="1" style="width: 323px; height: 266px">
                    </td>
                    <td colspan="6" style="height: 266px">
                        <table style="border-right: blue thin dashed; border-top: blue thin dashed; border-left: blue thin dashed;
                            width: 600px; border-bottom: blue thin dashed" id="TABLE1" onclick="return TABLE1_onclick()">
                            <tr>
                                <td colspan="2">
                                    <asp:Button ID="btnBack" runat="server" Font-Bold="True" Text="<<" ValidationGroup="non"
                                        Width="35px" />
                                    SN &nbsp;
                                    <asp:LinkButton ID="LnkB" runat="server" ValidationGroup="non" Width="75px">SN History</asp:LinkButton>
                                    <asp:TextBox ID="txtSN" runat="server" AutoPostBack="True" Width="385px"></asp:TextBox></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px; height: 22px">
                                    Process Name
                                </td>
                                <td style="width: 2465px; height: 22px">
                                    <asp:Label ID="LblProcessName" runat="server" Height="20px" Width="290px"></asp:Label></td>
                                <td style="width: 100px; height: 22px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px; height: 6px">
                                    WO</td>
                                <td style="width: 2465px; height: 6px">
                                    <asp:Label ID="lblWO" runat="server" Height="23px" Width="290px"></asp:Label></td>
                                <td style="width: 100px; height: 6px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    Assembly
                                </td>
                                <td style="width: 2465px">
                                    <asp:Label ID="lblAssy" runat="server" Height="23px" Width="290px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    Current SN</td>
                                <td style="width: 2465px">
                                    <asp:Label ID="lblSN" runat="server" Height="24px" Width="289px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    Description</td>
                                <td style="width: 2465px">
                                    <asp:Label ID="lblDescription" runat="server" Height="21px" Width="363px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    Shift</td>
                                <td style="width: 2465px">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Required Shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                                <td style="width: 100px">
                                    </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    Station Name</td>
                                <td style="width: 2465px">
                                    <asp:TextBox ID="txtStation" runat="server" AutoPostBack="True" Width="193px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtStation"
                                        ErrorMessage="Missing Station Name">*</asp:RequiredFieldValidator></td>
                                <td style="width: 100px">
                                    </td>
                            </tr>
                            <tr>
                                <td style="width: 845px; height: 12px">
                                    Status</td>
                                <td style="width: 2465px; height: 12px">
                                    <asp:RadioButtonList ID="RBStatus" runat="server" Height="12px" RepeatDirection="Horizontal"
                                        Width="200px">
                                        <asp:ListItem Value="P">Pass</asp:ListItem>
                                        <asp:ListItem Value="F">Fail</asp:ListItem>
                                        <asp:ListItem Selected="True">N/A</asp:ListItem>
                                    </asp:RadioButtonList></td>
                                <td style="width: 100px; height: 12px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                    user</td>
                                <td style="width: 2465px">
                                    <asp:Label ID="lblUser" runat="server" Height="27px" Width="198px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblErr" runat="server" Font-Size="Medium" Height="23px" Width="545px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                </td>
                                <td style="width: 2465px">
                                    <asp:Label ID="lblQty" runat="server" Height="21px" Width="159px"></asp:Label></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 845px">
                                </td>
                                <td style="width: 2465px">
                                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" Font-Size="Medium"
                                        ForeColor="MidnightBlue" Text="Submit" Width="96px" /></td>
                                <td style="width: 100px">
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 264px; height: 266px" valign="top" rowspan="">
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
                    <td colspan="1" style="width: 323px; height: 159px">
                    </td>
                    <td colspan="6" style="height: 159px">
                        <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" Width="580px">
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
                                        <asp:DropDownList ID="ddlDefect" runat="server" Width="319px">
                                        </asp:DropDownList>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                            SelectMethod="GetdsFailureMode" TypeName="TestingBD"></asp:ObjectDataSource>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comments">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Comments") %>' Width="215px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:TextBox ID="TextBox11" runat="server" Width="194px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EditRowStyle BorderStyle="Solid" BorderWidth="1px" ForeColor="Blue" />
                        </asp:GridView>
                    </td>
                    <td colspan="1" style="width: 264px; height: 159px">
                    </td>
                </tr>
            </table>
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
            &nbsp; &nbsp;&nbsp;
        </div>
    
    </div>
    </form>
</body>
</html>
