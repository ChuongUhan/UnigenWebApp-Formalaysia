<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ScanPanelBarcodeComponentID.aspx.vb" Inherits="ScanPanelBarcodeComponentID" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Scan Panel Barcode + ComponentID</title>
</head>
<body  style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View1" runat="server">
                        <table>
                            <tr>
                                <td style="width: 45px">
                                    USER</td>
                                <td style="width: 60px">
                                    <asp:TextBox ID="TextBox1" runat="server" Width="86px"></asp:TextBox></td>
                                <td style="width: 70px">
                                    <asp:Button ID="Btnlogin" runat="server" Text="login" Width="66px" /></td>
                            </tr>
                        </table>
                        <input id="Hidden1" runat="server" style="width: 55px" type="hidden" />
                    </asp:View>
                    <asp:View ID="View2" runat="server">
                <table>
                    <tr>
                        <td colspan="5" style="height: 59px">
                            <table>
                                <tr>
                                    <td style="width: 106px; height: 7px">
                                        PanelBarcode</td>
                                    <td style="width: 158px; height: 7px">
                                        <asp:TextBox ID="txtPanelBarcode" runat="server" AutoPostBack="True" Width="275px"></asp:TextBox></td>
                                    <td style="width: 10px; height: 7px">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 106px; height: 7px">
                                        ComponentID</td>
                                    <td style="width: 158px; height: 7px">
                                        <asp:TextBox ID="txtComponentID" runat="server" AutoPostBack="True" Width="275px"></asp:TextBox></td>
                                    <td style="width: 10px; height: 7px">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtComponentID"
                                            ErrorMessage="Missing ComponentID Entry" ValidationGroup="Submit" SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
                                </tr>
                                <tr style="color: #000000">
                                    <td style="width: 106px; height: 7px">
                                        Count:</td>
                                    <td style="width: 158px; height: 7px">
                                        <asp:Label ID="lblCnt" runat="server" Width="124px"></asp:Label></td>
                                    <td style="width: 10px; height: 7px">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="left" colspan="1" style="width: 248px; height: 59px;" valign="top">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Submit"
                                Width="248px" Height="78px" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5" style="height: 165px">
                            <asp:ListBox ID="lstSN" runat="server" Height="334px" Width="392px"></asp:ListBox></td>
                        <td colspan="1" style="width: 248px; height: 165px" align="left" valign="top">
                            <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 36px">
                            <asp:Button ID="btnClear" runat="server" Font-Bold="True" ForeColor="Red" Text="Remove "
                                Width="66px" /></td>
                        <td style="width: 53px">
                            <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                                ValidationGroup="Submit" Width="76px" /></td>
                        <td style="width: 25px">
                            <asp:Button ID="btnHome" runat="server" Text="Home" Width="65px" /></td>
                        <td style="width: 23px">
                        </td>
                        <td>
                        </td>
                        <td style="width: 248px">
                        </td>
                    </tr>
                </table>
                    </asp:View>
                </asp:MultiView><br />
                <br />
                <br />
                <br />
                <br />
                &nbsp;</div>
        </div>
        &nbsp;
    
    </div>
    </form>
</body>
</html>
