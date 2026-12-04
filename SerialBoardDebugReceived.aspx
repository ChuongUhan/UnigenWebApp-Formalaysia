<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SerialBoardDebugReceived.aspx.vb" Inherits="SerialBoardDebugReceived" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Received Serialized Debug board </title>


</head>
<body style="font-size: 13pt; color: black; background-image: url(Image/Back07.gif);" >
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <div>
                    <table border="0" style="background-color: transparent; border-top-width: thin; border-left-width: thin; border-left-color: #ffffff; border-bottom-width: thin; border-bottom-color: #ffffff; border-top-color: #ffffff; border-right-width: thin; border-right-color: #ffffff; width: 864px;" id="TABLE1" onclick="return TABLE1_onclick()">
                            <tr>
                                <td align="left" rowspan="1" style="width: 7694px; height: 24px;">
                                    <a href="DataHome.aspx">Home</a></td>
                                <td align="center" colspan="4" style="font-weight: bold; font-size: 16pt; height: 24px; width: 6081px;">                                 Received Failure Boards</td>
                                <td align="left" style="height: 24px; width: 1698px;">
                                </td>
                                <td align="left" style="width: 7337px; height: 24px">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 24px; width: 7694px;" >
                                    Received From
                                </td>
                                <td align="left" style="width: 4031px; height: 24px;" >
                                    <asp:Label ID="lblFrom" runat="server" Text="Label" Width="176px"></asp:Label></td>
                                <td align="left" style="width: 1584px; height: 24px;">
                                </td>
                                <td align="left" style="width: 4726px; height: 24px;" >
                                    Revcd Date</td>
                                <td align="left" style="width: 6081px; height: 24px;">
                                    <asp:Label ID="lblDate" runat="server" Width="126px" Height="20px"></asp:Label></td>
                                <td align="left" style="height: 24px; width: 1698px;">
                                </td>
                                <td align="left" style="width: 7337px; height: 24px">
                                    <asp:Button ID="btn" runat="server" Height="1px" Width="1px" /></td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 24px; width: 7694px;" >
                                    Recipient</td>
                                <td align="left" style="width: 4031px; height: 24px;">
                                    <asp:Label ID="lblUser" runat="server" Width="178px" Height="21px"></asp:Label></td>
                                <td align="left" style="width: 1584px; height: 24px;" >
                                </td>
                                <td align="left" style="width: 4726px; height: 24px;" >
                                    Sender</td>
                                <td align="left" style="width: 6081px; height: 24px;">
                                    <asp:Label ID="lblSender" runat="server" Height="21px" Width="148px"></asp:Label></td>
                                <td align="left" style="height: 24px; width: 1698px;">
                                    </td>
                                <td align="left" style="width: 7337px; height: 24px">
                                </td>
                            </tr>
                        <tr>
                            <td align="left" style="width: 7694px; height: 24px">
                                    Wo# / RMA#</td>
                            <td align="left" style="width: 4031px; height: 24px">
                                    <asp:TextBox ID="txtWo" runat="server" Width="170px"></asp:TextBox></td>
                            <td align="left" style="width: 1584px; height: 24px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                        ErrorMessage="Missing WO#/RMA# " ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="width: 4726px; height: 24px">
                                    Shift</td>
                            <td align="left" style="width: 6081px; height: 24px">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="130px">
                                    </asp:DropDownList></td>
                            <td align="left" style="width: 1698px; height: 24px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Please select your shift" InitialValue="0" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="width: 7337px; height: 24px">
                            </td>
                        </tr>
                            <tr>
                                <td align="left" style="height: 24px; width: 7694px;">
                                    Assey #(Opt)</td>
                                <td align="left" style="width: 4031px; height: 24px;">
                                    <asp:TextBox ID="txtAssy" runat="server" Width="249px"></asp:TextBox></td>
                                <td align="left" style="width: 1584px; height: 24px; ">
                                    </td>
                                <td align="left" style="width: 4726px; height: 24px; ">
                                    BatchID</td>
                                <td align="left" style="width: 6081px; height: 24px;" >
                                    <asp:TextBox ID="txtBatchID" runat="server" Width="128px"></asp:TextBox></td>
                                <td align="left" style="height: 24px; width: 1698px;">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                                        ErrorMessage="Please Click Get BatchID, and write down ID on the traveler" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                                <td align="left" style="width: 7337px; height: 24px">
                                    <asp:Button ID="btnGetSubBatchID" runat="server"   Text="Get BatchID" ValidationGroup="batch"
                                        Width="89px" /></td>
                            </tr>
                            <tr>
                                <td align="left" style="height: 25px; width: 7694px;">
                                    Comments</td>
                                <td align="left" colspan="4" style="height: 25px; width: 6081px;">
                                    <asp:TextBox ID="txtComments" runat="server" Width="398px"></asp:TextBox></td>
                                <td align="left" style="height: 25px; width: 1698px;">
                                </td>
                                <td align="left" style="width: 7337px; height: 25px">
                                    <asp:Button ID="btnSubmit" runat="server" ForeColor="Blue"
                                        Text="Submit" Width="88px" Font-Bold="True" ValidationGroup="0" /></td>
                            </tr>
                        </table>
                    
                </div>

            </div>
        </div>
    
    </div>
            <table border="0" style="height: 194px">
            <tr>
                <td style="width: 770px; height: 23px" valign="top">
        <asp:GridView ID="GVReceived" runat="server" Width="687px" AutoGenerateColumns="False" BackColor="White" BorderColor="Blue" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" GridLines="Vertical">
            <Columns>
                <asp:TemplateField HeaderText="Item">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Item") %>' Width="54px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Item") %>' Width="10px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SN">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("SN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                      
                        <asp:TextBox ID="txtSN" runat="server" Text='<%# Bind("SN") %>' ForeColor="Blue" Width="193px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Failure Description">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[Failure Description]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:DropDownList ID="ddlFailure" runat="server" DataSourceID="ObjectDataSource1"
                            DataTextField="FailureMode" DataValueField="FailureID" Width="339px">
                        </asp:DropDownList>
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                            SelectMethod="dsFailureMode" TypeName="FALabDB"></asp:ObjectDataSource>
                    </ItemTemplate>
                    <HeaderTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" Width="336px" Text="Check to apply 1st failure to non-selected items"  />
                    </HeaderTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comments">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Comments") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        
                        <asp:TextBox ID="txtComments" runat="server" Text='<%# Bind("Comments") %>' Width="223px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ButtonType="Button" HeaderText="Show History" ShowSelectButton="True" />
            </Columns>
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#8080FF" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ValidationGroup="0" />
                    <asp:ListBox ID="lstLastSN" runat="server" Height="26px" Width="204px" Visible="False"></asp:ListBox><br />
                    </td>
                <td style="width: 797px; height: 23px" valign="top">
                    <asp:GridView ID="GVSNReceive" runat="server" Width="721px" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None">
                        <FooterStyle BackColor="Tan" />
                        <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                        <HeaderStyle BackColor="Tan" Font-Bold="True" />
                        <AlternatingRowStyle BackColor="PaleGoldenrod" />
                    </asp:GridView>
                    <asp:GridView ID="GVSNPassQA" runat="server" Width="721px" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
                        <RowStyle ForeColor="#000066" />
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
