<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HQSNWIPTracking.aspx.vb" Inherits="HQSNWIPTracking" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <style type="text/css">
        .GVFixedHeader
        {
            font-weight: bold;
            background-color: Green;
            position: relative;
            top: expression(this.parentNode.parentNode.parentNode.scrollTop-1);
        }
    </style>
    <title>HQ-WIP TRACKING SYSTEM FOR SERIALIZED</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
    <div>
        <div>
            <table style="background-image: url(Image/Back07.gif)">
                <tr>
                    <td colspan="5">
        <table>
            <tr>
                <td style="width: 106px; height: 10px">
                    WO#
                </td>
                <td style="width: 167px; height: 7px">
                    <asp:TextBox ID="txtWO" runat="server" AutoPostBack="True" Width="163px"></asp:TextBox></td>
                <td style="width: 10px; height: 7px">
                </td>
            </tr>
            <tr>
                <td style="width: 106px; height: 10px">
                    Count:</td>
                <td style="width: 167px; height: 7px">
                    <asp:Label ID="lblCnt" runat="server" Width="124px"></asp:Label></td>
                <td style="width: 10px; height: 7px">
                </td>
            </tr>
        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="5" style="height: 116px">
        <asp:ListBox ID="lstSN" runat="server" Height="189px" Width="298px"></asp:ListBox></td>
                </tr>
                <tr>
                    <td style="width: 36px">
                        <asp:Button ID="btnClear" runat="server" Font-Bold="True" ForeColor="Red" Text="Remove "
                            Width="66px" /></td>
                    <td style="width: 53px">
                        <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                            ValidationGroup="0" Width="76px" /></td>
                    <td style="width: 25px">
                        <asp:Button ID="btnExport" runat="server" Text="ExportExcel" Width="80px" /></td>
                    <td style="width: 25px">
                     <asp:Button ID="btnHome" runat="server" Text="Home" Width="65px" />
                        </td>
                    <td>
                    </td>
                </tr>
            </table>
    </div>
    
   <div>&nbsp</div>
    <div>
        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="#E0E0E0" HeaderStyle-CssClass="GVFixedHeader" Font-Size="12px" Font-Names="Times New Roman,Times,serif">
            <Columns>
                <asp:BoundField HeaderText="AssemblyNO" DataField="AssemblyNO">
                </asp:BoundField>
                <asp:BoundField HeaderText="WO" DataField="WO" >
                </asp:BoundField>
                <asp:BoundField DataField="customername" HeaderText="Customer" />
                <asp:BoundField HeaderText="AssyDescription" DataField="AssyDescription" >
                </asp:BoundField>
                <asp:BoundField HeaderText="KitQty" DataField="KitQty" />
                <asp:BoundField HeaderText="DateStarted" DataField="DateStarted"/>
                <asp:BoundField HeaderText="AOI_B (1)" DataField="67" />
                <asp:BoundField HeaderText="WASH (2)" DataField="29" />
                <asp:BoundField HeaderText="AOI_T (3)" DataField="66" />
                <asp:BoundField HeaderText="DEPANEL (4)" DataField="27" />
                <asp:BoundField HeaderText="WASH2 (5)" DataField="131" />
                <asp:BoundField HeaderText="QC TOP (6)" DataField="35" />
                <asp:BoundField HeaderText="WAVE HAND (7)" DataField="76" />
                <asp:BoundField HeaderText="WASH3 (8)" DataField="132" />
                <asp:BoundField HeaderText="WASH4 (9)" DataField="199" />
                <asp:BoundField HeaderText="WAVE-V (10)" DataField="44" />
                <asp:BoundField HeaderText="WAVE-S (11)" DataField="45" />
                <asp:BoundField HeaderText="MECH (12)" DataField="9" />
                <asp:BoundField HeaderText="AXI (13)" DataField="2" />
                <asp:BoundField HeaderText="ICT (14)" DataField="49" />
                <asp:BoundField DataField="13" HeaderText="FCT (15)" />
                <asp:BoundField DataField="50" HeaderText="Verify 1 (16)" />
                <asp:BoundField HeaderText="Verify 2 (17)" DataField="38" />
                <asp:BoundField HeaderText="VPD (18)" DataField="162" />
                <asp:BoundField HeaderText="HIPOT (19)" DataField="80" />
                <asp:BoundField HeaderText="REWORK (20)" DataField="57" />
                <asp:BoundField HeaderText="ATE TEST (21)" DataField="96" />
                <asp:BoundField HeaderText="TEST 4C (22)" DataField="191" />
                <asp:BoundField HeaderText="TEST FRU (23)" DataField="180" />
                <asp:BoundField HeaderText="TEST FINAL(24)" DataField="143" />
                <asp:BoundField HeaderText="BI (25)" DataField="178" />
                <asp:BoundField HeaderText="FQC (26)" DataField="12" />
                <asp:BoundField HeaderText="FQA (27)" DataField="11" />
                <asp:BoundField HeaderText="Completed Qty" DataField="PACKING" />                
            </Columns>
            <HeaderStyle BackColor="#FFC080" BorderColor="Black" BorderStyle="Ridge" BorderWidth="1px" CssClass="GVFixedHeader" Font-Names="Times New Roman,Times,serif" Font-Size="11px" />
            <FooterStyle Font-Size="Smaller" />
        </asp:GridView>
     </div>
     
    <div>&nbsp</div>
    <div>1-INSPECTION - AOI BOTTOM</div>
    <div>2-WASH - PCBA CLEANING</div>
    <div>3-INSPECTION - AOI TOP</div>
     <div>4-2ND OP - AUTO DEPANEL (ROUTER)</div>
    <div>5-WASH - PCBA CLEANING 2</div>
    <div>6-INSPECTION - SMT QC TOP</div>
    <div>7-WAVE SOLDER - PTH HAND LOAD</div>
    <div>8-WASH - PCBA CLEANING 3</div>
    <div>9-WASH - PCBA CLEANING 4</div>
    <div>10-INSPECTION - WAVE VISUAL</div>
    <div>11-WAVE SOLDER</div>
    <div>12-MECH ASSY - FINAL MECHANICAL</div>
    <div>13-INSPECTION - AXI</div>
    <div>14-TEST - ICT</div>
    <div>15-TEST - FUNCTIONAL 1</div>
    <div>16-TEST - VERIFICATION 1</div>
    <div>17-TEST - VERIFICATION 2</div>
    <div>18-TEST - VPD</div>
    <div>19-TEST - HI POT</div>
    <div>20-REWORK</div>
    <div>21-TEST - ATE TEST</div>
    <div>22-TEST - 4C</div>
    <div>23-TEST - FRU</div>
    <div>24-TEST - FINAL TEST</div>
    <div>25-TEST - BURN IN </div>
    <div>26-INSPECTION - FINAL QC</div>
    <div>27-INSPECTION - FINAL QA</div>
    </form>
</body>
</html>
