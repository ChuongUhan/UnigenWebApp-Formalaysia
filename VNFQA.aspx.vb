
Partial Class VNFQA
    Inherits System.Web.UI.Page
    Dim mydata As New System.Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Label2.Text = Date.Now.ToShortDateString

        lblErr.Text = ""
        If Not IsPostBack Then
            Try




                lblQty.Text = Session("KitQty")
                lblAssy.Text = Session("Assy")
                lblCustomer.Text = Session("Customer")
                lblUser.Text = Session("User")
                lblWO.Text = Session("WO")
                lblSupervisor.Text = Session("Supervisor")
                lblPCBSide.Text = Session("PCBSide")


                ViewState("UserGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString
                Session("UserGuideID") = ViewState("UserGuideID")
                ''
                Dim InspectedQty As Integer

                InspectedQty = QCData.GetQcInspectTotalByWOwSideProcess(Session("WO"), Session("PCBSide"), 11)
                lblInspectedQty.Text = InspectedQty


                ' QCData.GetDefectDescByCheckpoint(1)

                mydata = QCData.GetQCDetail
                GvDefecDetail.DataSource = mydata.Tables("EmptQCDetail")
                GvDefecDetail.DataBind()
                Session("QcDataSet") = mydata

                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()




            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        If IsPostBack Then

            Try
                Dim rowcnt As Integer = 1
                Dim SumDefect As Integer = 0
                Dim PassQty As Integer
                Dim FailQty As Integer
                lblErr.Text = ""




                If txtPassQty.Text.Trim = "" Then
                    PassQty = 0
                Else
                    PassQty = CType(txtPassQty.Text.Trim, Integer)
                End If

                If txtFailQty.Text.Trim = "" Then
                    FailQty = 0
                Else
                    FailQty = CType(txtFailQty.Text.Trim, Integer)
                End If

                If FailQty = 0 And PassQty = 0 Then
                    lblErr.Text = "Pass Qty and Failed Qty can not both be Zero!"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                Dim InspectedQty As Integer

                InspectedQty = QCData.GetQcInspectTotalByWOwSideProcess(Session("WO"), Session("PCBSide"), 11)
                lblInspectedQty.Text = InspectedQty

                For Each row As GridViewRow In GvDefecDetail.Rows

                    Dim Location As String
                    '  Dim PK As Integer
                    Dim Comments As String
                    Dim Count As String
                    Dim DefectCount As Integer
                    Dim DefectID As Integer
                    'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
                    Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)

                    Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                    Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If Count = "" Then
                        DefectCount = 0
                    Else
                        DefectCount = CType(Count, Integer)
                    End If

                    SumDefect = SumDefect + DefectCount

                    If Location <> "" And DefectCount = 0 Then
                        lblErr.Text = "Defect Count has to be inputed!"
                        lblErr.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    If Location = "" And DefectCount > 0 Then
                        lblErr.Text = "Defected location has to be inputed at row of " & rowcnt
                        lblErr.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If

                    If Location <> "" And DefectCount > 0 And DefectID = 49 Then
                        lblErr.Text = "Please Select Defect Description for " & Location
                        lblErr.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If



                    'If Location <> "" And DefectCount > 0 And DefectID <> 49 And Side = "" Then
                    '    lblErr.Text = "Please select PCB side at row of " & rowcnt
                    '    lblErr.ForeColor = Drawing.Color.Red
                    '    Exit Sub
                    'End If


                    If Not InStr(Location, " ") = 0 Then
                        lblErr.Text = "No space between characters at row of " & rowcnt
                        lblErr.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If



                    If Not InStr(Location, ",") = 0 Then
                        lblErr.Text = "No more than one location at the row of " & rowcnt
                        lblErr.ForeColor = Drawing.Color.Red
                        Exit Sub
                    End If
                    rowcnt += 1
                Next

                If FailQty > 0 And SumDefect = 0 Then
                    lblErr.Text = "Missing Defect Locations for " & FailQty & " Rejected Boards"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If


                If FailQty > SumDefect Then
                    lblErr.Text = "Defected Locations are Less than Rejected Borads!"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If



                If FailQty = 0 And SumDefect > 0 Then
                    lblErr.Text = "How many rejected board have defects?"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                If CType(txtPassQty.Text, Integer) + CType(txtFailQty.Text, Integer) + CType(lblInspectedQty.Text, Integer) > CType(lblQty.Text, Integer) Then
                    lblErr.Text = "Total inspection Qty is greater than Kit's Qty! Please call your Supervisor!"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If









                For Each row As GridViewRow In GvDefecDetail.Rows
                    Dim Side As String
                    Dim Location As String
                    '  Dim PK As Integer
                    Dim Comments As String
                    Dim Count As String
                    Dim DefectCount As Integer
                    Dim DefectID As Integer
                    'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
                    Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)

                    Side = Session("PCBSide")
                    Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                    Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

                    If Count = "" Then
                        DefectCount = 0
                    Else
                        DefectCount = CType(Count, Integer)
                    End If
                    QCData.InsrtNewDefect1(lblWO.Text.ToUpper, PassQty, FailQty, 11, "N/A", ddlShift.SelectedItem.Text, Session("UserID"), CType(DefectID, Integer), Location.ToUpper, DefectCount, Comments.ToString.ToUpper, Side, ViewState("UserGuideID"), lblPCBSide.Text.Trim)
                Next




                'Session("CheckpointID") = 11
                'Session("CheckPoint") = "FQA"
                'Session("Shift") = ddlShift.SelectedItem.Text
                'Session("WO") = lblWO.Text



                Response.Redirect("DataHome.aspx", False)




                '   Response.Redirect("InspectionRpt.aspx", False)

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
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
