
Partial Class RptFirstArticleLogDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Myarry() As String
        Dim Input As String = Request.QueryString("ID")
        Myarry = Input.Split("^")
        Dim WO As String = Myarry(0)
        Dim SDate As String = Myarry(1)
        Dim EDate As String = Myarry(2)
      
        Dim dsFirstArticleStatus As System.Data.DataSet
        dsFirstArticleStatus = FirstArticleDB.ds1stArticalStatus(SDate, EDate, WO)

        gvFirstArticleStatus.DataSource = dsFirstArticleStatus.Tables(0)
        gvFirstArticleStatus.DataBind()

    End Sub

    Protected Sub gvFirstArticleStatus_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFirstArticleStatus.RowDataBound


        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myGV As New System.Web.UI.WebControls.GridView
            Dim CheckID As Integer = e.Row.DataItem("PostFirstArticleCheckID")
            myGV = CType(e.Row.FindControl("gvDetail"), System.Web.UI.WebControls.GridView)
            Dim dsDetail As System.Data.DataSet
            dsDetail = FirstArticleDB.ds1stArticalStatusDetail(CheckID)
            myGV.DataSource = dsDetail.Tables("1stArticleStatusDetail")
            myGV.DataBind()

            
        End If

    End Sub
End Class
