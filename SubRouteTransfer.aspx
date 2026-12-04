<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SubRouteTransfer.aspx.vb" Inherits="SubRouteTransfer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Transaction between main/sub process</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
                  <div>
                      &nbsp;&nbsp;
                      <table>
                          <tr>
                              <td style="width: 715px; height: 215px">
                    <table style="background-image: url(Image/Back07.gif);">
                        <tr>
                            <td colspan="7" style="height: 497px">
                             
        <table>
            <tr>
                <td style="width: 106px; height: 21px;">
                    <a href="DataHome.aspx">Home</a></td>
                <td colspan="4" style="height: 21px; font-weight: bold; font-size: 18px; text-align: center;">
                    PCBA Transfer (Main&gt;Sub&gt;Sub&gt;Main)</td>
                <td style="height: 21px; width: 20px;">
                </td>
            </tr>
            <tr>
                <td style="width: 106px">
                    From
                </td>
                <td style="width: 248px">
                                    <asp:Label ID="lblFrom" runat="server" Width="176px"></asp:Label></td>
                <td style="width: 10px">
                </td>
                <td style="width: 119px">
                    To</td>
                <td style="width: 173px">
                    <asp:Label ID="lblTo" runat="server"  Width="180px"></asp:Label></td>
                <td style="width: 20px">
                </td>
            </tr>
            <tr>
                <td style="width: 106px">
                    Sender</td>
                <td style="width: 248px">
                    <asp:label ID="lblSender" runat="server" ></asp:Label></td>
                <td style="width: 10px">
                </td>
                <td style="width: 119px">
                    Recipient</td>
                <td style="width: 173px">
                    <asp:Label ID="lblRecipient" runat="server"  Width="180px"></asp:Label></td>
                <td style="width: 20px">
                </td>
            </tr>
            <tr>
                <td style="width: 106px; height: 21px">
                    Wo# / RMA#</td>
                <td style="width: 248px; height: 21px">
                                    <asp:TextBox ID="txtWo" runat="server" Width="198px"></asp:TextBox></td>
                <td style="width: 10px; height: 21px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWo"
                                        ErrorMessage="Missing WO#/RMA# " ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 119px; height: 21px; color: #000000;">
                    Date</td>
                <td style="width: 173px; height: 21px">
                    <asp:Label ID="lblDate" runat="server" Width="180px"></asp:Label></td>
                <td style="height: 21px; width: 20px;">
                                    </td>
            </tr>
            <tr>
                <td style="width: 106px; height: 21px;">
                    Assey #(Opt)</td>
                <td style="width: 248px; height: 21px;">
                                    <asp:TextBox ID="txtAssy" runat="server" Width="198px"></asp:TextBox></td>
                <td style="width: 10px; height: 21px;">
                </td>
                <td style="width: 119px; height: 21px;">
                    Shift</td>
                <td style="width: 173px; height: 21px;">
                    <asp:DropDownList ID="ddlShift" runat="server" Width="173px">
                                    </asp:DropDownList></td>
                <td style="height: 21px; width: 20px;">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlShift"
                                        ErrorMessage="Please select your shift" InitialValue="0" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 106px; height: 21px">
                    BatchID</td>
                <td style="width: 248px; height: 21px">
                                    <asp:TextBox ID="txtBatchID" runat="server" Width="114px" ReadOnly="True"></asp:TextBox>
                                    <asp:Button ID="btnGetSubBatchID" runat="server" Text="Get BatchID" ValidationGroup="batch"
                                        Width="79px" /></td>
                <td style="width: 10px; height: 21px">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBatchID"
                                        ErrorMessage="Please Click Get BatchID, and write down ID on the traveler" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
                <td style="width: 119px; height: 21px">
                    Original BatchID</td>
                <td style="width: 173px; height: 21px">
                    <asp:TextBox ID="txtOriginalBatychID" runat="server" Width="168px"></asp:TextBox></td>
                <td style="width: 20px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 106px; height: 21px">
                                    Comments</td>
                <td style="height: 21px" colspan="4">
                                    <asp:TextBox ID="txtComments" runat="server" Width="376px"></asp:TextBox>
                    <asp:Label ID="Label1" runat="server" Text="Status" Width="56px"></asp:Label>
                    <asp:DropDownList ID="ddlStatus" runat="server" Width="104px">
                        <asp:ListItem Value="0">Select One</asp:ListItem>
                        <asp:ListItem Value="P">Pass</asp:ListItem>
                        <asp:ListItem Value="F">Failed</asp:ListItem>
                    </asp:DropDownList></td>
                <td style="height: 21px; width: 20px;">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlStatus"
                        ErrorMessage="Please select a status" InitialValue="0" ValidationGroup="0">*</asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td style="width: 106px;">
                    Scan SN:</td>
                <td style="width: 248px;">
                    <asp:TextBox ID="txtSN" runat="server" Width="126px" AutoPostBack="True"></asp:TextBox>
                    <asp:LinkButton ID="lnkSN" runat="server" Width="56px"></asp:LinkButton></td>
                <td style="width: 10px;">
                </td>
                <td style="width: 119px;">
                    Count:</td>
                <td style="width: 173px;">
                    <asp:Label ID="lblCnt" runat="server" Width="124px"></asp:Label></td>
                <td style="width: 20px">
                </td>
            </tr>
        </table>
        <asp:ListBox ID="lstSN" runat="server" Height="302px" Width="703px">
        </asp:ListBox></td>
                        </tr>
                        <tr>
                            <td style="width: 36px">
                    <asp:Button ID="btnClear" runat="server" Text="Remove " Width="66px" Font-Bold="True" ForeColor="Red" /></td>
                            <td style="width: 63px">
                            </td>
                            <td style="width: 90px">
                            </td>
                            <td style="width: 91px">
                                    <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="Blue" Text="Submit"
                                        ValidationGroup="0" Width="76px" /></td>
                            <td style="width: 72px">
                            </td>
                            <td style="width: 95px">
                            </td>
                            <td style="width: 27px">
                            </td>
                        </tr>
                    </table>
                              </td>
                              <td style="width: 448px; height: 215px" valign="top">
                                  <asp:GridView ID="GV" runat="server" BackColor="White" BorderColor="White" BorderStyle="Ridge"
                                      BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None" Height="63px"
                                      Width="461px">
                                      <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                                      <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                                      <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                                      <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                                      <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                                  </asp:GridView>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server"
            ValidationGroup="0" />
                              </td>
                          </tr>
                      </table>
                    
                </div>
         
    </form>
</body>
</html>
