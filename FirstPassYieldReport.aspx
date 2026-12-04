<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FirstPassYieldReport.aspx.vb" Inherits="FirstPassYieldReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">

  .header

  {

    font-weight:bold;

    position:absolute;

    background-color:White;

  }

  </style>
</head>
<body  background="Image/Back07.gif">
    <form id="form1" runat="server">
    

      <table border="0" style="border-right: #0033cc thin dashed; border-top: #0033cc thin dashed;
            border-left: #0033cc thin dashed; width: 511px; border-bottom: #0033cc thin dashed">
            <tr>
                <td style="width: 204px">
                    <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                <td style="width: 85px">
                </td>
                <td style="width: 222px">
                </td>
            </tr>
            <tr>
                <td rowspan="9" style="width: 204px">
                    <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"
                        BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"
                        ForeColor="#663399" Height="200px" ShowGridLines="True" Width="220px">
                        <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                        <SelectorStyle BackColor="#FFCC66" />
                        <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                        <OtherMonthDayStyle ForeColor="#CC9966" />
                        <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                        <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                        <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                    </asp:Calendar>
                </td>
                <td colspan="2" style="font-size: 20px; color: red;">
                    First Pass Yield Report</td>
            </tr>
            <tr>
                <td align="left" style="width: 85px">
                </td>
                <td align="left" style="width: 222px">
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 85px">
                    <asp:Button ID="BtnStart" runat="server" Text="Start Day" Width="87px" /></td>
                <td align="left" style="width: 222px">
                    <asp:Label ID="LblStart" runat="server" Text="LblStart" Width="130px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" style="width: 85px; height: 12px">
                    <asp:Button ID="BtnEnd" runat="server" Text=" End Day" Width="86px" /></td>
                <td align="left" style="width: 222px; height: 12px">
                    <asp:Label ID="lblEnd" runat="server" Text="LblEnd" Width="132px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" style="width: 85px">
                    Process</td>
                <td align="left" style="width: 222px">
                    <asp:DropDownList ID="ddlProcess" runat="server" ValidationGroup="go" Width="152px">
                                        </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlProcess"
                        ErrorMessage="Selection Required" InitialValue="99" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td align="left" style="width: 85px; height: 25px">
                    </td>
                <td align="left" style="width: 222px; height: 25px">
                    <asp:DropDownList ID="ddlAssembly" runat="server" Width="112px" Visible="False">
                       
                    </asp:DropDownList>&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlAssembly"
                        ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 85px; height: 14px">WO</td>
                <td style="width: 222px; height: 14px">
                 <asp:DropDownList ID="ddlWO" runat="server" Width="152px">
                       
                    </asp:DropDownList>&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlWO"
                        ErrorMessage="Please Select Report Type" InitialValue="0" ValidationGroup="go">*</asp:RequiredFieldValidator></td>
             
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnGo" runat="server" Height="25px" Text="GO" ValidationGroup="go"
                        Width="88px" /></td>
            </tr>
            <tr>
                <td colspan="2" style="height: 2px">
                    <asp:Label ID="lblErr" runat="server" Width="251px"></asp:Label></td>
            </tr>
        </table>
        <asp:Panel ID="Panel1" runat="server" Style="position: absolute; left: 528px; top: 8px;" Height="584px" Width="312px" ScrollBars="Vertical">
          <asp:GridView ID="GridView2" runat="server" BackColor="Black" BorderColor="Black"
            BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" Font-Bold="False"
           OnRowDataBound="GridView2_RowDataBound"
            Font-Size="Small" HorizontalAlign="Center" 
             Width="264px" Height="136px"  PageSize="25">
            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" VerticalAlign="Bottom" />
            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
        </asp:Panel>
              
               
      
             
       
    
        
    
   
    </form>
</body>
</html>
