<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UpdateAttachment.aspx.vb" Inherits="UpdateAttachment" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Update Attachment</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
        &nbsp;
        <table>
            <tr>
                <td style="width: 137px">
                    <asp:Button ID="btnHome" runat="server" BackColor="Transparent" ForeColor="Blue"
                        Text="Home" Width="72px" /></td>
            </tr>
        </table>
        <table>
            <tr>
                <td style="width: 89px">
                    USER:</td>
                <td style="width: 491px">
                    <asp:Label ID="llbuser" runat="server" Text="Label" Width="339px"></asp:Label></td>
            </tr>
            <tr>
                <td style="width: 89px;">
                    File Name:&nbsp;</td>
                <td style="width: 491px;">
                    <input id="Text2" type="text" style="width: 149px" runat="server" />
                    <input id="btnSearch" runat="server" style="width: 69px" type="button" value="Search" /></td>
            </tr>
            <tr>
                <td style="width: 89px">
                </td>
                <td style="width: 491px">
                <asp:GridView ID="GridViewMatrix" runat="server" Width="467px" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" AutoGenerateColumns="False" Height="1px" GridLines="Horizontal">
                    <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                    <Columns>
                        <asp:TemplateField>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AttachmentID") %>' Width="20px"></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:RadioButton ID="RadioButton1" runat="server" OnCheckedChanged="Check_Click" Width="1px" AutoPostBack="True" TextAlign="Left" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="AttachmentID" HeaderText="AttachmentID" Visible="False" />
                        <asp:BoundField DataField="FileName" HeaderText="File Name" />
                        <asp:BoundField DataField="StoreDirectory" HeaderText="Store Directory" Visible="False" />
                        <asp:BoundField DataField="SaveAsFileName" HeaderText="SaveAsFileName" Visible="False" />
                    </Columns>
                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <AlternatingRowStyle BackColor="#F7F7F7" />
                </asp:GridView>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
            </tr>
            <tr>
                <td style="width: 89px">
                    New File</td>
                <td style="width: 491px">
                    <asp:FileUpload ID="FileUpload1" runat="server" Width="458px" Height="23px" /></td>
            </tr>
            <tr>
                <td style="width: 89px">
                </td>
                <td style="width: 491px">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" Width="70px" />
        <asp:Button ID="Button1" runat="server" Text="Download" Width="80px" /></td>
            </tr>
        </table>
        <asp:Literal ID="Literal2" runat="server" Visible="False"></asp:Literal><br />
        &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp;
        &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<br />&nbsp; &nbsp;&nbsp;         
        <asp:Literal ID="Literal3" runat="server"></asp:Literal>
      
    </form>
</body>
</html>
