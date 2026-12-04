Imports System.Data
Partial Class CloseSerialBoardDebug
    Inherits System.Web.UI.Page




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ViewState("UserID") = Request.QueryString("UserID").Trim
            ViewState("User") = Request.QueryString("User").Trim
            lbluser.Text = ViewState("User")
            btnUpdate.Visible = False
            btnUpdate.Enabled = False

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


    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If IsPostBack Then



            If ViewState("RB") = 0 Then  ' update Sn only
                If ValideUpdateSN() Then
                    UpdateSN()
                End If

            ElseIf ViewState("RB") = 1 Then  ' update batch Only
                If ViewState("BatchID") <> "" Then
                    FALabDB.updateSerilBoardDebugBatch(ViewState("BatchID"), ViewState("UserID"), "Close")
                    Response.Redirect("CloseSerialBoardDebug.aspx?UserID=" & ViewState("UserID") & "&User=" & ViewState("User"), False)

                Else
                    MessageBox("Missing BatchID!")
                End If
            ElseIf ViewState("RB") = 2 Then ' update both sn and batch 
                If ValideUpdateSN() Then
                    If ViewState("BatchID") <> "" Then
                        FALabDB.updateSerilBoardDebugBatch(ViewState("BatchID"), ViewState("UserID"), "Close")
                        UpdateSN()
                    Else
                        MessageBox("Missing BatchID!")
                    End If
                End If
            End If


        End If

    End Sub

    Private Sub UpdateSN()

        Try
            Dim RowCnt As Integer = 0
            For Each row As GridViewRow In GVReceivedDetails.Rows
                Dim SN As String
                Dim BatchID As String
                Dim ReturnTo As String
                Dim Comments As String
                Dim SelectIndex As Integer
                Dim NCR As String
                SN = (CType(CType(row.FindControl("lblSN"), Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
                BatchID = (CType(CType(row.FindControl("lblBatchID"), Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
                ReturnTo = CType(CType(row.FindControl("ddlReTurn"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
                SelectIndex = CType(CType(row.FindControl("ddlReTurn"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                NCR = (CType(CType(row.FindControl("txtNCR"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                Comments = (CType(CType(row.FindControl("txtReturnComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

                If SelectIndex > 0 Then
                    FALabDB.UpdateSerilBoardDebugStatus(SN, BatchID, ReturnTo, ViewState("UserID"), NCR, Comments)
                End If

            Next

            Response.Redirect("CloseSerialBoardDebug.aspx?UserID=" & ViewState("UserID") & "&User=" & ViewState("User"), False)

        Catch ex As Exception
            MessageBox(ex.ToString)

        End Try

    End Sub





    Protected Function ValideUpdateSN() As Boolean

        Try
            Dim RowCnt As Integer = 0
            For Each row As GridViewRow In GVReceivedDetails.Rows
                Dim SN As String
                Dim BatchID As String
                Dim ReturnTo As String
                Dim Comments As String
                Dim SelectIndex As Integer
                Dim NCR As String
                SN = (CType(CType(row.FindControl("lblSN"), Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
                BatchID = (CType(CType(row.FindControl("lblBatchID"), Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
                ReturnTo = CType(CType(row.FindControl("ddlReTurn"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
                SelectIndex = CType(CType(row.FindControl("ddlReTurn"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                NCR = (CType(CType(row.FindControl("txtNCR"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim


                Comments = (CType(CType(row.FindControl("txtReturnComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If ReturnTo.Trim.ToUpper = "MRB" <> 0 And NCR.Trim = "" Then
                    MessageBox("Missing NCR Info!")
                    CType(row.FindControl("txtNCR"), Web.UI.WebControls.TextBox).BackColor = Drawing.Color.Salmon
                    CType(row.FindControl("txtNCR"), Web.UI.WebControls.TextBox).Focus()
                    Return False
                    'ElseIf SelectIndex > 0 Then
                    '    Response.Write(SN & "," & BatchID & "</BR>")
                End If
            Next
        Catch ex As Exception
            MessageBox(ex.ToString)
            Return False
        End Try
        Return True
    End Function

    Protected Sub GVReceivedDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVReceivedDetails.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myLinktext As String
            myLink = CType(e.Row.FindControl("HyperLinkSN"), System.Web.UI.WebControls.HyperLink)
            myLinktext = CType(e.Row.FindControl("HyperLinkSN"), System.Web.UI.WebControls.HyperLink).Text
            myLink.NavigateUrl = "SerialBoardDebugHistory.aspx?SN=" & myLinktext
        End If
    End Sub

    'Protected Sub RBUpdate_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RBUpdate.SelectedIndexChanged
    '    If RBUpdate.SelectedIndex = 0 Then
    '        btnUpdate.Text = "Submit Update SN Status Info"
    '    ElseIf RBUpdate.SelectedIndex = 1 Then
    '        btnUpdate.Text = "Submit Close Debuging Batch"
    '    ElseIf RBUpdate.SelectedIndex = 2 Then
    '        btnUpdate.Text = "Submit Update SN Status Info and Close Debuging Batch"


    '    End If
    'End Sub

    Protected Sub btnGet_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGet.Click
        If IsPostBack Then


            Try
                ViewState("BatchID") = txtBatchID.Text.Trim
                Dim ds As DataSet
                ds = FALabDB.dsFailureBoardReturnTemplate(ViewState("BatchID"))

                If ds.Tables(0).Rows.Count = 0 Or ds.Tables(1).Rows.Count = 0 Then
                    btnUpdate.Visible = False
                End If

                If ds.Tables(1).Rows.Count > 0 Then
                    btnUpdate.Enabled = True
                    btnUpdate.Visible = True
                End If


                For i As Integer = 0 To RBUpdate.Items.Count - 1
                    If Not RBUpdate.Items(i).Selected Then
                        RBUpdate.Items(i).Enabled = False
                    End If
                Next


                If RBUpdate.SelectedIndex = 0 Then
                    ViewState("RB") = 0
                ElseIf RBUpdate.SelectedIndex = 1 Then
                    ViewState("RB") = 1
                ElseIf RBUpdate.SelectedIndex = 2 Then
                    ViewState("RB") = 2

                End If

                If ViewState("RB") = 0 Then

                    GVReceivedDetails.DataSource = ds.Tables(1)
                    GVReceivedDetails.DataBind()

                ElseIf ViewState("RB") = 1 Then
                    GridView1.DataSource = ds.Tables(0)
                    GridView1.DataBind()

                ElseIf ViewState("RB") = 2 Then
                    GridView1.DataSource = ds.Tables(0)
                    GridView1.DataBind()
                    GVReceivedDetails.DataSource = ds.Tables(1)
                    GVReceivedDetails.DataBind()


                End If
                txtBatchID.Text = ""






            Catch ex As Exception


            End Try
        End If

    End Sub
End Class
