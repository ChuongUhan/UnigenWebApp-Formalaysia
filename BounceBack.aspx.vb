
Partial Class BounceBack
    Inherits System.Web.UI.Page

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try
            Dim dsAssyCust As System.Data.DataSet

            dsAssyCust = QCData.SelectAssyCustByWo(txtWo.Text)

            If dsAssyCust.Tables(0).Rows.Count = 0 Then

                lblErr2.Visible = True
                lblErr2.Text = "Order can not be found in system!"
                lblErr2.ForeColor = Drawing.Color.Red
            Else
                Session("WO") = txtWo.Text
                Session("Customer") = dsAssyCust.Tables(0).Rows(0).Item("CustomerName")
                Session("Assy") = dsAssyCust.Tables(0).Rows(0).Item("AssemblyNO")
                Session("KitQty") = dsAssyCust.Tables(0).Rows(0).Item("KitQty")

                If ViewState("QProcessName") = "QC" Then

                    Response.Redirect("QC.aspx", False)
                ElseIf ViewState("QProcessName") = "QA" Then

                    Response.Redirect("FQALog.aspx", False)
                Else
                    Response.Redirect("DateHome.aspx", False)
                End If
             
            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try

    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ViewState("QProcessName") = Session("Qprocess")
    End Sub
End Class
