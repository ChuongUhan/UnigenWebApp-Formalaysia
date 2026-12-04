<%@ Page Language="VB" AutoEventWireup="false" CodeFile="smalltraveler2.aspx.vb" Inherits="smalltraveler2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Small T</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td style="width: 154px; height: 233px" valign="top">
                    <table border="1" style="width: 337px; height: 230px">
                        <tr>
                            <td style="font-weight: bold; font-size: 12px; width: 215px; height: 7px; text-align: center;
                                text-decoration: none">
                                Traveller</td>
                            <td style="font-size: 11px; width: 99px; line-height: normal; height: 7px; text-align: right">
                                (UHAN-R-CM-081)</td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 82px" valign="top" align="center">
                                <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px;
                                    border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px">
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Assembly #</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblPN2" runat="server" Width="121px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            W/O #</td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblWo2" runat="server" Width="57px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Description</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblDesc2" runat="server" Width="123px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            Qty</td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblqty2" runat="server" Width="47px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 8px">
                                            Released Date</td>
                                        <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                            <asp:Label ID="lblSdate2" runat="server" Text="Label" Width="118px"></asp:Label></td>
                                        <td colspan="2" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            border-bottom: 1px dashed; height: 8px">
                                            Due Date:<asp:Label ID="lblDue2" runat="server" Width="37px"></asp:Label></td>
                                    </tr>
                                </table>
                                <asp:GridView ID="gvTraveler2" runat="server" AutoGenerateColumns="False" Font-Size="XX-Small"
                                    Height="63px" Width="329px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Step">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Center" />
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
                                        <asp:TemplateField HeaderText="Current">
                                            <ItemTemplate>
                                                O
                                            </ItemTemplate>
                                            <ItemStyle Font-Size="XX-Small" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Int">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <table style="height: 10px">
                                    <tr>
                                        <td style="font-size: 12px; vertical-align: top; width: 81px; height: 40px">
                                            Comments</td>
                                        <td style="width: 238px; height: 40px">
                                        </td>
                                    </tr>
                                </table>
                                <img src="Image/mergeed.gif" /></td>
                        </tr>
                    </table>
                </td>
                <td style="width: 9px; height: 233px; background-color: #ffffff">
                </td>
                <td style="width: 169px; height: 233px" valign="top">
                    <table border="1" style="width: 337px; height: 230px">
                        <tr>
                            <td style="font-weight: bold; font-size: 12px; width: 215px; height: 7px; text-align: center;
                                text-decoration: none">
                                Traveller</td>
                            <td style="font-size: 11px; width: 99px; line-height: normal; height: 7px; text-align: right">
                                (UHAN-R-CM-081)</td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 86px" valign="top" align="center">
                                <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px;
                                    border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px">
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Assembly #</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblPN3" runat="server" Width="121px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            W/O #</td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblWo3" runat="server" Width="57px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Description</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="LblDesc3" runat="server" Width="123px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            Qty</td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblQty3" runat="server" Width="47px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 8px">
                                            Released Date</td>
                                        <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                            <asp:Label ID="lblSdate3" runat="server" Text="Label" Width="118px"></asp:Label></td>
                                        <td colspan="2" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            border-bottom: 1px dashed; height: 8px">
                                            Due Date:<asp:Label ID="lblDue3" runat="server" Width="37px"></asp:Label></td>
                                    </tr>
                                </table>
                                <asp:GridView ID="gvTraveler3" runat="server" AutoGenerateColumns="False" Font-Size="XX-Small"
                                    Height="63px" Width="329px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Step">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Center" />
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
                                        <asp:TemplateField HeaderText="Current">
                                            <ItemTemplate>
                                                O
                                            </ItemTemplate>
                                            <ItemStyle Font-Size="XX-Small" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ini">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <table style="height: 10px">
                                    <tr>
                                        <td style="font-size: 12px; vertical-align: top; width: 82px; height: 40px">
                                            Comments</td>
                                        <td style="width: 238px; height: 40px">
                                        </td>
                                    </tr>
                                </table>
                                <img src="Image/mergeed.gif" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="width: 154px; height: 15px" valign="top">
                    <asp:Label ID="Label4" runat="server" BackColor="Black" Height="5px" Width="338px"></asp:Label></td>
                <td style="width: 9px; height: 15px; background-color: #ffffff">
                </td>
                <td style="width: 169px; height: 15px" valign="top">
                    <asp:Label ID="Label3" runat="server" BackColor="Black" BorderStyle="None" Height="5px"
                        Width="339px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 154px; height: 182px" valign="top">
                    <table border="1" style="width: 337px; height: 201px">
                        <tr>
                            <td style="font-weight: bold; font-size: 12px; width: 215px; height: 12px; text-align: center;
                                text-decoration: none">
                                Traveller</td>
                            <td style="font-size: 11px; width: 99px; line-height: normal; height: 12px; text-align: right">
                                (UHAN-R-CM-081)</td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 85px" valign="top" align="center">
                                <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px;
                                    border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px">
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Assembly #</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblPN1" runat="server" Width="121px"></asp:Label></td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            W/O #</td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblWo1" runat="server" Width="57px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Description</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblDesc1" runat="server" Width="123px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            Qty</td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 696px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblqty1" runat="server" Width="47px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 8px">
                                            Released Date</td>
                                        <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                            <asp:Label ID="lblSdate1" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                        <td colspan="2" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            border-bottom: 1px dashed; height: 8px">
                                            Due Date:<asp:Label ID="lblDue1" runat="server" Width="37px"></asp:Label></td>
                                    </tr>
                                </table>
                                <asp:GridView ID="gvTraveler1" runat="server" AutoGenerateColumns="False" Font-Size="XX-Small"
                                    Height="72px" Width="329px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Step">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Center" />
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
                                        <asp:TemplateField HeaderText="Current">
                                            <ItemTemplate>
                                                O
                                            </ItemTemplate>
                                            <ItemStyle Font-Size="XX-Small" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Int">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <table style="height: 10px">
                                    <tr>
                                        <td style="font-size: 12px; vertical-align: top; width: 82px; height: 40px">
                                            Comments</td>
                                        <td style="width: 238px; height: 40px">
                                        </td>
                                    </tr>
                                </table>
                                <img src="Image/mergeed.gif" /></td>
                        </tr>
                    </table>
                </td>
                <td style="width: 9px; height: 182px; background-color: #ffffff">
                </td>
                <td style="width: 169px; height: 182px" valign="top">
                    <table border="1" style="width: 337px; height: 178px">
                        <tr>
                            <td style="font-weight: bold; font-size: 12px; width: 215px; height: 12px; text-align: center;
                                text-decoration: none">
                                Traveller</td>
                            <td style="font-size: 11px; width: 99px; line-height: normal; height: 12px; text-align: right">
                                (UHAN-R-CM-081)</td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 86px" align="center">
                                <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px;
                                    border-left: 1px dashed; width: 328px; border-bottom: 1px dashed; height: 59px">
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Assembly #</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblPN4" runat="server" Width="121px"></asp:Label></td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            W/O #</td>
                                        <td align="right" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblWo4" runat="server" Width="57px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 4px">
                                            Description</td>
                                        <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 398px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblDesc4" runat="server" Width="123px"></asp:Label></td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            Qty</td>
                                        <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                            border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                            <asp:Label ID="lblqty4" runat="server" Width="47px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 1772px; border-bottom: 1px dashed; height: 8px">
                                            Released Date</td>
                                        <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                            <asp:Label ID="lblSdate4" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                        <td colspan="2" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                            border-bottom: 1px dashed; height: 8px">
                                            Due Date:<asp:Label ID="lblDue4" runat="server" Width="37px"></asp:Label></td>
                                    </tr>
                                </table>
                                <asp:GridView ID="gvTraveler4" runat="server" AutoGenerateColumns="False" Font-Size="XX-Small"
                                    Height="72px" Width="329px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Step">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("AssyRoute") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Center" />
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
                                        <asp:TemplateField HeaderText="Current">
                                            <ItemTemplate>
                                                O
                                            </ItemTemplate>
                                            <ItemStyle Font-Size="XX-Small" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ini">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Int") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("Int") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <table style="height: 10px; border-right: #3333ff thin dashed; border-top: #3333ff thin dashed; border-left: #3333ff thin dashed; border-bottom: #3333ff thin dashed;">
                                    <tr>
                                        <td style="font-size: 12px; vertical-align: top; width: 82px; height: 40px" valign="bottom">
                                            Comments</td>
                                        <td style="width: 238px; height: 40px">
                                        </td>
                                    </tr>
                                </table>
                                <img src="Image/mergeed.gif" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    
    </div>
        <br />
        &nbsp;&nbsp;
    
    </form>
</body>
</html>
