Imports ExpertChart
Imports System.data
Imports System.Drawing

Partial Class RptTestingWeeklyPick
    Inherits System.Web.UI.Page

    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
                ViewState("Sdate") = Calendar1.SelectedDate.ToShortDateString
            Else
                LblStart.Text = Date.Now.ToShortDateString
                ViewState("Sdate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
                ViewState("Edate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEnd.Text = Date.Now.ToShortDateString
                ViewState("Edate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            ViewState("Edate") = Date.Now.ToShortDateString
            ViewState("Sdate") = Date.Now.ToShortDateString
          
            Dim dsTestType As New System.Data.DataSet
            dsTestType = TestingBD.GetTestingType1()
            ddlTestType.DataSource = dsTestType.Tables(0)
            ddlTestType.DataValueField = "ProcessID"
            ddlTestType.DataTextField = "TestType"
            ddlTestType.DataBind()


            RequiredFieldValidator1.Enabled = False

            RequiredFieldValidator3.Enabled = False



            lblGiven.Visible = False
            txtGiven.Visible = False

        End If

    End Sub


    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click


        If DateDiff(DateInterval.Day, CType(ViewState("Sdate"), Date), CType(ViewState("Edate"), Date)) < 0 Then
            lblErr.Text = "Please End date can't be eralier than Start Date!"
            Exit Sub


        End If



        If IsPostBack Then





            gvTestingSummaryWO.DataSource = Nothing
            gvTestingSummaryWO.DataBind()
            gvTestingSummaryAssy.DataSource = Nothing
            gvTestingSummaryAssy.DataBind()

            Dim Given As String
            If txtGiven.Text.Trim Is Nothing Then
                Given = ""
            Else
                Given = txtGiven.Text.Trim
            End If

            Select Case RBList.SelectedValue
                Case 1 'daily

                    Select Case ddlRepType.SelectedValue
                        Case 2 'byWO

                            Try
                                Dim dsTestingSummary As DataSet
                                dsTestingSummary = TestingBD.GetDailyTestDataSummary(LblStart.Text, lblEnd.Text, ddlRepType.SelectedItem.Text, ddlTestType.SelectedValue, "", "")
                                ViewState("TestingSummaryWO") = dsTestingSummary.Tables(0)
                                Dim dt As System.Data.DataTable
                                dt = dsTestingSummary.Tables(0)
                                gvTestingSummaryWO.DataSource = dsTestingSummary.Tables(0)
                                gvTestingSummaryWO.DataBind()
                            Catch ex As Exception
                                Session("Exception") = ex
                                Response.Redirect("ErrorPage.aspx", False)
                            End Try



                        Case 1 'byAssy
                            Try
                                Dim dsTestingSummary As DataSet
                                dsTestingSummary = TestingBD.GetDailyTestDataSummary(LblStart.Text, lblEnd.Text, ddlRepType.SelectedItem.Text, ddlTestType.SelectedValue, "", "")
                                ViewState("TestingSummaryAssy") = dsTestingSummary.Tables(0)
                                Dim dt As System.Data.DataTable
                                dt = dsTestingSummary.Tables(0)
                                gvTestingSummaryAssy.DataSource = dsTestingSummary.Tables(0)
                                gvTestingSummaryAssy.DataBind()
                            Catch ex As Exception
                                Session("Exception") = ex
                                Response.Redirect("ErrorPage.aspx", False)
                            End Try





                        Case 3 'GivenWO
                            Try
                                Dim dsTestingSummary As DataSet
                                dsTestingSummary = TestingBD.GetDailyTestDataSummary(LblStart.Text, lblEnd.Text, ddlRepType.SelectedItem.Text, ddlTestType.SelectedValue, Given, "")
                                ViewState("TestingSummaryWO") = dsTestingSummary.Tables(0)
                                Dim dt As System.Data.DataTable
                                dt = dsTestingSummary.Tables(0)
                                gvTestingSummaryWO.DataSource = dsTestingSummary.Tables(0)
                                gvTestingSummaryWO.DataBind()
                            Catch ex As Exception
                                Session("Exception") = ex
                                Response.Redirect("ErrorPage.aspx", False)
                            End Try



                        Case 4 'givenAssy'GivenWO


                            Try
                                Dim dsTestingSummary As DataSet
                                dsTestingSummary = TestingBD.GetDailyTestDataSummary(LblStart.Text, lblEnd.Text, ddlRepType.SelectedItem.Text, ddlTestType.SelectedValue, "", Given)
                                ViewState("TestingSummaryAssy") = dsTestingSummary.Tables(0)
                                Dim dt As System.Data.DataTable
                                dt = dsTestingSummary.Tables(0)
                                gvTestingSummaryAssy.DataSource = dsTestingSummary.Tables(0)
                                gvTestingSummaryAssy.DataBind()
                            Catch ex As Exception
                                Session("Exception") = ex
                                Response.Redirect("ErrorPage.aspx", False)
                            End Try
                    End Select

                Case 2 'weekly
                    Select Case ddlRepType.SelectedValue


                        Case 1
                            Response.Redirect("RptTestingWeeklyAssy.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 2
                            Response.Redirect("RptTestingWeeklyWO.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 3
                            Response.Redirect("RptTestingWeeklyWO.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 4
                            Response.Redirect("RptTestingWeeklyAssy.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                    End Select
                Case 3 'monthly
                    Select Case ddlRepType.SelectedValue
                        Case 1
                            Response.Write(ddlRepType.SelectedItem.Text)


                            Response.Redirect("RptTestingMonthlyAssy.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 2
                            Response.Write(ddlRepType.SelectedItem.Text)
                            Response.Redirect("RptTestingMonthlyWO.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 3
                            Response.Write(ddlRepType.SelectedItem.Text)
                            Response.Redirect("RptTestingMonthlyWO.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                        Case 4
                            Response.Write(ddlRepType.SelectedItem.Text)
                            Response.Redirect("RptTestingMonthlyAssy.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ddlTestType.SelectedValue.ToString & "&Test=" & ddlTestType.SelectedItem.ToString & "&Given=" & Given, False)
                    End Select
            End Select
        End If
    End Sub

    Protected Sub ddlRepType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRepType.SelectedIndexChanged
        If IsPostBack Then

            If ddlRepType.SelectedValue = 3 Then
                RequiredFieldValidator1.Enabled = True


                lblGiven.Visible = True
                lblGiven.Text = "Given WO#"
                txtGiven.Visible = True
                txtGiven.Text = ""
                RequiredFieldValidator3.Enabled = True
            ElseIf ddlRepType.SelectedValue = 4 Then

                RequiredFieldValidator1.Enabled = True
               
                lblGiven.Visible = True
                lblGiven.Text = "Given Assembly#"
                txtGiven.Visible = True
                txtGiven.Text = ""
                RequiredFieldValidator3.Enabled = True
            Else
                RequiredFieldValidator1.Enabled = False

                lblGiven.Text = ""
                lblGiven.Visible = False
                txtGiven.Visible = False
                txtGiven.Text = ""
                RequiredFieldValidator3.Enabled = False
            End If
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
    Protected Sub gvTestingSummaryAssy_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTestingSummaryAssy.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim BtnLink As System.Web.UI.WebControls.HyperLink
            BtnLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            Dim Process As String = e.Row.DataItem("TestType")
            Dim ProcessID As Integer = CType(e.Row.DataItem("ProcessID"), Integer)
            Dim AssyNO As String = e.Row.DataItem("AssemblyNO")
            BtnLink.NavigateUrl = "RptTestingAssy.aspx?AssyNO=" & AssyNO & "&Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ProcessID _
            & "&Process=" & Process
        End If
    End Sub

    Protected Sub gvTestingSummaryWO_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTestingSummaryWO.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim BtnLink As System.Web.UI.WebControls.LinkButton
            BtnLink = CType(e.Row.FindControl("LinkButton1"), System.Web.UI.WebControls.LinkButton)
            Dim myWo As String = e.Row.DataItem("WO")
            Dim Customer As String = e.Row.DataItem("CustomerName")
            Dim Assy As String = e.Row.DataItem("AssemblyNO")
            Dim Qty As String = e.Row.DataItem("KitQty")
            Dim Process As String = e.Row.DataItem("TestType")
            Dim ProcessID As Integer = CType(e.Row.DataItem("ProcessID"), Integer)
            BtnLink.PostBackUrl = "RptTestDaily.aspx?WO=" & myWo & "&Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&ProcessID=" & ProcessID _
            & "&Cust=" & Customer & "&Assy=" & Assy & "&Qty=" & Qty & "&Process=" & Process
        End If
    End Sub
    Protected Sub gvTestingSummaryWO_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvTestingSummaryWO.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("TestingSummaryWO"), System.Data.DataTable)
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
            gvTestingSummaryWO.DataSource = dataView
            gvTestingSummaryWO.DataBind()
        End If
    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub

   

   

   
    Protected Sub gvTestingSummaryAssy_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvTestingSummaryAssy.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("TestingSummaryAssy"), System.Data.DataTable)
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
            gvTestingSummaryAssy.DataSource = dataView
            gvTestingSummaryAssy.DataBind()
        End If
    End Sub
End Class
