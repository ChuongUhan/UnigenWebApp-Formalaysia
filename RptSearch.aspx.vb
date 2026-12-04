
Partial Class RptRearch
    Inherits System.Web.UI.Page
    Dim dsAllYield As New System.Data.DataSet
    Dim dsAllProcessYield As New System.Data.DataSet
    Dim dsAllDefect As New System.Data.DataSet
    Dim dsProcessDefect As New System.Data.DataSet
    Dim dv As New System.Data.DataView
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            '  Session("RptType") = "Monthly Quality Detail Report"
        End If
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then

            LblStart.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Sdate") = LblStart.Text
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then


            lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Edate") = lblEnd.Text
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            dsAllYield = RPT.GetAllYieldByTime(LblStart.Text, lblEnd.Text)
            gvAllYield.DataSource = dsAllYield.Tables(0)
            gvAllYield.DataBind()


            'dsAllDefect = RPT.GetAllDefectPatternByTime(LblStart.Text, lblEnd.Text)
            'gvAllDefect.DataSource = dsAllDefect.Tables(0)
            'gvAllDefect.DataBind()



            dsAllProcessYield = RPT.GetAllProcessYieldByTime(LblStart.Text, lblEnd.Text)
            gvAllProcessYield.DataSource = dsAllProcessYield.Tables(0)
            gvAllProcessYield.DataBind()

            'dsProcessDefect = RPT.GetAllProcessDefectPatternByTime(LblStart.Text, lblEnd.Text)

            'dv = dsProcessDefect.Tables(0).DefaultView
            'GvProcessDefect.DataSource = dv
            'GvProcessDefect.DataBind()
            'Session("ProcessDefect") = dsProcessDefect

        End If
    End Sub

    Protected Sub GvProcessDefect_PageIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GvProcessDefect.PageIndexChanged

    End Sub

    Protected Sub GvProcessDefect_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GvProcessDefect.RowCommand
        If IsPostBack Then



            If e.CommandName = "Select" Then
                Dim index As Integer = CType(e.CommandArgument, Int32)
                '  Response.Write(index)
                Dim row As GridViewRow = GvProcessDefect.Rows(index)
                Dim cProcessID As TableCell = row.Cells(3)
                Dim cDefectID As TableCell = row.Cells(2)
                Dim CDefect As TableCell = row.Cells(0)
                Response.Write(CType(cDefectID.Text, Integer) & "<Br>" & CType(cProcessID.Text, Integer) & "<br>" & CDefect.Text)
            End If
        End If

    End Sub
  
    '    Protected Sub GvProcessDefect_Sorted(ByVal sender As Object, ByVal e As System.EventArgs) Handles GvProcessDefect.Sorted
    '        Dim dt As System.Data.DataTable = Session("ProcessDefect")

    'dim  dv  as DataView= new DataView(dt); 

    'dv.Sort = e.sortExpression + direction; 

    '        GvProcessDefect.DataSource = dv

    '        GvProcessDefect.DataBind()


    '    End Sub

    '    Protected Sub GvProcessDefect_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GvProcessDefect.Sorting
    '        Dim sortExpression As String = e.SortExpression


    'if (GridViewSortDirection == SortDirection.Ascending)

    '{

    'GridViewSortDirection = SortDirection.Descending;

    'SortGridView(sortExpression, DESCENDING);

    '}

    '        Else

    '{

    'GridViewSortDirection = SortDirection.Ascending;

    'SortGridView(sortExpression, ASCENDING); 

    '} 


    '    End Sub


    Public Property GridViewSortDirection() As SortDirection
        Get
            If ViewState("sortDirection") Is System.DBNull.Value Then
                ViewState("sortDirection") = SortDirection.Ascending
                Return ViewState("sortDirection")
            End If
        End Get
        Set(ByVal value As SortDirection)

            ViewState("sortDirection") = value
        End Set
    End Property

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Response.Redirect("~/test/travel.aspx")
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub
End Class
