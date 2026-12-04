<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Elephant.aspx.vb" Inherits="Elephant" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Elephant</title>
</head>
<body background="Image/bg_blue_2.gif">
    <form id="form1" runat="server" >
    <div >
        <img src="Image/running.gif" style="width: 237px" /><br />
                 <table style="width: 240px">
                     <tr>
                         <td style="width: 240px">
                             <asp:Button ID="btnHome" runat="server" Text="Home" Width="94px" /></td>
                     </tr>
                <tr>
                    <td style="width: 240px">
                           <a href="ElephantPassQA.aspx">  Elephant Status</a></td>
                </tr>
                <tr>
                    <td style="width: 240px; height: 15px;">
                        <a href="ElephantFamilyStatus.aspx">Elephant Subassembly Status</a></td>
                </tr>
                <tr>
                    <td style="width: 240px; height: 18px;">
                      <a href="frmFaWO.aspx">FA inventory Status</a></td>
                </tr>
                     <tr>
                         <td style="width: 240px; height: 18px">
                        <a href="FAReceivedSnStatus.aspx"> FA Debug Details</a></td>
                     </tr>
                     <tr>
                         <td style="width: 240px; height: 18px">
                        <a href="ElephantBySO.aspx">Shipped  Elephant</a>
                         </td>
                     </tr>
                     <tr>
                         <td style="width: 240px; height: 18px">
                       <a href="ElephantTrunkEarSO.aspx">     Trunk--&gt;Elephant-SO#</a> </td>
                     </tr>
            </table>
   
        <img src="Image/elephant.gif" style="width: 239px; height: 238px" /><center >
            &nbsp;&nbsp;</center>
    </div>
    </form>
</body>
</html>
