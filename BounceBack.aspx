<%@ Page Language="VB" AutoEventWireup="false" CodeFile="BounceBack.aspx.vb" Inherits="BounceBack" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <div style="z-index: 102; left: 12px; width: 57px; position: absolute; top: 20px;
                height: 18px">
                <asp:Button ID="btnHome" runat="server" Text="Home" />
            </div>
            <center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;</center>
                <center>
                    &nbsp;<center>
                        <table border="0" style="width: 323px; background-color: #99ccff">
                            <tr>
                                <td colspan="2" style="font-size: 30px; color: #3366cc; height: 16px">
                                    Please Enter Wo #</td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 268px; height: 6px">
                                    <asp:Label ID="lblWo" runat="server" Text="WO" Width="84px"></asp:Label></td>
                                <td align="left" style="width: 295px; height: 6px">
                                    <asp:TextBox ID="txtWo" runat="server" Width="112px"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="height: 25px">
                                    <asp:Label ID="lblErr2" runat="server" Width="272px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="height: 12px">
                                    <asp:Button ID="btnSubmit" runat="server" Text="GO" Width="101px" /></td>
                            </tr>
                        </table>
                    </center>
                </center>
            </center>
        </div>
    
    </div>
    </form>
</body>
</html>
