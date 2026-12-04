
Partial Class WebPartialTraveller
    Inherits System.Web.UI.Page

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Response.Write("<script language='javascript'> {self.close() }</script>")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

  
        If Not IsPostBack Then
            Try
                Dim TravellerID As String = Request.QueryString("TravellerID")
                Dim dsTravel As System.Data.DataSet
                dsTravel = WOWIP.GetProductionTraveller3(TravellerID)
                gvTraveler.DataSource = dsTravel.Tables(0)
                gvTraveler.DataBind()
                gvTraveler.Columns(0).ItemStyle.Width = 20
                gvTraveler.Columns(1).ItemStyle.Width = 260
                gvTraveler.Columns(2).ItemStyle.Width = 20
                gvTraveler.Columns(4).ItemStyle.Width = 20
                gvTraveler.Columns(5).ItemStyle.Width = 60

                Dim dsAssemblyInstruction As System.Data.DataSet
                dsAssemblyInstruction = WOWIP.GetAssemblyInstruction(TravellerID)

                If dsAssemblyInstruction.Tables(0).Rows.Count > 0 Then
                    If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(0) Then
                        txtInstruction.Text = ""
                    Else
                        txtInstruction.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(0)
                    End If


                    If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(1) Then
                        txtME.Text = ""
                    Else
                        txtME.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(1)
                    End If


                    If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(2) Then
                        txtDate1.Text = ""
                    Else
                        txtDate1.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(2)
                    End If
                End If





            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx")
            End Try
        End If

    End Sub






    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    'Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
    '    Response.Redirect("DataHome.aspx", False)
    'End Sub



    Protected Sub gvTraveler_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTraveler.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            ' Dim myDllSide As New System.Web.UI.WebControls.CheckBox
            Dim myLabel As New System.Web.UI.WebControls.Label

            Dim myimage As New System.Web.UI.WebControls.Image
            ' myDllSide = CType(e.Row.FindControl("CheckBox1"), System.Web.UI.WebControls.CheckBox)
            myLabel = CType(e.Row.FindControl("Label8"), System.Web.UI.WebControls.Label)
            myimage = CType(e.Row.FindControl("Image1"), System.Web.UI.WebControls.Image)
            myLabel.Visible = False
            If myLabel.Text <> "True" Then
                '  myDllSide.Visible = False
                myimage.Visible = False

            End If
        End If
    End Sub
End Class
