Imports System.Web.Services
Imports System.Web.Script.Services


Partial Class RptReceivinglog_Waiting_ForIQA_Check
    Inherits System.Web.UI.Page
    Dim dsReceivingRecord As New System.Data.DataSet



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dt As System.Data.DataTable
            ''dt = RPT.Get_List_IQA_Need_Check()
            dt = RPT.Get_List_IQA_Need_Check("", "")
            gvReceivinglog.DataSource = dt
            gvReceivinglog.DataBind()

            'Dim Input As String = Request.QueryString("ID")
            'Dim Myarry() As String
            'Myarry = Input.Split("^")

            'Dim SDate As String = Myarry(0)
            'Dim EDate As String = Myarry(1)

            'Try
            '    dsReceivingRecord = RPT.GetdsReceivingRecord1(SDate, EDate)

            '    Dim dt As System.Data.DataTable
            '    dt = dsReceivingRecord.Tables(0)
            '    ViewState("ReceivingRecord") = dt
            '    gvReceivinglog.DataSource = dt ' dsReceivingRecord.Tables(0)
            '    gvReceivinglog.DataBind()
            'Catch ex As Exception
            '    Session("Exception") = ex
            '    Response.Redirect("ErrorPage.aspx", False)
            'End Try

        End If
    End Sub

    'Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
    '    If IsPostBack Then
    '        Try
    '            dsReceivingRecord = RPT.GetdsReceivingRecord1(LblStart.Text, lblEnd.Text)

    '            Dim dt As System.Data.DataTable
    '            dt = dsReceivingRecord.Tables(0)
    '            ViewState("ReceivingRecord") = dt
    '            gvReceivinglog.DataSource = dt ' dsReceivingRecord.Tables(0)
    '            gvReceivinglog.DataBind()
    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try
    '    End If
    'End Sub

    Protected Sub gvReceivinglog_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReceivinglog.RowCommand
        If e.CommandName = "Select" Then
            If IsPostBack Then
                Dim id As Integer
                '     TableReceivingRecordSession = CType(ViewState("ReceivingRecord"), System.Data.DataTable)

                id = Convert.ToInt32(e.CommandArgument)

                Dim Currentrow As GridViewRow = gvReceivinglog.Rows(id)
                Dim Hidden As HtmlControls.HtmlInputHidden = CType(Currentrow.FindControl("Hidden1"), HtmlControls.HtmlInputHidden)
                Response.Write(Hidden.Value)
                Response.Redirect("ReceivingDetailView.aspx?ReceivingID=" & Hidden.Value, False)

                '    drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
                'id = drwCurrentRow.Item(0)
                ' Response.Redirect("RptFQA.aspx?ID=" & drwCurrentRow.Item("ReceivingID"))
                'Dim dsReceivingDetail As System.Data.DataSet
                'dsReceivingDetail = RPT.GetdsReceivingRecordDetail(drwCurrentRow.Item(Hidden.Value))

                'GridView1.DataSource = dsReceivingDetail.Tables(0)
                'GridView1.DataBind()
            End If
        End If
    End Sub

    Protected Sub gvReceivinglog_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReceivinglog.RowDataBound
        'If Not e.Row.RowType = DataControlRowType.Footer _
        '   And Not e.Row.RowType = DataControlRowType.Header _
        '   And Not e.Row.RowType = DataControlRowType.Pager Then
        '    e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
        'End If

        'If Not e.Row.RowType = DataControlRowType.Footer _
        '   And Not e.Row.RowType = DataControlRowType.Header _
        '   And Not e.Row.RowType = DataControlRowType.Pager Then
        '    If e.Row.RowState = DataControlRowState.Normal Then
        '        e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
        '    ElseIf e.Row.RowState = DataControlRowState.Alternate Then
        '        e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
        '    End If
        'End If

        'If e.Row.RowType = DataControlRowType.DataRow Then

        '    Dim myLink As New System.Web.UI.WebControls.HyperLink
        '    myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
        '    'If Not e.Row.DataItem("NCR") Is DBNull.Value Then
        '    '    Dim NCR As String = e.Row.DataItem("NCR")
        '    '    myLink.NavigateUrl = "http://192.168.1.241/intranet/DCC/ncr/ncrform.cfm?ncrno=" & NCR
        '    'End If



        '    Dim PFLabel As System.Web.UI.WebControls.Label
        '    PFLabel = CType(e.Row.FindControl("Label1"), System.Web.UI.WebControls.Label)
        '    If PFLabel.Text.Trim.ToUpper = "P" Then
        '        '  PFLabel.BackColor = Drawing.Color.Green
        '        e.Row.Cells(11).BackColor = Drawing.Color.Green
        '    Else
        '        PFLabel.BackColor = Drawing.Color.Red
        '        ' e.Row.Cells(5).BackColor = Drawing.Color.Red
        '        e.Row.Cells(11).BackColor = Drawing.Color.Red
        '    End If

        'End If





    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub


    Private Function ConvertSortDirectionToSql(ByVal sortDirection As SortDirection) As String
        Dim newSortDirection As String = String.Empty
        Select Case (sortDirection)
            Case sortDirection.Ascending
                newSortDirection = "ASC"
            Case sortDirection.Descending
                newSortDirection = "DESC"
        End Select
        Return newSortDirection
    End Function

    Protected Sub gvWeeklySummaryTotal_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReceivinglog.PageIndexChanging
        gvReceivinglog.DataSource = CType(ViewState("ReceivingRecord"), System.Data.DataTable)
        gvReceivinglog.PageIndex = e.NewPageIndex
        gvReceivinglog.DataBind()
    End Sub





    Protected Sub gvWeeklySummaryTotal_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvReceivinglog.Sorting
        If IsPostBack Then
            Dim MydataTable As System.Data.DataTable = CType(ViewState("ReceivingRecord"), System.Data.DataTable)
            Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)
            If ViewState("SortDirection") = SortDirection.Ascending Then
                e.SortDirection = SortDirection.Descending
                ViewState("SortDirection") = e.SortDirection
                dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)
            Else
                e.SortDirection = SortDirection.Ascending
                ViewState("SortDirection") = e.SortDirection
                dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)
            End If
            gvReceivinglog.DataSource = dataView
            gvReceivinglog.DataBind()
        End If
    End Sub

    Protected Sub btn_Search_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Search.Click
        Dim dt As System.Data.DataTable
        ''dt = RPT.Get_List_IQA_Need_Check()
        Dim Start_Time As String
        Dim End_Time As String
        Start_Time = ""
        End_Time = ""
        dt = RPT.Get_List_IQA_Need_Check(Start_Time, End_Time)
        gvReceivinglog.DataSource = dt
        gvReceivinglog.DataBind()
        'Try

        'Catch ex As Exception

        'End Try

    End Sub


    Public Function Test() As String

        Return "{""Cotent"":""Hunter Test""}"
    End Function


    Protected Sub btn_test_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_test.Click
        Dim test_txt As String
        test_txt = Test()
        lbl_test_content.Text = test_txt
    End Sub
End Class
