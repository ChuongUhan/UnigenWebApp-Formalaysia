Imports System.Data

Partial Class WeeklyReceivingRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

     
            If Not IsPostBack Then


                Dim Input As String = Request.QueryString("ID")
                Dim Myarry() As String
                Myarry = Input.Split("^")

                Dim SDate As String = Myarry(0)
                Dim EDate As String = Myarry(1)


                Image1.ImageUrl = "WeeklyReceivingYieldChart.aspx?ID=" & SDate & "^" & EDate & "^"


                ''p_selectWeeklyReceivingSummaryRptChart @Sdate=N'10/5/2008',@Edate=N'11/29/2008'




                Dim dsWeekLyReceivingSummary As DataSet



                dsWeekLyReceivingSummary = RPT.GetWeeklyReceivingSummaryRptChart(SDate, EDate)


                '' PCount, FCount
                Dim TPassItems, TFailItems As Integer
                TPassItems = 0
                TFailItems = 0


                Dim i As Integer
                For i = 0 To dsWeekLyReceivingSummary.Tables(0).Rows.Count - 1
                    TPassItems += dsWeekLyReceivingSummary.Tables(0).Rows(i)("PCount")

                    TFailItems += dsWeekLyReceivingSummary.Tables(0).Rows(i)("FCount")

                Next
                lblPass.Text = TPassItems + TFailItems
                lblFail.Text = TFailItems

                '' lblYield.Text = Format(TPassItems / (TPassItems + TFailItems))

                lblYield.Text = String.Format("{0:00.00}%", 100 * TPassItems / (TPassItems + TFailItems))



                GVSummary.DataSource = dsWeekLyReceivingSummary.Tables(0)
                GVSummary.DataBind()

                Dim dsWeekLyReceivingReject As DataSet
                dsWeekLyReceivingReject = ReceivingDB.GetReceivingReject(SDate, EDate)

                RVReject.DataSource = dsWeekLyReceivingReject.Tables(0)
                RVReject.DataBind()


            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try


    End Sub

    Protected Sub RVReject_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles RVReject.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            If Not e.Row.DataItem("NCR") Is DBNull.Value Then
                Dim NCR As String = e.Row.DataItem("NCR")
                myLink.NavigateUrl = "http://192.168.1.241/intranet/DCC/ncr/ncrform.cfm?ncrno=" & NCR
            End If
        End If


    End Sub
End Class
