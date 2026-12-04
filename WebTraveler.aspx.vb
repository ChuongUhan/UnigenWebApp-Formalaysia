
Partial Class WebTraveler
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not IsPostBack Then
                lblDate.Text = Date.Now
                lblDue.Text = Session("DueDate")
                lblSdate.Text = Session("SDate")
                lblPN.Text = Session("AssyNo").ToString.ToUpper
                lblDesc.Text = Session("Description")
                lblWo.Text = Session("WO").ToString.ToUpper
                lblQty.Text = Session("Qty")

                Dim TravellerID As String = Session("AssyNo").ToString.Trim + "." & Session("ClassID").ToString + "." + Session("CustomerCode").ToString.Trim

                ViewState("TravellerID") = TravellerID
                Dim dsTravel As System.Data.DataSet
                dsTravel = WOWIP.GetProductionTraveller(TravellerID)
                gvTraveler.DataSource = dsTravel.Tables(0)
                gvTraveler.DataBind()





                Dim dsAssemblyInstruction As System.Data.DataSet
                dsAssemblyInstruction = WOWIP.GetAssemblyInstruction(TravellerID)
                If dsAssemblyInstruction.Tables(0).Rows.Count > 0 Then
                    If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(0) Then
                        txtInstruction.Text = ""
                    Else
                        txtInstruction.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(0)
                    End If
                End If
                imagePN.ImageUrl = "Code39-1.aspx?id=" & lblPN.Text
                ImageWO.ImageUrl = "Code39-1.aspx?id=" & lblWo.Text
                ImageQty.ImageUrl = "Code39-1.aspx?id=" & Session("Qty")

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

    Protected Sub btmSamll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btmSamll.Click
        Response.Redirect("SmallWebTraveler.aspx?TravellerID=" & ViewState("TravellerID"), False)
    End Sub

    Protected Sub gvTraveler_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTraveler.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myDllSide As New System.Web.UI.WebControls.CheckBox
            Dim myLabel As New System.Web.UI.WebControls.Label
            myDllSide = CType(e.Row.FindControl("CheckBox1"), System.Web.UI.WebControls.CheckBox)
            myLabel = CType(e.Row.FindControl("Label8"), System.Web.UI.WebControls.Label)
            myLabel.Visible = False
            If myLabel.Text <> "True" Then
                myDllSide.Visible = False
            End If
        End If
    End Sub

    Protected Sub txtInstruction_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInstruction.TextChanged

    End Sub

    Protected Sub gvTraveler_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvTraveler.SelectedIndexChanged

    End Sub
End Class
