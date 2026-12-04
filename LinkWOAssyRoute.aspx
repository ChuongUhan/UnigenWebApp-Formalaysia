<%@ Page Language="VB" AutoEventWireup="false" CodeFile="LinkWOAssyRoute.aspx.vb" Inherits="LinkWOAssyRoute" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Link Wo-Assy  Route</title>
   
</head>
<body  style="background-image: url(Image/Back07.gif)">

<script type="text/javascript" language="javascript">  
 function fnCheckUnCheck(objId)  
   {
  var grd = document.getElementById("<%=GridView1.ClientID%>");  
     //Collect A
   var rdoArray = grd.getElementsByTagName("input");  
    for(i=0;i<=rdoArray.length-1;i++)  
    {  
     if(rdoArray[i].type == 'radio')
      {
       if(rdoArray[i].id != objId)  
        {  
         rdoArray[i].checked = false; 
     
        }  
     }
   }  
}  



//function fnCheckUnCheck(objId)  
//   {
//  var grd = document.getElementById("<%= GridView1.ClientID %>");  
     //Collect A
//   var rdoArray = grd.getElementsByTagName("input");  
//    for(i=0;i<=rdoArray.length-1;i++)  
 //   {  
 //    if(rdoArray[i].type == 'radio')
 //     {
  //     if(rdoArray[i].id != objId)  
  //      {  
//        rdoArray[i].checked = false; 
    //       chkB.parentElement.parentElement.style.backgroundColor='white'; 
    //       chkB.parentElement.parentElement.style.color='black';  
    //    }  
    // }
   //}  
//}  

//
//function HighlightRow(chkB) 
//{
//var IsChecked = chkB.checked;            
//if(IsChecked)
// {
//       chkB.parentElement.parentElement.style.backgroundColor='#228b22';  
//       chkB.parentElement.parentElement.style.color='white'; 
 // }else 
 // {
//      chkB.parentElement.parentElement.style.backgroundColor='white'; 
//       chkB.parentElement.parentElement.style.color='black'; 
//  }
//} 





</script>

    <form id="form1" runat="server">
    <div>
        <div>
               <table border="0">
                <tr>
                    <td>
                    </td>
                    <td style="width: 27px">
                        WO#:</td>
                    <td colspan="4">
            <asp:TextBox ID="txtWO" runat="server"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" Width="85px" BackColor="Tan" />
                        <asp:Button ID="btnHome" runat="server" Text="Home" Width="76px" /></td>
                </tr>
                <tr>
                    <td rowspan="2">
                    </td>
                    <td colspan="5" style="height: 3px">
            <asp:GridView ID="GridView1" runat="server" Width="1453px" AutoGenerateColumns="False" BackColor="#DEBA84" BorderColor="#DEBA84" BorderWidth="1px" CellPadding="3" BorderStyle="None" CellSpacing="2">
                <Columns>
                    <asp:BoundField DataField="AssemblyNO" HeaderText="AssemblyNO" />
                    <asp:BoundField DataField="AssyDescription" HeaderText="AssyDescription" />
                    <asp:TemplateField HeaderText="SideCnt">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("SideCnt") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Button ID="btnSideCnt" runat="server" Text='<%# Bind("SideCnt") %>' Width="95px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ClassName" HeaderText="Class" />
                    <asp:BoundField DataField="TravellerID" HeaderText="TravellerID" />
                    <asp:TemplateField HeaderText="Select one to link">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                       <ItemTemplate >  
                        <input id="grdRdo" name="grdRdo" type="radio"  runat="server" onclick="fnCheckUnCheck(this.id);"  />  
                         </ItemTemplate>
                        </asp:TemplateField>
                    <asp:BoundField DataField="ApprovedStatus" HeaderText="Approved Status" />
                    <asp:BoundField DataField="ApprovedDate" HeaderText="Approved Date" />
                    <asp:BoundField DataField="ApprovedUser" HeaderText="Approved By" />
                </Columns>
                <RowStyle HorizontalAlign="Center" BackColor="#FFF7E7" ForeColor="#8C4510" />
                <FooterStyle BackColor="#F7DFB5" ForeColor="#8C4510" />
                <PagerStyle ForeColor="#8C4510" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#738A9C" ForeColor="White" Font-Bold="True" />
                <HeaderStyle BackColor="#A55129" Font-Bold="True" ForeColor="White" />
            </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="width: 27px; height: 28px;">
                    </td>
                    <td style="width: 72px; height: 28px;">
            <asp:Button ID="btnUpdate" runat="server" Text="Update link" Width="96px" BackColor="Tan" /></td>
                    <td style="width: 82px; height: 28px;">
                    </td>
                    <td style="width: 73px; height: 28px;">
                    </td>
                    <td style="width: 174px; height: 28px;">
                    </td>
                </tr>
            </table>
        </div>
    
    </div>
    </form>
</body>
</html>
