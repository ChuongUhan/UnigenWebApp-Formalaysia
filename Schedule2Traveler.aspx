<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Schedule2Traveler.aspx.vb" Inherits="Schedule2Traveler" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Schdule to Traveler</title>
</head>
<body background="Image/Back07.gif">
<script language=javascript type="text/javascript">
function WriteNotfind()
{
var str='<br /> <br /> <br />  <br />  <br /> <center> <img src="Image/Sorry.gif" /> </center>'
document.write(str)
}

function WriteWaiting()
{
var str='<br /><br /><br /><br /><table align="center"><tr><td align="center" style="width: 100px"><a href="DataHome.aspx"><img src="Image/home.gif" /></a></td></tr><tr><td style="width: 100px"></td></tr><tr><td align="center" style="width: 100px"><img src="Image/l2.gif" /></td></tr></table> '
document.write(str)
}

</script>
  <form id="form1" runat="server">
    
</form>
</body>
</html>
