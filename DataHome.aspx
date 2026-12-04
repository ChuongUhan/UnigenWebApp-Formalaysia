<%@ Page Language="VB" AutoEventWireup="false" CodeFile="DataHome.aspx.vb" Inherits="DataHome" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Unigen Quality Data Home Page</title>
   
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
<body  style ="background-image: url(Image/Back07.gif)">
    <form id="form1"  runat="server">
       
        <table border="0" style="border-right: #3300ff thin solid; border-top: #3300ff thin solid; border-left: #3300ff thin solid; border-bottom: #3300ff thin solid">
            <tr>
                <td style="height: 73px; width: 3px;">
                </td>
                <td align="center" colspan="3" style="font-weight: bold; width: 190px; height: 73px;
                    background-color: transparent">
        <img src="Image/logo.gif" style="width: 187px; border-right: #3333ff thin dashed; border-top: #3333ff thin dashed; border-left: #3333ff thin dashed; border-bottom: #3333ff thin dashed;" /></td>
                <td style="height: 73px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" colspan="3" style="background-color: transparent; font-weight: bold; width: 190px;">
                    QC Data Entry</td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    
                      <a href="QCUSerLogin.aspx?ID=QC" onmouseover="ChangeColor();"  onmouseout="RestoreColor();" >SMT QC </a></td>
                <td style="width: 3px; height: 21px;">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="UserLogin.aspx?ID=Receiving" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Receiving Inspection</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                     <a href="QcUserLogin.aspx?ID=1st article" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">1st Article Check</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 20px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="QCUserLogin.aspx?ID=QA" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">FQA</a>
                <td style="width: 3px; height: 20px;">
                </td>
               
            </tr>
            <tr>
                <td style="height: 20px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                                 
                     <a href="QCUserLogin.aspx?ID=FQC" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">FQC</a>
                    
                <td style="width: 3px; height: 20px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                      <a href="TestingLogin.aspx?ID=Testing User" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">FT/SPD/CTC Testing</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                   <A href="QCUSerLogin.aspx?ID=Re Inspection" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Re Inspection</A></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                 
                <A href="frmSerializedBoardDashBoard.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Serialized Board</A> 
                </td>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                     <a href="QCUSerLogin.aspx?ID=5DX" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> 5DX</a></td>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                  <a href="SubRouteTransferlogin.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Sn Board Sub Transaction</a> </td>
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            
            
            
           
            
            
            
            
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                                      
                        <a href="QCUSerLogin.aspx?ID=PTH QC" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">PTH QC</a></td>
                    
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" colspan="3" style="background-color: transparent; width: 190px; font-weight: bold;">
                    Repair Center</td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                     <a href="FALabLogin.aspx?ID=FaReceiving" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Receiving</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="FALabLogin.aspx?ID=FaDebug" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> Debug Log</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                  <a href="RptFADebuglog.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> Debug Rpt</a></td>
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                    <a href="FALabLogin.aspx?ID=SFaReceiving" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Recv SN F Board</a>
                </td>
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                   <a href="FALabLogin.aspx?ID=DebugSBaord" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Debug SN Board</a>
                </td>
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                    <a href="FALabLogin.aspx?ID=ReturnDebugSBaord" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Update SN Batch Status</a>
                 </td>
                <td style="width: 3px; height: 21px">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px; height: 23px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent; height: 23px;">
                    
                    <a href="SerialBoardDubugRptHome.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Search SN Debug Info </a> </td>
                <td style="width: 3px; height: 23px">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td align="center" colspan="3" style="background-color: transparent; font-weight: bold; width: 190px;">
                    QC Reports</td>
                <td style="height: 23px">
                </td>
            </tr>
            
                     
            
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="RPT1stArticle.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">1st Article Rpt </a>
                </td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                     <a href="DailyReptSelection.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Daily Summary</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="RptWeekSelection.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Weekly Summary</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="RptMonthSelection.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Monthly Summary</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="ReceivigInspectionRptSelection.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Incoming Inspection Rpt</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                        <a href="SelectSupplierRept.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Supplier/Mfger Rpt</a></td>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                   <a href="RptTesting.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Testing Report</a></td>
                <td style="height: 21px; width: 3px;">
                </td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                   <a href="RptFQALOG.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">FQA Log</a></td>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
            
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                    <a href="SerialBoardWIPSearch.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">SN WIP Status</a></td>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
            
             
            
            
            <tr>
                <td style="width: 3px">
                </td>
                <td align="center" colspan="3" style="background-color: transparent; font-weight: bold; width: 190px;">
                    Others
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                   <a href="EnterWO.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> New WO</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                   <a href="AdminTool.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Admin Tool</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 3px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                  <a href = "UPLMattachmentLookup.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">UPLM attachments</a></td>
                <td style="height: 3px; width: 3px;">
                </td>
                <td style="height: 3px">
                </td>
            </tr>
            
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                  <a href= "ReprintTraveler.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Re-Print Traveller</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 3px">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent">
                 <a href="Elephant.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();"> Elephant</a></td>
                <td style="width: 3px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
               <td align="left" style="width: 183px; background-color: transparent;">
                  <a href= "AcumulativeSNProcessStaus.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">Serial Board Status</a></td>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
            <tr>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="background-color: transparent; width: 3px;">
                </td>
                <td align="left" style="width: 183px; background-color: transparent;">
                  <a href= "HDDHome.aspx" onmouseover="ChangeColor();"  onmouseout="RestoreColor();">HDD Erase</a></td>
                <td style="height: 23px; width: 3px;">
                </td>
                <td style="height: 23px">
                </td>
            </tr>
        </table>
        <br />
        &nbsp;<br />
        <br />
        
    </form>
</body>
</html>
