<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TestPage.aspx.vb" Inherits="TestPage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    
    <script type="text/javascript" src="Script/jquery-2.2.4.min.js"></script>
    <script type="text/javascript" src="Script/jquery-ui.min.js"></script>
    <link href="Script/jquery-ui.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="Script/jquery.datetimepicker.full.min.js"></script>
    <link href="Script/jquery.datetimepicker.min.css" rel="stylesheet" />
    
    <style type="text/css">
        #tbl_test tr td {
            padding:9px;
        }
    </style>
    
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table id="tbl_test" cellspacing="0" cellpadding="4" rules="all" border="1" style="background-color:White;border-color:#7f90bf;border-width:1px;border-style:None;height:13px;width:100%;border-collapse:collapse;">
            
        </table>
    </div>
    </form>
    
    
    <script type="text/javascript">
        window.onload = function()
        {
            var html_insert = '<thead>'+
                '<tr>'+
                    '<th>'+
                        'aaaaa'+
                    '</th>'+
                    '<th>'+
                    '    aaaaa1'+
                    '</th>'+
                    '<th>'+
                    '    aaaaa2'+
                    '</th>'+
                '</tr>'+
            '</thead>'+
            '<tbody>'+
            '    <tr>'+
            '        <td>'+
            '            bbb'+
            '        </td>'+
            '        <td>'+
            '            bbb1'+
            '        </td>'+
            '        <td>'+
            '            bbb2'+
            '        </td>'+
            '    </tr>'+
            '</tbody>'
            $("#tbl_test").html(html_insert);
        }
    </script>
</body>
</html>
