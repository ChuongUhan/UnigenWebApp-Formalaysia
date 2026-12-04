Imports System.Web.UI
Partial Class UpdateAssemblyTravellerDoc
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("TravellerID")
            ViewState("TravellerID") = Input
            BindGridView(ViewState("TravellerID"))
        End If
        
    End Sub

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Response.Write("<script language='javascript'> {self.close() }</script>")
    End Sub

    Protected Sub GVRoute_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GVRoute.RowEditing
        If IsPostBack Then
            GVRoute.EditIndex = e.NewEditIndex
            GVRoute.Rows(e.NewEditIndex).Cells(2).BackColor = Drawing.Color.Red
            ' Dim TravellerID As String = GVRoute.Rows(e.NewEditIndex).Cells(5).Text
            BindGridView(ViewState("TravellerID"))
        End If
    End Sub

    Protected Sub GVRoute_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GVRoute.RowCancelingEdit
        GVRoute.EditIndex = -1
        BindGridView(ViewState("TravellerID"))
    End Sub

    'Protected Sub GVRoute_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GVRoute.RowUpdating
    '    If IsPostBack Then
    '        Try

    '            Dim index As Integer = e.RowIndex
    '            Dim dt As System.Data.DataTable = CType(ViewState("dt"), System.Data.DataTable)
    '            Dim SEQ As Integer = CType(dt.Rows(index)("SEQ"), Integer)
    '            GVRoute.Rows(e.RowIndex).Cells(2).BackColor = Drawing.Color.GreenYellow
    '            Dim Document As String = CType(GVRoute.Rows(e.RowIndex).FindControl("TextBox1"), System.Web.UI.WebControls.TextBox).Text
    '            CustomerDB.UpdateAssemblyProcessTravellerDoc(SEQ, Document)
    '            GVRoute.EditIndex = -1
    '            BindGridView(ViewState("TravellerID"))
    '        Catch ex As Exception
    '            Throw ex
    '        End Try
    '    End If

    'End Sub


    Protected Sub BindGridView(ByVal TravellerID As String)
        Try
            Dim dsRoute As System.Data.DataSet
            dsRoute = CustomerDB.GetdsAssemblyRouteByTravellerIDForDocument(TravellerID)
            Dim dt As System.Data.DataTable = dsRoute.Tables(0)
            ViewState("dt") = dt
            GVRoute.DataSource = dt
            GVRoute.DataBind()
            GVRoute.Columns(0).ItemStyle.Width = 20
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub GVRoute_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GVRoute.SelectedIndexChanged

    End Sub
End Class
