<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Customer.aspx.vb" Inherits="Customer_Customer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Edit Customer</title>
</head>
<body  style ="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp;
        <asp:Button ID="btnHome" runat="server" Text="Home" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblCode" runat="server" Text="Last CustomerCode" Width="131px"></asp:Label>
        <asp:Label ID="lbllastCustomerCode" runat="server" Width="131px"></asp:Label><br />
        <br />
            <h2>Customer Maintenceance </h2>
        <table border="0">
            <tr>
                <td style="width: 692px; height: 204px">
                    &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp;
                    <asp:GridView ID="gvCustomer" runat="server" AutoGenerateColumns="False" DataSourceID="ObjectDataSource1"
                        Width="696px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" AllowPaging="True" PageSize="20">
                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                        <Columns>
                            <asp:TemplateField HeaderText="CustomerCode" SortExpression="CustomerCode">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" ReadOnly="True" Text='<%# Bind("CustomerCode") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("CustomerCode") %>' Width="99px"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CustomerName" SortExpression="CustomerName">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("CustomerName") %>' Width="278px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBox2"
                                        ErrorMessage="Customer name required" ValidationGroup="update">*</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ActiveStatus" SortExpression="ActiveStatus">
                                <EditItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ActiveStatus") %>' />
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1"  runat="server" Checked='<%# Bind("ActiveStatus")%> '
                                         Enabled="false" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="20px" />
                            </asp:TemplateField>
                            <asp:TemplateField ShowHeader="False">
                                <EditItemTemplate>
                                    <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Update"
                                        Text="Update" ValidationGroup="update" Width="54px" />&nbsp;<asp:Button ID="Button2"
                                            runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" Width="54px" />
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Button ID="Button1" runat="server" CausesValidation="False" CommandName="Edit"
                                        Text="Edit" Width="117px" />
                                </ItemTemplate>
                                <ItemStyle Width="40px" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" ConflictDetection="CompareAllValues"
                        DataObjectTypeName="TermCustomer" DeleteMethod="DeleteCustomer" InsertMethod="InsertCustomer"
                        OldValuesParameterFormatString="original_{0}" SelectMethod="GetCusomer" TypeName="CustomerDB"
                        UpdateMethod="UpdateCustomer">
                        <UpdateParameters>
                            <asp:Parameter Name="original_Customer" Type="Object" />
                            <asp:Parameter Name="Customer" Type="Object" />
                        </UpdateParameters>
                    </asp:ObjectDataSource>
                </td>
                <td style="width: 272px; height: 204px" valign="middle"><asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="add" Width="138px" /><asp:ValidationSummary ID="ValidationSummary2" runat="server" ValidationGroup="update" Width="140px" />
                    <asp:Label ID="lblerr" runat="server" Width="142px" ForeColor="Red" Height="93px" /></td>
                <td style="width: 213px; height: 204px" valign="middle">
                    <asp:GridView ID="gvCustomerList" runat="server" AllowPaging="True" AllowSorting="True"
                        BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px"
                        CellPadding="4" Height="1px" PageSize="24" Width="700px">
                        <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                        <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
        &nbsp;
        <br />
        To Add new customers, enter the customer information&nbsp; and&nbsp; click
        Add New Customer&nbsp;
        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" CellPadding="4"
            DataSourceID="ObjectDataSource1" GridLines="None" Height="50px" Width="349px" DefaultMode="Insert" ForeColor="#333333">
            <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
            <RowStyle BackColor="#EFF3FB" />
            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
            <Fields>
                <asp:TemplateField HeaderText="CustomerCode" SortExpression="CustomerCode">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <InsertItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1"
                            ErrorMessage="Required Customer Code " ValidationGroup="add">*</asp:RequiredFieldValidator>
                    </InsertItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("CustomerCode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CustomerName" SortExpression="CustomerName">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <InsertItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("CustomerName") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox2"
                            ErrorMessage="Required Customer Name" ValidationGroup="add">*</asp:RequiredFieldValidator>
                    </InsertItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ActiveStatus" SortExpression="ActiveStatus">
                    <EditItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ActiveStatus") %>' />
                    </EditItemTemplate>
                    <InsertItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ActiveStatus") %>' />
                    </InsertItemTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ActiveStatus") %>'
                            Enabled="false" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">
                    <InsertItemTemplate>
                        <asp:Button ID="Button2" runat="server" CausesValidation="False"
                                CommandName="Cancel" Text="Cancel" Width="139px" />
                        <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Insert"
                            Text="Add New Customer" ValidationGroup="add" Width="140px"   />
                    </InsertItemTemplate>
                    <ItemTemplate>
                        <asp:Button ID="Button1" runat="server" CausesValidation="False" CommandName="New"
                            Text="New" Width="73px" />
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Right" />
                </asp:TemplateField>
            </Fields>
            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <EditRowStyle BackColor="#2461BF" />
            <CommandRowStyle BackColor="#D1DDF1" Font-Bold="True" />
            <FieldHeaderStyle BackColor="#DEE8F5" Font-Bold="True" />
            <AlternatingRowStyle BackColor="White" />
        </asp:DetailsView>
    </div>
    </form>
</body>
</html>
