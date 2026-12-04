Imports System.Data
Partial Class WebTraveller3
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Not IsPostBack Then
                Dim WO As String = Session("WO") '' Request.QueryString("WO")



                lblDate.Text = Date.Today
                lblDue.Text = Session("DueDate")
                lblSdate.Text = Session("SDate")
                lblPN.Text = Session("AssyNo").ToString.ToUpper
                lblDesc.Text = Session("Description")
                lblWo.Text = Session("WO").ToString.ToUpper
                lblQty.Text = Session("Qty")
                lblClass.Text = Session("ClassName")



                Dim TravellerID As String = Session("TravellerID")  ''.ToString.Trim + "." & Session("ClassID").ToString + "." + Session("SideCnt").ToString.Trim






                Dim ds As DataSet = SMTOven.dsSMTOvenTempSettingByWO(WO)
                Dim dsSNRange As DataSet = WOWIP.dsWOSNMACRange(WO)
                GridViewSN.DataSource = dsSNRange.Tables(0)
                GridViewSN.DataBind()

                'GridViewSN.Columns(0).ItemStyle.Width = 120

                'GridViewSN.Columns(1).ItemStyle.Width = 120
                'GridViewSN.Columns(2).ItemStyle.Width = 120
                'GridViewSN.Columns(3).ItemStyle.Width = 120

                'GridViewSN.Columns(4).ItemStyle.Width = 90
                'GridViewSN.Columns(5).ItemStyle.Width = 90




                If ds.Tables(0).Rows.Count > 0 Then
                    LabelT.Text = "Recipe_Name: " & ds.Tables(0).Rows(0)("Recipe_Name").ToString & " Speed: " & ds.Tables(0).Rows(0)("Speed_Setpoint").ToString & " CM/MIN"
                End If

                If ds.Tables(2).Rows.Count > 0 Then
                    LabelB.Text = "Recipe_Name: " & ds.Tables(2).Rows(0)("Recipe_Name").ToString & " Speed: " & ds.Tables(2).Rows(0)("Speed_Setpoint").ToString & " CM/MIN"
                End If

                GridViewT.DataSource = ds.Tables(1)
                GridViewT.DataBind()
                GridViewB.DataSource = ds.Tables(3)
                GridViewB.DataBind()





                'ViewState("TravellerID") = TravellerID
                Dim dsTravel As System.Data.DataSet
                dsTravel = WOWIP.GetProductionTraveller3(TravellerID)
                gvTraveler.DataSource = dsTravel.Tables(0)
                gvTraveler.DataBind()

                gvTraveler.Columns(0).ItemStyle.Width = 20

                gvTraveler.Columns(1).ItemStyle.Width = 220
                gvTraveler.Columns(2).ItemStyle.Width = 20
                gvTraveler.Columns(3).ItemStyle.Width = 20

                gvTraveler.Columns(4).ItemStyle.Width = 260
                gvTraveler.Columns(5).ItemStyle.Width = 40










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

    Protected Sub gvTraveler_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTraveler.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            ' Dim myDllSide As New System.Web.UI.WebControls.CheckBox
            Dim myLabel As New System.Web.UI.WebControls.Label

            Dim myimage As New System.Web.UI.WebControls.Image

            Dim mySF As New System.Web.UI.WebControls.Label

            Dim mySFimage As New System.Web.UI.WebControls.Image



            ' myDllSide = CType(e.Row.FindControl("CheckBox1"), System.Web.UI.WebControls.CheckBox)
            myLabel = CType(e.Row.FindControl("Label8"), System.Web.UI.WebControls.Label)
            myimage = CType(e.Row.FindControl("Image1"), System.Web.UI.WebControls.Image)

            mySF = CType(e.Row.FindControl("Label4"), System.Web.UI.WebControls.Label)

            mySFimage = CType(e.Row.FindControl("Image2"), System.Web.UI.WebControls.Image)


            myLabel.Visible = False
            If myLabel.Text <> "True" Then
                '  myDllSide.Visible = False
                myimage.Visible = False
            End If


            mySF.Visible = False
            If mySF.Text = Nothing Then
                '  myDllSide.Visible = False
                mySFimage.Visible = False
            End If

            ''Note: Reflow profile setting applies to all line ovens, except of line 3, and line 4, line 7 ovens

        End If
    End Sub
    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub btmSamll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btmSamll.Click
        Response.Redirect("SmallWebTraveler.aspx?TravellerID=" & Session("TravellerID"), False)
    End Sub

    'Protected Sub GridViewB_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridViewB.RowDataBound
    '    If e.Row.RowType = DataControlRowType.Footer Then
    '        ' e.Row.Cells(1).Text = "Botm"
    '        e.Row.Cells(0).Text = CType(ViewState("RecipB"), System.Data.DataTable).Rows(0)("Recipe_Name").ToString
    '        e.Row.Cells(2).Text = "cm/min"
    '        e.Row.Cells(3).Text = CType(ViewState("RecipB"), System.Data.DataTable).Rows(0)("Speed_Setpoint").ToString
    '    End If

    'End Sub


    'Protected Sub GridViewT_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridViewT.RowDataBound
    '    If e.Row.RowType = DataControlRowType.Footer Then
    '        '   e.Row.Cells(1).Text = "Top "
    '        e.Row.Cells(0).Text = CType(ViewState("RecipT"), System.Data.DataTable).Rows(0)("Recipe_Name").ToString
    '        e.Row.Cells(2).Text = "cm/min"
    '        e.Row.Cells(3).Text = CType(ViewState("RecipT"), System.Data.DataTable).Rows(0)("Speed_Setpoint").ToString


    '    End If
    'End Sub

    Protected Sub GridViewSN_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridViewSN.SelectedIndexChanged

    End Sub
End Class
