<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TravellerSetup3.aspx.vb" Inherits="TravellerSetup3" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Traveller set up </title>
</head>
<body style="background-image: url(Image/Back07.gif)"   >
    <form id="form1" runat="server">
     <table>
            <tr>
                <td style="width: 137px">
                <asp:Button ID="btnHome" runat="server" Text="Home" BackColor="Transparent" ForeColor="Blue" /></td>
                <td style="width: 39px">
                </td>
                <td style="width: 1228px; font-size: 15px; color: #ff0033;">
                    <asp:Literal ID="Literal2" runat="server"></asp:Literal></td>
            </tr>
        </table>
          <table border="0" style="width: 822px; height: 426px">
            <tr>
                <td align="center" colspan="4" rowspan="5" valign="top" style="width: 308px">
                    <table id="TABLE1" border="0" style="background-color: transparent; border-right: #3366ff 1px solid; border-top: #3366ff 1px solid; border-left: #3366ff 1px solid; border-bottom: #3366ff 1px solid; width: 304px; height: 119px;">
                        <tr>
                              <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Assy No.</td>
                           <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <input id="Text4" runat="server" readonly="readonly" style="width: 206px" type="text" /></td>
                        </tr>
                        <tr>
                              <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Rev</td>
                           <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <input id="TEXT3" style="width: 206px" type="text" readonly="readOnly" runat="server" /></td>
                        </tr>
                        <tr>
                              <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Description</td>
                           <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <input id="Text2" runat="server" style="width: 206px" type="text" readonly="readOnly" /></td>
                        </tr>
                        <tr>
                             <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Side Cnt</td>
                            <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <input id="Text1" runat="server" style="width: 206px" type="text" readonly="readOnly" /></td>
                        </tr>
                    </table>
                </td>
                <td style="width: 125px; background-color: transparent">
                </td>
                <td align="center" colspan="10" rowspan="5"
                    valign="top" style="width: 328px">
                    <table id="Table2" border="0" style="background-color: transparent; border-right: #3366ff 1px solid; border-top: #3366ff 1px solid; border-left: #3366ff 1px solid; border-bottom: #3366ff 1px solid;">
                        <tr>
                            <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Assy No.</td>
                                <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <asp:TextBox ID="txtAssy" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Rev</td>
                           <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <asp:TextBox ID="txtRev" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                        </tr>
                        <tr>
                              <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Description</td>
                               <td align="left" style="width: 75px; height: 1px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <asp:TextBox ID="txtDes" runat="server" Font-Size="Smaller" Width="206px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 75px; height: 4px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                Side Cnt</td>
                            <td align="left" style="width: 75px; height: 4px; border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid;">
                                <asp:DropDownList ID="ddlSides" runat="server" Font-Size="Smaller" Width="211px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="width: 52px; height: 21px">
                </td>
                <td align="left" colspan="5" rowspan="5"
                    valign="top"><table id="Table3" language="javascript" onclick="return TABLE1_onclick()">
                        <tr>
                            <td style="width: 15px; height: 122px;" colspan="2" rowspan="4">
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
                <td align="left" colspan="1" rowspan="5" valign="top" style="width: 305px">
           <table id="Table5" style="width: 312px">
                    <tr>
                        <td style="width: 283px; height: 97px;" colspan="2" rowspan="4">
                            <img src="Image/flash-over.gif" style="width: 301px; height: 122px" /></td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                    </tr>
                </table>
                </td>
                <td align="left" colspan="1" rowspan="5" style="width: 16539px" valign="top">
                </td>
                <td align="left" colspan="1" rowspan="5" style="width: 1322px" valign="top">
                    <img src="Image/dram-over.gif" style="width: 327px; height: 128px" /></td>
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
                <td style="width: 52px; height: 28px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent; height: 3px;">
                </td>
                <td style="width: 52px; height: 3px;">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent; height: 16px;">
                </td>
                <td style="width: 52px; height: 16px;">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4" rowspan="1" valign="middle" style="width: 308px; height: 7px; border-top-width: 1px; font-weight: bold; border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px; border-bottom-color: #0033cc; border-top-color: #0033cc; border-right-width: 1px; border-right-color: #0033cc;">
                                   Existing Assy Process Route</td>
                <td style="width: 125px; height: 7px; background-color: transparent">
                </td>
                <td align="center" colspan="10" rowspan="1" valign="middle" style="height: 7px; border-top-width: 1px; font-weight: bold; border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px; border-bottom-color: #0033cc; width: 328px; border-top-color: #0033cc; border-right-width: 1px; border-right-color: #0033cc;">
                    Assy Process Route on Traveller</td>
                <td style="width: 52px; height: 7px">
                </td>
                <td align="center" colspan="5" rowspan="1" valign="middle" style="height: 7px; border-top-width: 1px; font-weight: bold; border-left-width: 1px; font-size: 18px; border-left-color: #0033cc; border-bottom-width: 1px; border-bottom-color: #0033cc; border-top-color: #0033cc; border-right-width: 1px; border-right-color: #0033cc;">
                    Process List
                </td>
                <td align="center" colspan="1" rowspan="1" style="width: 305px; height: 7px; border-top-width: 1px; font-weight: bold; border-left-width: 1px; font-size: 18px; border-left-color: #3333ff; border-bottom-width: 1px; border-bottom-color: #3333ff; border-top-color: #3333ff; border-right-width: 1px; border-right-color: #3333ff;" valign="middle">
                    Check Mark SF Control Route</td>
                <td align="center" colspan="1" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                    border-left-width: 1px; font-size: 18px; border-left-color: #3333ff; border-bottom-width: 1px;
                    border-bottom-color: #3333ff; width: 16539px; border-top-color: #3333ff; height: 7px;
                    border-right-width: 1px; border-right-color: #3333ff" valign="middle">
                </td>
                <td align="center" colspan="1" rowspan="1" style="border-top-width: 1px; font-weight: bold;
                    border-left-width: 1px; font-size: 18px; border-left-color: #3333ff; border-bottom-width: 1px;
                    border-bottom-color: #3333ff; width: 1322px; border-top-color: #3333ff; height: 7px;
                    border-right-width: 1px; border-right-color: #3333ff" valign="middle">
                    <asp:Literal ID="Literal1" runat="server" Text="Select one if apply "></asp:Literal></td>
            </tr>
            <tr>
                <td colspan="4" rowspan="11" style="border-top-width: thin; border-left-width: thin; border-left-color: #99ff66; border-bottom-width: thin; border-bottom-color: #99ff66; border-top-color: #99ff66; border-right-width: thin; border-right-color: #99ff66; width: 308px;" valign="top">
                    <asp:ListBox ID="lstExistingRoute" runat="server" Font-Size="Smaller" Height="369px"
                        SelectionMode="Multiple" Width="305px"></asp:ListBox></td>
                <td style="width: 125px; background-color: transparent">
                </td>
                <td colspan="10" rowspan="11" style="width: 328px;" valign="top">
                    <asp:ListBox ID="lstNewRoute" runat="server" Font-Size="Smaller" Height="369px" Width="309px"></asp:ListBox></td>
                <td style="width: 52px">
                </td>
                <td colspan="5" rowspan="11" valign="top">
                    <asp:ListBox ID="lstprocess" runat="server" Font-Size="Smaller" Height="368px" Width="300px"></asp:ListBox>
                    </td>
                <td colspan="1" rowspan="12" style="width: 305px;" valign="top">
                    <asp:Panel ID="Panel1" runat="server" Height="526px" ScrollBars="Auto" Width="310px" BorderColor="Blue" BorderStyle="Solid" BorderWidth="1px" Font-Size="Smaller">
                        <asp:CheckBoxList ID="ShopFloorSNScan" runat="server" Width="299px" Height="30px" RepeatLayout="Flow">
                        </asp:CheckBoxList></asp:Panel>
                   
                </td>
                <td colspan="1" rowspan="12" style="width: 16539px" valign="top">
                </td>
                <td colspan="1" rowspan="16" style="width: 1322px" valign="top">
                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="True" Width="355px" BorderColor="RoyalBlue" BorderStyle="Dashed" BorderWidth="1px" RepeatLayout="Flow" >
                        <asp:ListItem Value="0">Mac</asp:ListItem>
                        <asp:ListItem Value="1">Tracking SN</asp:ListItem>
                        <asp:ListItem Value="2">Non Tracking SN</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:GridView ID="GridViewMatrix" runat="server" AutoGenerateColumns="False" BackColor="LightGoldenrodYellow"
                        BackImageUrl="~/Image/Back07.gif" BorderColor="RoyalBlue" BorderWidth="1px" CellPadding="2"
                        Font-Size="Smaller" ForeColor="Black" GridLines="None" Height="174px" Width="357px" BorderStyle="Solid">
                        <Columns>
                            <asp:BoundField DataField="ID" HeaderText="ID" />
                            <asp:BoundField DataField="Sn Type" HeaderText="SN Name On Traveller" >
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
                    <asp:ImageButton ID="btnUp" runat="server" ImageUrl="~/Image/up.gif" Height="20px" Width="20px" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent">
                    <asp:ImageButton ID="imbtnAll" runat="server" ImageUrl="~/Image/Right.gif" Height="20px" Width="20px" /></td>
                <td style="width: 52px">
                    <asp:ImageButton ID="ImbtnAdd" runat="server" ImageUrl="~/Image/left.gif" Height="20px" Width="20px" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent">
                    </td>
                <td style="width: 52px">
                    <asp:ImageButton ID="imbtnRemove" runat="server" ImageUrl="~/Image/Right.gif" Height="20px" Width="20px" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent">
                </td>
                <td style="width: 52px">
                    <asp:ImageButton ID="btnDown" runat="server" ImageUrl="~/Image/Down.gif" Height="20px" Width="20px" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent">
                </td>
                <td align="center" style="width: 52px">
                    </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent; height: 15px;">
                </td>
                <td style="width: 52px; height: 15px;">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent; height: 2px;">
                </td>
                <td style="width: 52px; height: 2px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" rowspan="1" valign="top" style="height: 70px; width: 308px;">
                   <asp:TextBox ID="txtInstruction0" runat="server" Height="183px" TextMode="MultiLine"
                        Width="299px" ReadOnly="True"></asp:TextBox></td>
                <td style="width: 125px; height: 70px; background-color: transparent">
                </td>
                <td colspan="10" rowspan="1" style="width: 328px; height: 70px;" valign="top">
                    <asp:TextBox ID="txtInstruction" runat="server" Height="184px" TextMode="MultiLine"
                        Width="303px"></asp:TextBox>
                    </td>
                <td style="width: 52px; height: 70px">
                </td>
                <td colspan="5" rowspan="5" style="width: 293px; background-color: transparent"
                    valign="top">
                    (Select at least one from following class)
                    <br />
                    <asp:CheckBoxList ID="CheckClass" runat="server" BorderColor="MediumOrchid" BorderWidth="1px"
                        RepeatLayout="Flow" Width="274px" Font-Size="Smaller">
                    </asp:CheckBoxList>
                    &nbsp;
                </td>
            </tr>
              <tr>
                  <td colspan="4" rowspan="1" style="width: 308px" valign="top">
                  </td>
                  <td style="width: 125px; background-color: transparent">
                  </td>
                  <td colspan="10" rowspan="1" style="width: 328px" valign="top">
                  </td>
                  <td style="width: 52px">
                  </td>
                  <td colspan="1" rowspan="1" style="width: 305px" valign="top">
                    <asp:Button ID="btnSave" runat="server" BackColor="NavajoWhite" Text="Save" Width="97px" Font-Size="Small" /></td>
                  <td colspan="1" rowspan="1" style="width: 16539px" valign="top">
                  </td>
              </tr>
            <tr>
                <td colspan="15" rowspan="1" style="height: 1px; background-color: transparent;" valign="top">
                  </td>
                <td style="width: 52px; height: 1px">
                </td>
                <td colspan="1" rowspan="1" style="width: 305px; height: 1px; background-color: transparent"
                    valign="top">
                    </td>
                <td colspan="1" rowspan="1" style="width: 16539px; height: 1px; background-color: transparent"
                    valign="top">
                </td>
            </tr>
              <tr>
                  <td colspan="15" rowspan="1" style="height: 1px; background-color: transparent" valign="top">
                  </td>
                  <td style="width: 52px; height: 1px">
                  </td>
                  <td colspan="1" rowspan="1" style="width: 305px; height: 1px; background-color: transparent"
                      valign="top">
                  </td>
                  <td colspan="1" rowspan="1" style="width: 16539px; height: 1px; background-color: transparent"
                      valign="top">
                  </td>
              </tr>
              <tr>
                  <td colspan="15" rowspan="1" style="height: 331px; background-color: transparent"
                      valign="top">
                  </td>
                  <td style="width: 52px; height: 331px">
                  </td>
                  <td colspan="1" rowspan="1" style="width: 305px; height: 331px; background-color: transparent"
                      valign="top">
                  </td>
                  <td colspan="1" rowspan="1" style="width: 16539px; height: 331px; background-color: transparent"
                      valign="top">
                  </td>
              </tr>
        </table>
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;&nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp; &nbsp;&nbsp;
                  </form>
</body>
</html>
