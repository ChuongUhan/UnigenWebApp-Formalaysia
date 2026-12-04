Imports System.data
Partial Class SerialBoardWIPSearch
    Inherits System.Web.UI.Page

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

    Protected Sub txtWO_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWO.TextChanged
        If IsPostBack Then
            Try
                If txtWO.Text.Trim <> "" Then
                    For i As Integer = 0 To lstSN.Items.Count - 1
                        If lstSN.Items(i).Value = txtWO.Text.Trim Then
                            MessageBox("Duplicated entry!")
                            txtWO.Text = ""
                            txtWO.Focus()
                            Exit Sub
                        End If
                    Next
                    lstSN.Items.Add(txtWO.Text.Trim)
                    lblCnt.Text = lstSN.Items.Count
                    txtWO.Text = ""
                    txtWO.Focus()
                End If
            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
        End If

    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        If IsPostBack Then
            If lstSN.SelectedIndex > -1 Then
                lstSN.Items.Remove(lstSN.Items(lstSN.SelectedIndex))
                lblCnt.Text = lstSN.Items.Count
            Else
                MessageBox("Please select one item to remove!")
            End If
           
        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Dim dsWIp As DataSet

        Try

            Dim StrWO As String = ""
            Dim I As Integer
            For I = 0 To lstSN.Items.Count - 1
                If StrWO = "" Then
                    StrWO = lstSN.Items(0).ToString
                Else
                    StrWO = StrWO & "," & lstSN.Items.Item(I).ToString
                End If
            Next
            dsWIp = BoardSNBarcode.GetdsGeneralSNWIP(StrWO)

            GVWIP.DataSource = dsWIp.Tables(0)
            GVWIP.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

   

    Protected Sub GVWIP_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVWIP.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLnkWO As New System.Web.UI.WebControls.HyperLink
            Dim myWo As String = e.Row.DataItem("WO")

            myLnkWO = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLnkWO.NavigateUrl = "SerialBoardWOWIP.aspx?WO=" & myWo

            '   mylnkBatchID = CType(e.Row.FindControl("lnkBatchID"), System.Web.UI.WebControls.LinkButton)
            ' mylnkBatchID.PostBackUrl = "SNDebugRpt3.aspx?BatchID=" & myBatchID

        End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
