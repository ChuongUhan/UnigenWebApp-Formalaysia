<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SerialBoardDebug.aspx.vb" Inherits="SerialBoardDebug" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
               <table border="0" style="width: 1280px; background-color: transparent; border-top-width: thin; border-left-width: thin; border-left-color: #ffffff; border-bottom-width: thin; border-bottom-color: #ffffff; border-top-color: #ffffff; border-right-width: thin; border-right-color: #ffffff;" id="TABLE2" onclick="return TABLE1_onclick()">
                            <tr>
                <tr>
                    <td colspan="2" style="width: 1px; height: 24px;">
                        <a href="DataHome.aspx">Home</a></td>
                    <td align="center" colspan="3" style="font-size: 20px; width: 390px; height: 24px;">
                        Serialized Board Debug Info Collection</td>
                    <td align="center" colspan="1" style="font-size: 20px; width: 332px; height: 24px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="5" style="height: 286px">
             <table border="0" id="TABLE3" style="width: 1024px; border-right: #0033cc thin dashed; border-top: #0033cc thin dashed; border-left: #0033cc thin dashed; border-bottom: #0033cc thin dashed;" onclick="return TABLE3_onclick()">
            <tr>
                <td style="width: 2277px">
                    Enter BatchID</td>
                <td colspan="2" style="width: 376px">
                                    <asp:TextBox ID="txtBatchID" runat="server" Width="177px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtBatchID"
                        ErrorMessage="Missing BatchID" ValidationGroup="1">*</asp:RequiredFieldValidator></td>
                <td style="width: 596px"><asp:Button ID="Btnback" runat="server" Font-Bold="True" Font-Size="Medium" Height="23px"
                                        Text="<<" ValidationGroup="non" Width="36px" />Enter SN</td>
                <td colspan="3">
                                    <asp:TextBox ID="txtSN" runat="server" AutoPostBack="True" Width="205px" ValidationGroup="1" CausesValidation="True"></asp:TextBox>
                                    <asp:LinkButton ID="LnkB" runat="server" Height="18px" ValidationGroup="non" Width="106px">SN History</asp:LinkButton></td>
            </tr>
            <tr>
                <td style="width: 2277px">
                    Current BatchID</td>
                <td colspan="2" style="width: 376px">
                    <asp:LinkButton ID="lnkBatchID" runat="server" Width="182px" ValidationGroup="non">BatchID</asp:LinkButton></td>
                <td style="width: 596px">
                    Current SN</td>
                <td colspan="2">
                                    <asp:Label ID="lblSN" runat="server" Width="289px"></asp:Label></td>
                <td style="width: 67px">
                </td>
            </tr>
            <tr>
                <td style="width: 2277px">
                    WO#</td>
                <td colspan="2" style="width: 376px">
                                    <asp:Label ID="lblWO" runat="server" Width="184px"></asp:Label></td>
                <td style="width: 596px">
                    Recv From</td>
                <td colspan="2">
                                    <asp:Label ID="lblReceivedFrom" runat="server" Text="Label" Width="288px"></asp:Label></td>
                <td style="width: 67px">
                </td>
            </tr>
            <tr>
                <td style="width: 2277px">
                    Assy#</td>
                <td colspan="2" style="width: 376px">
                                    <asp:Label ID="lblAssyNO" runat="server" Width="235px"></asp:Label></td>
                <td style="width: 596px">
                    User</td>
                <td colspan="2">
                                    <asp:Label ID="lblUser" runat="server" Text="Label" Width="287px"></asp:Label></td>
                <td style="width: 67px">
                </td>
            </tr>
                 <tr>
                     <td style="width: 2277px; height: 13px">
                                    Failure Description</td>
                     <td colspan="2" style="height: 13px; width: 376px;">
                         <asp:Label ID="lblFailure" runat="server" Width="235px"></asp:Label></td>
                     <td style="width: 596px; height: 13px">
                         Tester Name</td>
                     <td colspan="2" style="height: 13px">
                         <asp:DropDownList ID="ddlTester" runat="server" Width="188px">
                         </asp:DropDownList>
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlTester"
                             ErrorMessage="Please select a tester name" InitialValue="0" ValidationGroup="2">*</asp:RequiredFieldValidator></td>
                     <td style="width: 67px; height: 13px">
                     </td>
                 </tr>
            <tr>
                <td style="width: 2277px; height: 13px;">
                    Current &nbsp;Board Debug Status</td>
                <td style="height: 13px; width: 376px;" colspan="2">
                                    <asp:RadioButtonList ID="RBLstTB" runat="server" RepeatDirection="Horizontal" Width="233px">
                                        <asp:ListItem Value="Pass">Pass</asp:ListItem>
                                        <asp:ListItem Value="Fail">Fail</asp:ListItem>
                                        <asp:ListItem Selected="True">NO Change</asp:ListItem>
                                    </asp:RadioButtonList></td>
                <td style="width: 596px; height: 13px;">
                Shift</td>
                <td style="height: 13px;" colspan="2">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="187px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Missing Shift Info" InitialValue="0" Width="7px" ValidationGroup="2">*</asp:RequiredFieldValidator></td>
                <td style="width: 67px; height: 13px;">
                    </td>
            </tr>
                 <tr>
                     <td colspan="3" style="height: 11px">
                                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" Font-Size="Medium"
                                        ForeColor="RoyalBlue" Text="Submit Debug Data" Width="201px" ValidationGroup="2" BackColor="Gold" Font-Bold="True" /></td>
                     <td colspan="4" style="height: 11px">
                                    <asp:Label ID="lblErr" runat="server" Font-Size="Medium" Height="23px" Width="436px"></asp:Label></td>
                 </tr>
        </table>
                     
                        
        <asp:GridView ID="GVDefect" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="MidnightBlue" BorderStyle="Dashed" BorderWidth="2px" CellPadding="3" GridLines="Vertical" Width="1028px">
            <Columns>
                <asp:TemplateField HeaderText="Item">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Item") %>' Width="42px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Item") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Defect Loc">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("[Defect Loc]") %>' Width="108px"  ></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                           <asp:TextBox ID="txtLoc" runat="server" Text='<%# Bind("[Defect Loc]") %>' Width="106px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            
            
           <asp:TemplateField HeaderText="Defect Description">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("[Defect Description]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    
                    
                    <ItemTemplate>
                        &nbsp;<asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                            DataTextField="DefectDescription" DataValueField="DefectID" Width="198px">
                        </asp:DropDownList>
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetFQA"
                            TypeName="QCData">
                            <SelectParameters>
                                <asp:Parameter DefaultValue="13" Name="CheckPointID" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                            </ItemTemplate>
                            
                            
                            
                            
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ActionTaken">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("TokenAction") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                     
                        <asp:TextBox ID="txtAction" runat="server" Text='<%# Bind("TokenAction") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Defect Part DateCode">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("DateCode") %>' Width="123px"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                      
                        <asp:TextBox ID="txtDateCode" runat="server" Text='<%# Bind("DateCode") %>' Width="119px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="New ComponentID">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("ComponentID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                    
                        <asp:TextBox ID="txtComponentID" runat="server" Text='<%# Bind("ComponentID") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comments">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Comments") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
             
                        <asp:TextBox ID="txtComments" runat="server" Text='<%# Bind("Comments") %>'></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                
                
                
            </Columns>
            <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
            <AlternatingRowStyle BackColor="Gainsboro" />
        </asp:GridView>
                        &nbsp;
                    </td>
                    <td colspan="1" style="width: 332px; height: 286px;" valign="top">
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ValidationGroup="1" />
        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True"
            ShowSummary="False" ValidationGroup="2" />
                    </td>
                </tr>
            </table>
        </div>
        &nbsp;
    
    </div>
    </form>
</body>
</html>
