<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SMTProfileUpdate.aspx.vb" Inherits="SMTProfileUpdate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Update SMT Profile</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <div>
            <asp:Button ID="btnHome" runat="server" Text="Home" /><br />
            <br />
            <table border="0" style="font-size: 10pt">
                <tr>
                    <td style="border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid;
                        font-weight: bold; border-left: dodgerblue 1px solid; width: 165px; color: #003399;
                        border-bottom: dodgerblue 1px solid; height: 11px; background-color: palegoldenrod">
                        Line Name</td>
                    <td style="width: 267px; height: 11px">
                        <asp:DropDownList ID="ddlLine" runat="server" AutoPostBack="True" Width="156px">
                        </asp:DropDownList></td>
                    <td style="width: 85px; height: 11px">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlLine"
                            ErrorMessage="RequiredFieldValidator" InitialValue="12">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td style="border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid;
                        font-weight: bold; border-left: dodgerblue 1px solid; width: 165px; color: #003399;
                        border-bottom: dodgerblue 1px solid; height: 3px; background-color: palegoldenrod">
                        <span style="color: #003399; background-color: #eee8aa">Recipe Name</span></td>
                    <td style="width: 267px; color: #a31515; height: 3px">
                        <asp:DropDownList ID="ddlRecipe" runat="server" AutoPostBack="True" Width="262px">
                        </asp:DropDownList></td>
                    <td style="width: 85px; color: #a31515; height: 3px">
                    </td>
                </tr>
            </table>
            <asp:GridView ID="GVRecipe" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="1032px">
                <RowStyle BackColor="White" ForeColor="#003399" />
                <Columns>
                    <asp:BoundField DataField="Profile_Recipe_ID" HeaderText="RecipeID " ReadOnly="True" />
                    <asp:BoundField DataField="Recipe_Name" HeaderText="Recipe Name " ReadOnly="True" />
                    <asp:BoundField DataField="SMT_LName" HeaderText="SMT_LName" ReadOnly="True" />
                    <asp:TemplateField HeaderText="OvenName" >
                        <EditItemTemplate>
                            <asp:TextBox ID="OvenName" runat="server" Text='<%# Bind("OvenName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("OvenName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Speed (CM/MIN)">
                        <EditItemTemplate>
                            <asp:TextBox ID="Speed" runat="server" Text='<%# Bind("Speed_Setpoint") %>' Width="84px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="Speed"
                                ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="Speed"
                                ErrorMessage="CompareValidator" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("Speed_Setpoint") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Recipe_Notes">
                        <EditItemTemplate>
                            <asp:TextBox ID="Note" runat="server" Text='<%# Bind("Recipe_Notes") %>' Height="32px" TextMode="MultiLine" Width="198px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("Recipe_Notes") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:CommandField ShowDeleteButton="True" />
                </Columns>
                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                <EditRowStyle HorizontalAlign="Center" />
            </asp:GridView>
        </div>
        <asp:GridView ID="GDVOven" runat="server" Width="1255px" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <RowStyle BackColor="White" ForeColor="#003399" />
            <Columns>
                <asp:BoundField DataField="Zone_Number" HeaderText="ZNumber" ReadOnly="True" />
                <asp:BoundField DataField="Profile_Recipe_ID" HeaderText="RecipeID" ReadOnly="True" >
                    <HeaderStyle Width="45px" />
                    <ItemStyle Width="45px" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Zone 1">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="Z1"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="Z1"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                      
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="33px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 2">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z2" runat="server" Text='<%# Bind("[Zone 2]") %>'   Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="Z2"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="Z2"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Zone 2]") %>'  Width="45px"></asp:Label>
                  
                  
                  
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 3">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="Z3"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="Z3"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 4">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z4" runat="server" Text='<%# Bind("[Zone 4]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="Z4"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator6" runat="server" ControlToValidate="Z4"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 5">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z5" runat="server" Text='<%# Bind("[Zone 5]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="Z5"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator7" runat="server" ControlToValidate="Z5"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 6">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z6" runat="server" Text='<%# Bind("[Zone 6]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Z6"
                            ErrorMessage="missing value" Width="8px">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="Z6"
                            ErrorMessage="Need a numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 7">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z7" runat="server" Text='<%# Bind("[Zone 7]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="Z7"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator8" runat="server" ControlToValidate="Z7"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 8">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z8" runat="server" Text='<%# Bind("[Zone 8]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="Z8"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator9" runat="server" ControlToValidate="Z8"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 9">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z9" runat="server" Text='<%# Bind("[Zone 9]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="Z9"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator10" runat="server" ControlToValidate="Z9"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label9" runat="server" Text='<%# Bind("[Zone 9]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 10">
                    <EditItemTemplate>
                        <asp:TextBox ID="Z10" runat="server" Text='<%# Bind("[Zone 10]") %>'  Width="45px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="Z10"
                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator11" runat="server" ControlToValidate="Z10"
                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label10" runat="server" Text='<%# Bind("[Zone 10]") %>' Width="45px"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="True" />
            </Columns>
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
            <EditRowStyle BackColor="#FFE0C0" />
        </asp:GridView>
             <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    </div>
    </form>
</body>
</html>
