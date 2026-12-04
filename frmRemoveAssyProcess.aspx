<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmRemoveAssyProcess.aspx.vb" Inherits="frmRemoveAssyProcess" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Remove Existing Assy Route</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue" Text="Home" /><br />
                <br />
                <center>
                    <table border="0" style="font-size: 12px; width: 570px; background-color: #99ccff">
                        <tr>
                            <td align="center" colspan="3" style="font-weight: bold; font-size: 25px; height: 31px">
                                Remove Existing Assembly Process
                            </td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style="width: 94px; background-color: transparent">
                                Assembly #</td>
                            <td align="left" colspan="2" style="width: 276px; background-color: transparent">
                                <asp:DropDownList ID="ddlAssy" runat="server" AutoPostBack="True" Width="360px">
                                </asp:DropDownList></td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style="width: 94px; height: 28px; background-color: transparent">
                                Assy. Description</td>
                            <td align="left" colspan="2" style="width: 276px; height: 28px; background-color: transparent">
                                <asp:TextBox ID="txtDescription" runat="server" AutoPostBack="True" Width="453px"></asp:TextBox></td>
                        </tr>
                        <tr style="color: #000000">
                            <td align="left" style="width: 94px; height: 23px; background-color: transparent">
                                Rev</td>
                            <td align="left" colspan="2" style="width: 276px; height: 23px; background-color: transparent">
                                <asp:Label ID="lblRev" runat="server" Text="Label" Width="222px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 94px; height: 16px; background-color: transparent">
                            </td>
                            <td align="left" colspan="2" style="width: 276px; height: 16px; background-color: transparent; text-align: center;">
                                <asp:Button ID="btnSubmit" runat="server" Text="Remove" Width="137px" /></td>
                        </tr>
                    </table>
                    <asp:GridView ID="gvToute" runat="server" BackColor="LightSteelBlue" BorderColor="#CCCCCC"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="570px">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <RowStyle ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                    &nbsp;
                </center>
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
