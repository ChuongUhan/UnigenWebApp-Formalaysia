<%@ Page Language="VB" AutoEventWireup="false" CodeFile="InspectionRpt.aspx.vb" Inherits="InspectionRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Inline Inspection Report</title>
</head>
<body background="Image/Back07.gif">
    <form id="form1" runat="server">
   
       <center>
           &nbsp;
           <div style="z-index: 101; left: 0px; width: 104px; position: absolute; top: 4px; height: 16px">
               <asp:Button ID="btnHome" runat="server" Text="Home" />
               </div>
          
       
        <table style="left: -170px; top: -566px">
            <tr>
                <td style="width: 100px">
                            <img src="Image/logo.gif" /></td>
                <td align="center" colspan="3" style="font-weight: normal; font-size: 20pt">
                    Inline Quality Inspection Report</td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 21px" align="left">
                    Customer</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblCustomer" runat="server" Width="173px"></asp:Label></td>
                <td style="width: 187px; height: 21px" align="left">
                            Assembly #</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblAssy" runat="server" Width="141px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 21px;" align="left">
                            WO</td>
                <td style="width: 100px; height: 21px;" align="left">
                            <asp:Label ID="lblWO" runat="server" Width="138px"></asp:Label></td>
                <td style="width: 187px; height: 21px;" align="left">
                            Control Point</td>
                <td style="width: 100px; height: 21px;" align="left">
                    <asp:Label ID="lblControlPoint" runat="server" Width="92px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px" align="left">
                            Kit Qty</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                <td style="width: 187px" align="left">
                            Shift</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblShift" runat="server" Width="100px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px" align="left">
                            Inspector</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblInspector" runat="server" Width="100px"></asp:Label></td>
                <td style="width: 187px" align="left">
                    Line</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblLine" runat="server" Width="136px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px" align="left">
                    Pass Brd Qty</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblPass" runat="server" Width="134px"></asp:Label></td>
                <td style="width: 187px" align="left">
                    Total Pass Brd Qty</td>
                <td style="width: 100px" align="left">
                            <asp:Label ID="lblTotalPass" runat="server" Width="136px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 21px" align="left">
                    Failed Brd Qty</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblFail" runat="server" Width="74px"></asp:Label></td>
                <td style="width: 187px; height: 21px" align="left">
                    Total Failed Brd Qty</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblTotalFail" runat="server" Width="98px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 21px" align="left">
                    Inspection Yield</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblYield" runat="server" Width="100px"></asp:Label></td>
                <td style="width: 187px; height: 21px" align="left">
                            Over All Inspection Yield</td>
                <td style="width: 100px; height: 21px" align="left">
                            <asp:Label ID="lblAllYield" runat="server" Width="112px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
        </table>
        <asp:GridView ID="gvInspectionCrossTable" runat="server" Width="687px" style="left: -170px; top: -566px" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" HorizontalAlign="Center">
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
        </asp:GridView>
           &nbsp;
             </center>
    </form>
</body>
</html>
