<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UploadMPI.aspx.vb" Inherits="UploadMPI" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>MPI Upload For On Line Display</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
      
        <table border=1>
            <tr>
                <td colspan="2" style="width: 458px">
                    <img src="Image/logo.gif" /></td>
                <td align="center" style="font-weight: bold; font-size: 20px; color: #3366cc;">
                    Upload MPI
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 153px">
                    Customer</td>
                <td colspan="2" style="width: 458px">
                    <asp:DropDownList ID="ddlCustomer" runat="server" AutoPostBack="True" Font-Size="Small"
                        Height="24px" Width="455px">
                    </asp:DropDownList></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 153px">
                    Assembly</td>
                <td colspan="2" style="width: 458px">
                    <asp:DropDownList ID="ddlAssembly" runat="server" Width="455px">
                    </asp:DropDownList></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 153px; height: 6px;">
                    MPI File Source</td>
                <td colspan="2" style="width: 458px; height: 6px;">
                    <asp:FileUpload ID="FileUpload1" runat="server" Font-Size="Small" Height="21px" Width="453px" /></td>
                <td style="height: 6px">
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lblErr2" runat="server" Width="618px"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="2" style="width: 458px">
                </td>
                <td style="width: 100px">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="114px" /></td>
                <td>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
