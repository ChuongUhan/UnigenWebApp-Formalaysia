Imports System.data
Partial Class RptFQALOG
    Inherits System.Web.UI.Page

    Dim dsFQALOG As New DataSet
    Dim dsFQAQCProcess As New dataset
    Protected Sub BtnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            dsFQAQCProcess = FQAData.GetFQAQCProcess()
            RadioButtonList1.DataSource = dsFQAQCProcess.Tables(0)
            RadioButtonList1.DataTextField = "ProcessName"
            RadioButtonList1.DataValueField = "ProcessID"
            RadioButtonList1.SelectedIndex = 0
            RadioButtonList1.DataBind()
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            Try
                '  Response.Write(RadioButtonList1.SelectedValue)
                dsFQALOG = RPT.GetdsFQALog(LblStart.Text, lblEnd.Text, RadioButtonList1.SelectedValue)
                ViewState("FQALOG") = dsFQALOG
                Dim dt As System.Data.DataTable
                dt = dsFQALOG.Tables(0)
                gvFQALOG.DataSource = dsFQALOG.Tables(0)
                gvFQALOG.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub gvFQALOG_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvFQALOG.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim dsFQALOGSession As System.Data.DataSet

        If e.CommandName = "Select" Then

            '  Dim wo As String
            Dim id As Integer

            dsFQALOGSession = CType(ViewState("FQALOG"), System.Data.DataSet)

            id = Convert.ToInt32(e.CommandArgument)
            drwCurrentRow = dsFQALOGSession.Tables(0).Rows(id) ''.Item("FQAdataID")
            'id = drwCurrentRow.Item(0)
            Response.Redirect("RptFQA.aspx?ID=" & drwCurrentRow.Item("FQAdataID"))
            '  Response.Write(drwCurrentRow.Item("FQAdataID"))

            ' Response.Write(id)

        End If
    End Sub

    Protected Sub gvFQALOG_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFQALOG.RowDataBound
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




        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            'Dim myProcessID As String = e.Row.DataItem("ProcessID")
            'Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            ''  Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            'Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            'Dim myCustCode As String = e.Row.DataItem("CustomerCode")
            'Dim mySDate As String = Session("Sdate")
            'Dim myEDate As String = Session("EDate")
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            If Not e.Row.DataItem("NCRNumber") Is DBNull.Value Then
                Dim NCR As String = e.Row.DataItem("NCRNumber")


                ''   myLink.NavigateUrl = "http://192.168.1.241/intranet/DCC/ncr/ncrform.cfm?ncrno=" & NCR
            End If

         

        End If


    End Sub






    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then
            Try


                dsFQALOG = RPT.GetdsFQALogWWO(txtWo.Text, RadioButtonList1.SelectedValue)
                ViewState("FQALOG") = dsFQALOG
                Dim dt As System.Data.DataTable
                dt = dsFQALOG.Tables(0)
                gvFQALOG.DataSource = dsFQALOG.Tables(0)
                gvFQALOG.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub
End Class
