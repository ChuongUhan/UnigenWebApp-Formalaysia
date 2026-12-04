<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SerialBoardDebugReceived2.aspx.vb" Inherits="SerialBoardDebugReceived2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body  style="background-image: url(Image/thinskin.jpg)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <div>
                    <div>
        <table style="border-right: thin solid; border-top: thin solid; border-left: thin solid; border-bottom: thin solid">
            <tr>
                <td style="width: 100px; height: 21px;">
                   <a href="DataHome.aspx">Home</a></td>
                <td colspan="4" style="height: 21px">
                    Received Failure Boards</td>
                <td style="height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    Received From</td>
                <td style="width: 70px">
                                    <asp:Label ID="lblFrom" runat="server" Text="Label" Width="134px"></asp:Label></td>
                <td style="width: 11px">
                </td>
                <td style="width: 100px">
                    Received Date</td>
                <td style="width: 100px">
                                    <asp:Label ID="lblDate" runat="server" Height="20px" Width="74px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    User</td>
                <td style="width: 70px">
                                    <asp:Label ID="lblUser" runat="server" Height="21px" Width="137px"></asp:Label></td>
                <td style="width: 11px">
                </td>
                <td style="width: 100px">
                    Shift</td>
                <td style="width: 100px">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="104px">
                                    </asp:DropDownList></td>
                <td>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Please select your shift" InitialValue="0" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 100px">
                    WO#/RMA#</td>
                <td style="width: 70px">
                                    <asp:TextBox ID="txtWo" runat="server" Width="134px"></asp:TextBox></td>
                <td style="width: 11px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                        ErrorMessage="Missing WO#/RMA# " ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 100px">
                    Supervisor</td>
                <td style="width: 100px">
                                    <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    ASSY#(Opt)</td>
                <td style="width: 70px">
                                    <asp:TextBox ID="txtAssy" runat="server" Width="132px"></asp:TextBox></td>
                <td style="width: 11px">
                </td>
                <td style="width: 100px">
                </td>
                <td style="width: 100px">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px">
                    BatchID</td>
                <td style="width: 70px">
                                    <asp:TextBox ID="txtBatchID" runat="server" ReadOnly="True" Width="133px"></asp:TextBox></td>
                <td style="width: 11px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                                        ErrorMessage="Please Click Get BatchID, and write down ID on the traveler" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 100px">
                                    <asp:Button ID="btnGetSubBatchID" runat="server" Text="Get BatchID" ValidationGroup="batch"
                                        Width="89px" /></td>
                <td style="width: 100px">
                                    <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                                        ValidationGroup="0" Width="88px" /></td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="width: 100px; height: 26px;">
                    Comments</td>
                <td colspan="4" style="height: 26px">
                                    <asp:TextBox ID="txtComments" runat="server" Width="379px"></asp:TextBox></td>
                <td style="height: 26px">
                </td>
            </tr>
        </table>
                    </div>
                </div>
            </div>
        </div>
        <asp:GridView ID="GVReceived" runat="server" AutoGenerateColumns="False" BackColor="White"
            BorderColor="Blue" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" GridLines="Vertical"
            Width="405px">
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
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
                        <asp:TextBox ID="txtSN" runat="server" ForeColor="Blue" Text='<%# Bind("SN") %>'
                            Width="230px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comments">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Comments") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:TextBox ID="txtComments" runat="server" Text='<%# Bind("Comments") %>' Width="223px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#8080FF" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ValidationGroup="0" />
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
        <br />
    
    </div>
    </form>
</body>
</html>
