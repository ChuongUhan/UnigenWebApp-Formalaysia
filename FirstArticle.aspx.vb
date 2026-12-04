
Partial Class FirstArticle
    Inherits System.Web.UI.Page
    Dim mdsFirstArticleKitting As System.Data.DataSet
    Dim mdsFirstArticleProcessList As System.Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Try
                lblAssy.Text = Session("Assy")

                lblKitQty.Text = Session("KitQty")


                lblCustomer.Text = Session("Customer")

                lblWO.Text = Session("WO")

                lbluser.Text = (Session("User"))

                'lblQty.Text = Session("KitQty")
                'lblAssy.Text = Session("Assy")
                'lblCustomer.Text = Session("Customer")
                'lblUser.Text = Session("User")
                'lblWO.Text = Session("WO")
                'lblSupervisor.Text = Session("Supervisor")


                ViewState("1stArticleGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString

              
                mdsFirstArticleProcessList = FirstArticleDB.dsFirstArticleProcessList
                Dim mySortedList As New SortedList()
                Dim i As Integer
                mySortedList.Add(0, "Select One")
                For i = 0 To mdsFirstArticleProcessList.Tables(0).Rows.Count - 1
                    mySortedList.Add(mdsFirstArticleProcessList.Tables(0).Rows(i).Item(0), mdsFirstArticleProcessList.Tables(0).Rows(i).Item(1))
                Next
                ddlFirstArticalCheckProcess.DataSource = mySortedList
                ddlFirstArticalCheckProcess.DataValueField = "Key"
                ddlFirstArticalCheckProcess.DataTextField = "Value"
                ddlFirstArticalCheckProcess.DataBind()


                Dim mySortedArray As New SortedList
                mySortedArray.Add(0, "")
                mySortedArray.Add(1, "T")
                mySortedArray.Add(2, "B")
                mySortedArray.Add(3, "T&B")


                ddlPCBSide.DataSource = mySortedArray
                ddlPCBSide.DataValueField = "Key"
                ddlPCBSide.DataTextField = "Value"
                ddlPCBSide.DataBind()


                Dim dsLine As System.Data.DataSet
                dsLine = QCData.GetSMTLine()
                ddlLine.DataSource = dsLine.Tables("SMTLine")
                ddlLine.DataValueField = "StationID"
                ddlLine.DataTextField = "lName"
                ddlLine.DataBind()


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then

            If RadioButtonList2.Items(2).Selected Then
                lblmesssage.Text = "Please Select Accept/Reject Status"
                lblmesssage.ForeColor = Drawing.Color.Red
                Exit Sub
            End If





            Dim Status As String
            Dim Comment As String
            '  Dim ID As Integer
            Dim Wo As String
            Dim CkectItem As String
            Dim seq As Integer
            Dim ProgName As String = ""

            Wo = lblWO.Text.Trim.ToUpper
            Try


                For Each row As GridViewRow In gvKittinig.Rows
                    Status = CType(CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList), System.Web.UI.WebControls.RadioButtonList).SelectedItem.Text.Trim
                    CkectItem = CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text
                    seq = CType(CType(CType(row.FindControl("Label3"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text, Integer)
                    Comment = (CType(CType(gvKittinig.FooterRow.FindControl("txtComment"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    '   FirstArticleDB.InsertFirstArticleAll(Wo, lbluser.Text.Trim, ddlFirstArticalCheckProcess.SelectedItem.Text, Comment, ddlFirstArticalCheckProcess.SelectedValue, CkectItem, ddlPCBSide.SelectedItem.Text, RadioButtonList2.SelectedItem.Text, Status, seq)
                 

                    '' Dim RequiredFieldValidator3 As System.Web.UI.WebControls.RequiredFieldValidator = CType(row.FindControl("RequiredFieldValidator3"), System.Web.UI.WebControls.RequiredFieldValidator)
                    If CType(row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox).Enabled = True Then
                        ProgName = CType(CType(row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text
                        If CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList).SelectedValue = 1 Or CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList).SelectedValue = 2 Then
                            If ProgName.Trim = "" Then
                                CType(row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox).BackColor = Drawing.Color.Pink
                                CType(row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox).Focus()
                                lblmesssage.Text = "Missing Program Name!"
                                Exit Sub
                            Else
                                CType(row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox).BackColor = Drawing.Color.White
                            End If
                        End If
                    End If

                    FirstArticleDB.InsertFirstArticleAll1(Wo, lbluser.Text.Trim, ddlFirstArticalCheckProcess.SelectedItem.Text, Comment, ddlFirstArticalCheckProcess.SelectedValue, CkectItem, ddlPCBSide.SelectedItem.Text, RadioButtonList2.SelectedItem.Text, Status, seq, ViewState("1stArticleGuideID"), ProgName.Trim, ddlLine.SelectedItem.ToString)


                Next
                FillDLLCheckProcess(ddlFirstArticalCheckProcess.SelectedValue, lblWO.Text.Trim, ddlPCBSide.SelectedItem.Text)
                lblmesssage.Text = ""
                lblmesssage.ForeColor = Drawing.Color.Green

                Response.Redirect("FirstArticleBounceBack.aspx", False)
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try


        End If
    End Sub

    Protected Sub ddlFirstArticalCheckProcess_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFirstArticalCheckProcess.SelectedIndexChanged
        If IsPostBack Then


            Dim mySortedArray As New SortedList
            mySortedArray.Add(0, "")
            mySortedArray.Add(1, "T")
            mySortedArray.Add(2, "B")
            mySortedArray.Add(3, "T&B")


            ddlPCBSide.DataSource = mySortedArray
            ddlPCBSide.DataValueField = "Key"
            ddlPCBSide.DataTextField = "Value"
            ddlPCBSide.DataBind()





            If ddlPCBSide.SelectedIndex = 0 Or ddlFirstArticalCheckProcess.SelectedValue = 0 Then
                '  Response.Write(ddlPCBSide.SelectedIndex)
                lblmesssage.Text = "Select Side of PCB!"
                lblmesssage.ForeColor = Drawing.Color.Red
                gvKittinig.DataSource = Nothing
                gvKittinig.DataBind()
                Exit Sub

            Else
                lblmesssage.Text = ""
                lblmesssage.ForeColor = Drawing.Color.Green
                FillDLLCheckProcess(ddlFirstArticalCheckProcess.SelectedValue, lblWO.Text.Trim, ddlPCBSide.SelectedItem.Text)
            End If

        End If
    End Sub

    Protected Sub FillDLLCheckProcess(ByVal CheckListID As Integer, ByVal Wo As String, ByVal PcbSide As String)
        Try
            mdsFirstArticleKitting = FirstArticleDB.dsFirstArticleList(CheckListID, Wo, PCBSide)
            If mdsFirstArticleKitting.Tables(0).Rows.Count = 0 Then

                lblmesssage.Text = "Select Process has been finished first article check!"
                gvKittinig.DataSource = Nothing
                gvKittinig.DataBind()
            Else
                lblmesssage.Text = ""
                gvKittinig.DataSource = mdsFirstArticleKitting 'dsFirstArticalKitting.Tables(0)
                gvKittinig.DataBind()
            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub ddlPCBSide_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlPCBSide.SelectedIndexChanged

        If IsPostBack Then


            If ddlPCBSide.SelectedIndex = 0 Or ddlFirstArticalCheckProcess.SelectedValue = 0 Then
                If ddlPCBSide.SelectedIndex = 0 Then
                    lblmesssage.Text = "Select Side of PCB!"
                    lblmesssage.ForeColor = Drawing.Color.Red


                ElseIf ddlFirstArticalCheckProcess.SelectedValue = 0 Then
                    lblmesssage.Text = "Select Process!"
                    lblmesssage.ForeColor = Drawing.Color.Red


                ElseIf (ddlPCBSide.SelectedIndex = 0 And ddlFirstArticalCheckProcess.SelectedValue = 0) Then

                    lblmesssage.Text = "Select Process!"
                    lblmesssage.ForeColor = Drawing.Color.Red

                End If
               
                gvKittinig.DataSource = Nothing
                gvKittinig.DataBind()
                Exit Sub

            Else
                lblmesssage.Text = ""
                lblmesssage.ForeColor = Drawing.Color.Green
                FillDLLCheckProcess(ddlFirstArticalCheckProcess.SelectedValue, lblWO.Text.Trim, ddlPCBSide.SelectedItem.Text)
            End If

        End If



    End Sub

    'Protected Sub RadioButtonList2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RadioButtonList2.SelectedIndexChanged
    '    If RadioButtonList2.SelectedValue = 0 Then

    '        For Each row As GridViewRow In gvKittinig.Rows
    '            Dim AccpetBtn As System.Web.UI.WebControls.RadioButtonList
    '            AccpetBtn = (CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList))
    '            AccpetBtn.SelectedIndex = 0
    '        Next
    '    Else
    '        Dim AccpetBtn As System.Web.UI.WebControls.RadioButtonList
    '        For Each row As GridViewRow In gvKittinig.Rows
    '            AccpetBtn = (CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList))
    '            AccpetBtn.SelectedIndex = 2
    '        Next
    '    End If
    'End Sub

    Protected Sub gvKittinig_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvKittinig.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim txtBox As System.Web.UI.WebControls.TextBox
            txtBox = CType(e.Row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox)

            '   Dim RequiredFieldValidator3 As System.Web.UI.WebControls.RequiredFieldValidator = CType(e.Row.FindControl("RequiredFieldValidator3"), System.Web.UI.WebControls.RequiredFieldValidator)

         

            If ddlFirstArticalCheckProcess.SelectedIndex = 2 And e.Row.RowIndex > 5 Then
                txtBox.Visible = True
                txtBox.Enabled = True
            Else
                txtBox.Visible = False
                txtBox.Enabled = False
            End If

        End If




    End Sub

    Protected Sub gvKittinig_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvKittinig.SelectedIndexChanged

    End Sub
End Class
