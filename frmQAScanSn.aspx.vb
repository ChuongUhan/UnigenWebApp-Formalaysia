Imports System.Data
Partial Class frmQAScanSn
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Input As String = Request.QueryString("user")
        ViewState("user") = Input
        lblUser.Text = ViewState("user")
        txtSN.Focus()
        If IsPostBack Then
            lblQty.Text = ""
            lblWO.Text = ""
            lblAssy.Text = ""
            lblDescription.Text = ""
            lblErr.Text = ""
            lblSN.Text = txtSN.Text
            txtSN.Focus()
            Dim dsSNAssyInfo As DataSet
            dsSNAssyInfo = BoardSNBarcode.GetdsAssyWoBySN(lblSN.Text)
            If dsSNAssyInfo.Tables(0).Rows.Count > 0 Then
                lblWO.Text = dsSNAssyInfo.Tables(0).Rows(0)("WO")
                lblAssy.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssemblyNO")
                lblDescription.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssyDescription")
                lblQty.Text = dsSNAssyInfo.Tables(0).Rows(0)("KitQty")
            Else
                lblErr.Text = "Invalide Serial number!"
                txtSN.Text = ""
                txtSN.Focus()
                lblErr.ForeColor = Drawing.Color.Red
            End If

            Dim dsboardStatus As DataSet
            dsboardStatus = BoardSNBarcode.GetdsSNBoardStatusInAllProcess(txtSN.Text.Trim)
            If dsboardStatus.Tables(0).Rows.Count > 0 Then
                GV.Visible = True
                GV.DataSource = dsboardStatus.Tables(0)
                GV.DataBind()
            Else
                GV.Visible = False
            End If
            txtSN.Focus()
        End If

        If Not IsPostBack Then
            Try
                Select Case RBLstTB.SelectedValue
                    Case "P"
                        ViewState("TB") = "P"
                    Case "F"
                        ViewState("TB") = "F"

                    Case "N/A"
                        ViewState("TB") = "N/A"
                    Case Else
                        ViewState("TB") = "N/A"
                End Select

                Select Case RBLstT.SelectedValue
                    Case "P"
                        ViewState("T") = "P"
                    Case "F"
                        ViewState("T") = "F"

                    Case "N/A"
                        ViewState("T") = "N/A"
                    Case Else
                        ViewState("T") = "N/A"
                End Select

                Select Case RBLstB.SelectedValue
                    Case "P"
                        ViewState("B") = "P"
                    Case "F"
                        ViewState("B") = "F"

                    Case "N/A"
                        ViewState("B") = "N/A"
                    Case Else
                        ViewState("B") = "N/A"
                End Select
                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()

                Dim Mydata As DataSet
                '  QCData.GetDefectDescByCheckpoint(1)

                Mydata = QCData.GetQCDetail
                GvDefecDetail.DataSource = Mydata.Tables("EmptQCDetail")
                GvDefecDetail.DataBind()
                Session("QcDataSet") = Mydata

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub
    'Protected Sub Loadme()

    '    If IsPostBack Then
    '        lblQty.Text = ""
    '        lblWO.Text = ""
    '        lblAssy.Text = ""
    '        lblDescription.Text = ""
    '        lblErr.Text = ""
    '        lblSN.Text = txtSN.Text
    '        txtSN.Focus()
    '        Dim dsSNAssyInfo As DataSet
    '        dsSNAssyInfo = BoardSNBarcode.GetdsAssyWoBySN(lblSN.Text)
    '        If dsSNAssyInfo.Tables(0).Rows.Count > 0 Then
    '            lblWO.Text = dsSNAssyInfo.Tables(0).Rows(0)("WO")
    '            lblAssy.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssemblyNO")
    '            lblDescription.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssyDescription")
    '            lblQty.Text = dsSNAssyInfo.Tables(0).Rows(0)("KitQty")
    '        Else
    '            lblErr.Text = "Invalide Serial number!"
    '            txtSN.Text = ""
    '            txtSN.Focus()
    '            lblErr.ForeColor = Drawing.Color.Red
    '        End If
    '        txtSN.Focus()
    '    End If


    '    If Not IsPostBack Then
    '        Try
    '            Select Case RBLstTB.SelectedValue
    '                Case "P"
    '                    ViewState("TB") = "P"
    '                Case "F"
    '                    ViewState("TB") = "F"
    '                Case "N/A"
    '                    ViewState("TB") = "N/A"
    '                Case Else
    '                    ViewState("TB") = "N/A"
    '            End Select

    '            Dim Mydata As DataSet
    '            QCData.GetDefectDescByCheckpoint(1)

    '            Mydata = QCData.GetQCDetail
    '            GvDefecDetail.DataSource = Mydata.Tables("EmptQCDetail")
    '            GvDefecDetail.DataBind()
    '            Session("QcDataSet") = Mydata

    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try

    '    End If
    'End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click


        Try

            Dim rowcnt As Integer = 1
            Dim TBrowcnt As Integer = 1
            Dim Trowcnt As Integer = 1
            Dim Browcnt As Integer = 1
            If txtSN.Text.Trim = "" Then
                lblErr.Text = "Missing Board SN!"
                txtSN.Focus()
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            For Each row As GridViewRow In GvDefecDetail.Rows

                Dim Side As String
                Dim Location As String

                Dim DefectID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                Response.Write(Side)

                If Side = "T" Then
                    Trowcnt += 1
                ElseIf Side = "B" Then
                    Browcnt += 1
                ElseIf Side = "TB" Then
                    TBrowcnt += 1
                End If


                If Location <> "" And DefectID = 49 Then
                    lblErr.Text = "Please Select Defect Description for " & Location
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                'If Location <> "" And DefectID <> 49 Then
                '    lblErr.Text = "Please select PCB side at row of " & rowcnt
                '    lblErr.ForeColor = Drawing.Color.Red
                '    Exit Sub
                'End If

                If Location <> "" And DefectID <> 49 And Side = "" Then
                    lblErr.Text = "Please select PCB side at row of " & rowcnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If


                If Not InStr(Location, " ") = 0 Then
                    lblErr.Text = "No space between characters at row of " & rowcnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If
                rowcnt += 1
            Next
            ''

            If ViewState("T") = "F" And Trowcnt = 1 Then
                lblErr.Text = "Insufficient Top Fail Info !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("T") = "P" And Trowcnt > 1 Then
                lblErr.Text = "Inconsistant Inspection Result on Top"

                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("T") = "N/A" And Trowcnt > 1 Then
                lblErr.Text = "Inconsistent Inspection Result on Top!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("B") = "F" And Browcnt = 1 Then
                lblErr.Text = "Insufficient Bottom Fail Info!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If
            If ViewState("B") = "P" And Browcnt > 1 Then
                lblErr.Text = "Inconsistent Inspection Result on Bottom!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("B") = "N/A" And Browcnt > 1 Then
                lblErr.Text = "Inconsistent Inspection Result on Bottom!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            ''
            If ViewState("TB") = "F" And TBrowcnt = 1 Then
                lblErr.Text = "Insufficient Fail Info !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            If ViewState("TB") = "P" And TBrowcnt > 1 Then
                lblErr.Text = "Inconsistant Inspection Result!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("TB") = "N/A" And TBrowcnt > 1 Then
                lblErr.Text = "Inconsistent Inspection Result!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If
            Dim message As String = ""

            message = BoardSNBarcode.InsertBoardPassFailStatus1(txtSN.Text.Trim, 11, ViewState("T"), "T", 0, 0, ViewState("user"), "", 0, "", "QA", ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message
                Exit Sub
            End If

            message = BoardSNBarcode.InsertBoardPassFailStatus1(txtSN.Text.Trim, 11, ViewState("B"), "B", 0, 0, ViewState("user"), "", 0, "", "QA", ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message
                Exit Sub
            End If

            message = BoardSNBarcode.InsertBoardPassFailStatus1(txtSN.Text.Trim, 11, ViewState("TB"), "TB", 0, 0, ViewState("user"), "", 0, "", "QA", ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message
                Exit Sub
            End If

            For Each row As GridViewRow In GvDefecDetail.Rows
                Dim Side As String
                Dim Location As String
                Dim Comments As String
                Dim DefectID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If Location.Trim <> "" Then
                    BoardSNBarcode.InsertBoardPassFailStatus(txtSN.Text.Trim, 11, "F", Side, DefectID, 0, ViewState("user"), Location.ToUpper, 0, Comments, "QA", ddlShift.SelectedItem.Text)
                End If
            Next
            Response.Redirect("Success.aspx?ID=" & ViewState("user") & "^" & "frmQAScanSn.aspx", False)
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub


    Protected Sub RBlstTB_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RBLstTB.SelectedIndexChanged
        If IsPostBack Then
            Select Case RBLstTB.SelectedValue
                Case "P"
                    ViewState("TB") = "P"
                Case "F"
                    ViewState("TB") = "F"

                Case "N/A"
                    ViewState("TB") = "N/A"
                Case Else
                    ViewState("TB") = "N/A"
            End Select


        End If
    End Sub


   



    Protected Sub LnkB_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LnkB.Click

        Response.Redirect("ShowSNBoardDefect.aspx?ID=" & txtSN.Text.Trim, False)


    End Sub

    'Protected Sub Page_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad
    '    Loadme()
    'End Sub

    Protected Sub RBLstT_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RBLstT.SelectedIndexChanged

        If IsPostBack Then


            Select Case RBLstT.SelectedValue
                Case "P"
                    ViewState("T") = "P"
                Case "F"
                    ViewState("T") = "F"

                Case "N/A"
                    ViewState("T") = "N/A"
                Case Else
                    ViewState("T") = "N/A"
            End Select
        End If
     
    End Sub

    Protected Sub RBLstB_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RBLstB.SelectedIndexChanged
        If IsPostBack Then



            Select Case RBLstB.SelectedValue
                Case "P"
                    ViewState("B") = "P"
                Case "F"
                    ViewState("B") = "F"

                Case "N/A"
                    ViewState("B") = "N/A"
                Case Else
                    ViewState("B") = "N/A"
            End Select
        End If
    End Sub

    Protected Sub Page_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("frmSerializedBoardDashBoard.aspx", False)
    End Sub
End Class
