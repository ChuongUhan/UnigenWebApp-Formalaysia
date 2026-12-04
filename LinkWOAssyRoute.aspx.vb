
Partial Class LinkWOAssyRoute
    Inherits System.Web.UI.Page


    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        'If IsPostBack Then


        Dim dsAssyRouteWo As System.Data.DataSet
        dsAssyRouteWo = AssemblyDB.dsAssyRouteLinkWO(txtWO.Text.Trim)

        If dsAssyRouteWo.Tables(0).Rows.Count > 0 Then
            btnUpdate.Enabled = True
            btnUpdate.Visible = True
        Else

            btnUpdate.Enabled = False
            btnUpdate.Visible = False
        End If

        ViewState("AssyRouteTable") = dsAssyRouteWo.Tables(0)
        GridView1.DataSource = dsAssyRouteWo.Tables(0)
        GridView1.DataBind()
        '   End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            btnUpdate.Enabled = False
            btnUpdate.Visible = False
        End If
    End Sub

  

    'Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GridView1.RowCommand
    '    ' Dim rIndex As Integer = CType(e.CommandArgument, Integer)
    '    ' Response.Write(rIndex)
    '    Dim drwCurrentRow As System.Data.DataRow
    '    Dim TableAssyRoute As System.Data.DataTable
    '    TableAssyRoute = CType(ViewState("AssyRouteTable"), System.Data.DataTable)
    '    Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '    drwCurrentRow = TableAssyRoute.Rows(ID)
    '    Dim TravellerID As String = drwCurrentRow.Item("TravellerID")
    '    ' BindGridView(TravellerID)
    '    Dim NewWindow As String = "window.open('UpdateAssemblyTravellerDoc.aspx?TravellerID=" & TravellerID & "','_blank','width=800, height=600,location=1, resizable=1, scrollbars=1, toolbar=0');"
    '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "nothing", NewWindow, True)
    'End Sub

 


    Protected Sub btnUpdate_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If IsPostBack Then
            ViewState("CheckSelect") = False
            For Each grdRow As GridViewRow In GridView1.Rows
                Dim htmlRdo As New HtmlInputRadioButton
                htmlRdo = DirectCast(grdRow.FindControl("grdRdo"), HtmlInputRadioButton)
                If htmlRdo.Checked = True Then
                    ViewState("CheckSelect") = True
                    ' Do Something
                    Dim TravellerID As String = grdRow.Cells(4).Text
                    AssemblyDB.updateWoTravellerLink(TravellerID, txtWO.Text.Trim)
                    Response.Redirect("LinkWOAssyRoute.aspx", False)
                Else
                    'Do something else
                End If
            Next
            If ViewState("CheckSelect") = False Then
                ScriptManager.RegisterClientScriptBlock(Me, btnUpdate.GetType, "msg", "alert('Please select a process route in order to link Wo#.!');", True)
                Exit Sub
            End If
        End If
    End Sub

    'Protected Sub GridView1_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowCreated
    '    If (e.Row.RowType = DataControlRowType.DataRow) Then
    '        e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#FF9956'")
    '        e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;")
    '    End If
    'End Sub

 

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim Btn As System.Web.UI.WebControls.Button
            Btn = CType(e.Row.FindControl("btnSideCnt"), System.Web.UI.WebControls.Button)
            Dim TravellerID As String = e.Row.DataItem("TravellerID")
            Btn.Attributes.Add("onclick", "window.open('WebPartialTraveller.aspx?TravellerID=" & TravellerID & "','_blank','width=800, height=800,location=1, resizable=1, scrollbars=1, toolbar=0');")
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class









