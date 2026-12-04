
Partial Class QCWoRptSummary
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Sdate As String = Session("SDate")

        Dim Edate As String = Session("EDate")
        Dim ProcessID As Integer = Session("ProcessID")

        lblStart.Text = Sdate

        lblEnd.Text = Edate
        lblCheckPoint.Text = Session("Process") & " Summary Report With Wo#"
       
        Image1.ImageUrl = "BarChartInGivenTimeRange.aspx?BarID=" & Sdate & "^" & Edate & "^" & ProcessID & "^"

        Dim dsQualitySummary As System.Data.DataSet
        dsQualitySummary = RPT.GetSummaryDataByTimeRangeProcess(Session("SDate"), Session("EDate"), ProcessID)
        Dim MydataTable As System.Data.DataTable = dsQualitySummary.Tables(0)
        Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)
        ViewState("dsQualitySummary") = dsQualitySummary.Tables(0)

        gvQualiySummary.DataSource = dataView
        gvQualiySummary.DataBind()
    End Sub
    Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
        End If

        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            If e.Row.RowState = DataControlRowState.Normal Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
            ElseIf e.Row.RowState = DataControlRowState.Alternate Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
            End If
        End If


        'WO PassQty FailQty Month QcCheckPint ProcessID AssemblyNO CustomerName KitQty 
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myProcessID As String = e.Row.DataItem("ProcessID")



            Dim myWo As String = e.Row.DataItem("WO")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myQty As Integer = e.Row.DataItem("KitQty")
            Dim myControlStation As String = e.Row.DataItem("Control Point")
            Dim myPqty As Integer = e.Row.DataItem("Pass Qty")
            Dim myFQty As Integer = e.Row.DataItem("Failed Qty")
            Dim myCust As String = e.Row.DataItem("CustomerName")
            Dim mySDate As String = Session("Sdate")
            Dim myEDate As String = Session("EDate")



            'Dim Mylabel As System.Web.UI.WebControls.Label
            'Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
            'Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            ' If myFQty > 0 Then
            '   myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"
            ' End If


            myLink.NavigateUrl = "QRpt1.aspx?ProcessID=" & myProcessID & "&WO=" & myWo & "&Assy=" & myAssyNo & "&Qty=" & myQty & "&Station=" & myControlStation & "&Pqty=" & myPqty & "&FQty=" & myFQty & "&Cust=" & myCust & "&SDate=" & mySDate & "&EDate=" & myEDate

        End If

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

    Protected Sub gvCustomerList_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvQualiySummary.PageIndexChanging
        gvQualiySummary.DataSource = CType(ViewState("dsQualitySummary"), System.Data.DataTable)
        gvQualiySummary.PageIndex = e.NewPageIndex
        gvQualiySummary.DataBind()
    End Sub





    Protected Sub gvCustomerList_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvQualiySummary.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("dsQualitySummary"), System.Data.DataTable)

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

            gvQualiySummary.DataSource = dataView

            gvQualiySummary.DataBind()

        End If


    End Sub
End Class
