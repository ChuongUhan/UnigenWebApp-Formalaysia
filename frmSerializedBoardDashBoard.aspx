<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmSerializedBoardDashBoard.aspx.vb" Inherits="frmSerializedBoardDashBoard" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Serialized Board Dash Board</title>

</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div >
      
       
            <table style="height: 77px; border-right: #0066cc thin dashed; border-top: #0066cc thin dashed; border-left: #0066cc thin dashed; border-bottom: #0066cc thin dashed;">
                <tr>
                    <td style="width: 38px; height: 159px" valign="top">
                        </td>
                    <td style="height: 159px">
                    </td>
                    <td align="left" style="width: 304px; height: 159px" valign="middle">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/logo.gif" /><br />
                    
                        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="View1" runat="server">
                <table>
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            Login</td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txtUserID" runat="server" TextMode="Password" Width="250px"></asp:TextBox></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                            <asp:Button ID="btnLogin" runat="server" Text="login" Width="68px" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:Label ID="lblErr" runat="server" Font-Size="Medium" ForeColor="Red" Width="270px"></asp:Label></td>
                    </tr>
                </table>
            </asp:View>
            <asp:View ID="View2" runat="server">
                <table>
                    <tr>
                        <td style="width: 161px">
                        </td>
                        <td style="width: 100px">
               <asp:Button ID="btnPrevious1" runat="server" Text="Previous"  OnClick="PreviousClick" Width="68px" /></td>
                        <td style="width: 145px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 161px">
                            WO</td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txtWO" runat="server" Width="250px"></asp:TextBox></td>
                        <td style="width: 145px">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Missing WO" ControlToValidate="txtWO" ValidationGroup="Next1">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 161px">
                            </td>
                        <td style="width: 100px">
                            <asp:Button ID="btnNext1" runat="server" Text="Next" Width="68px" ValidationGroup="Next1" /></td>
                        <td style="width: 145px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:Label ID="lblErr1" runat="server" Font-Size="Medium" ForeColor="Red" Width="276px"></asp:Label></td>
                    </tr>
                </table>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Next1" />
            </asp:View>
            <asp:View ID="View3" runat="server">
                <table>
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                <asp:Button ID="btnProvious1" runat="server" Text="Previous" OnClick="PreviousClick" Width="68px" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                        Process</td>
                        <td style="width: 100px">
                <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="0" Width="250px">
                        </asp:DropDownList></td>
                        <td style="width: 100px">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                            ErrorMessage="RequiredFieldValidator" InitialValue="0" ValidationGroup="go" Width="11px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            </td>
                        <td style="width: 100px">
                        <asp:Button ID="btnGO" runat="server" Text="GO" Width="68px" ValidationGroup="go" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        <asp:Label ID="lblErr2" runat="server" Width="272px" ForeColor="Red"></asp:Label></td>
                    </tr>
                </table>
                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ValidationGroup="go" />
            </asp:View>
                        </asp:MultiView>&nbsp;
                        <br />
                    </td>
                    <td style="height: 159px">
                    </td>
                    <td style="height: 159px">
                    </td>
                </tr>
            </table>
           
    </div>
        &nbsp;
    </form>
</body>
</html>
