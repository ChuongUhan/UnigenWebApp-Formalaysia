<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WebTraveler.aspx.vb" Inherits="WebTraveler" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Unigen Production Traveler</title>
    <link  href="PrintNoHeaderFooter.css"  rel="stylesheet" type="text/css" media="print">
    
   
    
</head>
<body style="background-image: url(Image/Back07.gif);">
    <form id="form1" runat="server" >
    <div>
       <asp:Button ID="btnHome" runat="server" BackColor="#C0C0FF" ForeColor="Blue"
            Text="Home" />
        <asp:Button ID="btmSamll" runat="server" Text="Next" /><center style="font-size: 14px">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <table border="1">
           
            <tr>
                <td colspan="3" style="height: 168px; width: 630px;">
        <table  style="width: 633px; height: 201px; border-right: thin solid; border-top: thin solid; border-left: thin solid; border-bottom: thin solid; font-size: 14px;" border="0">
            <tr>
                <td align="left" style="width: 238px; height: 20px">
                </td>
                <td align="left" colspan="4" style="font-weight: bold; font-size: 20px; height: 20px;
                    text-align: center">
                    Production Traveller</td>
            </tr>
            <tr>
                <td style="width: 238px; height: 20px;" align="left">
                    Assembly #</td>
                <td colspan="2" style="height: 20px; width: 300px;" align="left">
                    <asp:Label ID="lblPN" runat="server" Width="284px"></asp:Label></td>
                <td style="height: 20px; font-size: 9px;" align="right">
                    </td>
                <td style="width: 90px; height: 20px" align="left">
                    </td>
            </tr>
            
            <tr>
                <td style="width: 238px; height: 1px" align="left">
                    PN Barcode</td>
                <td colspan="2" style="height: 1px; width: 300px;" align="left">
                    <asp:Image ID="imagePN" runat="server" Height="24px" Width="281px" /></td>
                <td style="height: 1px">
                </td>
                <td style="width: 90px; height: 1px">
                </td>
            </tr>
            <tr>
                <td style="width: 238px; height: 21px" align="left">
                    Description</td>
                <td style="height: 21px" colspan="4" align="left">
                    <asp:Label ID="lblDesc" runat="server" Width="382px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 238px" align="left">
                    W/O #</td>
                <td align="left" colspan="2" style="width: 300px">
                    <asp:Label ID="lblWo" runat="server" Width="281px"></asp:Label></td>
                <td>
                    </td>
                <td style="width: 90px" align="left">
                    </td>
            </tr>
            <tr>
                <td style="width: 238px; height: 8px;" align="left">
                    W/O Barcode</td>
                <td style="height: 8px; width: 300px;" align="left" colspan="2">
                    <asp:Image ID="ImageWO" runat="server" Height="19px" Width="95px" /></td>
                <td style="height: 8px; font-size: 15px;">
                    </td>
                <td style="width: 90px; height: 8px;" align="left">
                    </td>
            </tr>
            <tr>
                <td style="width: 238px; height: 21px;" align="left">
                    Kit Qty</td>
                <td colspan="2" style="height: 21px; width: 300px;" align="left">
                    <asp:Label ID="lblQty" runat="server" Width="275px"></asp:Label></td>
                <td style="height: 21px;">
                </td>
                <td style="width: 90px; height: 21px">
                </td>
            </tr>
            <tr>
                <td style="width: 238px; height: 20px" align="left">
                    Qty Barcode</td>
                <td style="height: 20px; width: 300px;" align="left" colspan="2">
                    <asp:Image ID="ImageQty" runat="server" Height="23px" Width="92px" /></td>
                <td style="height: 20px">
                </td>
                <td style="width: 90px; height: 20px">
                </td>
            </tr>
            <tr>
                <td align="left" style="width: 238px;">
                    Released Date</td>
                <td align="left" colspan="1" style="width: 300px;">
                    <asp:Label ID="lblSdate" runat="server" Text="Label" Width="119px"></asp:Label></td>
                <td align="left" colspan="1" style="width: 135px;">
                    Due Date</td>
                <td align="left" colspan="2" style="width: 300px;">
                    <asp:Label ID="lblDue" runat="server" Text="Label" Width="98px"></asp:Label></td>
                </tr>
             </table>
              </td>
            </tr>
            <tr>
                <td  colspan="3" style="height: 127px; width: 630px;">
        <asp:GridView ID="gvTraveler" runat="server" AutoGenerateColumns="False"
            Width="632px" Height="198px" HorizontalAlign="Center" Font-Size="Small">
            <Columns >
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
                <asp:TemplateField HeaderText="1st Article">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("1stArtical") %>'></asp:Label>
                    </ItemTemplate>
                    
                    
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IN" >
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("IN") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("IN") %>' Width="40px" ></asp:Label>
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
                    <asp:TextBox ID="txtInstruction" runat="server" BorderColor="Gray" BorderStyle="Solid"
                        Height="203px" ReadOnly="True" TextMode="MultiLine" Width="625px"></asp:TextBox>
                    <table border="0" style="font-weight: normal; font-size: 12px; color: #3300ff; text-align: left" >
                          <tr>
                            <td style="width: 100px; height: 11px;">
                                ME:</td>
                            <td colspan="2" style="height: 11px">
                                <asp:TextBox ID="TextBox9" runat="server" Width="201px" Font-Underline="True"></asp:TextBox></td>
                            <td style="width: 100px; height: 11px;">
                                Propared By:</td>
                            <td colspan="2" style="width: 212px; height: 11px;">
                                <asp:TextBox ID="TextBox10" runat="server" Width="204px" Font-Underline="True"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; height: 7px">
                    (FM-750-01-05)</td>
                            <td style="width: 100px; height: 7px">
                            </td>
                            <td style="width: 100px; height: 7px">
                            </td>
                            <td style="width: 100px; height: 7px">
                                Print Date &amp; Time</td>
                            <td colspan="2" style="height: 7px; width: 212px;">
                    <asp:Label ID="lblDate" runat="server" Width="211px" ></asp:Label></td>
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
