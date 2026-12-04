<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NewAssembly.aspx.vb" Inherits="PCBAssembly_NewAssembly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>New PCBA Assembly</title>

</head>
<body background="Image/Back07.gif">
    <form id="NewPCBAAssembly" runat="server" FONT-SIZE="15 PIX">
    <div style = "text-align: center">
        <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue" Text="Home" />
        <table border="0">
            <tr>
                <td style="width: 9px; height: 22px;" >
                    </td>
                <td colspan="3" style="height: 22px" align="left">
                    <table style="width: 792px">
                        <tr>
                            <td style="width: 29px">
                                <img src="Image/logo.gif" /></td>
                            <td style="font-size: 30px; width: 620px;" align="center">
                                New Assembly Process Setup</td>
                        </tr>
                    </table>
                </td>
                <td style="height: 22px">
                </td>
            </tr>
            <tr>
                <td style="width: 9px; height: 111px;" >
                    </td>
                <td colspan="3" style="height: 111px">
            <table style="color: black; vertical-align: baseline; line-height: normal; font-family: Monospace; letter-spacing: normal; text-align: left; background-color: #ffffff; direction: ltr; font-size:  small; width: 795px; background-image: url(Image/Back07.gif);" border="0" bcolor="black" >
                <tr>
                    <td style="width: 186px; height: 28px">
                        Customer</td>
                    <td colspan="3" style="height: 28px">
        <asp:DropDownList ID="ddlCustomer" runat="server" Width="460px" AutoPostBack="True"  Font-Size="Small" Height="24px">
        </asp:DropDownList>
                        <asp:Label ID="lblErr" runat="server" Width="37px"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 186px; height: 28px;">
                        Assembly NO</td>
                    <td style="width: 209px; height: 28px;">
                        <asp:TextBox ID="txtAssemblyNO" runat="server" Width="455px" Font-Size="Small"></asp:TextBox></td>
                    <td style="width: 33px; height: 28px">
                        Rev</td>
                    <td style="width: 5px; height: 28px">
                        <asp:TextBox ID="txtRev" runat="server" Width="53px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="width: 186px; height: 22px;">
                        Assembly Name</td>
                    <td colspan="3" style="height: 22px">
                        <asp:TextBox ID="txtAssemblyName" runat="server" Width="454px" Font-Size="Small"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="width: 186px; height: 22px">
                        Sides</td>
                    <td colspan="3" style="height: 22px">
                        <asp:DropDownList ID="ddlSides" runat="server" Width="234px">
                            <asp:ListItem Value="0">Select One</asp:ListItem>
                            <asp:ListItem>1</asp:ListItem>
                            <asp:ListItem>2</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlSides"
                            ErrorMessage="Please specify how many side for this assy#" InitialValue="0" Width="380px">*</asp:RequiredFieldValidator></td>
                </tr>
            </table>
                    <asp:Label ID="lblErr2" runat="server" Width="632px"></asp:Label></td>
                <td style="height: 111px;">
                </td>
            </tr>
           
            <tr>
                <td style="width: 9px; height: 21px;" >
                    </td>
                <td style="width: 381px; height: 21px; font-weight: bold; font-size: 15px;" align="center">
                    Process Name Selection List</td>
                <td style="width: 39px; height: 21px;">
                </td>
                <td style="height: 21px; width: 393px; font-weight: bold; font-size: 15px;" align="center" >
                    Selected Process</td>
                <td style="height: 21px;" >
                </td>
            </tr>
            <tr>
                <td style="width: 9px; height: 386px;" >
                    </td>
                <td colspan="3" style="height: 386px">
                    <table border="0" style="width: 423px; height: 70px">
    <tr>
      <td height="138" rowspan="11" style="width: 58px">

                    <asp:ListBox ID="ListBox1" runat="server" Height="285px" Width="324px" Font-Size="X-Small">
                    </asp:ListBox></td>
      <td style="width: 58px; height: 29px;"></td>
      <td height="138" rowspan="11" style="width: 48px">
                    <asp:ListBox ID="lstSelectedProcess" runat="server" Height="288px" Width="336px" AppendDataBoundItems="True" Font-Size="X-Small"></asp:ListBox></td>
    </tr>
    <tr>
      <td style="width: 58px; height: 8px;">
                    </td>
    </tr>
    <tr>
      <td height="19" style="width: 58px">
          <asp:ImageButton ID="btnRigth" runat="server" ImageUrl="~/Image/Right.gif" /></td>
    </tr>
    <tr>
      <td height="13" style="width: 58px">
        </td>
    </tr>
                        <tr>
                            <td height="13" style="width: 58px">
                                <asp:ImageButton ID="btnUp" runat="server" ImageUrl="~/Image/up.gif" /></td>
                        </tr>
                        <tr>
                            <td height="13" style="width: 58px">
                    </td>
                        </tr>
                        <tr>
                            <td height="13" style="width: 58px">
                                <asp:ImageButton ID="btnDown" runat="server" ImageUrl="~/Image/Down.gif" /></td>
                        </tr>
                        <tr>
                            <td height="13" style="width: 58px">
        </td>
                        </tr>
                        <tr>
                            <td style="width: 58px; height: 5px;">
                                <asp:ImageButton ID="btnLeft" runat="server" ImageUrl="~/Image/left.gif" /></td>
                        </tr>
                        <tr>
                            <td height="13" style="width: 58px">
                                </td>
                        </tr>
    <tr>
      <td style="height: 23px; width: 58px;">
          </td>
    </tr>
  </table>
                    <asp:Button ID="BtnSave" runat="server" Text="Save" Width="163px" />
                    &nbsp;
                    &nbsp;&nbsp;
                        </td>
                <td style="height: 386px;">
                </td>
            </tr>
        </table>
        <asp:ListBox ID="MyListBox" runat="server" Height="4px" Width="250px" Visible="False"></asp:ListBox>
        &nbsp; &nbsp;
        &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;&nbsp;
   </div>
    </form>
</body>
</html>
