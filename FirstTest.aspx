<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FirstTest.aspx.vb" Inherits="FirstTest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Testing Data Collection</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
         &nbsp;
           
            <center >
               
                    <table border="0" style="width: 650px; height: 271px">
                        <tr>
                            <td align="left" rowspan="3" style="font-size: 12px; width: 2877px;">
                                <img src="Image/logo.gif" style="width: 140px; height: 76px" /></td>
                            <td align="left" colspan="8" style="font-size: 12px; height: 24px; ">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="8" style="font-size: 24px; height: 24px; 
                                text-align: center">
                                    Testing Data Collection</td>
                        </tr>
                        <tr>
                            <td align="left" colspan="8" style="font-size: 12px; height: 24px; 
                                text-align: right">
                                <asp:Label ID="lblDate" runat="server" Width="103px"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                WO</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:Label ID="lblWO" runat="server" Text="Label" Width="224px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Kit Qty</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:Label ID="lblQty" runat="server" Width="94px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                Assembly</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:Label ID="lblAssy" runat="server" Text="Label" Width="223px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Shift</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:DropDownList ID="ddlShift" runat="server" Width="106px">
                                </asp:DropDownList>
                            </td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlShift"
                                    ErrorMessage="Please select your shift" InitialValue="0">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                BatchID</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:Label ID="lblSubBatchID" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Passed &nbsp;Brd Qty</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:Label ID="lblPassQty" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                Customer</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:Label ID="lblCustomer" runat="server" Text="Label" Width="222px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Failed Brd Qty</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:Label ID="lblFailedQty" runat="server" Width="102px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                                </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                Operator</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:Label ID="lblUser" runat="server" Text="Label" Width="219px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Test Type</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:Label ID="lbltest" runat="server" Width="105px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                                </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 23px;">
                                Current
                                Received&nbsp; Brd Qty</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 23px;  width: 227px;">
                                &nbsp;<asp:TextBox ID="txtReceivingQty" runat="server" Width="104px"></asp:TextBox>&nbsp;
                                <asp:CompareValidator ID="CompareValidator7" runat="server" ControlToValidate="txtReceivingQty"
                                    ErrorMessage="Received Qty must be an numeric integer!" Operator="DataTypeCheck"
                                    Type="Integer">*</asp:CompareValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtReceivingQty"
                                    ErrorMessage="Missing Received Qty">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="font-size: 12px; height: 23px;">
                                </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 23px;">
                                Received From
                            </td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 23px;">
                                &nbsp;<asp:Label ID="lblFrom" runat="server" Width="104px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 23px;">
                                </td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                Current
                                Pass Brd Qty</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                &nbsp;<asp:TextBox ID="txtPassQty" runat="server" Width="104px"></asp:TextBox>
                                <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="txtPassQty"
                                    ErrorMessage="Pass Qty must be as numeric number!" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassQty"
                                    ErrorMessage="Missing Pass Qty">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Current
                                Failed Brd Qty</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:TextBox ID="txtFailQty" runat="server" Width="92px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="Missing Failed Qty!">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtFailQty"
                                    ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px;">
                                Tester Name</td>
                            <td align="left" colspan="4" style="font-size: 12px; height: 24px;  width: 227px;">
                                <asp:DropDownList ID="ddlTester" runat="server" Width="188px">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlTester"
                                    ErrorMessage="Please select a tester name" InitialValue="0">*</asp:RequiredFieldValidator></td>
                            <td align="left" style="font-size: 12px; height: 24px;">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px;">
                                Transfering Qty</td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px;">
                                <asp:TextBox ID="txtDepositionQty" runat="server" Enabled="False" Width="91px">0</asp:TextBox></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px;">
                                <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="txtDepositionQty"
                                    ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator></td>
                        </tr>
                        <tr>
                            <td align="left" style="font-size: 12px; width: 2877px; height: 24px">
                                Failed Brd Transfer to
                            </td>
                            <td align="left" colspan="4" style="font-size: 12px; width: 227px; height: 24px">
                                <asp:DropDownList ID="ddlDeposition" runat="server" Width="190px" AutoPostBack="True">
                                </asp:DropDownList></td>
                            <td align="left" style="font-size: 12px; height: 24px">
                            </td>
                            <td align="left" style="font-size: 12px; width: 10431px; height: 24px">
                                <asp:Button ID="btnSubmit" runat="server" BorderColor="ControlLightLight" ForeColor="Blue"
                                    Text="Submit" Width="112px" /></td>
                            <td align="left" style="font-size: 12px; width: 895px; height: 24px">
                            </td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="8" style="font-size: 12px; height: 24px">
                                <asp:Label ID="lblErr" runat="server" Width="705px"></asp:Label></td>
                            <td align="left" style="font-size: 12px; width: 679px; height: 24px">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="9" style="font-size: 12px; height: 22px;">
                                <asp:GridView ID="gvTestFailDetail" runat="server" AutoGenerateColumns="False" Width="722px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Items">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("FailDetailID") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("FailDetailID") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="30px" HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Failed Qty">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Qty") %>' Width="24px"></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtQty" runat="server" Width="41px"></asp:TextBox>
                                                <asp:CompareValidator ID="CompareValidator6" runat="server" ControlToValidate="txtQty"
                                                    ErrorMessage="CompareValidator" Operator="DataTypeCheck" Type="Integer">*</asp:CompareValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="50px" />
                                            <ItemStyle Width="60px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Failure Symptom">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Symptom") %>' Width="248px"></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtSymptom" runat="server" Width="247px"></asp:TextBox>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Comments">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Comments") %>' Width="334px"></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtComments" runat="server" Width="337px"></asp:TextBox>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ShowSummary="False" Width="152px" />
                            </td>
                        </tr>
                    </table>
            </center>
        </div>
        <br />
        &nbsp;</div>
     
    </form>
</body>
</html>
