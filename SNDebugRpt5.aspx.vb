Imports System.Data

Partial Class SNDebugRpt5
    Inherits System.Web.UI.Page

    Dim dsREceived As New System.Data.DataSet

    Protected Sub BtnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then



            LblStart.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Sdate") = LblStart.Text
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then


            lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Edate") = lblEnd.Text
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("RptType") = "Real Time Quality Detail Report"
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            dsREceived = FALabDB.dsDebugReceivedSNByDate(LblStart.Text, lblEnd.Text)
            Dim dt As System.Data.DataTable
            dt = dsREceived.Tables(0)
            GVDebugBydate.DataSource = dsREceived.Tables(0)
            GVDebugBydate.DataBind()
        End If
    End Sub

   
    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub

    Protected Sub GVDebugBydate_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDebugBydate.RowDataBound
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

End Class
