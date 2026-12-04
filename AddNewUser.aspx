<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AddNewUser.aspx.vb" Inherits="AddNewUser" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

  

<head runat="server">
    <title>New User</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp;&nbsp;
        <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
       <h2> User Maintenceance
       </h2>
        <table border="0">
            <tr>
                <td style="width: 100px; height: 180px">
                    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            DataSourceID="ObjectDataSource1" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" Width="596px">
            <Columns>
                <asp:TemplateField HeaderText="UserID" SortExpression="UserID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("UserID") %>' ReadOnly="True"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("UserID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="User Name" SortExpression="UserName">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("UserName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("UserName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Supervisor" SortExpression="Supervisor">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Supervisor") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Supervisor") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Password" SortExpression="Password">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Password") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("Password") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Level" SortExpression="Level">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Level") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("Level") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:CheckBoxField DataField="ActiveStatus" HeaderText="ActiveStatus" SortExpression="ActiveStatus" />
                <asp:TemplateField ShowHeader="False">
                    <EditItemTemplate>
                        <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Update"
                            Text="Update" />&nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False"
                                CommandName="Cancel" Text="Cancel" />
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Button ID="Button1" runat="server" CausesValidation="False" CommandName="Edit"
                            Text="Edit" />
                    </ItemTemplate>
                    <ControlStyle BackColor="LightSteelBlue" />
                    <HeaderStyle Font-Bold="True" Font-Names="Arial" />
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" ConflictDetection="CompareAllValues"
            DataObjectTypeName="TermUser" DeleteMethod="DeleteTerms" InsertMethod="InsertUsers"
            OldValuesParameterFormatString="original_{0}" SelectMethod="GetUsers" TypeName="NewUser"
            UpdateMethod="UpdateTerms">
            <UpdateParameters>
                <asp:Parameter Name="original_User" Type="Object" />
                <asp:Parameter Name="User" Type="Object" />
            </UpdateParameters>
        </asp:ObjectDataSource>
        </td>
                <td style="width: 383px; height: 180px">
        <asp:Label ID="lblErr" runat="server" Width="343px"></asp:Label>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Edit" Width="174px" />
                </td>
            </tr>
        </table>
        <br />
        &nbsp;To Add new users, enter the user information&nbsp; and&nbsp; click Add New
        User<br />
        <br />
        <table>
            <tr>
                <td style="width: 236px; height: 159px">
                    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" DataSourceID="ObjectDataSource1"
                        DefaultMode="Insert" Height="50px" Width="111px" CellPadding="4" ForeColor="#333333" GridLines="None">
                        <Fields>
                            <asp:TemplateField HeaderText="UserID" SortExpression="UserID">
                                <EditItemTemplate>
                                 </EditItemTemplate>
                                <InsertItemTemplate>
                                    <asp:TextBox ID="txtUSerID" runat="server" Text='<%# Bind("UserID") %>' Width="102px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtUSerID"
                                        ErrorMessage="Required Field" ValidationGroup="Add">*</asp:RequiredFieldValidator>
                                </InsertItemTemplate>
                                <ItemTemplate>
                                    &nbsp;
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="UserName" SortExpression="UserName">
                                <EditItemTemplate>
                                    &nbsp;
                                </EditItemTemplate>
                                <InsertItemTemplate>
                                    <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("UserName") %>' Width="102px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUserName"
                                        ErrorMessage="Required field" ValidationGroup="Add">*</asp:RequiredFieldValidator>
                                </InsertItemTemplate>
                                <ItemTemplate>
                                    &nbsp;
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Supervisor" SortExpression="Supervisor">
                                <EditItemTemplate>
                                    &nbsp;
                                </EditItemTemplate>
                                <InsertItemTemplate>
                                    <asp:TextBox ID="txtSupervisor" runat="server" Text='<%# Bind("Supervisor") %>' Width="102px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSupervisor"
                                        ErrorMessage="Required Field" ValidationGroup="Add">*</asp:RequiredFieldValidator>
                                </InsertItemTemplate>
                                <ItemTemplate>
                                    &nbsp;
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Password" SortExpression="Password">
                                <EditItemTemplate>
                                    &nbsp;
                                </EditItemTemplate>
                                <InsertItemTemplate>
                                    <asp:TextBox ID="txtPassword" runat="server" Text='<%# Bind("Password") %>' Width="102px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtPassword"
                                        ErrorMessage="Required Field" ValidationGroup="Add">*</asp:RequiredFieldValidator>
                                </InsertItemTemplate>
                                <ItemTemplate>
                                    &nbsp;
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ShowHeader="False">
                                <InsertItemTemplate>
                                    <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Insert"
                                        Text="Add New User" Width="121px" ValidationGroup="Add" />&nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False"
                                            CommandName="Cancel" Text="Cancel" Width="98px" />
                                </InsertItemTemplate>
                                <ItemTemplate>
                                    &nbsp;
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Fields>
                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <CommandRowStyle BackColor="#D1DDF1" Font-Bold="True" />
                        <RowStyle BackColor="#EFF3FB" />
                        <FieldHeaderStyle BackColor="#DEE8F5" Font-Bold="True" />
                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#2461BF" />
                        <AlternatingRowStyle BackColor="White" />
                    </asp:DetailsView>
                    </td>
                <td style="width: 261px; height: 159px">
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ValidationGroup="Add"
                        Width="244px" />
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
