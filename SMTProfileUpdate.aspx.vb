
Partial Class SMTProfileUpdate
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dsLine As System.Data.DataSet
            dsLine = QCData.GetSMTLine()
            ddlLine.DataSource = dsLine.Tables("SMTLine")
            ddlLine.DataValueField = "StationID"
            ddlLine.DataTextField = "lName"
            ddlLine.DataBind()

        End If
    End Sub

    Protected Sub ddlLine_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlLine.SelectedIndexChanged

        If IsPostBack Then
            Dim dsRecipeName As System.Data.DataSet
            dsRecipeName = SMTOven.dsSMTOvenRecipeNameByLine(ddlLine.SelectedItem.Text)
            If dsRecipeName.Tables(0).Rows.Count > 0 Then
                ViewState("Line") = ddlLine.SelectedItem.Text
                ddlRecipe.DataSource = dsRecipeName.Tables("SMTOvenRecipeName")
                ddlRecipe.DataValueField = "Profile_Recipe_ID"
                ddlRecipe.DataTextField = "Recipe_Name"
                ddlRecipe.DataBind()
                BindData("", "")
            End If
        End If

    End Sub

    Protected Sub ddlRecipe_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRecipe.SelectedIndexChanged
        If IsPostBack Then
            ViewState("Recipe") = ddlRecipe.SelectedItem.Text
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Protected Sub GDVOven_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GDVOven.RowCancelingEdit
        If IsPostBack Then
            GDVOven.EditIndex = -1
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Protected Sub GDVOven_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GDVOven.RowEditing
        If IsPostBack Then
            GDVOven.EditIndex = e.NewEditIndex
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Protected Sub GDVOven_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GDVOven.RowUpdating
       
        If IsPostBack Then
            Dim i As Integer = e.RowIndex
            Dim TopSettings As String = ""
            Dim BotSettings As String = ""
            Dim ZoneIDs As String = "1,2,3,4,5,6,7,8,9,10"

            Select Case i
                Case 0
                    TopSettings = CType(GDVOven.Rows(i).FindControl("Z1"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z2"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z3"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z4"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z5"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z6"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z7"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z8"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z9"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z10"), System.Web.UI.WebControls.TextBox).Text
                Case 1
                    BotSettings = CType(GDVOven.Rows(i).FindControl("Z1"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z2"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z3"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z4"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z5"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z6"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z7"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z8"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z9"), System.Web.UI.WebControls.TextBox).Text & "," & _
                                        CType(GDVOven.Rows(i).FindControl("Z10"), System.Web.UI.WebControls.TextBox).Text
            End Select

            Select Case i
                Case 0
                    SMTOven.UpdateSmtProfile(ViewState("Recipe"), "", "", ViewState("Line"), "", ZoneIDs, TopSettings, "")
                Case 1
                    SMTOven.UpdateSmtProfile(ViewState("Recipe"), "", "", ViewState("Line"), "", ZoneIDs, "", BotSettings)
            End Select

            GDVOven.EditIndex = -1
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Private Sub BindData(ByVal Line As String, ByVal Recipe As String)
        Try
            Dim dsSMTOven As System.Data.DataSet
            dsSMTOven = SMTOven.dsSMTOvenTempSetting(Line, Recipe)
            GDVOven.DataSource = dsSMTOven.Tables(1)
            GDVOven.DataBind()
            GVRecipe.DataSource = dsSMTOven.Tables(0)
            GVRecipe.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub GVRecipe_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GVRecipe.RowCancelingEdit
        If IsPostBack Then
            GVRecipe.EditIndex = -1
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Protected Sub GVRecipe_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GVRecipe.RowDeleting
        MessageBox("No Function Provided, ask system admin for detail, thanks")
    End Sub

 

    Protected Sub GVRecipe_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GVRecipe.RowEditing
        If IsPostBack Then
            GVRecipe.EditIndex = e.NewEditIndex
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If
    End Sub

    Protected Sub GVRecipe_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GVRecipe.RowUpdating
        If IsPostBack Then

            Dim i As Integer = e.RowIndex
            Dim Recipe_Notes, Speed_Setpoint, OvenName As String
            Recipe_Notes = CType(GVRecipe.Rows(i).FindControl("Note"), System.Web.UI.WebControls.TextBox).Text.Trim
            Speed_Setpoint = CType(GVRecipe.Rows(i).FindControl("Speed"), System.Web.UI.WebControls.TextBox).Text.Trim
            OvenName = CType(GVRecipe.Rows(i).FindControl("OvenName"), System.Web.UI.WebControls.TextBox).Text.Trim
            SMTOven.UpdateSmtProfile(ViewState("Recipe"), Recipe_Notes, Speed_Setpoint, ViewState("Line"), OvenName, "", "", "")
            GVRecipe.EditIndex = -1
            BindData(ViewState("Line"), ViewState("Recipe"))
        End If

    End Sub

    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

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
End Class
