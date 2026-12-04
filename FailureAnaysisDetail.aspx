<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FailureAnaysisDetail.aspx.vb" Inherits="FailureAnaysisDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Failure Analysis Details</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div>
                <div>
                    <center>
                        </center>
                    <center>
                        <table border="0" style="width: 1280px">
                        
                            <tr>
                                <td align="left" rowspan="3" style="font-size: 12px; width: 363px; ">
                                    <img src="Image/logo.gif" /></td>
                                <td align="left" colspan="4" style="font-size: 12px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="4" style="font-weight: bold; font-size: 24px; height: 24px;
                                    ">
                                    &nbsp;Debug Data Collection</td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" colspan="4" style="font-size: 12px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 363px; height: 24px; ">
                                    SubBatchID</td>
                                <td align="left" style="font-size: 12px; width: 558px; height: 24px; ">
                                    <asp:TextBox ID="txtBatchID" runat="server" Width="261px"></asp:TextBox></td>
                                <td align="left" style="font-size: 12px; width: 3555px; height: 24px; ">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                                        ErrorMessage="Please Get BatchID from receiving, and write down batchID on the traveler" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                                <td align="left" style="font-size: 12px; width: 1739px; height: 24px; ">
                                </td>
                                <td align="left" style="font-size: 12px; width: 16833px; height: 24px; ">
                                    <asp:Label ID="lblDate" runat="server" Width="103px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="font-size: 12px; width: 363px; height: 24px; ">
                                    WO# / RMA#</td>
                                <td align="left" style="font-size: 12px; width: 558px; height: 24px; ">
                                    <asp:TextBox ID="txtWo" runat="server" Width="262px"></asp:TextBox></td>
                                <td align="left" style="font-size: 12px; width: 3555px; height: 24px; ">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                        ErrorMessage="WO#/RMA# Missing" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                                <td align="left" style="font-size: 12px; width: 1739px; height: 24px; ">
                                    Shift</td>
                                <td align="left" style="font-size: 12px; width: 16833px; height: 24px; ">
                                    <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                    </asp:DropDownList></td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                    </td>
                            </tr>
                            <tr style="color: #000000">
                                <td align="left" style="font-size: 12px; width: 363px; height: 24px; ">
                                    User</td>
                                <td align="left" style="font-size: 12px; width: 558px; height: 24px; ">
                                    <asp:Label ID="lblUser" runat="server" Width="182px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 3555px; height: 24px; ">
                                    </td>
                                <td align="left" style="font-size: 12px; width: 1739px; color: #000000; height: 24px;
                                    ">
                                    Supervisor</td>
                                <td align="left" style="font-size: 12px; width: 16833px; height: 24px; ">
                                    <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Please select your shift" InitialValue="0" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                    </td>
                            </tr>
                            <tr style="color: #000000">
                                <td align="left" style="font-size: 12px; width: 363px; height: 24px">
                                    Order Debug Status
                                </td>
                                <td align="left" style="font-size: 12px; width: 558px; height: 24px">
                                    <asp:RadioButtonList ID="RbtnStatus" runat="server" BorderStyle="Dotted" RepeatDirection="Horizontal"
                                        RepeatLayout="Flow" Width="256px">
                                        <asp:ListItem Value="0">Finish </asp:ListItem>
                                        <asp:ListItem Selected="True" Value="1">Not Finish</asp:ListItem>
                                    </asp:RadioButtonList></td>
                                <td align="left" style="font-size: 12px; width: 3555px; height: 24px">
                                </td>
                                <td align="left" style="font-size: 12px; width: 1739px; color: #000000; height: 24px">
                                    Tester Name</td>
                                <td align="left" style="font-size: 12px; width: 16833px; height: 24px">
                                    <asp:DropDownList ID="ddlTester" runat="server" Width="188px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlTester"
                                        ErrorMessage="Please select a tester name" InitialValue="0">*</asp:RequiredFieldValidator></td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px">
                                </td>
                            </tr>
                            <tr style="color: #000000">
                                <td align="left" style="font-size: 12px; height: 24px; " colspan="2">
                                    <asp:Label ID="lblErr" runat="server" Width="324px"></asp:Label></td>
                                <td align="left" style="font-size: 12px; width: 3555px; height: 24px; ">
                                </td>
                                <td align="left" colspan="2" style="font-size: 12px; color: #000000; height: 24px;
                                    ">
                                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                        Text="Submit" Width="112px" ValidationGroup="0" /></td>
                                <td align="left" style="font-size: 12px; width: 23170px; height: 24px; ">
                                    </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="6" style="font-size: 12px; height: 24px; ">
                                    <asp:GridView ID="gvFailureDetail" runat="server" Width="1260px" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SEQ">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("SEQ") %>' Width="43px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label8" runat="server" Text='<%# Bind("SEQ") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SN">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("SN") %>' Width="203px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtSN" runat="server" Width="207px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Failure Description">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("FailureDescription") %>' Width="118px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlFailure" runat="server" DataSourceID="ObjectDataSource2"
                                                        DataTextField="FailureMode" DataValueField="FailureID" Width="296px">
                                                    </asp:DropDownList><asp:ObjectDataSource ID="ObjectDataSource2" runat="server" OldValuesParameterFormatString="original_{0}"
                                                        SelectMethod="dsFailureMode" TypeName="FALabDB"></asp:ObjectDataSource>
                                                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Defected Description">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Defect") %>' Width="221px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                                                        DataTextField="DefectDescription" DataValueField="DefectID" Width="232px">
                                                    </asp:DropDownList>
                                                  
                                                  
                                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetFQA"
                                                        TypeName="QCData" OldValuesParameterFormatString="original_{0}">
                                                        <SelectParameters>
                                                            <asp:Parameter DefaultValue="13" Name="CheckPointID" Type="Int32" />
                                                        </SelectParameters>
                                                    </asp:ObjectDataSource>
                                                    
                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Defected Loc">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Location") %>' Width="65px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDefectLoc" runat="server" Width="65px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Status") %>' Width="47px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlStatus" runat="server" Width="94px">
                                                        <asp:ListItem Value="0">Select One</asp:ListItem>
                                                        <asp:ListItem Value="1">Pass</asp:ListItem>
                                                        <asp:ListItem Value="2">Failed</asp:ListItem>
                                                        <asp:ListItem Value="3">No Change</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action Taken ">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("ActionToken") %>' Width="81px"></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtAction" runat="server" Width="83px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Comment">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Comment") %>'></asp:TextBox>
                                                </EditItemTemplate>
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtComment" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        
                                              
                                            
                                            
                                            
                                            
                                            
                                            
                                        </Columns>
                                    </asp:GridView>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ShowSummary="False" ValidationGroup="0" />
                &nbsp;&nbsp;</td>
                            </tr>
                        </table>
                    </center>
                </div>
                <br />
                &nbsp; &nbsp;&nbsp;
            </div>
        </div>
    
    </div>
    </form>
</body>
</html>
