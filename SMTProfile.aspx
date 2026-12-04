<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SMTProfile.aspx.vb" Inherits="SMTProfile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>New SMT Reflow Profile</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnHome" runat="server" Text="Home" ValidationGroup="home" /><br />
        <br />
        <table border="0" style="font-size: 10pt">
            <tr>
                <td style="width: 165px; border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid; border-left: dodgerblue 1px solid; border-bottom: dodgerblue 1px solid; height: 11px; color: #003399; font-weight: bold; background-color: palegoldenrod;">
                    Line Name</td>
                <td style="width: 267px; height: 11px;">
                    <asp:DropDownList ID="ddlLine" runat="server" Width="156px" AutoPostBack="True">
                    </asp:DropDownList></td>
                <td style="width: 85px; height: 11px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlLine"
                        ErrorMessage="Missing select line name" InitialValue="12">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 165px; height: 3px; border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid; border-left: dodgerblue 1px solid; border-bottom: dodgerblue 1px solid; color: #003399; font-weight: bold; background-color: palegoldenrod;">
                    SMT Reflow Oven Name</td>
                <td style="width: 267px; height: 3px;">
                    <asp:TextBox ID="txtOvenName" runat="server" Width="259px"></asp:TextBox></td>
                <td style="width: 85px; height: 3px">
                </td>
            </tr>
            <tr>
                <td style="width: 165px; border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid; border-left: dodgerblue 1px solid; border-bottom: dodgerblue 1px solid; height: 2px; color: #003399; font-weight: bold; background-color: palegoldenrod;">
                    Recipe Name</td>
                <td style="width: 267px; height: 2px;">
                    <asp:TextBox ID="txtRecipeName" runat="server" Width="259px"></asp:TextBox></td>
                <td style="width: 85px; height: 2px;">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="txtRecipeName"
                        ErrorMessage="Missing Reflow Recipe Name">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 165px; height: 3px; border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid; border-left: dodgerblue 1px solid; border-bottom: dodgerblue 1px solid; color: #003399; font-weight: bold; background-color: palegoldenrod;">
                    Conveyor Speed (<span style="color: #a31515">CM/MIN</span>)</td>
                <td style="width: 267px; height: 3px">
                    <asp:TextBox ID="txtSpeed" runat="server" Width="259px"></asp:TextBox></td>
                <td style="width: 85px; height: 3px">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtSpeed"
                        ErrorMessage="Missing speed setting">*</asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator11" runat="server" ControlToValidate="txtSpeed"
                        ErrorMessage="Speed setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td style="width: 165px; height: 18px; border-right: dodgerblue 1px solid; border-top: dodgerblue 1px solid; border-left: dodgerblue 1px solid; border-bottom: dodgerblue 1px solid; color: #003399; font-weight: bold; background-color: palegoldenrod;">
                    Recipe Note</td>
                <td style="width: 267px; height: 18px;">
                    <asp:TextBox ID="txtRecipeNote" runat="server" Width="259px" TextMode="MultiLine"></asp:TextBox></td>
                <td style="width: 85px; height: 18px">
                </td>
            </tr>
        </table>
        <asp:GridView ID="GDVOven" runat="server" AutoGenerateColumns="False" Height="110px"
            Width="976px" BackColor="White" BorderColor="#999999" BorderWidth="1px" CellPadding="3" GridLines="Vertical" BorderStyle="None">
            <Columns>
                <asp:BoundField DataField="Setting" HeaderText="Zone Number" />
                <asp:TemplateField HeaderText="Zone 1">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                     
                        <asp:TextBox ID="Z1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="Z1"
                            ErrorMessage="Zone1 setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="Z1"
                            ErrorMessage="Missing Zone1 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 2">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                   
                        <asp:TextBox ID="Z2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="Z2"
                            ErrorMessage="Zone2 setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Z2"
                            ErrorMessage="Missing Zone2 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 3">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                       
                        <asp:TextBox ID="z3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="Z3"
                            ErrorMessage="Zone3 setting requires an numeric value" Type="Double" Operator="DataTypeCheck" >*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="z3"
                            ErrorMessage="Missing Zone3 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 4">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                     
                        <asp:TextBox ID="z4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="Z4"
                            ErrorMessage="Zone4 setting requirese an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="z4"
                            ErrorMessage="Missing Zone4 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 5">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="42px"></asp:TextBox>
                     
                    </EditItemTemplate>
                    <ItemTemplate>
                       
                           <asp:TextBox ID="z5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="Z5"
                            ErrorMessage="Zone5 setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="z5"
                            ErrorMessage="Missing Zone5 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 6">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                       
                           <asp:TextBox ID="z6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator6" runat="server" ControlToValidate="Z6"
                           ErrorMessage="Zone6 setting requires an numeric value" Type="Double" Operator="DataTypeCheck" >*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="z6"
                            ErrorMessage="Missing Zone6 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 7">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                      
                           <asp:TextBox ID="z7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator7" runat="server" ControlToValidate="Z7"
                            ErrorMessage="Zone7 setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="z7"
                            ErrorMessage="Missing Zone7 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 8">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        
                           <asp:TextBox ID="z8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator8" runat="server" ControlToValidate="Z8"
                           ErrorMessage="Zone8 setting requires an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="z8"
                            ErrorMessage="Missing Zone8 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 9">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox9" runat="server" Text='<%# Bind("[Zone 9]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                       
                           <asp:TextBox ID="z9" runat="server" Text='<%# Bind("[Zone 9]") %>' Width="42px" ></asp:TextBox>
                            <asp:CompareValidator ID="CompareValidator10" runat="server" ControlToValidate="z9"
                            ErrorMessage="Require an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="z9"
                            ErrorMessage="Missing Zone9 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Zone 10">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox10" runat="server" Text='<%# Bind("[Zone 10]") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                         <asp:TextBox ID="z10" runat="server" Text='<%# Bind("[Zone 10]") %>' Width="42px" ></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator9" runat="server" ControlToValidate="Z10"
                            ErrorMessage="Require an numeric value" Type="Double" Operator="DataTypeCheck">*</asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="z10"
                            ErrorMessage="Missing Zone10 Setting">*</asp:RequiredFieldValidator>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <HeaderStyle Font-Size="Smaller" Width="42px" BackColor="#000084" Font-Bold="True" ForeColor="White" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" ForeColor="White" Font-Bold="True" />
            <AlternatingRowStyle BackColor="Gainsboro" />
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
        </asp:GridView>
        <br />
        &nbsp; &nbsp; &nbsp;
        <asp:Button ID="btnSave" runat="server" Text="Save" Width="72px" />
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
    
    </div>
        &nbsp;&nbsp;<br />
        &nbsp;
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    </form>
</body>
</html>
