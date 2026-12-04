<%@ Page Language="VB" AutoEventWireup="false" CodeFile="InComingInspection.aspx.vb" Inherits="InComingInspection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">  
    <title>InComing Inspection</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
  <%--  <form id="form1" runat="server">--%>
   <form id="form1" runat="server" defaultbutton="btnSearch">

    <div>
        <div>
            <table  border="0">
                <tr>
                    <td style="width: 799px; height: 482px;">
                        <table   border="0" style="width: 771px">
                            <tr>
                                <td rowspan="3" style="width: 168px">
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/logo.gif" ValidationGroup="home" /></td>
                                <td style="width: 265px">
                                </td>
                                <td style="width: 752px">
                                </td>
                                <td align="right" style="width: 1264px">
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="3" style="font-size: 25px" valign="middle">
                                    Receiving Inspection Form</td>
                            </tr>
                            <tr>
                                <td style="width: 265px; height: 23px">
                                </td>
                                <td align="right" style="width: 752px; height: 23px">
                                </td>
                                <td style="width: 1264px; height: 23px">
                                    </td>
                            </tr>
                             <tr>
                                <td align="right" style="width: 168px; height: 88px;">ComponentID:<br />
                                    <br />
                                    Receipt_Num:<br />
                                </td>
                                <td  align="left" style="width: 265px; height: 88px;" valign="middle">
                                    <asp:TextBox ID="txtComponentID" runat="server"></asp:TextBox>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txtReceiptNum" runat="server"></asp:TextBox><br />
                                    <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="Eg: 75600','75601','75602"></asp:Label></td>
                                <td align="left" valign="middle" style="height: 88px; width: 752px;"><asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
                                
                                <td style="width: 1264px; height: 88px;">
                                    <asp:Label ID="lblerror1" runat="server" Text="" ForeColor="red"></asp:Label></td>

                            </tr>
                            <tr>
                                <td align="right" style="width: 168px">
                                    User Name</td>
                                <td align="left" style="width: 265px" valign="middle">
                                    <asp:Label ID="lblUser" runat="server" Width="152px"></asp:Label></td>
                                <td align="right" style="width: 752px">
                                    Date Received&nbsp; (mm/dd/yy)</td>
                                <td align="left" style="width: 1264px" valign="middle">
                                    <asp:TextBox ID="txtDateReceived" runat="server" Width="88px"></asp:TextBox>
                                    </td>
                            </tr>
                            
                            <tr style="color: #000000">
                                <td align="right" style="width: 168px; height: 28px">
                                    PO#</td>
                                <td align="left" style="width: 265px; height: 28px" valign="middle">
                                    <asp:TextBox ID="txtPO" runat="server" Width="184px" Height="24px"></asp:TextBox>
                                   </td>
                                <td align="right" style="width: 752px; color: #000000; height: 28px">
                                    Date Inspected&nbsp; (mm/dd/yy)</td>
                                <td align="left" style="width: 1264px; height: 28px" valign="middle">
                                    <asp:TextBox ID="txtDeteInspected" runat="server" Width="88px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr style="color: #000000">
                                <td align="right" style="width: 168px">
                                    PO Qty</td>
                                <td align="left" style="width: 265px" valign="middle">
                                    <asp:TextBox ID="txtPOQTY" runat="server" Width="80px"></asp:TextBox>
                                    </td>
                                <td align="right" style="width: 752px; color: #000000">
                                    Unigen Part Number</td>
                                <td align="left" style="width: 1264px" valign="middle">
                                    <asp:TextBox ID="txtUnigenPN" runat="server" Width="232px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 28px;">
                                    Qty Received</td>
                                <td align="left" style="width: 265px; height: 28px;" valign="middle">
                                    <asp:TextBox ID="txtQtyReceived" runat="server" Width="80px"></asp:TextBox>
                                    </td>
                                <td align="right" style="width: 752px; color: #000000; height: 28px;">
                                    Manufacturing Part#</td>
                                <td align="left" style="width: 1264px; height: 28px;" valign="middle">
                                    <asp:TextBox ID="txtMfgerPN" runat="server" Width="232px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 23px">
                                    Sampling Qty:</td>
                                <td align="left" style="width: 265px; height: 23px" valign="middle">
                                    <asp:TextBox ID="txtAQLQty" runat="server" Width="80px"></asp:TextBox>
                                    </td>
                                <td align="right" style="width: 752px; color: #000000; height: 23px">
                                    Manufacturer</td>
                                <td align="left" style="width: 1264px; height: 23px" valign="middle">
                                    <asp:DropDownList ID="ddlManufacturer" runat="server" Width="304px">
                                    </asp:DropDownList>
                                    </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 28px;">
                                    Date Code</td>
                                <td align="left" style="width: 265px; height: 28px;" valign="middle">
                                    <asp:TextBox ID="txtDateCode" runat="server" Width="80px"></asp:TextBox>
                                    </td>
                                <td align="right" style="width: 752px; height: 28px;">
                                    Supplier (Vendor)&nbsp;</td>
                                <td align="left" style="width: 1264px; height: 28px;" valign="middle">
                                    <asp:DropDownList ID="ddlSupplier" runat="server" Width="256px">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblvendor" runat="server" BackColor="#80FF80" Text="Label"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px">
                                    Lot Code</td>
                                <td align="left" style="width: 265px" valign="middle">
                                    <asp:TextBox ID="txtLotCode" runat="server" Width="80px"></asp:TextBox></td>
                                <td align="right" style="width: 752px">
                                    Description</td>
                                <td align="left" style="width: 1264px" valign="middle">
                                    <asp:TextBox ID="txtDescription" runat="server" Width="296px"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px">
                                    RoHSl</td>
                                <td align="left" style="width: 265px" valign="middle">
                                    <asp:DropDownList ID="ddlROHS" runat="server" Width="102px">
                                        <asp:ListItem  Value="0">Select One</asp:ListItem>
                                        <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                        <asp:ListItem Value="2">NO</asp:ListItem>
                                    </asp:DropDownList>
                                    </td>
                                <td align="right" style="width: 752px">
                                    Value</td>
                                <td align="left" style="width: 1264px" valign="middle">
                                    <asp:TextBox ID="txtValue" runat="server" Width="118px"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 2px">
                                    Pass or Fail</td>
                                <td align="left" style="width: 265px; height: 2px" valign="middle">
                                    <asp:DropDownList ID="ddlPf" runat="server" Width="104px">
                                        <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                        <asp:ListItem Value="1">Pass</asp:ListItem>
                                        <asp:ListItem Value="2">Fail</asp:ListItem>
                                    </asp:DropDownList>
                                    </td>
                                <td align="right" style="width: 752px; height: 2px">
                                    Package Type</td>
                                <td align="left" style="width: 1264px; height: 2px" valign="middle">
                                    <asp:DropDownList ID="ddlPackage" runat="server" Width="125px">
                                    </asp:DropDownList>
                                    </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 2px">
                                    Rev
                                </td>
                                <td align="left" style="width: 265px; height: 2px" valign="middle">
                                    <asp:TextBox ID="txtRev" runat="server" Width="80px"></asp:TextBox></td>
                                <td align="right" style="width: 752px; height: 2px">
                                    Purchase Type
                                </td>
                                <td align="left" style="width: 1264px; height: 2px" valign="middle">
                                    &nbsp;<asp:RadioButtonList ID="RbtnUsedFor" runat="server" BorderStyle="Dotted" RepeatDirection="Horizontal"
                                        RepeatLayout="Flow" Width="376px">
                                        <asp:ListItem Value="0">Consigned</asp:ListItem>
                                        <asp:ListItem Value="1">Turnkey</asp:ListItem>
                                        <asp:ListItem Value="2">Transferred</asp:ListItem>
                                        <asp:ListItem Value="3">DVT/EVT</asp:ListItem>
                                    </asp:RadioButtonList></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 18px">
                                    Rejected Reason</td>
                                <td align="left" style="width: 265px; height: 18px" valign="middle">
                                    <asp:DropDownList ID="ddlFailReason" runat="server" Width="161px">
                                    </asp:DropDownList></td>
                                <td align="right" style="width: 752px; height: 18px">
                                    Total # Rejected</td>
                                <td align="left" style="width: 1264px; height: 18px" valign="middle">
                                    <asp:TextBox ID="txtTotalRejected" runat="server" Width="80px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 18px">
                                    NCR#</td>
                                <td align="left" style="width: 265px; height: 18px" valign="middle">
                                    <asp:TextBox ID="txtNCR" runat="server" Width="80px"></asp:TextBox></td>
                                <td align="right" style="width: 752px; height: 18px">
                                    Data Sheet
                                </td>
                                <td align="left" style="width: 1264px; height: 18px" valign="middle">
                                    <asp:DropDownList ID="DdlDataSheet" runat="server" Width="155px">
                                        <asp:ListItem Value="0">N/A</asp:ListItem>
                                        <asp:ListItem Value="1">Missing</asp:ListItem>
                                        <asp:ListItem Value="1">Complete</asp:ListItem>
                                    </asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 168px; height: 18px">
                                    Comments</td>
                                <td align="left" style="width: 265px; height: 18px" valign="middle">
                                    <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Width="186px"></asp:TextBox></td>
                                <td align="right" style="width: 752px; height: 18px">
                                    </td>
                                <td align="left" style="width: 1264px; height: 18px" valign="middle">
                                    </td>
                            </tr>
                        </table><table   border="0" style="width: 771px">
                            <tr>
                                <td align="right" style="width: 2252px; height: 18px">
                                </td>
                                <td align="left" style="width: 2951px; height: 18px" valign="middle">
                                </td>
                                <td align="right" style="width: 1190px; height: 18px">
                       
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Width="84px" /></td>
                                <td align="left" style="width: 3236px; height: 18px" valign="middle">
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 833px; height: 482px;">
                        <asp:Label ID="Label1" runat="server" Text="Upload file"></asp:Label><asp:FileUpload
                            ID="FileUpload_File1" runat="server" /><asp:Button ID="btn_AddFile" runat="server"
                                Text="Add" Width="64px" /><asp:Label ID="lbl_UploadFileStatus" runat="server" Style="color: red"></asp:Label><asp:GridView
                                    ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="STT">
                                            <ItemTemplate>
                                                <asp:Label ID="Label4" runat="server" Text='<%# Container.DataItemIndex +1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FileName" HeaderText="FileName" />
                                        <asp:TemplateField HeaderText="SaveName" Visible="False">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("SaveName") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_itemofgrid_SaveName" runat="server" Text='<%# Bind("SaveName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <%--<asp:LinkButton ID="linkbutton_deleteItem" runat="server" CommandName="delet" CommandArgument='<%# Eval("FileName") %>' Text="Delete"></asp:LinkButton>--%>
                                                <asp:LinkButton ID="linkbutton_deleteItem" runat="server" CommandArgument='<%# Container.DataItemIndex %>'
                                                    CommandName="delet" Text="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" Height="232px" Width="182px" />
                        <asp:Label ID="lblError" runat="server" Height="122px" Width="179px" ForeColor="red"></asp:Label>&nbsp;<br />
                        &nbsp;<br />
                        <br />
                        </td>
                        
                      
                        
                    <td valign="top" style="width: 560px">                        
                        <asp:GridView ID="gvbroker" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
                            <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
                            <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                            <AlternatingRowStyle BackColor="White" />
                        </asp:GridView>
                        <asp:Label ID="txtwarning" runat="server" BackColor="Red" BorderColor="White" Font-Bold="True"
                            Font-Size="XX-Large" ForeColor="Yellow" Height="40px" Text="WARNING BROKER" Width="336px"></asp:Label>&nbsp;<br />
                        <br />
                        <asp:Label ID="Label2" runat="server" BackColor="Red" Font-Bold="True" ForeColor="Yellow"
                            Text="Label"></asp:Label>
                        <asp:GridView ID="dgvPO" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
                            <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
                            <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                            <AlternatingRowStyle BackColor="White" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            <asp:GridView ID="gvReceiving" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal"
                Width="915px">
                <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                <Columns>
                    <asp:TemplateField HeaderText="Case">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("CaseName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("CaseName") %>' Width="26px"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Dimension.Notes">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Demension") %>' Width="163px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            &nbsp;<asp:TextBox ID="txtDimension" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                       <asp:TemplateField HeaderText="Equipment Measurement">
                    <EditItemTemplate>
                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("EquimentMeasurement") %>' Width="300px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <%--<asp:DropDownList ID="ddlEqMe" runat="server" Width="300px">
                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                     
                                <asp:ListItem Value="1">Multimeter (UMYS-C2500001)</asp:ListItem>
                                <asp:ListItem Value="2">Static Field Meter (UMYS-C2500002)</asp:ListItem>
                                <asp:ListItem Value="3">Digital Surface Resistance Meter (UMYS-C2500003)</asp:ListItem>
                                <asp:ListItem Value="4">Digital Caliper (UMYS-C2500019)</asp:ListItem>
                                <asp:ListItem Value="5">Digital Caliper (UMYS-C2500020)</asp:ListItem>
                                <asp:ListItem Value="6">Multimeter (UMYS-C2500021)</asp:ListItem>
                                <asp:ListItem Value="7">Light Meter (UMYS-C2500022)</asp:ListItem>
                                <asp:ListItem Value="8">Digital Caliper (UMYS-C2500023)</asp:ListItem>
                                <asp:ListItem Value="9">Digital Caliper (UMYS-C2500024)</asp:ListItem>
                                <asp:ListItem Value="10">Multimeter (UMYS-C2500021)</asp:ListItem>
                                <asp:ListItem Value="11">N/A</asp:ListItem>
                            </asp:DropDownList>--%>
                            <asp:DropDownList ID="ddlEqMe" runat="server" Width="300px">
                            </asp:DropDownList>

                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Tol +">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("TolPlus") %>' Width="62px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtTolPlus" runat="server" Width="61px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tol -">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("TolMinus") %>' Width="64px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtTolMinus" runat="server" Width="57px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#1">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("sample1") %>' Width="128px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            &nbsp;<asp:TextBox ID="txtSample1" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#2">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("sample2") %>' Width="141px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtSample2" runat="server" Width="140px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    
                    <asp:TemplateField HeaderText="Sample#3">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("sample3") %>' Width="137px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtSample3" runat="server" Width="130px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    
                    
                    <asp:TemplateField HeaderText="Sample#4">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox9" runat="server" Text='<%# Bind("Sample4") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                             
                            <asp:TextBox ID="txtSample4" runat="server" Width="130px"></asp:TextBox>
                        </ItemTemplate>
                        
                        
                        
                        
                        
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#5">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox10" runat="server" Text='<%# Bind("Sample5") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                                <asp:TextBox ID="txtSample5" runat="server" Width="130px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#6">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox11" runat="server" Text='<%# Bind("Sample6") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                             <asp:TextBox ID="txtSample6" runat="server" Width="130px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#7">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox12" runat="server" Text='<%# Bind("Sample7") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                             <asp:TextBox ID="txtSample7" runat="server" Width="130px"></asp:TextBox>  
                            
                            
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#8">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox13" runat="server" Text='<%# Bind("Sample8") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                              <asp:TextBox ID="txtSample8" runat="server" Width="130px"></asp:TextBox> 
                            
                            
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#9">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox14" runat="server" Text='<%# Bind("Sample9") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtSample9" runat="server" Width="130px"></asp:TextBox> 
                            
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sample#10">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox15" runat="server" Text='<%# Bind("Sample10") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                             
                             <asp:TextBox ID="txtSample10" runat="server" Width="130px"></asp:TextBox> 
                         
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Accept/Reject">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("AcceptOrReject") %>' Width="80px"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlAcc" runat="server" Width="95px">
                                <asp:ListItem Selected="True" Value="0">Select One</asp:ListItem>
                                <asp:ListItem Value="1">Accept</asp:ListItem>
                                <asp:ListItem Value="2">Reject</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                
                    
                </Columns>
                <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                <AlternatingRowStyle BackColor="#F7F7F7" />
            </asp:GridView>
        </div>
    
    </div>
    </form>
</body>
</html>
