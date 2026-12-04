<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptFADebuglog.aspx.vb" Inherits="RptFADebuglog" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FA Debug Log</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
               <table >
            <tr>
                <td style="width: 39px; height: 28px; background-color: blanchedalmond;">
                    Wo#</td>
                <td style="width: 100px; height: 28px;">
        <asp:TextBox ID="txtWO" runat="server"></asp:TextBox></td>
                <td style="width: 1px; height: 28px;">
                </td>
            </tr>
            <tr>
                <td style="width: 39px; height: 28px; background-color: blanchedalmond;">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlLogic"
                        ErrorMessage="Please Select as option" InitialValue="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 100px">
                    <asp:DropDownList ID="ddlLogic" runat="server" Width="153px">
                        <asp:ListItem Value="0">Select one</asp:ListItem>
                        <asp:ListItem Value="1">OR</asp:ListItem>
                        <asp:ListItem Value="2">AND</asp:ListItem>
                    </asp:DropDownList></td>
                <td style="width: 1px">
                </td>
            </tr>
            <tr>
                <td style="width: 39px; height: 28px; background-color: blanchedalmond;">
                    SubBatchID</td>
                <td style="width: 100px; height: 23px;">
        <asp:TextBox ID="txtBatchID" runat="server"></asp:TextBox></td>
                <td style="width: 1px; height: 23px;">
                </td>
            </tr>
            <tr>
                <td style="width: 39px; height: 28px; background-color: blanchedalmond">
                </td>
                <td style="width: 100px; height: 23px">
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="155px" /></td>
                <td style="width: 1px; height: 23px">
                </td>
            </tr>
        </table>
        <asp:GridView ID="gvlog" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="1183px">
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <RowStyle ForeColor="#000066" />
            <Columns>
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("WO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="BatchID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("BatchID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("BatchID") %>'>HyperLink </asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Assembly Number">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyNumber") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssemblyNumber") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="Qty" HeaderText="Qty" />
                <asp:BoundField DataField="ReceivedFrom" HeaderText="ReceivedFrom" />
                <asp:BoundField DataField="ReceivedDate" HeaderText="Received Date" />
                <asp:BoundField DataField="ReceivingUser" HeaderText="Received by" />
                <asp:BoundField DataField="ClosedDate" HeaderText="Closed Date" />
                <asp:BoundField DataField="ClosingUser" HeaderText="Closed by" />
                <asp:BoundField DataField="Comment" HeaderText="Comment" />
                <asp:BoundField DataField="BatchID" HeaderText="BatchID" Visible="False" />
            </Columns>
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
    </div>
    </form>
</body>
</html>
