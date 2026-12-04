<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WebTraveller1.aspx.vb" Inherits="WebTraveller1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Web Traveller</title>
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue" Height="22px"
                Text="Home" Width="46px" /><asp:Button ID="btmSamll" runat="server" Height="22px"
                    Text="Next" Width="58px" /><center style="font-size: 14px">
                       <table  border="1" style="border-right: lightgrey thin solid; padding-right: 0px; border-top: lightgrey thin solid; padding-left: 0px; padding-bottom: 0px; border-left: lightgrey thin solid; padding-top: 0px; border-bottom: lightgrey thin solid; width: 662px; height: 833px;">
                    <tr>
                        <td colspan="3" style="width: 611px; height: 77px" valign="top">
                            <table border="0" style="border-right: beige thin solid; border-top: beige thin solid; font-size: 12px;
                                border-left: beige thin solid; width: 663px; border-bottom: beige thin solid; width=650px;">
                                <tr>
                                    <td align="left" style="width: 82px; height: 16px;" rowspan="2">
                                        <img src="Image/logo.gif" style="width: 84px; height: 36px" /></td>
                                    <td align="left" colspan="5" style="font-weight: bold; font-size: 20px; height: 16px;
                                        text-align: center" rowspan="2">
                                        Production Traveller</td>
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
                                    <td  style="width: 82px; height: 1px">
                                        PN Barcode</td>
                                    <td colspan="3" style="height: 1px">
                                        <asp:Image ID="imagePN" runat="server" Height="17px" Width="344px" /></td>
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
                                    <td align="left" style="width: 82px;">
                                        WO #</td>
                                    <td align="left" style="width: 90px;">
                                        <asp:Label ID="lblWo" runat="server" Width="123px"></asp:Label></td>
                                    <td align="left" style="width: 90px;">
                                        WO Barcode</td>
                                    <td align="left" style="width: 128px;">
                                        <asp:Image ID="ImageWO" runat="server" Height="14px" Width="95px" /></td>
                                    <td align="left" style="width: 494px;">
                                        Class</td>
                                    <td align="left" style="width: 201px;">
                                        <asp:Label ID="lblClass" runat="server" Width="83px"></asp:Label></td>
                                </tr>
                                <tr align="left">
                                    <td style="width: 82px; height: 2px">
                                        Kit Qty</td>
                                    <td style="width: 90px; height: 2px">
                                        <asp:Label ID="lblQty" runat="server" Width="125px" Height="11px"></asp:Label></td>
                                    <td style="width: 90px; height: 2px">
                                        QTY Barcode</td>
                                    <td style="width: 128px; height: 2px">
                                        <asp:Image ID="ImageQty" runat="server" Height="14px" Width="54px" /></td>
                                    <td style="width: 494px; height: 2px">
                                        (FM-750-01-05)</td>
                                    <td style="width: 201px; height: 2px">
                                    </td>
                                </tr>
                                <tr align="left">
                                    <td style="width: 82px; height: 22px;">
                                        Released Date</td>
                                    <td style="width: 90px; height: 22px;">
                                        <asp:Label ID="lblSdate" runat="server" Text="Label" Width="119px"></asp:Label></td>
                                    <td style="width: 90px; height: 22px;">
                                        Due Date</td>
                                    <td style="width: 128px; height: 22px;">
                                        <asp:Label ID="lblDue" runat="server" Text="Label" Width="98px"></asp:Label></td>
                                    <td style="width: 494px; height: 22px;">
                                        Print Date &amp; Time</td>
                                    <td style="width: 201px; height: 22px;">
                                        <asp:Label ID="lblDate" runat="server" Width="75px"></asp:Label></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" style="width: 611px; height: 113px" valign="top">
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
                                    <asp:TemplateField HeaderText="1st">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/s.gif" />
                                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("1stArtical") %>' ></asp:Label>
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
                                    <asp:TemplateField HeaderText="Int">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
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
                                                     <asp:GridView ID="gvSNMAC" runat="server" Font-Size="XX-Small" Width="662px">
                            </asp:GridView>
                            <table style="width: 661px; height: 88px">
                                <tr>
                                    <td colspan="7" style="height: 97px">
                                <asp:TextBox ID="txtInstruction" runat="server" BorderColor="LightGray" BorderStyle="Solid"
                                Height="129px" TextMode="MultiLine" Width="654px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td style="font-size: 9px; width: 55px">
                                        ME:</td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                        <asp:TextBox ID="txtME" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                        Create Date</td>
                                    <td style="font-size: 9px; width: 50px">
                                        <asp:TextBox ID="txtDate1" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td colspan="7" style="font-size: 9px; width: 55px; height: 33px">
                     
                                        <asp:TextBox ID="TextBox11" runat="server" BorderColor="LightGray" BorderStyle="Solid"
                                            Height="37px" TextMode="MultiLine" Width="657px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td style="font-size: 9px; width: 55px">
                                        QE</td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                        <asp:TextBox ID="TextBox12" runat="server" Font-Underline="True" Width="201px"></asp:TextBox></td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                    </td>
                                    <td style="font-size: 9px; width: 55px">
                                        Date</td>
                                    <td style="font-size: 9px; width: 50px">
                                        <asp:TextBox ID="TextBox16" runat="server" Font-Underline="True" Width="199px"></asp:TextBox></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </center>
        </div>
        </form>
</body>
</html>
