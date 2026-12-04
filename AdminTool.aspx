<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AdminTool.aspx.vb" Inherits="AdminTool" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Admin Tool</title>
    <script type="text/javascript">
      var previousColor;
      function ChangeColor()
      {
          previousColor = window.event.srcElement.style.color;
          window.event.srcElement.style.color = "#FF0000";
      }
      function RestoreColor()
      {
          window.event.srcElement.style.color = previousColor;
      }
  </script>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
        &nbsp; &nbsp; &nbsp; &nbsp;
        <br />
        <table style="border-right: #0033ff thin solid; border-top: #0033ff thin solid; border-left: #0033ff thin solid; border-bottom: #0033ff thin solid; background-color: transparent">
            <tr>
                <td style="width: 3px; height: 75px">
                </td>
                <td align="center" colspan="3" style="font-weight: bold; height: 75px; background-color: transparent">
        <img src="Image/logo.gif" style="border-right: #3333ff thin dashed; border-top: #3333ff thin dashed; border-left: #3333ff thin dashed; border-bottom: #3333ff thin dashed" ></td>
                <td style="width: 3px; height: 75px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" colspan="3" style="font-weight: bold; height: 16px; background-color: transparent;">
                    Maintenance</td>
                <td style="width: 3px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                   <a href="Customer.aspx"onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> Edit Customer</a></td>
                <td style="width: 3px">
                </td>
                <td style="width: 3px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                    <a href="TravelerSetup.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">New Assembly</a></td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 21px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                   
                   <a href= "LinkWOAssyRoute.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Link WO &amp; Assy Route </a></td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 21px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                    <a href="NewSupplier.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">  New Supplier </a></td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                    <a href="uploadMPI.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Upload MPI</a></td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 21px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                  <a href= "NewManufacturer.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> New Manufacturer</a></td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                      <a href="OrderList.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">WO Log </a></td>
                <td style="width: 3px">
                </td>
                <td style="width: 3px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                   <a href="UserLogin.aspx?ID=EditUser" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">New User&nbsp;</a>
                </td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 21px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                  <a href="frmRemoveAssyProcess.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">  Remove Assy Process </a>  </td>
                <td style="height: 21px">
                </td>
                <td style="width: 3px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 16px; width: 3px;">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                    <a href="frmUpdateWo.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Update WO QTY</a></td>
                <td style="height: 16px">
                </td>
                <td style="width: 3px; height: 16px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 16px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                    
                   <a href= "SMTProfile.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Setup Reflow Profile Log</a></td>
                <td style="height: 16px">
                </td>
                <td style="width: 3px; height: 16px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 16px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent;">
                </td>
                <td align="left" style="height: 16px; background-color: transparent; width: 195px;">
                  <a href="SMTProfileUpdate.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Update Reflow Profile Log</a></td>
                <td style="height: 16px">
                </td>
                <td style="width: 3px; height: 16px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 16px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent">
                </td>
                <td align="left" style="width: 195px; height: 16px; background-color: transparent">
                 <a  href="Assy_Profile.aspx"> Link Assembly SMT Profile</a></td>
                <td style="height: 16px">
                </td>
                <td style="width: 3px; height: 16px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px; height: 16px">
                </td>
                <td align="center" style="height: 16px; background-color: transparent">
                </td>
                <td align="left" style="width: 195px; height: 16px; background-color: transparent">
                  <a  href="UploadReadSNFile.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">  Upload SN File</a></td>
                <td style="height: 16px">
                </td>
                <td style="width: 3px; height: 16px">
                </td>
            </tr>
        </table>
    
    </div>

    </form>
</body>
</html>
