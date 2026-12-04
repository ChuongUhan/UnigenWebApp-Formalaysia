Imports System.Data
Partial Class TestingInqury
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try


                Dim WO As String = Request.QueryString("WO").ToString
                Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
                Dim SelectedDate As String = Request.QueryString("SeleteDate").ToString

                Dim dsInqury As DataSet = RPT.dsTestingEntryInqury(WO, ProcessID, SelectedDate)
                DVTestingEntry.DataSource = dsInqury.Tables(0)

                DVTestingEntry.DataBind()

            Catch ex As Exception

            End Try
        End If
    End Sub
End Class
