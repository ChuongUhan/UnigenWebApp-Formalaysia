Imports System.Data

Partial Class SNDebugRpt1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then


            Dim Mycase As String = Request("Case")
            lblCase.Text = "Please entert : " & Mycase.ToString.Trim
            ViewState("Case") = Mycase

        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        Try
            If ViewState("Case").ToString.Trim.ToUpper = "WO" Then
                Dim dsSNDebuglog As DataSet
                dsSNDebuglog = FALabDB.dsSNDebuglogByWO(txtCase.Text.Trim, "")
                GVDebugWO.DataSource = dsSNDebuglog.Tables(0)
                GVDebugWO.DataBind()

            ElseIf ViewState("Case").ToString.Trim.ToUpper = "BATCHID" Then



                Dim dsSNDebuglog As DataSet
                dsSNDebuglog = FALabDB.dsSNDebuglogByWO("", txtCase.Text.Trim)
                GVDebugWO.DataSource = dsSNDebuglog.Tables(0)
                GVDebugWO.DataBind()


            End If


   

        Catch ex As Exception

        End Try
    End Sub

  

    Protected Sub GVDebugWO_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDebugWO.RowDataBound


        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLnkWO As New System.Web.UI.WebControls.HyperLink
            Dim mylnkBatchID As New System.Web.UI.WebControls.LinkButton
            Dim myWo As String = e.Row.DataItem("WO")
            Dim myBatchID As String = e.Row.DataItem("BatchID")

            myLnkWO = CType(e.Row.FindControl("HylnkWO"), System.Web.UI.WebControls.HyperLink)
            myLnkWO.NavigateUrl = "SNDebugRpt2.aspx?WO=" & myWo

            mylnkBatchID = CType(e.Row.FindControl("lnkBatchID"), System.Web.UI.WebControls.LinkButton)
            mylnkBatchID.PostBackUrl = "SNDebugRpt3.aspx?BatchID=" & myBatchID

        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
