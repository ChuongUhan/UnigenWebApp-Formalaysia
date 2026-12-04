<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UpdateTravellerDoc.aspx.vb" Inherits="UpdateTravellerDoc" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        
                            <asp:Button ID="Button1" runat="server" ForeColor="Blue" Text="Home" Width="73px" />
       
            <br />
            <br />
            <table>
                <tr>
                    <td style="border-right: #3399cc 1px dotted; border-top: #3399cc 1px dotted; border-left: #3399cc 1px dotted;
                        width: 1178px; border-bottom: #3399cc 1px dotted">
                        SMT profile settings</td>
                </tr>
                <tr>
                    <td style="border-right: #3399cc 1px dotted; border-top: #3399cc 1px dotted; border-left: #3399cc 1px dotted;
                        width: 1178px; border-bottom: #3399cc 1px dotted">
                        <asp:GridView ID="Gvd" runat="server" AutoGenerateColumns="False" BackColor="#DEBA84"
                            BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="0" Font-Size="Small"
                            Height="56px" Width="1177px">
                            <RowStyle BackColor="#FFF7E7" ForeColor="#8C4510" Height="20px" />
                            <Columns>
                                <asp:BoundField DataField="AssemblyNO" HeaderText="AssemblyNO" ReadOnly="True" />
                                <asp:TemplateField HeaderText="AssyDescription">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" ReadOnly="true" Text='<%# Bind("AssyDescription") %>'
                                            Width="434px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyDescription") %>' Width="440px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:Label ID="LabelID1" runat="server" Text='<%# Eval("ID") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="LabelID" runat="server" Text='<%# Bind("ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("TProfile_Recipe_ID") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="LabelTID" runat="server" Text='<%# Bind("TProfile_Recipe_ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Eval("BProfile_Recipe_ID") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="LabelBID" runat="server" Text='<%# Bind("BProfile_Recipe_ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="T_Recipe_Name">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddlTop" runat="server" DataSourceID="ObjectDataSource1" DataTextField="Recipe_Name"
                                            DataValueField="Profile_Recipe_ID" Font-Size="Small" Width="300px">
                                        </asp:DropDownList><asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="dsSMTProfileRecipName"
                                            TypeName="SMTOven"></asp:ObjectDataSource>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LinkTop" runat="server" OnClick="LinkTop_Click" Text='<%# Bind("T_Recipe_Name") %>'
                                            Width="176px"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="B_Recipe_Name">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddlBottom" runat="server" DataSourceID="ObjectDataSource1"
                                            DataTextField="Recipe_Name" DataValueField="Profile_Recipe_ID" Font-Size="Small"
                                            Width="300px">
                                        </asp:DropDownList><asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="dsSMTProfileRecipName"
                                            TypeName="SMTOven"></asp:ObjectDataSource>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LinkButton" runat="server" OnClick="LinkBottom_Click" Text='<%# Bind("B_Recipe_Name") %>'
                                            Width="174px"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:CommandField ShowEditButton="True" />
                            </Columns>
                            <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                            <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
                            <EditRowStyle Font-Size="Small" Height="22px" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="border-right: #3399cc 1px dotted; border-top: #3399cc 1px dotted; border-left: #3399cc 1px dotted;
                        width: 1178px; border-bottom: #3399cc 1px dotted">
                        <asp:GridView ID="GVRecipe" runat="server" AutoGenerateColumns="False" BackColor="White"
                            BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Small"
                            Width="1179px">
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <Columns>
                                <asp:BoundField DataField="Profile_Recipe_ID" HeaderText="RecipeID " ReadOnly="True" />
                                <asp:BoundField DataField="Recipe_Name" HeaderText="Recipe Name " ReadOnly="True" />
                                <asp:BoundField DataField="SMT_LName" HeaderText="SMT_LName" ReadOnly="True" />
                                <asp:TemplateField HeaderText="OvenName">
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
                                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Speed_Setpoint") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Recipe_Notes">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="Note" runat="server" Height="32px" Text='<%# Bind("Recipe_Notes") %>'
                                            TextMode="MultiLine" Width="198px"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Recipe_Notes") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            <EditRowStyle HorizontalAlign="Center" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="border-right: #3399cc 1px dotted; border-top: #3399cc 1px dotted; border-left: #3399cc 1px dotted;
                        width: 1178px; border-bottom: #3399cc 1px dotted; height: 23px">
                        <asp:GridView ID="GDVOven" runat="server" AutoGenerateColumns="False" BackColor="White"
                            BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Small"
                            Width="1179px">
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <Columns>
                                <asp:BoundField DataField="Zone_Number" HeaderText="ZNumber" ReadOnly="True" />
                                <asp:BoundField DataField="Profile_Recipe_ID" HeaderText="RecipeID" ReadOnly="True">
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
                                        <asp:TextBox ID="Z2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="45px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="Z2"
                                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="Z2"
                                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="45px"></asp:Label>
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
                                        <asp:TextBox ID="Z4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="45px"></asp:TextBox>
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
                                        <asp:TextBox ID="Z5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="45px"></asp:TextBox>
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
                                        <asp:TextBox ID="Z6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="45px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Z6"
                                            ErrorMessage="missing value" Width="8px">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="Z6"
                                            ErrorMessage="Need a numeric value" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="45px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Zone 7">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="Z7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="45px"></asp:TextBox>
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
                                        <asp:TextBox ID="Z8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="45px"></asp:TextBox>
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
                                        <asp:TextBox ID="Z9" runat="server" Text='<%# Bind("[Zone 9]") %>' Width="45px"></asp:TextBox>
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
                                        <asp:TextBox ID="Z10" runat="server" Text='<%# Bind("[Zone 10]") %>' Width="45px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="Z10"
                                            ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator11" runat="server" ControlToValidate="Z10"
                                            ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label10" runat="server" Text='<%# Bind("[Zone 10]") %>' Width="45px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            <EditRowStyle BackColor="#FFE0C0" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="border-right: #3399cc 1px dotted; border-top: #3399cc 1px dotted; border-left: #3399cc 1px dotted;
                        width: 1178px; border-bottom: #3399cc 1px dotted; height: 23px;">
                        Click Select button to update Instruction</td>
                </tr>
                <tr>
                    <td style="border-right: #0033cc 1px dashed; border-top: #0033cc 1px dashed; border-left: #0033cc 1px dashed;
                        width: 1178px; border-bottom: #0033cc 1px dashed; height: 799px" valign="top">
         
            <asp:GridView ID="GvAssy" runat="server" AutoGenerateColumns="False" BackColor="White"
                            BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Small" Height="83px" Width="1180px">
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <Columns>
                                <asp:CommandField ButtonType="Button" HeaderText="Select to change status" ShowSelectButton="True" />
                                <asp:TemplateField HeaderText="AssemblyNO">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        &nbsp;<asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Bind("AssemblyNO") %>'>HyperLink</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rev">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("AssemblyRev") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("AssemblyRev") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("AssyDescription") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssyDescription") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SideCnt" HeaderText="Side Cnt" />
                                <asp:BoundField DataField="ClassName" HeaderText="ClassName" />
                                <asp:TemplateField HeaderText="TravellerID" Visible="False">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("TravellerID") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("TravellerID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ApprovedStatus" HeaderText="Status" />
                            </Columns>
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                        </asp:GridView>
            <asp:Panel ID="Panel1" runat="server" Height="700px" ScrollBars="Both" Width="1178px">
                <table>
                    <tr>
                        <td colspan="2" style="height: 141px; border-top: #0066ff 1px dashed;">
                            Process Route Instruction</td>
                        <td colspan="8" style="height: 141px; border-top: #0066ff 1px dashed;" valign="top">
               <asp:GridView ID="GVRoute" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Font-Size="Small"
                    Width="997px" Height="174px">
                    <RowStyle ForeColor="#000066" />
                    <Columns>
                        <asp:TemplateField HeaderText="Route">
                            <EditItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("AssyRoute") %>' Width="20px"></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("AssyRoute") %>' Width="20px"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Process Name">
                            <EditItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Eval("ProcessName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("ProcessName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Process Instruction">
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server" AutoPostBack="True" Text='<%# Bind("DocumentName") %>'
                                    Width="376px"></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("DocumentName") %>' Width="382px"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:CommandField ButtonType="Button" ShowEditButton="True" />
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
                        </td>
                    </tr>
                    <tr style="border-top: #3366ff 1px dashed;">
                        <td colspan="2" style="border-top: #0066ff 1px dashed;">
                            Assembly Instruction</td>
                        <td colspan="8" style="border-top: #0066ff 1px dashed;">
                <asp:TextBox ID="txtAssyInstruction" runat="server" Height="99px" TextMode="MultiLine" Width="991px"></asp:TextBox></td>
                    </tr>
                    <tr >
                        <td colspan="2" rowspan="2" style="border-top: #0066ff 1px dashed; width: 118px; height: 48px">
                              <asp:RadioButtonList ID="RadStatus" runat="server"
                    Width="154px" RepeatLayout="Flow" ForeColor="DarkViolet" Height="73px">
                    <asp:ListItem>Approved</asp:ListItem>
                    <asp:ListItem>Rejected</asp:ListItem>
                                  <asp:ListItem Selected="True">Pending</asp:ListItem>
                </asp:RadioButtonList></td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                            By</td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                            <asp:TextBox ID="txtUserName" runat="server" Width="191px" ValidationGroup="2"></asp:TextBox></td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUserName"
                                ErrorMessage="RequiredFieldValidator" ValidationGroup="2">*</asp:RequiredFieldValidator></td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="79px" ValidationGroup="2" /></td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                        </td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                        </td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                        </td>
                        <td style="width: 118px; border-top: #0066ff 1px dashed;">
                            </td>
                    </tr>
                    <tr>
                        <td style="width: 118px; height: 16px">
                        </td>
                        <td style="width: 204px; height: 16px">
                        </td>
                        <td style="width: 23px; height: 16px">
                        </td>
                        <td style="width: 100px; height: 16px">
                        </td>
                        <td style="width: 100px; height: 16px">
                        </td>
                        <td style="width: 212px; height: 16px">
                        </td>
                        <td style="width: 313px; height: 16px">
                        </td>
                        <td style="width: 218px; height: 16px">
                        </td>
                    </tr>
                </table>
            </asp:Panel>
                            <asp:Button ID="btnClose" runat="server" Text="Close" Width="88px" /></td>
                </tr>
            </table>
                    
    </div>
    </form>
</body>
</html>
