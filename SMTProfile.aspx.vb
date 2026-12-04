Imports System.Web.UI.WebControls
Partial Class SMTProfile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            iniFilllLineName()
            iniFilll()
        End If
    End Sub

    Private Sub iniFilllLineName()



        Dim dsLine As System.Data.DataSet
        dsLine = QCData.GetSMTLine()
        ddlLine.DataSource = dsLine.Tables("SMTLine")
        ddlLine.DataValueField = "StationID"
        ddlLine.DataTextField = "lName"
        ddlLine.DataBind()
    End Sub

    Private Sub iniFilll()
        txtRecipeName.Text = ""
        txtRecipeNote.Text = ""
        txtSpeed.Text = ""
        txtOvenName.Text = ""
        Dim dsSMTOven As System.Data.DataSet
        dsSMTOven = SMTOven.dsSMTOvenTemplate()
        GDVOven.DataSource = dsSMTOven.Tables(0)
        GDVOven.DataBind()
    End Sub




    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If IsPostBack Then

            Try



                Dim TopSettings As String = ""
                Dim BotSettings As String = ""
                Dim ZoneIDs As String = "1,2,3,4,5,6,7,8,9,10"

                For i As Integer = 0 To GDVOven.Rows.Count - 1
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
                Next
                Dim msg As String = SMTOven.InsertNewSmtProfile(txtRecipeName.Text.Trim, txtRecipeNote.Text.Trim, txtSpeed.Text, ddlLine.SelectedItem.Text, txtOvenName.Text.Trim, ZoneIDs, TopSettings, BotSettings)
                If msg <> "OK" Then
                    MessageBox(msg)
                    Exit Sub
                End If
                iniFilll()
            Catch ex As Exception
                Throw ex
            End Try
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

    Protected Sub ddlLine_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlLine.SelectedIndexChanged
        If IsPostBack Then


            iniFilll()
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class


