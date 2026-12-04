Imports System.data
Partial Class SerialBoardWOWIP
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                ViewState("WO") = Request.QueryString("WO").Trim
                Dim dsWoWIp As DataSet

                dsWoWIp = BoardSNBarcode.dsGivenWOSNWIP(ViewState("WO"))
                ViewState("WoTable") = dsWoWIp.Tables(0)

                GV.DataSource = dsWoWIp.Tables(0)
                GV.DataBind()

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub Check_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim Btn As Button = CType(sender, Button)
        Dim row As GridViewRow = CType(Btn.NamingContainer, GridViewRow)
        Dim RowID As Integer = row.RowIndex
        Dim mytable As DataTable = CType(ViewState("WoTable"), DataTable)
        'Btn.Text = CType(RowID, String) & "You clicked this button."
        Dim myWO As String = mytable.Rows(RowID)("WO")
        Dim MyProcessID As Integer = mytable.Rows(RowID)("CurrentProcessID")

        Dim strQS As String = "SnBoardScanedGrouping.aspx?WO="
        strQS &= myWO
        strQS &= "&action="
        strQS &= "&ProcessID="
        strQS &= MyProcessID

        Dim strScript As StringBuilder = New StringBuilder()
        strScript.Append("<script language=JavaScript>")
        strScript.Append("window.open('" & strQS & "','_blank','width=500, height=300,location=0, resizable=1, scrollbars=1, toolbar=0');")
        strScript.Append("</script>")
        ClientScript.RegisterClientScriptBlock(GetType(SerialBoardWOWIP), "subscribescript", strScript.ToString())
    End Sub

    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub




    Protected Sub GV_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GV.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                Dim myHlknkWO As New System.Web.UI.WebControls.HyperLink
                Dim myHLkRework As New System.Web.UI.WebControls.HyperLink
                Dim myHlkRepair As New System.Web.UI.WebControls.HyperLink
                Dim myHlkMRB As New System.Web.UI.WebControls.HyperLink
                Dim myHlkEngDebug As New System.Web.UI.WebControls.HyperLink
                Dim myHlkCustomer As New System.Web.UI.WebControls.HyperLink
                '  Dim Btn As System.Web.UI.WebControls.Button

                'Dim myHyperLinkQty As New System.Web.UI.WebControls.HyperLink
                Dim myWo As String = e.Row.DataItem("WO")

                Dim myProcessID As Integer = CType(e.Row.DataItem("CurrentProcessID"), Integer)



                myHlknkWO = CType(e.Row.FindControl("HlkMain"), System.Web.UI.WebControls.HyperLink)
                myHLkRework = CType(e.Row.FindControl("HlkRework"), System.Web.UI.WebControls.HyperLink)
                myHlkRepair = (CType(e.Row.FindControl("HlkRpair"), System.Web.UI.WebControls.HyperLink))
                myHlkEngDebug = (CType(e.Row.FindControl("HlkEngDebug"), System.Web.UI.WebControls.HyperLink))
                myHlkMRB = (CType(e.Row.FindControl("HlkMRB"), System.Web.UI.WebControls.HyperLink))
                myHlkCustomer = (CType(e.Row.FindControl("myHlkCustomer"), System.Web.UI.WebControls.HyperLink))
                '     Btn = CType(e.Row.FindControl("Button1"), System.Web.UI.WebControls.Button)



                myHlknkWO.NavigateUrl = "SerialBoardSelectedProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID
                myHLkRework.NavigateUrl = "SerialBoardSelectedSubProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "&SubProcess=" & "Rework"
                myHlkRepair.NavigateUrl = "SerialBoardSelectedSubProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "&SubProcess=" & "REPAIR CENTER"

                myHlkEngDebug.NavigateUrl = "SerialBoardSelectedSubProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "&SubProcess=" & "ENGINEERING DEBUG"
                myHlkMRB.NavigateUrl = "SerialBoardSelectedSubProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "&SubProcess=" & "MRB"
                myHlkCustomer.NavigateUrl = "SerialBoardSelectedSubProcessWIPDetail.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "&SubProcess=" & "TO CUSTOMER"




                '    Btn.Attributes.Add("onclick", "window.open('SnBoardScanedGrouping.aspx?WO=" & myWo & "&ProcessID=" & myProcessID & "','_blank','width=500, height=500,location=0, resizable=1, scrollbars=1, toolbar=0');")


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

End Class
