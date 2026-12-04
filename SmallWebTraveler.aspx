<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SmallWebTraveler.aspx.vb" Inherits="SmallWebTraveler" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Small Traveler</title>
</head>
<body>
    <form id="form1" runat="server">
        <table>
            <tr>
                <td style="width: 154px; height: 194px;" valign="top">
              <table border=1 style="width: 337px; height: 230px;">
                  <tr>
                      <td style="width: 215px; height: 7px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                          Traveler</td>
                      <td style="height: 7px; font-size: 10px; text-align: right; line-height: normal; width: 99px;">
                          (HN-OP-01-F0001)</td>
                  </tr>
                  <tr>
                      <td style="height: 82px" colspan="2" valign="top" align="center">
                          <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px" >
                              <tr>
                                  <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      Assembly #</td>
                                  <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; width: 398px;">
                                      <asp:Label ID="lblPN2" runat="server" Width="121px"></asp:Label></td>
                                  <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      W/O #</td>
                                  <td align="right" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      <asp:Label ID="lblWo2" runat="server" Width="57px"></asp:Label></td>
                              </tr>
                              <tr>
                                  <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      Description</td>
                                  <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 398px; border-bottom: 1px dashed;">
                                      <asp:Label ID="lblDesc2" runat="server" Width="123px"></asp:Label></td>
                                  <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      Qty</td>
                                  <td align="left" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      <asp:Label ID="lblqty2" runat="server" Width="47px"></asp:Label></td>
                              </tr>
                              <tr>
                                  <td align="left" style="width: 1772px; height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      Released Date</td>
                                  <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                      <asp:Label ID="lblSdate2" runat="server" Text="Label" Width="118px"></asp:Label></td>
                                  <td colspan="2" style="height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                      Due Date:<asp:Label ID="lblDue2" runat="server" Width="37px"></asp:Label></td>
                              </tr>
                          </table>
                          <asp:GridView ID="gvTraveler2" runat="server" AutoGenerateColumns="False" Height="63px"
                               Width="329px" Font-Size="XX-Small">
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
                        <table style="height: 5px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                <tr>
                                    <td style="vertical-align: top; width: 82px; height: 32px; font-size: 12px;">
                                        Comments</td>
                                    <td style="width: 238px; height: 32px">
                                    </td>
                                </tr>
                            </table>
                          <img src="Image/mergeed.gif" /></td>
                  </tr>
              </table>
                </td>
                <td style="width: 9px; height: 194px; background-color: #ffffff;">
                    </td>
                <td style="width: 169px; height: 194px;" valign="top"><table border=1 style="width: 337px; height: 230px;">
                    <tr>
                        <td style="width: 215px; height: 7px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                            Traveler</td>
                        <td style="height: 7px; font-size: 10px; text-align: right; line-height: normal; width: 99px;">
                            (HN-OP-01-F0001)</td>
                    </tr>
                    <tr>
                        <td style="height: 86px" colspan="2" valign="top" align="center">
                            <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px" >
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Assembly #</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; width: 398px;">
                                        <asp:Label ID="lblPN3" runat="server" Width="121px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        W/O #</td>
                                    <td align="right" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblWo3" runat="server" Width="57px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Description</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 398px; border-bottom: 1px dashed;">
                                        <asp:Label ID="LblDesc3" runat="server" Width="123px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Qty</td>
                                    <td align="left" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblQty3" runat="server" Width="47px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Released Date</td>
                                    <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                        <asp:Label ID="lblSdate3" runat="server" Text="Label" Width="118px"></asp:Label></td>
                                    <td colspan="2" style="height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Due Date:<asp:Label ID="lblDue3" runat="server" Width="37px"></asp:Label></td>
                                </tr>
                            </table>
                            <asp:GridView ID="gvTraveler3" runat="server" AutoGenerateColumns="False" Height="63px"
                               Width="329px" Font-Size="XX-Small">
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
                            <table style="height: 5px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                <tr>
                                    <td style="vertical-align: top; width: 82px; height: 32px; font-size: 12px;">
                                        Comments</td>
                                    <td style="width: 238px; height: 32px">
                                    </td>
                                </tr>
                            </table>
                            <img src="Image/mergeed.gif" /></td>
                    </tr>
                </table>
                </td>
            </tr>
            <tr>
                <td style="width: 154px; height: 3px" valign="top">
                    <asp:Label ID="Label4" runat="server" BackColor="Black" Height="5px" Width="338px"></asp:Label></td>
                <td style="width: 9px; height: 3px; background-color: #ffffff">
                </td>
                <td style="width: 169px; height: 3px" valign="top">
                    <asp:Label ID="Label3" runat="server" BackColor="Black" BorderStyle="None" Height="5px"
                        Width="339px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 154px; height: 182px;" valign="top">
                
                <table border=1 style="width: 337px; height: 201px;">
                    <tr>
                        <td style="width: 215px; height: 12px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                            Traveler</td>
                        <td style="height: 12px; font-size: 10px; text-align: right; line-height: normal; width: 99px;">
                            (HN-OP-01-F0001)</td>
                    </tr>
                    <tr>
                        <td style="height: 73px" colspan="2" valign="top" align="center">
                            <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 329px; border-bottom: 1px dashed; height: 59px" >
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Assembly #</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; width: 398px;">
                                        <asp:Label ID="lblPN1" runat="server" Width="121px"></asp:Label></td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        W/O #</td>
                                    <td align="right" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblWo1" runat="server" Width="57px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Description</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 398px; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDesc1" runat="server" Width="123px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Qty</td>
                                    <td align="left" colspan="1" style="width: 696px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblqty1" runat="server" Width="47px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Released Date</td>
                                    <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 398px; border-bottom: 1px dashed; height: 8px; text-align: left">
                                        <asp:Label ID="lblSdate1" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                    <td colspan="2" style="height: 8px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Due Date:<asp:Label ID="lblDue1" runat="server" Width="37px"></asp:Label></td>
                                </tr>
                            </table>
                            <asp:GridView ID="gvTraveler1" runat="server" AutoGenerateColumns="False" Height="72px"
                               Width="329px" Font-Size="XX-Small">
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
                            <table style="height: 5px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                <tr>
                                    <td style="vertical-align: top; width: 82px; height: 32px; font-size: 12px;">
                                        Comments</td>
                                    <td style="width: 238px; height: 32px">
                                    </td>
                                </tr>
                            </table>
                            <img src="Image/mergeed.gif" /></td>
                    </tr>
                </table>
                </td>
                <td style="width: 9px; height: 182px; background-color: #ffffff;">
                </td>
                 <td style="width: 154px; height: 182px;" valign="top">
                                <table border=1 style="width: 337px; height: 201px;">
                    <tr>
                        <td style="width: 215px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                            Traveler</td>
                        <td style="font-size: 10px; text-align: right; line-height: normal; width: 99px;">
                            (HN-OP-01-F0001)</td>
                    </tr>
                    <tr>
                        <td style="height: 79px" colspan="2" align="center" valign="top">
                            <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 328px; border-bottom: 1px dashed; height: 59px" >
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Assembly #</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; width: 398px;">
                                        <asp:Label ID="lblPN4" runat="server" Width="121px"></asp:Label></td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        W/O #</td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblWo4" runat="server" Width="57px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Description</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 398px; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDesc4" runat="server" Width="123px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Qty</td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblqty4" runat="server" Width="47px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 1772px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Released Date</td>
                                    <td colspan="3" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 398px; border-bottom: 1px dashed; text-align: left">
                                        <asp:Label ID="lblSdate4" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                    <td colspan="2" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Due Date:<asp:Label ID="lblDue4" runat="server" Width="37px"></asp:Label></td>
                                </tr>
                            </table>
                            <asp:GridView ID="gvTraveler4" runat="server" AutoGenerateColumns="False" Height="72px"
                               Width="329px" Font-Size="XX-Small">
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
        <table style="height:5px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                <tr>
                                    <td style="vertical-align: top; width: 82px; height: 32px; font-size: 12px;">
                                        Comments</td>
                                    <td style="width: 238px; height: 32px">
                                    </td>
                                </tr>
                            </table>
                            <img src="Image/mergeed.gif" /></td>
                    </tr>
                </table>
                </td>
            </tr>
        </table>
        &nbsp;&nbsp;
                
    </form>
</body>
</html>
