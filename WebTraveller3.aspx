<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WebTraveller3.aspx.vb" Inherits="WebTraveller3" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Web Traveller 3</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
              <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue" Height="22px"
                Text="Home" Width="46px" /><asp:Button ID="btmSamll" runat="server" Height="22px"
                    Text="Next" Width="58px" />
           <center style="font-size: 14px">
                      </center>
            <center>
                            <table border="0" style="border-right: lightgrey thin solid; padding-right: 0px;
                    border-top: lightgrey thin solid; padding-left: 0px; padding-bottom: 0px; border-left: lightgrey thin solid;
                    padding-top: 0px; border-bottom: lightgrey thin solid">
                    <tr>
                        <td colspan="3" style="width: 630px; height: 119px">
                            <table border="0" style="border-right: beige thin solid; border-top: beige thin solid;
                                font-size: 12px; border-left: beige thin solid; width: 663px; border-bottom: beige thin solid;
                                height: 201px">
                                <tr>
                                    <td align="left" rowspan="2" style="width: 82px; height: 10px">
                                        <img src="Image/logo.gif" style="width: 84px; height: 36px" /></td>
                                    <td align="left" colspan="5" rowspan="2" style="font-weight: bold; font-size: 20px;
                                        height: 10px; text-align: center">
                                                Production Traveler</td>
                                </tr>
                                <tr>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 82px; height: 8px">
                                                Assembly #</td>
                                    <td align="left" colspan="3" style="height: 8px">
                                        <asp:Label ID="lblPN" runat="server" Width="284px"></asp:Label></td>
                                    <td align="left" style="width: 494px; height: 8px">
                                    </td>
                                    <td align="left" style="width: 201px; height: 8px">
                                    </td>
                                </tr>
                                <tr align="left">
                                    <td style="width: 82px; height: 1px">
                                                PN Barcode</td>
                                    <td colspan="3" style="height: 1px">
                                        <asp:Image ID="imagePN" runat="server" Height="17px" Width="181px" /></td>
                                    <td style="width: 494px; height: 1px">
                                    </td>
                                    <td style="width: 201px; height: 1px">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 82px; height: 6px">
                                                Description</td>
                                    <td align="left" colspan="5" style="height: 6px">
                                        <asp:Label ID="lblDesc" runat="server" Width="276px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 82px; height: 5px;">
                                        WO #</td>
                                    <td align="left" style="width: 90px; height: 5px;">
                                        <asp:Label ID="lblWo" runat="server" Width="123px"></asp:Label></td>
                                    <td align="left" style="width: 529px; height: 5px;">
                                        WO Barcode</td>
                                    <td align="left" style="width: 128px; height: 5px;">
                                        <asp:Image ID="ImageWO" runat="server" Height="14px" Width="95px" /></td>
                                    <td align="left" style="width: 494px; height: 5px;">
                                                Class</td>
                                    <td align="left" style="width: 201px; height: 5px;">
                                        <asp:Label ID="lblClass" runat="server" Width="83px"></asp:Label></td>
                                </tr>
                                <tr align="left">
                                    <td style="width: 82px; height: 1px">
                                                Kit Qty</td>
                                    <td style="width: 90px; height: 1px">
                                        <asp:Label ID="lblQty" runat="server" Height="11px" Width="125px"></asp:Label></td>
                                    <td style="width: 529px; height: 1px">
                                                QTY Barcode</td>
                                    <td style="width: 128px; height: 1px">
                                        <asp:Image ID="ImageQty" runat="server" Height="14px" Width="54px" /></td>
                                    <td style="width: 494px; height: 1px; font-size: 10px;">
                                        HN-OP-01-F0001</td>
                                    <td style="width: 201px; height: 1px">
                                    </td>
                                </tr>
                                <tr align="left">
                                    <td style="width: 82px;">
                                                Released Date</td>
                                    <td style="width: 90px;">
                                        <asp:Label ID="lblSdate" runat="server" Text="Label" Width="119px"></asp:Label></td>
                                    <td style="width: 529px;">
                                                Due Date</td>
                                    <td style="width: 128px;">
                                        <asp:Label ID="lblDue" runat="server" Text="Label" Width="98px"></asp:Label></td>
                                    <td style="width: 494px;">
                                                Print Date &amp; Time</td>
                                    <td style="width: 201px;">
                                        <asp:Label ID="lblDate" runat="server" Width="75px"></asp:Label></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" style="width: 630px; height: 106px" align="center">
                            <asp:GridView ID="gvTraveler" runat="server" AutoGenerateColumns="False" Font-Size="X-Small"
                                Height="198px" HorizontalAlign="Center" Width="663px">
                                <Columns>
                                    <asp:TemplateField HeaderText="Step">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Process">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ProcessDescription") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("ProcessDescription") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SF">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("SFRoute") %>' Width="35px"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            &nbsp;<asp:Image ID="Image2" runat="server" ImageUrl="~/Image/s.gif" />
                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("SFRoute") %>' Width="33px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="1st">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/s.gif" />
                                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Instruction">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Instruction") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("Instruction") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Comments">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Comments") %>' Width="70px"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                           <table style="border-right: #3333ff 1px solid; border-top: #3333ff 1px solid; border-left: #3333ff 1px solid; border-bottom: #3333ff 1px solid">
                                <tr>
                                    <td align="center" style="width: 100px; border-right: #3300ff 1px solid; border-top: #3300ff 1px solid; border-left: #3300ff 1px solid; border-bottom: #3300ff 1px solid;" valign="top">
                                        <asp:Label ID="LabelT" runat="server" Font-Size="X-Small" ForeColor="Blue" Width="320px"></asp:Label></td>
                                    <td align="center" style="width: 100px; border-right: #3300ff 1px solid; border-top: #3300ff 1px solid; border-left: #3300ff 1px solid; border-bottom: #3300ff 1px solid;" valign="top">
                                        <asp:Label ID="LabelB" runat="server" Font-Size="X-Small" ForeColor="Blue" Width="320px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 100px; border-right: #3300ff 1px solid; border-top: #3300ff 1px solid; border-left: #3300ff 1px solid; border-bottom: #3300ff 1px solid;" valign="top">
                                    <asp:GridView ID="GridViewT" runat="server" AutoGenerateColumns="False" Font-Size="X-Small"
                                                    Width="324px" Height="1px" PageSize="2">
                                                <RowStyle HorizontalAlign="Center" />
                                                <Columns>
                                                    <asp:BoundField DataField="Zone_Number" HeaderText="Top_Side" ReadOnly="True" />
                                                    <asp:TemplateField HeaderText="Z 1">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 2">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 3">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 4">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 5">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 6">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 7">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 8">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <FooterStyle HorizontalAlign="Center" />
                                                <HeaderStyle HorizontalAlign="Center" />
                                            </asp:GridView>
                                    </td>
                                    <td align="left" style="width: 100px; border-right: #3300ff 1px solid; border-top: #3300ff 1px solid; border-left: #3300ff 1px solid; border-bottom: #3300ff 1px solid;" valign="top">
                                    <asp:GridView ID="GridViewB" runat="server" AutoGenerateColumns="False" Font-Size="X-Small"
                                                    Width="324px" Height="1px" PageSize="2">
                                                <RowStyle HorizontalAlign="Center" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Botm_Side">
                                                        <EditItemTemplate>
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("Zone_Number") %>'></asp:Label>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label9" runat="server" Text='<%# Bind("Zone_Number") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 1">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("[Zone 1]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 2">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("[Zone 2]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 3">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Zone 3]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 4">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("[Zone 4]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 5">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("[Zone 5]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 6">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("[Zone 6]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 7">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("[Zone 7]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Z 8">
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="Z8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="20px"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("[Zone 8]") %>' Width="20px"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <FooterStyle HorizontalAlign="Center" />
                                                <HeaderStyle HorizontalAlign="Center" />
                                            </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            <table style="width: 663px">
                                <tr>
                                    <td style="border-right: #3300ff 1px dashed; border-top: #3300ff 1px dashed; font-size: 11px;
                                        border-left: #3300ff 1px dashed; width: 705px; border-bottom: #3300ff 1px dashed">
                                                                 </td>
                                </tr>
                            </table>
                            <asp:GridView ID="GridViewSN" runat="server" Font-Size="X-Small" Width="663px" BorderColor="MediumBlue" BorderStyle="Dashed" BorderWidth="1px" ForeColor="Black" HorizontalAlign="Center">
                            </asp:GridView>
                            <asp:TextBox ID="txtInstruction" runat="server" BorderColor="DarkBlue" BorderStyle="Dashed"
                                Height="96px" TextMode="MultiLine" Width="657px" BorderWidth="1px"></asp:TextBox>
                                        <table style="height: 39px; width: 663px;">
                                <tr>
                                    <td style="font-size: 10px; width: 53px; height: 19px; border-top: #3300ff 1px dashed; border-left: #0000cc 1px dashed; border-bottom: #3300cc 1px dashed;">
                                        ME</td>
                                    <td style="font-size: 10px; height: 19px; border-top: #3300ff 1px dashed; border-bottom: #3300cc 1px dashed;">
                                    </td>
                                    <td style="font-size: 10px; height: 19px; border-top: #3300ff 1px dashed; border-bottom: #3300cc 1px dashed;" align="left">
                                        <asp:TextBox ID="txtME" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                                    <td style="font-size: 10px; height: 19px; border-top: #3300ff 1px dashed; width: 15px; border-bottom: #3300cc 1px dashed;">
                                    </td>
                                    <td style="font-size: 10px; height: 19px; border-top: #3300ff 1px dashed; width: 63px; border-bottom: #3300cc 1px dashed;" colspan="3">
                                        Created Date</td>
                                    <td style="height: 19px; border-right: #0000cc 1px dashed; border-top: #0000cc 1px dashed; border-bottom: #0000cc 1px dashed; width: 249px;" align="left">
                                        <asp:TextBox ID="txtDate1" runat="server" Font-Underline="True" Width="203px"></asp:TextBox></td>
                                </tr>
                                                         <tr>
                                                             <td align="left" colspan="8" style="font-size: 8pt; height: 2px; border-right: #3300ff 1px dashed; border-top: #3300ff 1px dashed; border-left: #3300ff 1px dashed; border-bottom: #3300ff 1px dashed;">
                                                                 </td>
                                                         </tr>
                            </table>
                           
                                                   </td>
                    </tr>
                </table>
            </center>
         
    </form>
</body>
</html>
