<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SmallWebTraveler1.aspx.vb" Inherits="SmallWebTraveler1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>SMALL TRAVELLER</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
         
            <asp:Panel ID="Panel2" runat="server">
                <table border=1 style="width: 650px; height: 230px;">
                    <tr>
                        <td style="width: 439px; height: 12px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                            Traveler</td>
                        <td style="width: 101px; height: 12px; font-size: smaller; text-align: right; line-height: normal;">
                            (FM-750-01-09)</td>
                    </tr>
                    <tr>
                        <td style="height: 116px" colspan="2">
                            <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 639px; border-bottom: 1px dashed; height: 74px" >
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Assembly #</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblPN2" runat="server" Width="289px"></asp:Label></td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Description</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 718px; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDesc2" runat="server" Width="290px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 41920px; border-bottom: 1px dashed; height: 4px">
                                        W/O #</td>
                                    <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        <asp:Label ID="lblWo2" runat="server" Width="286px"></asp:Label></td>
                                    <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        Qty</td>
                                    <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        <asp:Label ID="Label8" runat="server" Width="47px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Released Date</td>
                                    <td align="left" colspan="2" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblSdate2" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                    <td style="width: 2730px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; text-align: right;" colspan="1">
                                        Due Date</td>
                                    <td colspan="2" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDue2" runat="server" Text="Label" Width="130px"></asp:Label></td>
                                </tr>
                            </table>
                            <asp:GridView ID="gvTraveler2" runat="server" AutoGenerateColumns="False" Height="72px"
                               Width="640px" Font-Size="XX-Small">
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
                                    <asp:TemplateField HeaderText="1st Article">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="IN">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("IN") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("IN") %>' Width="40px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="OUT">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("OUT") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("OUT") %>' Width="40px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Date") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("Date") %>' Width="40px"></asp:Label>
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
                                    <asp:TemplateField HeaderText="Notes">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Comments") %>' Width="70px"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="80px" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                           </td>
                    </tr>
                </table>
            </asp:Panel>
            &nbsp;
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <asp:Panel ID="Panel1" runat="server" Height="257px" Width="650px">
                <table border=1 style="width: 650px; height: 230px;">
                    <tr>
                        <td style="width: 439px; height: 12px; font-weight: bold; font-size: 12px; text-align: center; text-decoration: none;">
                            Traveler</td>
                        <td style="width: 101px; height: 12px; font-size: smaller; text-align: right; line-height: normal;">
                            (FM-750-01-09)</td>
                    </tr>
                    <tr>
                        <td style="height: 115px" colspan="2">
                            <table border="0" style="border-right: 1px dashed; border-top: 1px dashed; font-size: 9px; border-left: 1px dashed; width: 639px; border-bottom: 1px dashed; height: 74px" >
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Assembly #</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblPN1" runat="server" Width="289px"></asp:Label></td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                    <td align="right" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Description</td>
                                    <td align="left" colspan="3" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; width: 718px; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDesc1" runat="server" Width="290px"></asp:Label></td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                    <td align="left" colspan="1" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed;
                                        width: 41920px; border-bottom: 1px dashed; height: 4px">
                                        W/O #</td>
                                    <td align="left" colspan="3" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        <asp:Label ID="lblWo1" runat="server" Width="286px"></asp:Label></td>
                                    <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        Qty</td>
                                    <td align="left" colspan="1" style="border-right: 1px dashed; border-top: 1px dashed;
                                        border-left: 1px dashed; width: 718px; border-bottom: 1px dashed; height: 4px">
                                        <asp:Label ID="Label12" runat="server" Width="47px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 41920px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        Released Date</td>
                                    <td align="left" colspan="2" style="width: 718px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblSdate1" runat="server" Text="Label" Width="120px"></asp:Label></td>
                                    <td style="width: 2730px; height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed; text-align: right;" colspan="1">
                                        Due Date</td>
                                    <td colspan="2" style="height: 4px; border-right: 1px dashed; border-top: 1px dashed; border-left: 1px dashed; border-bottom: 1px dashed;">
                                        <asp:Label ID="lblDue1" runat="server" Text="Label" Width="130px"></asp:Label></td>
                                </tr>
                            </table>
                            <asp:GridView ID="gvTraveler1" runat="server" AutoGenerateColumns="False" Height="72px"
                               Width="640px" Font-Size="XX-Small">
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
                                    <asp:TemplateField HeaderText="1st Article">
                                        <ItemTemplate>
                                            &nbsp;
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="IN">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("IN") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("IN") %>' Width="40px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="OUT">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("OUT") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("OUT") %>' Width="40px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Date") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("Date") %>' Width="40px"></asp:Label>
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
                                    <asp:TemplateField HeaderText="Notes">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Comments") %>' Width="70px"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="80px" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        
        </div>
    
    </div>
    </form>
</body>
</html>
