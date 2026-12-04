<%@ Page Language="VB" AutoEventWireup="false" CodeFile="IssueRMA.aspx.vb" Inherits="IssueRMA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Issue RMA#</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;</div>
        <table border="1" style="width: 977px; height: 457px">
            <tr>
                <td style="height: 113px">
                </td>
                <td style="width: 781px; height: 113px">
                    <table border="1" style="width: 789px; height: 38px">
                        <tr>
                            <td align="center" rowspan="3" style="width: 128px" valign="middle">
                                <img src="Image/logo.gif" /></td>
                            <td style="width: 100px; height: 15px">
                            </td>
                            <td style="width: 100px; height: 15px">
                            </td>
                            <td style="width: 100px; height: 15px">
                            </td>
                            <td style="width: 100px; height: 15px">
                            </td>
                            <td style="width: 100px; height: 15px">
                            </td>
                            <td style="width: 100px; height: 15px">
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="6" style="font-weight: bold; font-size: 20pt; height: 13px">
                                ISSUE RMA#</td>
                        </tr>
                        <tr>
                            <td style="width: 100px; height: 23px">
                            </td>
                            <td style="width: 100px; height: 23px">
                            </td>
                            <td style="width: 100px; height: 23px">
                            </td>
                            <td style="width: 100px; height: 23px">
                            </td>
                            <td style="width: 100px; height: 23px">
                            </td>
                            <td style="width: 100px; height: 23px">
                            </td>
                        </tr>
                    </table>
       <table border=1 style="width: 790px">
            <tr>
                <td style="width: 157px">
                    RMA#</td>
                <td style="width: 121px">
                    <asp:TextBox ID="txtRMA" runat="server" Width="187px"></asp:TextBox></td>
                <td style="width: 262px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtRMA"
                        ErrorMessage="Missing RMA#">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 157px; height: 23px;">
                    Date Issue RMA</td>
                <td style="width: 121px; height: 23px;">
                    <asp:TextBox ID="txtDate" runat="server" Width="188px"></asp:TextBox></td>
                <td style="width: 262px; height: 23px;">
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtDate"
                        ErrorMessage="Inval;ide date format" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator></td>
            </tr>
           <tr>
               <td style="width: 157px; height: 23px">
                   Customer</td>
               <td style="width: 121px; height: 23px">
                   <asp:TextBox ID="txtCustomer" runat="server" Width="415px"></asp:TextBox></td>
               <td style="width: 262px; height: 23px">
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtCustomer"
                       ErrorMessage="Missing Customer Name">*</asp:RequiredFieldValidator></td>
           </tr>
           <tr>
               <td style="width: 157px; height: 23px">
                   Sales Man</td>
               <td style="width: 121px; height: 23px">
                   <asp:DropDownList ID="ddlSaleMan" runat="server" Width="228px">
                   </asp:DropDownList></td>
               <td style="width: 262px; height: 23px">
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlSaleMan"
                       ErrorMessage="Missing sales  man" InitialValue="0">*</asp:RequiredFieldValidator></td>
           </tr>
        </table>
        <asp:GridView ID="GVRMADetail" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="#CC9966" BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="789px" Height="146px">
            <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
            <RowStyle BackColor="White" ForeColor="#330099" />
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" />
                <asp:TemplateField HeaderText="OLD SALE#">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("[SALE#]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtSale" runat="server" Width="200px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RMA Type">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("RetrunType") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:DropDownList ID="ddlReturnType" runat="server" Width="136px">
                        </asp:DropDownList>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Return Reason">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ReturnReason") %>' Width="329px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtReturnReason" runat="server" Width="338px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
            <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="#FFFFCC" />
        </asp:GridView>
                </td>
                <td style="height: 113px; width: 324px;">
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Width="162px"></asp:Label></td>
            </tr>
            <tr>
                <td>
                </td>
                <td style="auto; width: 781px;" align=center>
                    <asp:Button ID="btnSave" runat="server" Text="Save" Width="169px" /></td>
                <td style="width: 324px">
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
