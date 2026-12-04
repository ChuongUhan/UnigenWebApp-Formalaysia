
Partial Class FQClog
    Inherits System.Web.UI.Page
    Dim mydata As New System.Data.DataSet



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                lblKitQty.Text = Session("KitQty")
                lblAssy.Text = Session("Assy")
                lblCustomer.Text = Session("Customer")
                lblWO.Text = Session("WO")
                lblUser.Text = Session("User")
                lblSupervisor.Text = Session("Supervisor")




                Dim dsReceivingFrom As System.Data.DataSet

                dsReceivingFrom = FQAData.GetProcessStation1


                ddlReceivingFrom.DataSource = dsReceivingFrom.Tables("ProcessStation1")
                ddlReceivingFrom.DataValueField = "ProcessID"
                ddlReceivingFrom.DataTextField = "ProcessName"
                ddlReceivingFrom.DataBind()


                

                Dim dsQAQty As System.Data.DataSet
                dsQAQty = FQAData.GetFQAAcceptQty(Session("WO"), 12)

                If dsQAQty.Tables(0).Rows.Count = 1 Then
                    lblTotalReceived.Text = dsQAQty.Tables(0).Rows(0).Item(0).ToString
                Else
                    lblTotalReceived.Text = 0

                End If


                Dim dsLine As System.Data.DataSet
                dsLine = QCData.GetSMTLine()
                ddlLine.DataSource = dsLine.Tables("SMTLine")
                ddlLine.DataValueField = "StationID"
                ddlLine.DataTextField = "lName"
                ddlLine.DataBind()




                lblDate.Text = Date.Now.ToShortDateString
                ViewState("UserGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString
                Session("UserGuideID") = ViewState("UserGuideID")



                ' ''QCData.GetDefectDescByCheckpoint(4)
                mydata = QCData.GetQCDetail
                GvDefecDetail.DataSource = mydata.Tables("EmptQCDetail")
                GvDefecDetail.DataBind()
                Session("QcDataSet") = mydata



            Catch ex As Exception

                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub




    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then
            Try
                Dim ReworkQty As Integer
                If txtReworkQty.Text.Trim = "" Then
                    ReworkQty = 0
                Else
                    ReworkQty = CType(txtReworkQty.Text, Integer)
                End If
                Dim ReceivedQty As Integer
                If txtReceivedQty.Text.Trim = "" Then
                    txtReceivedQty.Text = 0
                Else
                    ReceivedQty = CType(txtReceivedQty.Text, Integer)
                End If

                Dim RejectedQty As Integer
                If txtRejectedQty.Text.Trim = "" Then
                    RejectedQty = 0
                Else
                    RejectedQty = CType(txtRejectedQty.Text, Integer)
                End If

                Dim AQLQty As Integer

                If txtAQLQty.Text.Trim = "" Then
                    AQLQty = 0
                Else
                    AQLQty = CType(txtAQLQty.Text, Integer)
                End If
                Dim AQLAcceptQty As Integer
                If txtAQLAcceptQty.Text.Trim = "" Then
                    AQLAcceptQty = 0
                Else
                    AQLAcceptQty = CType(txtAQLAcceptQty.Text, Integer)
                End If
                Dim AQLRejectedQty As Integer
                If txtAQLRejectedQty.Text.Trim = "" Then
                    AQLRejectedQty = 0
                Else
                    AQLRejectedQty = CType(txtAQLRejectedQty.Text, Integer)
                End If
                Dim SPDtestQty As Integer


                If txtSPDtestQty.Text.Trim = "" Then
                    SPDtestQty = 0
                Else
                    SPDtestQty = CType(txtSPDtestQty.Text, Integer)
                End If

                Dim SPDRejectQty As Integer

                If txtSPDRejectQty.Text.Trim = "" Then
                    SPDRejectQty = 0
                Else
                    SPDRejectQty = CType(txtSPDRejectQty.Text, Integer)
                End If

                If ddlRework.SelectedIndex = 1 Then
                Else
                    lblReworkLotID.Text = ""
                End If

                Dim Deviation As String
                If txtDev.Text = "" Then
                    Deviation = ""

                Else
                    Deviation = txtDev.Text.Trim

                End If

                If txtAQLAcceptQty.Text = "" Then
                    txtAQLAcceptQty.Text = 0
                End If

                If txtAQLRejectedQty.Text.Trim = "" Then
                    txtAQLRejectedQty.Text = 0
                End If

                If txtAQLAcceptQty.Text.Trim = "" Then
                    txtAQLAcceptQty.Text = 0
                End If

                If txtReworkQty.Text.Trim = "" Then
                    txtReworkQty.Text = 0
                End If

                If txtReceivedQty.Text.Trim = "" Then
                    txtReceivedQty.Text = 0
                End If


                If txtSPDRejectQty.Text.Trim = "" Then
                    txtSPDRejectQty.Text = 0
                End If
                If txtRejectedQty.Text.Trim = "" Then
                    txtRejectedQty.Text = 0
                End If

                If CType(lblTotalReceived.Text, Integer) + CType(ReceivedQty, Integer) > CType(lblKitQty.Text, Integer) Then
                    lblError.Text = "Total Received Qty  + Receiving Qty is greater than Kit's Qty! Please call your Supervisor!"
                    lblError.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If


                If CType(SPDRejectQty, Integer) > CType(SPDtestQty, Integer) Then
                    lblError.Text = "Test Reject Qty can't be greater than Test Qty!"
                    lblError.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If




                If CType(RejectedQty, Integer) > CType(ReceivedQty, Integer) Then
                    lblError.Text = "Total rejected Qty Can't be greater than Received Qty!"
                    lblError.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                'If CType(txtAQLAcceptQty.Text.Trim, Integer) > CType(txtAQLQty.Text.Trim, Integer) Then
                '    lblError.Text = "AQL Accept Qty can't be greater than AQL Qty!"
                '    lblError.ForeColor = Drawing.Color.Red
                '    Exit Sub
                'End If

                Dim Status As String = "NONE"
                Select Case RadioButtonList1.SelectedValue
                    Case 0
                        Status = "NONE"
                    Case 1
                        Status = "Accept"
                    Case 2
                        Status = "Reject"
                End Select


                'If CType(txtAQLRejectedQty.Text.Trim, Integer) + CType(txtAQLAcceptQty.Text.Trim, Integer) > CType(txtAQLRejectedQty.Text.Trim, Integer) + CType(txtSPDRejectQty.Text.Trim, Integer) Then
                '    lblError.Text = "AQL Rejected Qty + AQL Accept Qty can't be greater than AQL Qty!"
                '    lblError.ForeColor = Drawing.Color.Red
                '    Exit Sub
                'End If
                Dim LocCnt As Integer = 0


                For Each row As GridViewRow In GvDefecDetail.Rows
                    Dim Side As String
                    Dim Location As String
                    Dim rowcnt As Integer
                    Dim Comments As String
                    Dim Count As String
                    Dim DefectCount As Integer
                    Dim DefectID As Integer
                    Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                    Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                    Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                    Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If Count = "" Then
                        DefectCount = 0
                    Else
                        DefectCount = CType(Count, Integer)
                    End If
                    If Location <> "" And DefectCount = 0 Then
                        lblError.Text = "Defect Count has to be inputed!"
                        lblError.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    If Location = "" And DefectCount > 0 Then
                        lblError.Text = "Defected location has to be inputed at row of " & rowcnt
                        lblError.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    If Location <> "" And DefectCount > 0 And DefectID = 49 Then
                        lblError.Text = "Please Select Defect Description for " & Location
                        lblError.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    If Location <> "" And DefectCount > 0 And DefectID <> 49 And Side = "" Then
                        lblError.Text = "Please select PCB side at row of " & rowcnt
                        lblError.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    If Not InStr(Location, " ") = 0 Then
                        lblError.Text = "No space between characters at row of " & rowcnt
                        lblError.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If

                    If Location <> "" Then
                        LocCnt += 1
                    End If

                    rowcnt += 1
                Next

                If LocCnt = 0 And RejectedQty > 0 Then
                    lblError.Text = "Please Provide Reject Reason/Location/Defect/comments !"
                    lblError.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If




                For Each row As GridViewRow In GvDefecDetail.Rows
                    Dim Side As String
                    Dim Location As String
                    Dim Comments As String
                    Dim Count As String
                    Dim DefectCount As Integer
                    Dim DefectID As Integer
                    Dim TestOption As String
                    Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                    Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                    Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                    Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If Count = "" Then
                        DefectCount = 0
                    Else
                        DefectCount = CType(Count, Integer)
                    End If
                    'Response.Write(Testchkbx.Checked)
                    If Testchkbx.Checked = True Then
                        TestOption = "N/A"
                    Else
                        TestOption = "Applied"
                    End If
                    '  FQAData.InsertAllFQASample(lblWO.Text, lblUser.Text, ReceivedQty, RejectedQty, AQLQty, AQLAcceptQty, AQLRejectedQty, SPDtestQty, SPDRejectQty, txtNCR.Text, lblReworkLotID.Text, DefectID, Location.ToUpper, 12, DefectCount, Comments, Side, ViewState("UserGuideID"), ReworkQty, Deviation, Text1.Value.ToString, TestOption, ddlReceivingFrom.SelectedValue)
                    FQAData.InsertAllFQASample(lblWO.Text, lblUser.Text, ReceivedQty, RejectedQty, AQLQty, AQLAcceptQty, AQLRejectedQty, SPDtestQty, SPDRejectQty, txtNCR.Text, lblReworkLotID.Text, DefectID, Location.ToUpper, 11, DefectCount, Comments, Side, ViewState("UserGuideID"), ReworkQty, Deviation, Text1.Value.ToString, TestOption, ddlReceivingFrom.SelectedValue, Status, ddlLine.SelectedValue, txtKitNum.text)



                Next
                Session("Qprocess") = "FQC"
                Response.Redirect("FQClog.aspx", False)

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





End Class
