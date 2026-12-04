
Partial Class SerialBoardDubugRptHome
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub BulletedList1_DataBinding(ByVal sender As Object, ByVal e As System.EventArgs) Handles BulletedList1.DataBinding

    End Sub

   
    Protected Sub BulletedList1_Click(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.BulletedListEventArgs) Handles BulletedList1.Click
      


        Select Case BulletedList1.Items(e.Index).Text


            Case "WO"
                Response.Redirect("SNDebugRpt1.aspx?Case=" & BulletedList1.Items(e.Index).Text, False)
            Case "BatchID"
                Response.Redirect("SNDebugRpt1.aspx?Case=" & BulletedList1.Items(e.Index).Text, False)
            Case "SN"
                Response.Redirect("SNDebugRpt4.aspx", False)
            Case "Received Date"
                Response.Redirect("SNDebugRpt5.aspx", False)
            Case "Debug Summary"
                Response.Redirect("SNDebugDailySummaryHome.aspx", False)


        End Select
        ''  End If
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub
End Class
