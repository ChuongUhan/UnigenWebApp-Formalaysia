Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Partial Class QC
    Inherits System.Web.UI.Page
    Dim mydata As New System.Data.DataSet
    Dim mydata1 As New System.Data.DataSet
    Dim dsMPI As New System.Data.DataSet
    'Protected WithEvents frame1 As System.Web.UI.HtmlControls.HtmlGenericControl
    'Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

    '    If IsPostBack Then

    '        Try
    '            Dim rowcnt As Integer = 1
    '            Dim SumDefect As Integer = 0
    '            Dim PassQty As Integer
    '            Dim FailQty As Integer
    '            lblErr.Text = ""
    '            lblLineErr.Text = ""
    '            lblProcessErr.Text = ""
    '            If ddlLine.SelectedValue = 12 Then

    '                lblLineErr.Text = "*"
    '                lblLineErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            Else
    '                lblLineErr.Text = ""
    '            End If


    '            If ddlProcess.SelectedValue = 99 Then

    '                lblProcessErr.Text = "*"
    '                lblProcessErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            Else
    '                lblProcessErr.Text = ""
    '            End If







    '            If txtPassQty.Text.Trim = "" Then
    '                PassQty = 0
    '            Else
    '                PassQty = CType(txtPassQty.Text.Trim, Integer)
    '            End If

    '            If txtFailQty.Text.Trim = "" Then
    '                FailQty = 0
    '            Else
    '                FailQty = CType(txtFailQty.Text.Trim, Integer)
    '            End If

    '            If FailQty = 0 And PassQty = 0 Then
    '                lblErr.Text = "Pass Qty and Failed Qty can not both be Zero!"
    '                lblErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            End If


    '            For Each row As GridViewRow In GvDefecDetail.Rows
    '                Dim Side As String
    '                Dim Location As String
    '                '  Dim PK As Integer
    '                Dim Comments As String
    '                Dim Count As String
    '                Dim DefectCount As Integer
    '                Dim DefectID As Integer
    '                'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
    '                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
    '                Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
    '                Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
    '                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                If Count = "" Then
    '                    DefectCount = 0
    '                Else
    '                    DefectCount = CType(Count, Integer)
    '                End If

    '                SumDefect = SumDefect + DefectCount

    '                If Location <> "" And DefectCount = 0 Then
    '                    lblErr.Text = "Defect Count has to be inputed!"
    '                    lblErr.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                End If
    '                If Location = "" And DefectCount > 0 Then
    '                    lblErr.Text = "Defected location has to be inputed at row of " & rowcnt
    '                    lblErr.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                End If

    '                If Location <> "" And DefectCount > 0 And DefectID = 49 Then
    '                    lblErr.Text = "Please Select Defect Description for " & Location
    '                    lblErr.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                End If



    '                If Location <> "" And DefectCount > 0 And DefectID <> 49 And Side = "" Then
    '                    lblErr.Text = "Please select PCB side at row of " & rowcnt
    '                    lblErr.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                End If


    '                If Not InStr(Location, " ") = 0 Then
    '                    lblErr.Text = "No space between characters at row of " & rowcnt
    '                    lblErr.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                End If

    '                rowcnt += 1

    '            Next


    '            If FailQty > 0 And SumDefect = 0 Then
    '                lblErr.Text = "Missing Defect Locations for " & FailQty & " Rejected Boards"
    '                lblErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            End If


    '            If FailQty > SumDefect Then
    '                lblErr.Text = "Defected Locations Less than Rejected Borads!"
    '                lblErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            End If



    '            If FailQty = 0 And SumDefect > 0 Then
    '                lblErr.Text = "Defected Locations for which Rejected board!"
    '                lblErr.ForeColor = Drawing.Color.Red
    '                Exit Sub
    '            End If



    '            For Each row As GridViewRow In GvDefecDetail.Rows
    '                Dim Side As String
    '                Dim Location As String
    '                '  Dim PK As Integer
    '                Dim Comments As String
    '                Dim Count As String
    '                Dim DefectCount As Integer
    '                Dim DefectID As Integer
    '                'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
    '                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                DefectID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
    '                Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
    '                Count = CType(CType(row.FindControl("TextBox10"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
    '                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

    '                If Count = "" Then
    '                    DefectCount = 0
    '                Else
    '                    DefectCount = CType(Count, Integer)
    '                End If
    '                QCData.InsrtNewDefect(lblWO.Text.ToUpper, PassQty, FailQty, ddlProcess.SelectedValue, ddlLine.SelectedItem.ToString, ddlShift.SelectedValue.ToString, Session("UserID"), CType(DefectID, Integer), Location.ToUpper, DefectCount, Comments.ToString.ToUpper, Side, ViewState("UserGuideID"))
    '            Next

    '            Session("Line") = ddlLine.SelectedItem.ToString
    '            Session("CheckpointID") = CType(ddlProcess.SelectedValue, Integer)
    '            Session("CheckPoint") = ddlProcess.SelectedItem.ToString
    '            Session("Shift") = ddlShift.SelectedItem.ToString
    '            Session("WO") = lblWO.Text

    '            Response.Redirect("InspectionRpt.aspx", False)

    '        Catch ex As Exception
    '            Throw ex
    '        End Try

    '    End If

    'End Sub

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    '    If Not IsPostBack Then


    '        Label2.Text = Date.Now.ToShortDateString

    '        lblErr.Text = ""
    '        If Not IsPostBack Then
    '            Try


    '                'mydata1 = QCData.GetQCDefect

    '                lblQty.Text = Session("KitQty")
    '                lblAssy.Text = Session("Assy")
    '                lblCustomer.Text = Session("Customer")
    '                lblUser.Text = Session("User")
    '                lblWO.Text = Session("WO")
    '                lblSupervisor.Text = Session("Supervisor")

    '                ViewState("UserGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString
    '                Session("UserGuideID") = ViewState("UserGuideID")
    '                ''
    '                dsMPI = AssemblyDB.dsMPIID(Session("Assy"))

    '                If dsMPI.Tables(0).Rows.Count <> 0 Then
    '                    ViewState("PMIID") = dsMPI.Tables(0).Rows(0).Item("PMIID")
    '                    ViewState("StoreDirectory") = dsMPI.Tables(0).Rows(0).Item("StoreDirectory")
    '                    ViewState("FileName") = dsMPI.Tables(0).Rows(0).Item("FileName")
    '                    ViewState("MPIReady") = True
    '                    btmMPI.Enabled = True
    '                Else
    '                    ViewState("MPIReady") = False
    '                    btmMPI.Enabled = False

    '                End If

    '                QCData.GetDefectDescByCheckpoint(1)

    '                mydata = QCData.GetQCDetail
    '                GvDefecDetail.DataSource = mydata.Tables("EmptQCDetail")
    '                GvDefecDetail.DataBind()
    '                Session("QcDataSet") = mydata

    '                Dim dsLine As System.Data.DataSet
    '                dsLine = QCData.GetSMTLine()
    '                ddlLine.DataSource = dsLine.Tables("SMTLine")
    '                ddlLine.DataValueField = "StationID"
    '                ddlLine.DataTextField = "lName"
    '                ddlLine.DataBind()




    '                Dim dsShift As System.Data.DataSet
    '                dsShift = UserLogin.SelectShift
    '                ddlShift.DataSource = dsShift.Tables("Shift")
    '                ddlShift.DataValueField = "ID"
    '                ddlShift.DataTextField = "Shift"
    '                ddlShift.DataBind()




    '                Dim dsCheckPoint As System.Data.DataSet
    '                dsCheckPoint = QCData.GetCheckpoint()

    '                ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
    '                ddlProcess.DataValueField = "CheckPointID"
    '                ddlProcess.DataTextField = "QcCheckPint"
    '                ddlProcess.DataBind()
    '            Catch ex As Exception
    '                Throw ex
    '            End Try
    '        End If
    '    End If
    'End Sub

    'Protected Sub Page_Error(ByVal sender As Object, _
    ' ByVal e As System.EventArgs) Handles Me.Error
    '    Dim ex As Exception
    '    ex = Server.GetLastError
    '    Session("Exception") = ex
    '    Response.Redirect("ErrorPage.aspx")
    'End Sub




    'Protected Sub btmMPI_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btmMPI.Click


    '    If ViewState("MPIReady") = True Then

    '        Dim StrPath As String = "http://Localhost/MPI/" & ViewState("FileName")

    '        Dim frame1 As HtmlControl = CType(Me.FindControl("frame1"), HtmlContainerControl)
    '        'frame1.Attributes("src") = "http://Localhost/MPI/773.pdf"

    '        frame1.Attributes("src") = StrPath
    '    End If








    'End Sub


   
    Protected Sub GvDefecDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvDefecDetail.RowDataBound

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
