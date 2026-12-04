<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptFirstArticalRpt.aspx.vb" Inherits="RptFirstArticalRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>First Artical Rpt</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GridView1" runat="server" Width="560px" AutoGenerateColumns="False" BackColor="White" BorderColor="White" BorderWidth="2px" CellPadding="3" GridLines="None" BorderStyle="Ridge" CellSpacing="1">
            <Columns>
                <asp:TemplateField HeaderText="First Article Report">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                        
                    </EditItemTemplate>
                    <ItemTemplate>
                    <ul>
                       <li>  WO:   <asp:Label ID="Label1" runat="server" Text='<%# Bind("WO") %>'></asp:Label> </li>
                       <li>  Date:  <asp:Label ID="Label13" runat="server" Text='<%# Bind("Date") %>'></asp:Label></li><li>  Operator: <asp:Label ID="Label14" runat="server" Text='<%# Bind("[ User]") %>'></asp:Label></li><li>  Comments:  <asp:Label ID="Label15" runat="server" Text='<%# Bind("Comments") %>'></asp:Label></li><li>  PCB Side:   <asp:Label ID="Label16" runat="server" Text='<%# Bind("PCBSide") %>'></asp:Label></li><li>  Inspection Status  <asp:Label ID="Label17" runat="server" Text='<%# Bind("InspectionStatus") %>'></asp:Label></li><li>  Line:  <asp:Label ID="Label18" runat="server" Text='<%# Bind("Line") %>'></asp:Label></li></ul>
                            
                            
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" Font-Italic="True" Font-Size="Medium" ForeColor="#E0E0E0" />
                    <ItemStyle Font-Size="Medium" ForeColor="#0000C0" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Detail Status">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                 <table border=1>
               
                        <asp:Repeater ID="Repeater2" runat="server">
                          
                           
                             
                             <HeaderTemplate>
                             <H5><tr>
                             <td>Checklist</td>
                             <td>Status</td>
                             <td>Comments</td>
                             </tr></H5>
                             </HeaderTemplate>
                               <ItemTemplate>
                              
                             
                                 <tr>
                                
                               <!--  <%# DataBinder.Eval(Container.DataItem,"ChecklistID") %>. -->
                                <td> <%# DataBinder.Eval(Container.DataItem,"Checklist") %></td>
                               
                                
                                 <td> <%# DataBinder.Eval(Container.DataItem,"Status") %></td>
                                <td><%# DataBinder.Eval(Container.DataItem,"Comments") %></td>
                                  </tr>
                                 
                         
                             </ItemTemplate>
                            </asp:Repeater>
                        
                      </table>
                       
                      
                    </ItemTemplate>
                    <FooterTemplate>
                        
                    </FooterTemplate>
                    <HeaderStyle Font-Italic="True" Font-Size="Medium" />
                    <ItemStyle Font-Size="Medium" ForeColor="Blue" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PostFirstArticleCheckID " Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("[PostFirstArticleCheckID]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("[PostFirstArticleCheckID]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" Font-Size="Smaller" />
            <SelectedRowStyle BackColor="#9471DE" ForeColor="White" Font-Bold="True" />
            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
        </asp:GridView>
        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" Width="1544px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
            <Columns>
                <asp:TemplateField HeaderText="PostFirstArticleCheckID " Visible="False">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("[PostFirstArticleCheckID ]") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("[PostFirstArticleCheckID ]") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="WO">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("WO") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("WO") %>'></asp:Label>
                          <li>Customer Name:&nbsp&nbsp <asp:Label ID="Label19" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label></li>
                          <li>Kit Qty:&nbsp&nbsp<asp:Label ID="Label110" runat="server" Text='<%# Bind("KitQty") %>'></asp:Label></li>
                          <li>Assembly NO:&nbsp&nbsp <asp:Label ID="Label18" runat="server" Text='<%# Bind("AssemblyNO") %>'></asp:Label></li>
                       
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Date") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Date") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PCB Side">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("PCBSide") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("PCBSide") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Inspection Status">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("InspectionStatus") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("InspectionStatus") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Line">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Line") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("Line") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comments">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Comments") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="User" HeaderText="User" />
                <asp:TemplateField HeaderText="Detail Status">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox8" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:GridView ID="GVDetail" runat="server" Width="651px" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Check List">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Checklist") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Checklist") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Status") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Reject Reason/Comments ">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("[Comments ]") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("[Comments ]") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <RowStyle BackColor="White" ForeColor="#003399" />
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <HeaderStyle BackColor="#003399" Font-Bold="True" Font-Italic="True" ForeColor="#CCCCFF" />
        </asp:GridView>
         </div>
      
     
    </form>
</body>
</html>
