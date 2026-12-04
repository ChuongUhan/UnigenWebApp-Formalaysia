<%@ Page Language="VB" AutoEventWireup="false" CodeFile="UploadReadSNFile.aspx.vb" Inherits="UploadReadSNFile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Upload SN File</title>
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div style="font-weight: bold; font-size: 15pt; color: #0066cc; letter-spacing: normal" >
        Upload Shop Floor Tracking Serial Number</div>
  <div>
        <asp:MultiView ID="MultiView1" runat="server">
                        <asp:View ID="View1" runat="server">
              
                <table>
                    <tr>
                        <td style="width: 294px; height: 1px; font-weight: bold; font-size: 15pt;">
                           Process List</td>
                        <td style="width: 27px; height: 1px;">
                        </td>
                        <td style="width: 298px; height: 1px; font-weight: bold; font-size: 15pt;" valign="top">
                           Selected Process</td>
                        <td style="width: 33px; height: 1px;">
                        </td>
                    </tr>
                    <tr>
                        <td rowspan="15" style="width: 294px" valign="top">
                <asp:ListBox ID="lstprocess" runat="server" Font-Size="Smaller" Height="368px" Width="300px">
                </asp:ListBox></td>
                        <td style="width: 27px">
                        </td>
                        <td rowspan="15" style="width: 298px" valign="top">
                <asp:ListBox ID="lstNewRoute" runat="server" Font-Size="Smaller" Height="369px" Width="309px">
                </asp:ListBox></td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px; height: 42px;">
                            <asp:ImageButton ID="imbtnRemove" runat="server" Height="40px" ImageUrl="~/Image/Right.gif"
                                Width="40px" /></td>
                        <td style="width: 33px; height: 42px;">
                            <asp:ImageButton ID="btnUp" runat="server" Height="40px" ImageUrl="~/Image/up.gif"
                                Width="40px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                            <asp:ImageButton ID="ImbtnAdd" runat="server" Height="40px" ImageUrl="~/Image/left.gif"
                                Width="40px" /></td>
                        <td style="width: 33px">
                            <asp:ImageButton ID="btnDown" runat="server" Height="40px" ImageUrl="~/Image/Down.gif"
                                Width="40px" /></td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px">
                        </td>
                        <td style="width: 33px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 27px; height: 6px;">
                        </td>
                        <td style="width: 33px; height: 6px;">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" rowspan="1" valign="top">
                         
                       </td>
                        <td style="width: 33px; height: 6px">
                        </td>
                    </tr>
                </table>
                <asp:Button ID="btnNext1" runat="server" Text="Next"  OnClick="NextClick" Width="80px" Font-Bold="True" ForeColor="Blue" />
                <asp:Literal ID="Literal2" runat="server"></asp:Literal>&nbsp;
                         <asp:HiddenField ID="HiddenField1" runat="server" />
                            </asp:View>
                <asp:View ID="View2" runat="server">
                <asp:ListBox ID="ShopFloorSNScan" runat="server" Height="109px" Width="482px"></asp:ListBox>
                <br />
               Upload Data File
                <asp:Label ID="Label1" runat="server" Text="WO#" Width="124px" Height="22px"></asp:Label>
      
        <asp:TextBox ID="txtWO" runat="server" ValidationGroup="upload"></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWO"
            ErrorMessage="RequiredFieldValidator" ValidationGroup="upload" Font-Size="Medium">Missing WO#</asp:RequiredFieldValidator><br />
                <asp:Label ID="Label3" runat="server" Height="24px" Text="Product Nickname" Width="124px"></asp:Label>&nbsp;<asp:DropDownList
                    ID="DropDownNameList" runat="server" Width="155px">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="DropDownNameList"
                    ErrorMessage="RequiredFieldValidator" Font-Size="Medium" InitialValue="0" ValidationGroup="save">Please select one</asp:RequiredFieldValidator><br />
                <asp:Label ID="Label2" runat="server" Text="Data File" Width="124px" Height="24px"></asp:Label>
        <asp:FileUpload ID="FileUpload1" runat="server" Width="359px" Height="25px" /><br />
        <asp:TextBox ID="txtSNs" runat="server" Height="526px" TextMode="MultiLine" Width="280px" ValidationGroup="save" ReadOnly="True"></asp:TextBox>&nbsp;<asp:TextBox
            ID="TextBox1" runat="server" Height="526px" TextMode="MultiLine" Width="268px"></asp:TextBox><br />
                   <asp:Button ID="btnPrevious1" runat="server" Text="Previous"  OnClick="PreviousClick" Width="80px" Font-Bold="True" ForeColor="Blue" />
        <asp:Button ID="Upload" runat="server" Text="Upload" Width="80px" ValidationGroup="upload" Font-Bold="True" ForeColor="Fuchsia" />
        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="save" Width="80px" Font-Bold="True" ForeColor="Fuchsia" />&nbsp;
                <asp:Label ID="lblStatus" runat="server" Width="303px"></asp:Label><br />
               
                </asp:View>
              </asp:MultiView>
            </div>
        <br /><br />
    </form>
</body>
</html>
