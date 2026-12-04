
Partial Class RPT1stArticle
    Inherits System.Web.UI.Page

    Dim dsFirstArticalLong As New System.Data.DataSet

    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Sdate") = Calendar1.SelectedDate.ToShortDateString
            Else
                LblStart.Text = Date.Now.ToShortDateString
                Session("Sdate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Edate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEnd.Text = Date.Now.ToShortDateString
                Session("Edate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("Edate") = Date.Now.ToShortDateString

            txtWO.Enabled = False
            txtWO.Visible = False
            Text1.Visible = False
            RequiredFieldValidator1.Enabled = False
            TxtMessage.Value = "Select Start Date and End Date"

        End If

        


    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then

            Try



                If RadioButtonList1.SelectedIndex = 0 Then

                    ' RequiredFieldValidator1.Enabled = False
                    dsFirstArticalLong = FirstArticleDB.ds1stArticleByTimeRange(LblStart.Text, lblEnd.Text)
                    ' ViewState("FQALOG") = dsFirstArticalLong
                    Dim dt As System.Data.DataTable
                    dt = dsFirstArticalLong.Tables(0)
                    gvFirstArticleLOG.DataSource = dsFirstArticalLong.Tables(0)
                    gvFirstArticleLOG.DataBind()

                Else
                    ' RequiredFieldValidator1.Enabled = True
                    Response.Redirect("RptFirstArticalRpt.aspx?WO=" & txtWO.Text.Trim & "&SDate=" & Date.Now.AddDays(-365).ToShortDateString & "&EDate=" & Date.Now.ToShortDateString, False)

                End If

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If

    End Sub

    'Protected Sub gvFQALOG_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvFirstArticleLOG.RowCommand
    '    Dim drwCurrentRow As System.Data.DataRow
    '    Dim dsFQALOGSession As System.Data.DataSet

    '    If e.CommandName = "Select" Then

    '        '  Dim wo As String
    '        Dim id As Integer

    '        dsFQALOGSession = CType(ViewState("FQALOG"), System.Data.DataSet)

    '        id = Convert.ToInt32(e.CommandArgument)
    '        drwCurrentRow = dsFQALOGSession.Tables(0).Rows(id) ''.Item("FQAdataID")
    '        'id = drwCurrentRow.Item(0)
    '        Response.Redirect("RptFQA.aspx?ID=" & drwCurrentRow.Item("FQAdataID"))
    '        '  Response.Write(drwCurrentRow.Item("FQAdataID"))

    '        ' Response.Write(id)

    '    End If
    'End Sub

    Protected Sub gvFQALOG_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFirstArticleLOG.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink

            Dim myWo As String = e.Row.DataItem("WO")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myQty As Integer = e.Row.DataItem("KitQty")
            Dim Sdate As String = Session("Sdate")
            Dim Edate As String = Session("Edate")
            '  Dim Mylabel As System.Web.UI.WebControls.Label
            '  Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
            '  Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "RptFirstArticalRpt.aspx?WO=" & myWo & "&SDate=" & Sdate & "&EDate=" & Edate
        End If

    End Sub






    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    

    Protected Sub RadioButtonList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RadioButtonList1.SelectedIndexChanged


        If RadioButtonList1.SelectedIndex = 0 Then
            txtWO.Enabled = False
            txtWO.Visible = False
            Text1.Visible = False
            RequiredFieldValidator1.Enabled = False
            TxtMessage.Value = "Select Start Date and End Date"

        Else

            txtWO.Enabled = True
            txtWO.Visible = True
            Text1.Visible = True
            RequiredFieldValidator1.Enabled = True
            TxtMessage.Value = "Enter WO#, then click go"

        End If

    End Sub
End Class
