Imports System.data
Partial Class QcInquiry
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

           
            Dim WO As String = Request.QueryString("WO").ToString
            Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
            Dim SeleteDate As String = Request.QueryString("SeleteDate").ToString
            ViewState("WO") = WO
            ViewState("ProcessID") = ProcessID

            Dim dsQcInquiry As DataSet = RPT.dsQcInstantQcInquiry(WO, SeleteDate, ProcessID)
            DetailsView1.DataSource = dsQcInquiry.Tables(0)
            DetailsView1.DataBind()

            Gdv.DataSource = dsQcInquiry.Tables(1)
            Gdv.DataBind()

        Catch ex As Exception
            Session("Exception") = ex.Message
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub
    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub
    Protected Sub DetailsView1_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles DetailsView1.DataBound

        Dim HLnk As System.Web.UI.WebControls.HyperLink
        Dim HLnkAssy As System.Web.UI.WebControls.HyperLink
        HLnk = CType(CType(sender, DetailsView).FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
        HLnkAssy = CType(CType(sender, DetailsView).FindControl("HyperLink2"), System.Web.UI.WebControls.HyperLink)


        HLnk.NavigateUrl = "QcInquryWORpt.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID")
        HLnkAssy.NavigateUrl = "QcInquryAssyHistory.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID")

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
