Imports System.data
Partial Class SerialBoardSubTransHistory
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try


            ViewState("SubTransID") = Request.QueryString("SubTransID").Trim
            Dim dsSunTransHistory As DataSet
            dsSunTransHistory = BoardSNBarcode.dsSubTransHistory(ViewState("SubTransID"))
            GV.DataSource = dsSunTransHistory.Tables(0)
            GV.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub
End Class
