<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TravellerSetup4.aspx.vb" Inherits="TravellerSetup4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div >
        <table>
            <tr>
                <td style="width: 137px">
                    <asp:Button ID="btnHome" runat="server" BackColor="Transparent" ForeColor="Blue"
                        Text="Home" /></td>
                <td style="width: 39px">
                </td>
                <td style="font-size: 15px; width: 1228px; color: #ff0033">
                    </td>
            </tr>
        </table>
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="View1" runat="server">
                <table border="0" style="width: 822px; height: 426px">
                    <tr>
                        <td align="center" colspan="4" rowspan="5" style="width: 308px" valign="top">
                            <table id="TABLE1" border="0" style="border-right: #3366ff 1px solid; border-top: #3366ff 1px solid;
                                border-left: #3366ff 1px solid; width: 304px; border-bottom: #3366ff 1px solid;
                                height: 119px; background-color: transparent">
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Assy No.</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <input id="Text4" runat="server" readonly="readonly" style="width: 206px" type="text" /></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Rev</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <input id="TEXT3" runat="server" readonly="readonly" style="width: 206px" type="text" /></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Description</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <input id="Text2" runat="server" readonly="readonly" style="width: 206px" type="text" /></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Side Cnt</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <input id="Text1" runat="server" readonly="readonly" style="width: 206px" type="text" /></td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td align="center" colspan="10" rowspan="5" style="width: 328px" valign="top">
                            <table id="Table2" border="0" style="border-right: #3366ff 1px solid; border-top: #3366ff 1px solid;
                                border-left: #3366ff 1px solid; border-bottom: #3366ff 1px solid; background-color: transparent">
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Assy No.</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <asp:TextBox ID="txtAssy" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Rev</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <asp:TextBox ID="txtRev" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        Description</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 1px">
                                        <asp:TextBox ID="txtDes" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 4px">
                                        Side Cnt</td>
                                    <td align="left" style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid;
                                        border-left: #3333ff 1px solid; width: 75px; border-bottom: #3333ff 1px solid;
                                        height: 4px">
                                        <asp:DropDownList ID="ddlSides" runat="server" Font-Size="Smaller" Width="211px">
                                            <asp:ListItem Value="0">SELECT ONE</asp:ListItem>
                                            <asp:ListItem>1</asp:ListItem>
                                            <asp:ListItem>2</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 52px; height: 21px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAssy"
                                ErrorMessage="Missing Assy No." ValidationGroup="Next1">*</asp:RequiredFieldValidator></td>
                        <td align="left" colspan="5" rowspan="5" valign="top" style="width: 307px">
                            <table id="Table3">
                                <tr>
                                    <td colspan="2" rowspan="4" style="width: 15px; height: 122px">
                                        <img src="Image/wireless-over.gif" style="width: 294px; height: 122px" /></td>
                                </tr>
                                <tr>
                                </tr>
                                <tr>
                                </tr>
                                <tr>
                                </tr>
                            </table>
                        </td>
                        <td align="left" colspan="1" rowspan="5" style="width: 65765px" valign="top">
                        </td>
                        <td align="left" colspan="1" rowspan="5" style="width: 134217727px" valign="top">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtRev"
                                ErrorMessage="Missing Rev" ValidationGroup="Next1">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px; height: 28px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtDes"
                                ErrorMessage="Missing Description" ValidationGroup="Next1">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; height: 3px; background-color: transparent">
                        </td>
                        <td style="width: 52px; height: 3px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlSides"
                                ErrorMessage="Please let me how many sides on this Assy" InitialValue="0" ValidationGroup="Next1">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; height: 16px; background-color: transparent">
                        </td>
                        <td style="width: 52px; height: 16px">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                            border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px;
                            border-bottom-color: #0033cc; width: 308px; border-top-color: #0033cc; height: 7px;
                            border-right-width: 1px; border-right-color: #0033cc" valign="middle">
                            Existing Assy Process Route</td>
                        <td style="width: 125px; height: 7px; background-color: transparent">
                        </td>
                        <td align="center" colspan="10" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                            border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px;
                            border-bottom-color: #0033cc; width: 328px; border-top-color: #0033cc; height: 7px;
                            border-right-width: 1px; border-right-color: #0033cc" valign="middle">
                            Assy Process Route on Traveller</td>
                        <td style="width: 52px; height: 7px">
                        </td>
                        <td align="center" colspan="5" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                            border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px;
                            border-bottom-color: #0033cc; border-top-color: #0033cc; height: 7px; border-right-width: 1px;
                            border-right-color: #0033cc; width: 307px;" valign="middle">
                            Process List
                        </td>
                        <td align="center" colspan="1" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                            border-left-width: 1px; font-size: 18px; border-left-color: #3333ff; border-bottom-width: 1px;
                            border-bottom-color: #3333ff; width: 65765px; border-top-color: #3333ff; height: 7px;
                            border-right-width: 1px; border-right-color: #3333ff" valign="middle">
                        </td>
                        <td align="center" colspan="1" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                            border-left-width: 1px; font-size: 18px; border-left-color: #3333ff; border-bottom-width: 1px;
                            border-bottom-color: #3333ff; width: 134217727px; border-top-color: #3333ff;
                            height: 7px; border-right-width: 1px; border-right-color: #3333ff" valign="middle">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" rowspan="11" style="border-top-width: thin; border-left-width: thin;
                            border-left-color: #99ff66; border-bottom-width: thin; border-bottom-color: #99ff66;
                            width: 308px; border-top-color: #99ff66; border-right-width: thin; border-right-color: #99ff66"
                            valign="top">
                            <asp:ListBox ID="lstExistingRoute" runat="server" Font-Size="Smaller" Height="369px"
                                SelectionMode="Multiple" Width="305px"></asp:ListBox></td>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td colspan="10" rowspan="11" style="width: 328px" valign="top">
                            <asp:ListBox ID="lstNewRoute" runat="server" Font-Size="Smaller" Height="369px" Width="309px">
                            </asp:ListBox></td>
                        <td style="width: 52px">
                        </td>
                        <td colspan="5" rowspan="11" valign="top" style="width: 307px">
                            <asp:ListBox ID="lstprocess" runat="server" Font-Size="Smaller" Height="368px" Width="300px">
                            </asp:ListBox>
                        </td>
                        <td colspan="1" rowspan="12" style="width: 65765px" valign="top">
                        </td>
                        <td colspan="1" rowspan="12" style="width: 134217727px" valign="top">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent; height: 30px;">
                        </td>
                        <td style="width: 52px; height: 30px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td align="center" style="width: 52px; height: 24px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px">
                            <asp:ImageButton ID="btnUp" runat="server" Height="20px" ImageUrl="~/Image/up.gif"
                                Width="20px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                            <asp:ImageButton ID="imbtnAll" runat="server" Height="20px" ImageUrl="~/Image/Right.gif"
                                Width="20px" /></td>
                        <td style="width: 52px">
                            <asp:ImageButton ID="ImbtnAdd" runat="server" Height="20px" ImageUrl="~/Image/left.gif"
                                Width="20px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px">
                            <asp:ImageButton ID="imbtnRemove" runat="server" Height="20px" ImageUrl="~/Image/Right.gif"
                                Width="20px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td style="width: 52px">
                            <asp:ImageButton ID="btnDown" runat="server" Height="20px" ImageUrl="~/Image/Down.gif"
                                Width="20px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 125px; background-color: transparent">
                        </td>
                        <td align="center" style="width: 52px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; height: 15px; background-color: transparent">
                        </td>
                        <td style="width: 52px; height: 15px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 125px; height: 2px; background-color: transparent">
                        </td>
                        <td style="width: 52px; height: 2px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" rowspan="1" style="width: 308px; height: 70px" valign="top">
                            <asp:TextBox ID="txtInstruction0" runat="server" Height="183px" ReadOnly="True" TextMode="MultiLine"
                                Width="299px"></asp:TextBox></td>
                        <td style="width: 125px; height: 70px; background-color: transparent">
                        </td>
                        <td colspan="10" rowspan="1" style="width: 328px; height: 70px" valign="top">
                            <asp:TextBox ID="txtInstruction" runat="server" Height="184px" TextMode="MultiLine"
                                Width="303px"></asp:TextBox>
                        </td>
                        <td style="width: 52px; height: 70px">
                        </td>
                        <td colspan="5" rowspan="1" style="width: 307px; background-color: transparent" valign="top">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" Height="189px" ValidationGroup="Next1"
                                Width="301px" />
                        </td>
                    </tr>
                </table>
                    <asp:Literal ID="Literal2" runat="server"></asp:Literal><br />
                <asp:Button ID="btnNext1" runat="server" Text="Next"  OnClick="NextClick" Width="88px" ValidationGroup="Next1" /></asp:View>
            <asp:View ID="View2" runat="server">
                            (Select at least one from following class)<br />
                &nbsp;<asp:CheckBoxList ID="CheckClass" runat="server" BorderColor="MediumOrchid" BorderWidth="1px"
                                Font-Size="Smaller" RepeatLayout="Flow" Width="274px">
                            </asp:CheckBoxList>
                <br />
                <asp:Button ID="btnPreviuos2" runat="server" Text="Previous" OnClick="PreviousClick" Width="97px"  /><asp:Button ID="btnNext2"
                    runat="server" Text="Next"  OnClick="NextClick" Width="85px" /></asp:View>
            <asp:View ID="View3" runat="server">
                Shop Floor Route Selection<br />
                <asp:CheckBoxList ID="ShopFloorSNScan" runat="server" BorderColor="Blue" BorderStyle="Dashed"
                    BorderWidth="1px" Width="298px">
                </asp:CheckBoxList><asp:Button ID="btnPreviuos3" runat="server" Text="Previous" OnClick="PreviousClick" Width="97px"  />
                <asp:Button ID="btnNext3"
                    runat="server" Text="Next"  OnClick="NextClick" Width="85px" /></asp:View>
            <asp:View ID="View4" runat="server">
                Tracking SN / Non Tracking SN Show On Traveler<br />
                <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="True" BorderColor="RoyalBlue"
                    BorderStyle="Dashed" BorderWidth="1px" RepeatLayout="Flow" Width="413px">
                    <asp:ListItem Value="0">Mac</asp:ListItem>
                    <asp:ListItem Value="1">Tracking SN</asp:ListItem>
                    <asp:ListItem Value="2">Non Tracking SN</asp:ListItem>
                </asp:CheckBoxList>
                <asp:GridView ID="GridViewMatrix" runat="server" AutoGenerateColumns="False" BackColor="LightGoldenrodYellow"
                    BackImageUrl="~/Image/Back07.gif" BorderColor="RoyalBlue" BorderStyle="Solid"
                    BorderWidth="1px" CellPadding="2" Font-Size="Smaller" ForeColor="Black" GridLines="None"
                    Height="174px" Width="417px">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Sn Type" HeaderText="SN Name On Traveller">
                            <ItemStyle Width="400px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="SN Options">
                            <ItemTemplate>
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Check_Click"
                                    RepeatDirection="Horizontal" Width="275px">
                                </asp:RadioButtonList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="Tan" />
                    <PagerStyle BackColor="PaleGoldenrod" BorderColor="Blue" ForeColor="DarkSlateBlue"
                        HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                    <HeaderStyle BackColor="Tan" Font-Bold="True" Font-Size="Small" />
                    <AlternatingRowStyle BackColor="PaleGoldenrod" />
                </asp:GridView>
                <asp:Button ID="btnPreviuos4" runat="server" Text="Previous" OnClick="PreviousClick" Width="97px"  />
                <asp:Button ID="btnSave" runat="server" BackColor="NavajoWhite" Font-Size="Small"
                    Text="Save" Width="83px" /></asp:View>
        </asp:MultiView>&nbsp;
        </div>
    </form>
</body>
</html>
