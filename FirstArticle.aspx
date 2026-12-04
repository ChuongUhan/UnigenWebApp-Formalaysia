<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FirstArticle.aspx.vb" Inherits="FirstArticle" Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>First Article Check List</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-size: 15px">
        &nbsp;&nbsp;
       <a href="DataHome.aspx"><img src="Image/home.gif" id="IMG1" onclick="return IMG1_onclick()" /></a> 
        <table style="width: 1000px" >
            <tr>
                <td style="width: 184px; height: 21px; background-color: navajowhite;">
                    Assembly #</td>
                <td style="width: 412px; background-color: gainsboro;">
                    <asp:Label ID="lblAssy" runat="server" Width="258px" meta:resourcekey="lblAssyResource1"></asp:Label></td>
                <td rowspan="11" style="width: 1829px" valign="top">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Submit" Width="236px" />
                </td>
            </tr>
            <tr>
                <td style="width: 184px; height: 21px; background-color: navajowhite;">
                    Kit Qty</td>
                <td style="width: 412px; background-color: gainsboro;">
                    <asp:Label ID="lblKitQty" runat="server" Width="139px" meta:resourcekey="lblKitQtyResource1"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 23px; background-color: navajowhite;">
                    Customer</td>
                <td style="width: 412px; background-color: gainsboro; height: 23px;">
                    <asp:Label ID="lblCustomer" runat="server" Width="249px" meta:resourcekey="lblCustomerResource1"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 23px; background-color: navajowhite;">
                    WO#</td>
                <td style="width: 412px; background-color: gainsboro; height: 23px;">
                    <asp:Label ID="lblWO" runat="server" Width="139px" meta:resourcekey="lblWOResource1"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 21px; background-color: navajowhite">
                    Line (Option)</td>
                <td style="width: 412px; background-color: gainsboro">
                    <asp:DropDownList ID="ddlLine" runat="server" Width="144px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlLine"
                        ErrorMessage="Please select a line" InitialValue="12" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 21px; background-color: navajowhite;">
                    1st Article Check
                    Process</td>
                <td style="width: 412px; background-color: gainsboro;">
                    <asp:DropDownList
            ID="ddlFirstArticalCheckProcess" runat="server" AutoPostBack="True" Width="227px" meta:resourcekey="ddlFirstArticalCheckProcessResource1" ValidationGroup="Submit">
        </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlFirstArticalCheckProcess"
                        ErrorMessage="Please select a process name" InitialValue="0" meta:resourcekey="RequiredFieldValidator2Resource1" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 184px; background-color: navajowhite;">
                    PCB Side</td>
                <td style="width: 412px; background-color: gainsboro;">
                    <asp:DropDownList ID="ddlPCBSide" runat="server" Width="143px" meta:resourcekey="ddlPCBSideResource1" ValidationGroup="Submit" AutoPostBack="True">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlPCBSide"
                        ErrorMessage="Please selecta pcb side" InitialValue="0" Width="27px" meta:resourcekey="RequiredFieldValidator1Resource1" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td colspan="2" style="height: 24px; background-color: navajowhite">
        <asp:GridView ID="gvKittinig" runat="server" AutoGenerateColumns="False" CssClass="myStyleSheet" Width="750px" CaptionAlign="Top" BorderColor="#CCCCCC" BorderStyle="None" ForeColor="Black" ShowFooter="True" BackColor="White" BorderWidth="1px" CellPadding="4" GridLines="Horizontal" meta:resourcekey="gvKittinigResource1">
            <Columns>
                <asp:TemplateField HeaderText="FirstArticleChecklistItemID" Visible="False" meta:resourcekey="TemplateFieldResource1">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("FirstArticleChecklistItemID") %>' meta:resourcekey="TextBox3Resource1" Width="216px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("FirstArticleChecklistItemID") %>' Width="209px" meta:resourcekey="Label2Resource1"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="1st Article Check List" meta:resourcekey="TemplateFieldResource2">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("FirstArticleChecklistItem") %>' Width="114px" meta:resourcekey="TextBox1Resource1"></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="Label3" runat="server" Text="Comments" Width="114px" meta:resourcekey="Label3Resource1"></asp:Label>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Font-Size="Small" Text='<%# Bind("FirstArticleChecklistItem") %>'
                            Width="125px" meta:resourcekey="Label1Resource1"></asp:Label>
                    </ItemTemplate>
                    <ItemStyle BackColor="BlanchedAlmond" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Inspection Status" meta:resourcekey="TemplateFieldResource3">
                    <FooterTemplate>
                      <asp:TextBox ID="txtComment" runat="server" Width="250px" TextMode="MultiLine" meta:resourcekey="txtCommentResource1"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate >
                           <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Font-Size="Small" Height="1px" Width="250px" meta:resourcekey="RadioButtonList1Resource1" >
                            <asp:ListItem Value="1" meta:resourcekey="ListItemResource4">Accept</asp:ListItem>
                            <asp:ListItem Value="2" meta:resourcekey="ListItemResource5">Reject</asp:ListItem>
                            <asp:ListItem Value="3" Selected="True" meta:resourcekey="ListItemResource6">N/A</asp:ListItem>
                        </asp:RadioButtonList>
                    </ItemTemplate>
                    <ItemStyle Width="250px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Program Name" >
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Width="230px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtMcProg" runat="server" Width="239px"></asp:TextBox>&nbsp;
                    </ItemTemplate>
                    <ItemStyle BackColor="Gold" Width="250px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SEQ" meta:resourcekey="TemplateFieldResource4" Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("SEQ") %>' meta:resourcekey="TextBox2Resource1"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("SEQ") %>' meta:resourcekey="Label3Resource2"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
            <RowStyle Font-Size="Small" VerticalAlign="Middle" Wrap="False" />
            <PagerStyle ForeColor="Black" HorizontalAlign="Right" BackColor="White" />
            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="LightSteelBlue" Font-Bold="True" ForeColor="White" />
            <EditRowStyle Font-Size="Small" />
        </asp:GridView>
       <asp:Label ID="lblmesssage" runat="server" Width="749px" Font-Bold="True" ForeColor="Red" meta:resourcekey="lblmesssageResource1" BorderColor="NavajoWhite" Font-Size="Smaller"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 23px; background-color: navajowhite;">
                    <asp:Label ID="Label9" runat="server" Text="First Article Inpsection Status " Width="223px" meta:resourcekey="Label9Resource1"></asp:Label></td>
                <td style="width: 412px; background-color: gainsboro; height: 23px;">
                    <asp:RadioButtonList ID="RadioButtonList2" runat="server" Height="19px" RepeatDirection="Horizontal"
                        Width="242px" RepeatLayout="Flow" meta:resourcekey="RadioButtonList2Resource1" ValidationGroup="Submit" >
                        <asp:ListItem Value="0" meta:resourcekey="ListItemResource1" Text="Accept"></asp:ListItem>
                        <asp:ListItem Value="1" meta:resourcekey="ListItemResource2" Text="Reject"></asp:ListItem>
                        <asp:ListItem Selected="True" Value="2" meta:resourcekey="ListItemResource3" Text="N/A"></asp:ListItem>
                    </asp:RadioButtonList></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 23px; background-color: navajowhite;">
                    User</td>
                <td style="width: 412px; background-color: gainsboro; height: 23px;">
                    <asp:Label ID="lbluser" runat="server" Width="146px" meta:resourcekey="lbluserResource1"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 184px; height: 26px; background-color: navajowhite;">
                </td>
                <td style="width: 412px; background-color: gainsboro; height: 26px;">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="144px" meta:resourcekey="btnSubmitResource1" BackColor="Honeydew" BorderColor="White" ValidationGroup="Submit" /></td>
            </tr>
        </table>
        &nbsp;<br />
        <br />
        <br />
        <br />
        &nbsp;<br />
        <br />
        &nbsp;</div>
         <br />
        <br />
          </form>
</body>

</html>
