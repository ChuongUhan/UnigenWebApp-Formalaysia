Imports System.Data
Partial Class frmUpdateSnStatusNoDetails
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then


                Dim user As String = Request.QueryString("user")
                Dim ProcessID As String = Request.QueryString("ProcessID")
                Dim ProcessClassID As String = Request.QueryString("ProcessClassID")
                Dim ProcessName As String = Request.QueryString("ProcessName")
                Dim WO As String = Request.QueryString("WO").Trim.ToUpper
                ViewState("user") = user
                ViewState("ProcessClassID") = ProcessClassID
                ViewState("WO") = WO
                ViewState("ProcessName") = ProcessName
                ViewState("ProcessID") = ProcessID
                lblUser.Text = user
                Literal1.Text = "UPDATE SN STATUS"
                LblProcessName.Text = ViewState("ProcessName")
                lblWO.Text = ViewState("WO")

                If Not IsNothing(Cache("Station")) Then

                    txtStation.Text = Cache("Station").ToString
                End If

                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()



                If ViewState("ProcessClassID") <> 0 Then
                    Dim Mydata As DataSet
                    Mydata = QCData.GetQCDetail
                    GvDefecDetail.DataSource = Mydata.Tables("EmptQCDetail")
                    GvDefecDetail.DataBind()
                    Session("QcDataSet") = Mydata
                End If


                'Dim dsLine As System.Data.DataSet
                'dsLine = TestingBD.GetTestingType1()
                'ddlLine.DataSource = dsLine.Tables("TestingType")
                'ddlLine.DataValueField = "ProcessID"
                'ddlLine.DataTextField = "TestType"
                'ddlLine.DataBind()
            End If
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try



        If IsPostBack Then
            lblQty.Text = ""

            lblAssy.Text = ""
            lblDescription.Text = ""
            lblErr.Text = ""
            lblSN.Text = txtSN.Text
            txtSN.Focus()
            Dim dsSNAssyInfo As DataSet
            dsSNAssyInfo = BoardSNBarcode.GetdsAssyWoBySN(lblSN.Text)

            If dsSNAssyInfo.Tables(0).Rows.Count > 0 Then
                If dsSNAssyInfo.Tables(0).Rows(0)("WO").ToString.Trim.ToUpper <> ViewState("WO").ToString.Trim.ToUpper Then
                    lblErr.Text = "Invalide Serial Number For Current WO!"
                    lblErr.ForeColor = Drawing.Color.Red
                Else

                    '  lblWO.Text = dsSNAssyInfo.Tables(0).Rows(0)("WO")
                    lblAssy.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssemblyNO")
                    lblDescription.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssyDescription")
                    lblQty.Text = dsSNAssyInfo.Tables(0).Rows(0)("KitQty")
                    lblErr.ForeColor = Drawing.Color.Empty
                    lblErr.Text = ""
                End If

            Else
                lblErr.Text = "Invalide Serial Number!"
                lblErr.ForeColor = Drawing.Color.Red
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


    End Sub

    Protected Sub GvDefecDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvDefecDetail.RowDataBound



        If e.Row.RowType = DataControlRowType.DataRow Then


            Dim dsDefect As DataSet = QCData.dsProcessDefectList(ViewState("ProcessID"))
            If dsDefect.Tables(0).Rows.Count = 0 Then
                dsDefect = QCData.dsProcessDefectList(ViewState("ProcessClassID"))
            End If



            Dim ddlDefect As New System.Web.UI.WebControls.DropDownList
            ddlDefect = CType(e.Row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList)

            ddlDefect.DataSource = dsDefect.Tables(0)
            ddlDefect.DataTextField = "DefectDescription"
            ddlDefect.DataValueField = "DefectID"
            ddlDefect.DataBind()


        End If
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("frmSerializedBoardDashBoard.aspx", False)
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try

            Dim rowcnt As Integer = 1
            Dim DefectRowcnt As Integer = 0
            'Dim Browcnt As Integer = 1
            If txtSN.Text.Trim = "" Then
                lblErr.Text = "Missing Board SN!"
                txtSN.Focus()
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            For Each row As GridViewRow In GvDefecDetail.Rows

                Dim Location As String
                Dim DefectID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)


                If Location.Trim <> "" Then
                    DefectRowcnt += 1
                End If



                If Location <> "" And DefectID = 49 Then
                    lblErr.Text = "Please Select Defect Description for " & Location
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






            ViewState("Shift") = ddlShift.SelectedItem.Text
            ViewState("Station") = txtStation.Text
            ViewState("Status") = RBStatus.SelectedValue


            If RBStatus.SelectedValue = "F" And DefectRowcnt = 0 Then
                lblErr.Text = "Please specify defected Location and Defect drscrition"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If





            Dim message As String = ""
            message = BoardSNBarcode.InsertBoardPassFailStatus2(txtSN.Text.Trim, ViewState("ProcessID"), ViewState("Status"), "N/A", 0, 0, ViewState("user"), "", 0, "", txtStation.Text.ToString, ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            End If


            Dim span As New TimeSpan(0, 0, 5)

            Cache.Insert("Station", txtStation.Text.Trim, Nothing, System.Web.Caching.Cache.NoAbsoluteExpiration, span)


            For Each row As GridViewRow In GvDefecDetail.Rows
                '    Dim Side As String
                Dim Location As String
                Dim Comments As String
                Dim DefectID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                ' Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If Location.Trim <> "" Then
                    BoardSNBarcode.InsertBoardPassFailStatus(txtSN.Text.Trim, ViewState("ProcessID"), "F", "N/A", DefectID, 0, ViewState("user"), Location.ToUpper, 0, Comments, ViewState("Station"), ddlShift.SelectedItem.Text)
                End If
            Next
            Response.Redirect("frmUpdateSnStatusNoDetails.aspx?user=" & ViewState("user") & "&ProcessID=" & ViewState("ProcessID") & "&ProcessName=" & ViewState("ProcessName") & "&ProcessClassID=" & ViewState("ProcessClassID") & "&WO=" & ViewState("WO"), False)
            '  Response.Redirect("Success.aspx?ID=" & ViewState("user") & "^" & "frmQCScanSn2.aspx", False)
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

   

   
End Class
