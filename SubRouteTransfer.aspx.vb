Imports System.Data
Partial Class SubRouteTransfer
    Inherits System.Web.UI.Page





    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try





            ViewState("sender") = Request.QueryString("Sender").Trim
            ViewState("recipient") = Request.QueryString("Recipient").Trim
            lblSender.Text = ViewState("sender")
            lblRecipient.Text = ViewState("recipient")
            '  ViewState("BatchID") = Request.QueryString("BatchID").Trim
            ' lblUser.Text = ViewState("User")

            ViewState("FromProcessID") = Request.QueryString("FromProcessID")

            ViewState("FromProcess") = Request.QueryString("FromProcess")

            ViewState("ToProcessID") = Request.QueryString("ToProcessID")
            ViewState("ToProcess") = Request.QueryString("ToProcess")

            lblDate.Text = Date.Today.ToShortDateString
            If Not IsPostBack Then

                'ViewState("sender") = Request.QueryString("Sender").Trim
                'ViewState("recipient") = Request.QueryString("Recipient").Trim
                'lblSender.Text = ViewState("recipient")
                'lblRecipient.Text = ViewState("recipient")
                ''  ViewState("BatchID") = Request.QueryString("BatchID").Trim
                '' lblUser.Text = ViewState("User")

                'ViewState("FromProcessID") = Request.QueryString("FromProcessID")

                'ViewState("FromProcess") = Request.QueryString("FromProcess")

                'ViewState("ToProcessID") = Request.QueryString("ToProcessID")
                'ViewState("ToProcess") = Request.QueryString("ToProcess")
                lblFrom.Text = ViewState("FromProcess")
                lblTo.Text = ViewState("ToProcess")

                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()
            End If

        Catch ex As Exception
            MessageBox(ex.ToString)
        End Try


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

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        If IsPostBack Then
            Try
                Dim SnStr As String = ""
                Dim I As Integer
                For I = 0 To lstSN.Items.Count - 1
                    If SnStr = "" Then
                        SnStr = lstSN.Items(0).ToString
                    Else
                        SnStr = SnStr & "," & lstSN.Items.Item(I).ToString
                    End If
                Next

                Response.Write(ddlStatus.SelectedValue)
                FALabDB.InsertSNBatchSubRouteTransfer1(txtBatchID.Text.Trim, _
                                                         txtWo.Text.Trim, _
                                                         txtAssy.Text.Trim, _
                                                         lstSN.Items.Count, _
                                                         txtComments.Text.Trim, _
                                                         ViewState("recipient"), _
                                                         ViewState("FromProcess"), _
                                                         ddlShift.SelectedItem.ToString, _
                                                         ViewState("ToProcess"), _
                                                         ViewState("FromProcessID"), _
                                                         ViewState("ToProcessID"), _
                                                          ViewState("SnRouteEnable"), _
                                                         ViewState("sender"), _
                                                         txtOriginalBatychID.Text.Trim, SnStr, ddlStatus.SelectedValue)

                '' save summary data
                ''save detail date

                Response.Redirect("DataHome.aspx", False)
            Catch ex As Exception

                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try


        End If

    End Sub

    Protected Sub btnGetSubBatchID_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGetSubBatchID.Click
        If IsPostBack Then


            If ViewState("ReworkID") Is Nothing Then
                Dim ReworkID As String
                ReworkID = ControlNumber.GetControlNum()
                ViewState("ReworkID") = ReworkID
                txtBatchID.Text = ReworkID
                txtBatchID.ForeColor = Drawing.Color.Red

            End If
        End If

    End Sub

    

    Protected Sub txtSN_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSN.TextChanged
        If IsPostBack Then
            Try
                If txtSN.Text.Trim <> "" Then
                    For i As Integer = 0 To lstSN.Items.Count - 1
                        If lstSN.Items(i).Value = txtSN.Text.Trim Then
                            MessageBox("Duplicated entry!")
                            txtSN.Text = ""
                            txtSN.Focus()
                            Exit Sub
                        End If
                    Next
                    lnkSN.Text = txtSN.Text.Trim
                    GV.DataMember = Nothing
                    GV.DataBind()

                    Dim msg As String
                    msg = FALabDB.VerifySNSubRouteTransaction(txtSN.Text.Trim, ViewState("FromProcessID"), ViewState("ToProcessID"))

                    Select Case msg

                        Case "0"
                            lstSN.Items.Add(txtSN.Text.Trim)
                            lblCnt.Text = lstSN.Items.Count
                            ViewState("SnRouteEnable") = 0
                            txtSN.Text = ""
                            txtSN.Focus()
                        Case "1"
                            lstSN.Items.Add(txtSN.Text.Trim)
                            lblCnt.Text = lstSN.Items.Count
                            ViewState("SnRouteEnable") = 1
                            txtSN.Text = ""
                            txtSN.Focus()
                        Case Else
                            MessageBox(msg)
                            txtSN.Text = ""
                            txtSN.Focus()
                    End Select
                End If


            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
        End If
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        If IsPostBack Then
            If lstSN.Items.Count > 0 Then
                lstSN.Items.Remove(lstSN.Items(lstSN.SelectedIndex))
                lblCnt.Text = lstSN.Items.Count
            End If

        End If
    End Sub

    Protected Sub lnkSN_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkSN.Click
        If IsPostBack Then
            Try
                Dim dsSN As DataSet
                dsSN = BoardSNBarcode.dsCurrentSnWIPProcess(lnkSN.Text.Trim)
                GV.DataSource = dsSN.Tables(0)
                GV.DataBind()
            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
        End If
    End Sub
End Class
