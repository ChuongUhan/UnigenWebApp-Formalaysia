<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FirstArticle1.aspx.vb" Inherits="FirstArticle1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>First Article Checklist</title>
</head>
<body style="background-image: url(Image/Back07.gif); page-break-before: always;">
    <form id="form1" runat="server">
    &nbsp;<center><div  >
        &nbsp;<table style="text-align: left">
            <tr>
                <td style="width: 129px; height: 21px">
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/home.gif" /></td>
                <td colspan="4" style="font-weight: bold; font-size: 20pt; color: #0000cc; font-style: italic;
                    height: 21px; text-align: center">
                    First Article Check List</td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 129px; height: 21px;">
                    Assembly No.</td>
                <td style="width: 1px; height: 21px;">
                    <asp:Label ID="lblAssy" runat="server" meta:resourcekey="lblAssyResource1" Width="221px"></asp:Label></td>
                <td style="height: 21px">
                </td>
                <td style="width: 98px; height: 21px">
                    Customer</td>
                <td style="width: 121px; height: 21px">
                    <asp:Label ID="lblCustomer" runat="server" meta:resourcekey="lblCustomerResource1"
                        Width="217px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 129px; height: 21px;">
                    WO</td>
                <td style="width: 1px; height: 21px;">
                    <asp:Label ID="lblWO" runat="server" meta:resourcekey="lblWOResource1" Width="139px"></asp:Label></td>
                <td style="height: 21px">
                </td>
                <td style="width: 98px; height: 21px">
                    Kit Qty</td>
                <td style="width: 121px; height: 21px">
                    <asp:Label ID="lblKitQty" runat="server" meta:resourcekey="lblKitQtyResource1" Width="139px"></asp:Label></td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 129px">
                    Line &nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlLine"
                        ErrorMessage="Please select a line" InitialValue="12" ValidationGroup="Submit" Width="2px">*</asp:RequiredFieldValidator></td>
                <td style="width: 1px">
                    <asp:DropDownList ID="ddlLine" runat="server" Width="144px">
                    </asp:DropDownList></td>
                <td>
                    </td>
                <td style="width: 98px">
                    PCB Side &nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlPCBSide"
                        ErrorMessage="Please selecta pcb side" InitialValue="0" meta:resourcekey="RequiredFieldValidator1Resource1"
                        ValidationGroup="Submit" Width="18px">*</asp:RequiredFieldValidator></td>
                <td style="width: 121px">
                    <asp:DropDownList ID="ddlPCBSide" runat="server" AutoPostBack="True" meta:resourcekey="ddlPCBSideResource1"
                        ValidationGroup="Submit" Width="143px">
                    </asp:DropDownList>
                </td>
                <td>
                    </td>
            </tr>
            <tr>
                <td style="width: 129px;">
                    User</td>
                <td style="width: 1px;">
                    <asp:Label ID="lbluser" runat="server" meta:resourcekey="lbluserResource1" Width="146px"></asp:Label></td>
                <td>
                </td>
                <td style="width: 98px">
                    Date &amp; Time</td>
                <td style="width: 121px">
                    <asp:Label ID="lblDate" runat="server" Text="Label" Width="178px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="6" style="height: 78px">
                    <asp:GridView ID="GVCheckList" runat="server" AutoGenerateColumns="False" BackColor="White"
                        BorderColor="Blue" BorderStyle="Dashed" BorderWidth="1px" CaptionAlign="Top"
                        CellPadding="3" CssClass="myStyleSheet"
                        meta:resourcekey="gvKittinigResource1" Width="751px" GridLines="Vertical">
                        <Columns>
                            <asp:TemplateField HeaderText="ChecklistID" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ChecklistID") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("ChecklistID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="First Article Checklist">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Checklist") %>'></asp:TextBox>
                                </EditItemTemplate>
                              
                                <ItemTemplate>
                                 <asp:Label ID="Label5" runat="server" Text='<%# Bind("ChecklistID") %>' Font-Size="Large" ForeColor="Black"></asp:Label>.
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("Checklist") %>' Font-Size="Large" ForeColor="Black"></asp:Label>
                                    <br />
                                       &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Repeater ID="Repeater1" runat="server" >
                                   
                                     <ItemTemplate>
                                       <%#(Container.DataItem("ChecklistItem"))%>
                                                                        </ItemTemplate>
                                  
                                     <SeparatorTemplate>,</SeparatorTemplate>
                                 
                                    </asp:Repeater>
                                     
                                </ItemTemplate>
                                <ItemStyle Width="600px" Font-Size="Small" Font-Bold="False" ForeColor="Blue" Font-Overline="False" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Inspection Status" meta:resourcekey="TemplateFieldResource3">
                                <FooterTemplate>
                                                                   </FooterTemplate>
                                <ItemTemplate>
                                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" Font-Size="Small" Height="1px"
                                        meta:resourcekey="RadioButtonList1Resource1" Width="109px" RepeatDirection="Horizontal">
                                        <asp:ListItem meta:resourcekey="ListItemResource4" Value="1">Accept</asp:ListItem>
                                        <asp:ListItem meta:resourcekey="ListItemResource5" Value="2">Reject</asp:ListItem>
                                        <asp:ListItem meta:resourcekey="ListItemResource6" Selected="True" Value="3">N/A</asp:ListItem>
                                    </asp:RadioButtonList>
                                </ItemTemplate>
                                <ItemStyle Width="100px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Comments/Reject Reason">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Width="52px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txDetailComment" runat="server" Width="234px" Height="38px" TextMode="MultiLine"></asp:TextBox>
                                </ItemTemplate>
                           
                                
                                <ItemStyle BackColor="FloralWhite" Width="250px" />
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                        <RowStyle Font-Size="Small" VerticalAlign="Middle" Wrap="False" BackColor="#EEEEEE" ForeColor="Black" />
                        <PagerStyle BackColor="MediumPurple" ForeColor="Black" HorizontalAlign="Center" BorderColor="#0000C0" BorderStyle="Dashed" BorderWidth="1px" />
                        <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                        <EditRowStyle Font-Size="Small" />
                        <AlternatingRowStyle BackColor="Gainsboro" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="width: 129px; height: 22px;">
                    Inspection Status&nbsp;
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="RadioButtonList2"
                        ErrorMessage="Please Provide Inspection Status" InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                <td style="width: 1px; height: 22px;">
                    <asp:RadioButtonList ID="RadioButtonList2" runat="server" Height="19px" meta:resourcekey="RadioButtonList2Resource1"
                        RepeatDirection="Horizontal" RepeatLayout="Flow" ValidationGroup="Submit" Width="236px">
                        <asp:ListItem meta:resourcekey="ListItemResource1" Text="Accept" Value="1"></asp:ListItem>
                        <asp:ListItem meta:resourcekey="ListItemResource2" Text="Reject" Value="2"></asp:ListItem>
                        <asp:ListItem Selected="True" Value="0">N/A</asp:ListItem>
                    </asp:RadioButtonList>
                    </td>
                <td style="height: 22px">
                    </td>
                <td style="width: 98px; height: 22px">
                </td>
                <td style="width: 121px; height: 22px">
                </td>
                <td style="height: 22px">
                </td>
            </tr>
            <tr>
                <td style="width: 129px; height: 26px;">
                    Comments</td>
                <td colspan="5" style="height: 26px">
                    <asp:TextBox ID="txtComment" runat="server" Width="457px"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="width: 129px; height: 19px;"></td>
                <td style="width: 1px; height: 19px;">
                    <asp:Button ID="btnSubmit" runat="server" BackColor="Honeydew" BorderColor="White"
                        meta:resourcekey="btnSubmitResource1" Text="Submit" ValidationGroup="Submit"
                        Width="70px" /></td>
                <td style="height: 19px;">
                </td>
                <td style="width: 98px; height: 19px;">
                </td>
                <td style="width: 121px; height: 19px;">
                </td>
                <td style="height: 19px;">
                </td>
            </tr>
            <tr>
                <td colspan="2" style="height: 96px" valign="top"><asp:ValidationSummary ID="ValidationSummary1" runat="server" Height="60px" ValidationGroup="Submit" Width="264px" /></td>
                <td colspan="1" style="height: 96px">
                </td>
                <td colspan="1" style="width: 98px; height: 96px">
                </td>
                <td colspan="1" style="width: 121px; height: 96px">
                </td>
                <td colspan="1" style="height: 96px;">
                </td>
            </tr>
        </table>
             
    </div>
    </center>
           </form>
</body>
</html>
