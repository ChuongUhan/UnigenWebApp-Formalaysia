Imports System.Data
Partial Class ComponentScanRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then

                Dim WO As String = Request.QueryString("WO")
                Dim Assy As Integer = CType(Request.QueryString("BOMID"), Integer)

                Dim dsWoCOm As DataSet
                dsWoCOm = ComponentCompare.dsDebugReceivedSNByDate(WO, Assy)
                GVSMatched.DataSource = dsWoCOm.Tables(0)
                GVSMatched.DataBind()
                GVSMissedScanned.DataSource = dsWoCOm.Tables(1)
                GVSMissedScanned.DataBind()
                GVSExtrascanned.DataSource = dsWoCOm.Tables(2)
                GVSExtrascanned.DataBind()
            End If
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub
End Class
