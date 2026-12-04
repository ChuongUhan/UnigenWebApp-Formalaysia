<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RptReceivinglog_Waiting_For_IQA.aspx.vb" Inherits="RptReceivinglog_Waiting_ForIQA_Check" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <script type="text/javascript" src="Script/jquery-2.2.4.min.js"></script>
    <script type="text/javascript" src="Script/jquery-ui.min.js"></script>
    <link href="Script/jquery-ui.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="Script/jquery.datetimepicker.full.min.js"></script>
    <link href="Script/jquery.datetimepicker.min.css" rel="stylesheet" />
    
    <script type="text/javascript">
        $(function () {
            //initialise the datepicker with the date format specified
            $(".datepicker").datepicker();
        });

//        window.onload = function () {

//            $("#txtDTStart").datetimepicker({
//                datepicker: false,
//                step: 10,
//                format: 'H:i'
//            });

//            $("#txtDTEnd").datetimepicker({
//                datepicker: false,
//                step: 10,
//                format: 'H:i'
//            });

//        };
        
        window.onload = function()
        {
            var I_data = {
                "Wo": "",
            }
            
//            $.ajax({
//                type: 'get',
//                dataType: 'json',
//                url: '/RptReceivinglog_Waiting_For_IQA.aspx/Test',
//                success: function (data) {
//                    console.log(data);
//                    
//                    
//                },
//                error: function (error) {
//                    console.log(error.toString());
//                }

//            });
            
            $.ajax({
                type: 'get',
                contentType: "application/json: charset=utf-8",
                url: '/RptReceivinglog_Waiting_For_IQA.aspx/Test',
                cache: false,
                success: function (data) {
                    console.log(data);
                    console.log("\nSuccess!");
                },
                error: function (error) {
                    console.log(error);
                    
                    console.log("\n error!")
                }

            });
            
        }
        
    </script>
    
    
</head>
<body style="background-image: url(Image/Back07.gif)">
    <form id="form1" runat="server">
    <div>
        <div>
            <div style="font-size: 15px">
                <table>
                    <tr>
                        <td style="width: 469px; height: 36px;">
                            <asp:Button ID="btnHome" runat="server" Text="Home" /></td>
                        <td style="width: 465px; height: 36px;">
                            &nbsp;</td>
                    </tr>
                </table>
                <table style="display:none">
                    <tr>
                        <td>FromTime</td>
                        <td>
                            <asp:TextBox ID="txtDTStart" CssClass="datepicker" MaxLength="10" AutoComplete="off" runat="server"></asp:TextBox>
                        </td>
                        
                        <td>ToTime</td>
                        <td>
                            <asp:TextBox ID="txtDTEnd" CssClass="datepicker" MaxLength="10" AutoComplete="off" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="btn_Search" runat="server" Text="Search" />
                        </td>
                    </tr>
                </table>
                <asp:Button ID="btn_test" runat="server" Text="Button" />
                <asp:Label ID="lbl_test_content" runat="server" Text="Label"></asp:Label></div>
            <asp:GridView ID="gvReceivinglog" runat="server" BackColor="White" BorderColor="#CC9966"
                BorderStyle="None" BorderWidth="1px" CellPadding="4" Height="13px" Width="100%" AutoGenerateColumns="False" AllowSorting="True">
                <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
                <RowStyle BackColor="White" Font-Size="Small" ForeColor="#330099" />
                <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" Font-Size="X-Small" />
                <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
                <HeaderStyle BackColor="DarkRed" Font-Bold="True" Font-Size="Small" ForeColor="#FFFFCC" />
                <Columns>
                    <asp:TemplateField HeaderText="No">
                        <ItemTemplate>
                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowSelectButton="True" Visible="False" />
                    <asp:BoundField DataField="PO" HeaderText="PO" />
                    <asp:BoundField DataField="UGPN" HeaderText="UGPN" />
                    <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Manufacturer" />
                    <asp:BoundField DataField="Receipt_num" HeaderText="Receipt_num" />
                    <asp:BoundField DataField="LotCode" HeaderText="LotCode" Visible="False" />
                    <asp:BoundField DataField="DateCode" HeaderText="DateCode" />
                    <asp:BoundField DataField="MSL" HeaderText="MSL" SortExpression="Supplier" />
                    <asp:BoundField DataField="Total_OriginQty" HeaderText="Q'ty" />
                    <asp:BoundField DataField="DateRevc" HeaderText="Receive Time" />
                    <asp:BoundField DataField="TimesDiff" HeaderText="Aging Date" />
                </Columns>
            </asp:GridView>
            &nbsp;
        </div>
    
    </div>
    </form>
</body>
</html>
