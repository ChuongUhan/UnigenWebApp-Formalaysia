<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TravelerSetup2.aspx.vb" Inherits="TravelerSetup2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Traveler Setup </title>

</head>
<body style="background-image: url(Image/Back07.gif);" >
    <form id="form1" runat="server">
   
        <table border="0"  style="width: 822px; height: 426px">
            <tr>
                <td colspan="4" align="center" style="background-color: #99ff99" rowspan="6" valign="top">
                        <table id="TABLE1" border="1"  bordercolor="black" style="background-color: #99ff99; border-right: blue 0px dotted; border-top: blue 0px dotted; border-left: blue 0px dotted; border-bottom: blue 0px dotted;">
            <tr>
                <td colspan="2" style="height: 44px">
                   <h4> Existing Assy Process Route</h4></td>
            </tr>
            <tr>
                <td style="width: 75px" align="left">
                    Customer</td>
                <td style="width: 100px">
                    <asp:Label ID="lblCust" runat="server" Text="Label" Width="208px" Font-Size="Smaller"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px" align="left">
                    Assy No.</td>
                <td style="width: 100px">
                    <asp:Label ID="lblAssyNo" runat="server" Text="Label" Width="208px" Font-Size="Smaller"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px" align="left">
                    Rev</td>
                <td style="width: 100px">
                    <asp:Label ID="lblRev" runat="server" Text="Label" Width="208px" Height="23px" Font-Size="Smaller"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px" align="left">
                    Description</td>
                <td style="width: 100px">
                    <asp:Label ID="lblDes" runat="server" Text="Label" Width="208px" Font-Size="Smaller"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 75px; height: 27px;" align="left">
                    Side Cnt</td>
                <td style="width: 100px; height: 27px;">
                    <asp:Label ID="lblSides" runat="server" Text="Label" Width="208px" Height="23px" Font-Size="Smaller"></asp:Label></td>
            </tr>
        </table>
                    </td>
                <td style="width: 125px; background-color: transparent";>
                </td>
                <td colspan="10" align="center" style="width: 102px; background-color: #ccccff;" rowspan="6" valign="top">
                <table id="Table2" border="1"  bordercolor="black" style="background-color: #ccccff; border-right: 0px dashed; border-top: 0px dashed; border-left: 0px dashed; border-bottom: 0px dashed;">
                
                
                    <tr>
                        <td colspan="2" style="height: 15px">
                    <h4> New Assy Process Route </h4></td>
                    </tr>
                    <tr>
                        <td style="width: 75px; height: 7px;" align="left">
                            Customer</td>
                        <td style="width: 212px; height: 7px;">
                    <asp:DropDownList ID="ddlCustomer" runat="server" Width="213px" Font-Size="Smaller">
                    </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td style="width: 75px; height: 8px;" align="left">
                            Assy No.</td>
                        <td style="width: 212px; height: 8px;">
                    <asp:TextBox ID="txtAssy" runat="server" Width="207px" Font-Size="Smaller"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td style="width: 75px;" align="left">
                            Rev</td>
                        <td style="width: 212px;">
                    <asp:TextBox ID="txtRev" runat="server" Width="206px" Font-Size="Smaller"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td style="width: 75px; height: 6px;" align="left">
                            Description</td>
                        <td style="width: 212px; height: 6px;">
                    <asp:TextBox ID="txtDes" runat="server" Width="205px" Font-Size="Smaller"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td style="width: 75px; height: 1px;" align="left">
                            Side Cnt</td>
                        <td style="width: 212px; height: 1px" align="left">
                            <asp:DropDownList ID="ddlSides" runat="server" Width="121px" Font-Size="Smaller">
                            </asp:DropDownList>
                            </td>
                    </tr>
                </table>
                </td>
                <td align="center" colspan="1" rowspan="6" style="width: 102px; background-color: #ccccff"
                    valign="top">
                </td>
                <td style="width: 100px; height: 21px;">
                </td>
                <td colspan="5" align="center" style="background-color: #cc99ff; width: 282px;" rowspan="6" valign="top">
                <table id="Table3" style="background-color: #cc99ff; width: 272px;" language="javascript" onclick="return TABLE1_onclick()">
                    <tr>
                        <td colspan="2">
                            <h4> Process List </h4></td>
                    </tr>
                    <tr>
                        <td style="width: 75px">
                            </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 75px">
                            </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 75px">
                            </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 75px">
                            </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 75px; height: 21px;">
                            </td>
                        <td style="width: 100px; height: 21px;">
                        </td>
                    </tr>
                </table>
                </td>
                <td align="center" colspan="1" rowspan="6" style="width: 337px" valign="top">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px; height: 28px;">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent; height: 26px;">
                </td>
                <td style="width: 100px; height: 26px;">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent">
                </td>
                <td style="width: 100px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" rowspan="10" style="background-color: #99ff99">
        <asp:ListBox ID="lstExistingRoute" runat="server" Height="329px" SelectionMode="Multiple"
                        Width="295px" Font-Size="Smaller"></asp:ListBox></td>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td colspan="10" rowspan="10" style="width: 102px; background-color: #ccccff">
        <asp:ListBox ID="lstNewRoute" runat="server" Height="329px"
                        Width="297px" Font-Size="Smaller"></asp:ListBox></td>
                <td colspan="1" rowspan="10" style="width: 102px; background-color: #ccccff">
                </td>
                <td style="width: 100px">
                </td>
                <td colspan="5" rowspan="10" style="background-color: #cc99ff; width: 282px;">
        <asp:ListBox ID="lstprocess" runat="server" Height="326px"
                        Width="276px" Font-Size="Smaller"></asp:ListBox></td>
                <td colspan="1" rowspan="10" style="width: 337px" valign="top">
                    <asp:Panel ID="Panel1" runat="server" Height="326px" ScrollBars="Auto" Width="340px">
                        <asp:CheckBoxList ID="CheckBoxList1" runat="server" Width="320px">
                        </asp:CheckBoxList></asp:Panel>
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px; height: 24px" align="center">
                    <asp:ImageButton ID="btnUp" runat="server" ImageUrl="~/Image/up.gif" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                    <asp:ImageButton ID="ImbtnAdd" runat="server" ImageUrl="~/Image/left.gif" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
        <asp:ImageButton ID="imbtnAll" runat="server" ImageUrl="~/Image/Right.gif" /></td>
                <td style="width: 100px">
                    <asp:ImageButton ID="imbtnRemove" runat="server" ImageUrl="~/Image/Right.gif" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px" align="center">
                    <asp:ImageButton ID="btnDown" runat="server" ImageUrl="~/Image/Down.gif" /></td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px">
                </td>
            </tr>
            <tr>
                <td style="width: 125px; background-color: transparent;">
                </td>
                <td style="width: 100px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" rowspan="1" style="height: 84px; background-color: transparent" valign="top">
                    &nbsp;<asp:TextBox ID="txtInstruction0" runat="server" Height="159px" TextMode="MultiLine" Width="283px"></asp:TextBox></td>
                <td style="width: 125px; height: 84px; background-color: transparent">
                </td>
                <td colspan="10" rowspan="1" style="width: 102px; height: 84px;" valign="top">
                    <asp:TextBox ID="txtInstruction" runat="server" Height="159px" TextMode="MultiLine" Width="291px"></asp:TextBox></td>
                <td colspan="1" rowspan="1" style="width: 102px; height: 84px" valign="top">
                </td>
                <td style="width: 100px; height: 84px">
                </td>
                <td colspan="5" rowspan="1" style="height: 84px; background-color: transparent; width: 282px;" valign="top">
                   (Select at least one from following class)
                    <br />
        <asp:CheckBoxList ID="CheckClass" runat="server" Width="274px" RepeatLayout="Flow">
        </asp:CheckBoxList>
                </td>
                <td colspan="1" rowspan="1" style="width: 337px; height: 84px; background-color: transparent"
                    valign="top">
                <asp:Label ID="lblErr" runat="server" Width="298px" Height="164px"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="4" rowspan="1" style="height: 1px; background-color: transparent" valign="top">
                </td>
                <td style="width: 125px; height: 1px; background-color: transparent">
                </td>
                <td colspan="10" rowspan="1" style="width: 102px; height: 1px" valign="top">
                    <asp:Button ID="btnSave" runat="server" Text="Save" Width="97px" BackColor="NavajoWhite" /></td>
                <td colspan="1" rowspan="1" style="width: 102px; height: 1px" valign="top">
                </td>
                <td style="width: 100px; height: 1px">
                </td>
                <td colspan="5" rowspan="1" style="width: 282px; height: 1px; background-color: transparent"
                    valign="top">
                </td>
                <td colspan="1" rowspan="1" style="width: 337px; height: 1px; background-color: transparent"
                    valign="top">
                </td>
            </tr>
        </table>
        <asp:ListBox ID="lstbuffer" runat="server" Width="188px" Height="180px"></asp:ListBox>&nbsp;&nbsp;
        <br />

       
    </form>
</body>
</html>
