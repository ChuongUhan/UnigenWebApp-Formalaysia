<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FQALog.aspx.vb" Inherits="FQALog" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>FQA Log</title>

<!-- script language="javascript">
if(window.history.forward(1)!=null)
{window.history.forward(1);}
</script -->



</head>
<body style="background-image: url(Image/Back07.gif)" >
    <form id="form1" runat="server">
    <div style="font-size: 12px">
        <table style="width: 650px; height: 271px; border-right: #0066ff thin dashed; border-top: #0066ff thin dashed; border-left: #0066ff thin dashed; border-bottom: #0066ff thin dashed;" border="0" >
            <tr>
                <td align="right" colspan="1" style="height: 24px; width: 167px;">
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Image/logo.gif" PostBackUrl="~/DataHome.aspx"
                        ValidationGroup="home" /></td>
                <td align="center" colspan="7" style="font-size: 25px; height: 24px">
                    Final QA Sampling
                </td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Assembly #</td>
                <td align="left" style="height: 1px; font-size: 12px; background-color: #ccccff;" colspan="6">
                    <asp:Label ID="lblAssy" runat="server" Text="Label" Width="304px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Customer</td>
                <td align="left" style="height: 1px; width: 166px; font-size: 12px; background-color: #ccccff;" colspan="4">
                    <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="173px"></asp:Label></td>
                <td align="left" style="width: 132px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Date</td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    <asp:Label ID="lblDate" runat="server" Width="73px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Wo#</td>
                <td align="left" style="height: 1px; width: 166px; font-size: 12px; background-color: #ccccff;" colspan="4">
                    <asp:Label ID="lblWO" runat="server" Text="Label" Width="110px"></asp:Label></td>
                <td align="left" style="height: 1px; font-size: 12px; width: 132px; background-color: #ccccff;">
                    Kit Qty
                </td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    <asp:Label ID="lblKitQty" runat="server" Width="73px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    User</td>
                <td align="left" style="height: 1px; width: 166px; font-size: 12px; background-color: #ccccff;" colspan="4">
                    <asp:Label ID="lblUser" runat="server" Text="Label" Width="110px"></asp:Label></td>
                <td align="left" style="width: 132px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Rework log ID</td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    <asp:Label ID="lblReworkLotID" runat="server" Width="101px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="font-size: 12px; width: 167px; height: 1px; background-color: #ccccff">
                    Supervisor</td>
                <td align="left" colspan="4" style="font-size: 12px; width: 166px; height: 1px; background-color: #ccccff">
                    <asp:Label ID="lblSupervisor" runat="server" Width="104px"></asp:Label></td>
                <td align="left" style="font-size: 12px; width: 132px; height: 1px; background-color: #ccccff">
                    Total Accepted Brd Qty.</td>
                <td align="left" style="font-size: 12px; width: 139px; height: 1px; background-color: #ccccff">
                    <asp:Label ID="lblTotalReceived" runat="server" Width="112px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Received Qty</td>
                <td align="left" style="height: 1px; width: 166px; font-size: 12px; background-color: #ccccff;" colspan="4">
                    <asp:TextBox ID="txtReceivedQty" runat="server" Width="71px" AutoCompleteType="Disabled"></asp:TextBox>&nbsp;
                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtReceivedQty"
                        ErrorMessage="Integer Required " Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit">*</asp:CompareValidator>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtReceivedQty"
                        ErrorMessage="Missing Received Qty" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                <td align="left" style="width: 132px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Total
                    Rejected Qty</td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    <asp:TextBox ID="txtRejectedQty" runat="server" Width="73px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtRejectedQty"
                        ErrorMessage="Integer Required " Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit">*</asp:CompareValidator>
                    </td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="font-size: 12px; width: 167px; height: 1px; background-color: #ccccff">
                    Received From</td>
                <td align="left" colspan="4" style="font-size: 12px; width: 166px; height: 1px; background-color: #ccccff">
                    <asp:DropDownList ID="ddlReceivingFrom" runat="server" Width="145px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlReceivingFrom"
                        ErrorMessage="Missing Receiving Info!" InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                <td align="left" style="font-size: 12px; height: 1px; background-color: #ccccff" colspan="2">
                    <asp:Label ID="lblError" runat="server" Width="299px"></asp:Label></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Line Name</td>
                <td align="left" style="height: 1px; width: 166px; font-size: 12px; background-color: #ccccff;" colspan="4">
                   <asp:TextBox ID="txtLineName" runat="server" AutoCompleteType="Disabled" Width="97px"></asp:TextBox></td>
                <td align="left" style="width: 132px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Kit Number</td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    <asp:TextBox ID="txtKitNum" runat="server" Width="73px" AutoCompleteType="Disabled"></asp:TextBox>&nbsp;
                    </td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="font-size: 12px; width: 167px; height: 1px; background-color: #ccccff">
                            Deviation</td>
                <td align="left" colspan="6" style="font-size: 12px; height: 1px; background-color: #ccccff">
                    <asp:TextBox ID="txtDev" runat="server" Width="479px"></asp:TextBox></td>
               
            </tr>
            
             <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    </td>
                <td align="center" style="height: 1px; font-size: 12px; background-color: #ccccff;" colspan="5">
                    <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                        Text="Submit" Width="112px" ValidationGroup="Submit" /></td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    </td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="font-size: 12px; width: 167px; height: 1px; background-color: #ccccff">
                    Sampling Status<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                        ControlToValidate="RadioButtonList1" ErrorMessage="Please provide sampling staus"
                        InitialValue="0" ValidationGroup="Submit">*</asp:RequiredFieldValidator></td>
                <td align="left" colspan="4" style="font-size: 12px; width: 166px; height: 1px; background-color: #ccccff">
                    <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                        Width="159px">
                        <asp:ListItem Value="1">Accept</asp:ListItem>
                        <asp:ListItem Value="2">Reject</asp:ListItem>
                        <asp:ListItem Selected="True" Value="0">Ini</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td align="left" style="font-size: 12px; width: 132px; height: 1px; background-color: #ccccff">
                    SPD/Verification/ Test</td>
                <td align="left" style="font-size: 12px; width: 139px; height: 1px; background-color: #ccccff">
                    <asp:CheckBox ID="Testchkbx" runat="server" EnableViewState="False"
                        Text="N/A" /></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; background-color: #ccccff; font-size: 12px;">
                                Tested Brd. Qty</td>
                <td align="left" colspan="4" style="width: 166px; height: 1px; background-color: #ccccff; font-size: 12px;">
                                <asp:TextBox ID="txtSPDtestQty" runat="server" Width="69px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="txtSPDtestQty"
                        ErrorMessage="Qty tested has to be Integer " Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit">*</asp:CompareValidator></td>
                <td align="left" style=" height: 1px; background-color: #ccccff; font-size: 12px; width: 132px;">
                                AQL Brd. Qty</td>
                <td align="left" style="height: 1px; background-color: #ccccff; font-size: 12px; width: 139px;">
                                <asp:TextBox ID="txtAQLQty" runat="server" Width="99px"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator6" runat="server" ControlToValidate="txtAQLQty"
                        ErrorMessage="AQL Qty has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; background-color: #ccccff; font-size: 12px;">
                    Rejected Brd. Qty</td>
                <td align="left" colspan="4" style="width: 166px; height: 1px; background-color: #ccccff; font-size: 12px;">
                                <asp:TextBox ID="txtSPDRejectQty" runat="server" Width="67px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="txtSPDRejectQty"
                        ErrorMessage="Qty rejected has to be Integer " Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit">*</asp:CompareValidator></td>
                <td align="left" style="height: 1px; background-color: #ccccff; font-size: 12px; width: 132px;">
                    AQL
                                Accepted Brd. Qty</td>
                <td align="left" style="height: 1px; background-color: #ccccff; font-size: 12px; width: 139px;">
                                <asp:TextBox ID="txtAQLAcceptQty" runat="server" Width="99px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator7" runat="server" ControlToValidate="txtAQLAcceptQty"
                        ErrorMessage="Qty Accepted has to be integer" Operator="DataTypeCheck" Type="Integer" ValidationGroup="Submit">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; background-color: #ccccff; font-size: 12px;">
                                NCR #</td>
                <td align="left" colspan="4" style="width: 166px; height: 1px; background-color: #ccccff; font-size: 12px;">
                                <asp:TextBox ID="txtNCR" runat="server" Width="66px"></asp:TextBox></td>
                <td align="left" style="height: 1px; background-color: #ccccff; font-size: 12px; width: 132px;">
                    AQL
                    Rejected Brd. Qty</td>
                <td align="left" style="height: 1px; background-color: #ccccff; font-size: 12px; width: 139px;">
                                <asp:TextBox ID="txtAQLRejectedQty" runat="server" Width="99px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator8" runat="server" ControlToValidate="txtAQLRejectedQty"
                        ErrorMessage="Qty Rejected has to be integer" Operator="DataTypeCheck" Type="Integer" ValueToCompare="Submit">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="font-size: 12px; width: 167px; height: 1px; background-color: #ccccff">
                    Comments</td>
                <td align="left" colspan="6" style="font-size: 12px; width: 166px; height: 1px; background-color: #ccccff">
        <input id="Text1" style="width: 480px" type="text" onkeypress= "return (event.keyCode!=13)" runat="server" /></td>
            </tr>
            <tr>
                <td align="left" colspan="1" style="width: 167px; height: 1px; font-size: 12px; background-color: #ccccff;">
                                Sent to Rework ?</td>
                <td align="left" colspan="4" style="width: 166px; height: 1px; font-size: 12px; background-color: #ccccff;">
                                <asp:DropDownList ID="ddlRework" runat="server" Width="121px" AutoPostBack="True">
                                    <asp:ListItem>Select One</asp:ListItem>
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="2">No</asp:ListItem>
                                </asp:DropDownList></td>
                <td align="left" style="width: 132px; height: 1px; font-size: 12px; background-color: #ccccff;">
                    Brd.
                    Qty to Rework</td>
                <td align="left" style="width: 139px; height: 1px; font-size: 12px; background-color: #ccccff;">
                                <asp:TextBox ID="txtReworkQty" runat="server" Width="114px" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator9" runat="server" ControlToValidate="txtReworkQty"
                        ErrorMessage="Qty to Rework has to be integer" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
            </tr>
            <tr>
                <td align="center" colspan="11" rowspan="6" valign="top" style="height: 1px; font-size: 12px; width: 166px; background-color: #ccccff;">
                    <asp:GridView ID="GvDefecDetail" runat="server" AutoGenerateColumns="False" Width="638px">
                        <Columns>
                            <asp:TemplateField HeaderText="DefectDetailID" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("DefectDetailID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText=" Location">
                                <EditItemTemplate>
                                    &nbsp;
                                </EditItemTemplate>
                                <ItemTemplate>
                                    &nbsp;<asp:TextBox ID="TextBox9" runat="server" Width="45px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Defect Description">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Defect") %>' Width="211px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    &nbsp;<asp:DropDownList ID="ddlDefect" runat="server" DataSourceID="ObjectDataSource1"
                                        DataTextField="DefectDescription" DataValueField="DefectID" Width="215px">
                                        <asp:ListItem Value="999999">Select one</asp:ListItem>
                                        <asp:ListItem></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
                                        SelectMethod="GetDefectDescByCheckpoint" TypeName="QCData">
                                        <SelectParameters>
                                            <asp:Parameter DefaultValue="11" Name="CheckPointID" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Side">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Side") %>' Width="46px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="DropDownList1" runat="server" Width="51px">
                                        <asp:ListItem></asp:ListItem>
                                        <asp:ListItem>T</asp:ListItem>
                                        <asp:ListItem>B</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Count">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("DefectQty") %>' Width="13px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    &nbsp;<asp:TextBox ID="TextBox10" runat="server" Width="36px"></asp:TextBox>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="TextBox10"
                                        ErrorMessage="*" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Comments">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Comments") %>' Width="215px"></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="TextBox11" runat="server" Width="212px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    &nbsp; &nbsp;
                </td>
            </tr>
        </table>
        &nbsp;&nbsp;
        <div style="z-index: 101; left: 693px; width: 211px; position: absolute; top: 49px;
            height: 100px">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" Width="417px" ValidationGroup="Submit" />
        </div>
        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
        &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<br />
        <br />
        <br />
        </div>
    </form>
</body>
</html>
