Imports System.Data

Partial Class SnBoardScanedGrouping
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim WO As String = Request.QueryString("WO")
            Dim ProcessID As Integer = Request.QueryString("ProcessID")
            Dim ds As DataSet
            ds = BoardSNBarcode.dsSnBoardProcessScanedGroup(WO, ProcessID)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()
        End If
    End Sub
End Class
