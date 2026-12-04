Imports System.Data
Partial Class QCWORawData
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

   
            Dim Myarry() As String
            Dim Input As String = Request.QueryString("ID")
            Myarry = Input.Split("^")
            Dim ProcessID As Integer = Myarry(0)
            Dim WO As String = Myarry(1)
            Dim SDate As String = Myarry(2)
            Dim EDate As String = Myarry(3)
            Dim dsQcWoRawData As System.Data.DataSet
            dsQcWoRawData = RPT.GetSelectQcWoRawData(SDate, EDate, ProcessID, WO)

            GvQCWoRawData.DataSource = dsQcWoRawData.Tables(0)

            GvQCWoRawData.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try


    End Sub

    Protected Sub GvQCWoRawData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvQCWoRawData.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try


                Dim myGV As New System.Web.UI.WebControls.GridView
                Dim CheckID As Integer = e.Row.DataItem("QCdataID")
                myGV = CType(e.Row.FindControl("gvDetail"), System.Web.UI.WebControls.GridView)
                Dim dsDetail As System.Data.DataSet
                dsDetail = RPT.GetQcWoRawDataDetail(CheckID)
                myGV.DataSource = dsDetail.Tables("QcWoRawDataDetail")
                myGV.DataBind()


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub
End Class
