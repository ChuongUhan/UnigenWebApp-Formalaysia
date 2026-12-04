Imports System.Data
Partial Class FirstArticle1
    Inherits System.Web.UI.Page
    Dim mdsFirstArticleKitting As System.Data.DataSet
    Dim mdsdsFirstArticleChecklist As System.Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Try
                'Session("Assy") = "test"
                'Session("KitQty") = 10
                'Session("Customer") = "Philip"
                'Session("WO") = "test"
                'Session("User") = "pan"

                'Session("UserID") = "a0567"

                lblAssy.Text = Session("Assy")

                lblKitQty.Text = Session("KitQty")

                lblCustomer.Text = Session("Customer")

                lblWO.Text = Session("WO")

                lbluser.Text = (Session("User"))


                lblDate.Text = Date.Now.ToString


                mdsdsFirstArticleChecklist = FirstArticleDB.dsFirstArticleChecklist



                GVCheckList.DataSource = mdsdsFirstArticleChecklist.Tables(0)
                GVCheckList.DataBind()




                '   ChecklistID, Checklist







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
        'If IsPostBack Then

        'If RadioButtonList2.SelectedIndex = -1 Then
        '    lblmesssage.Text = "Please Select Accept/Reject Status"
        '    lblmesssage.ForeColor = Drawing.Color.Red
        '    Exit Sub
        'End If


        ViewState("1stArticleGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString


        Dim DetailStatus As String
        Dim DetailComment As String
        Dim CheckList As String
        Dim Wo As String
        Dim lblId As Integer

        Wo = lblWO.Text.Trim.ToUpper
        Dim DetailStatusRtbn As System.Web.UI.WebControls.RadioButtonList
        Try


            For Each row As GridViewRow In GVCheckList.Rows
                DetailStatusRtbn = CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList)
                If DetailStatusRtbn.SelectedValue <> 3 Then
                    DetailStatus = CType(CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList), System.Web.UI.WebControls.RadioButtonList).SelectedItem.Text.Trim
                    ''  Response.Write(DetailStatus & "<br />")
                    CheckList = CType(row.FindControl("Label2"), System.Web.UI.WebControls.Label).Text
                    lblId = Integer.Parse(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label).Text)
                    DetailComment = CType(row.FindControl("txDetailComment"), System.Web.UI.WebControls.TextBox).Text
                    DetailStatus = DetailStatusRtbn.SelectedItem.Text
                    FirstArticleDB.InsertFirstArticleResults(Wo, lbluser.Text.Trim, ddlPCBSide.SelectedItem.Text, RadioButtonList2.SelectedItem.Text, ViewState("1stArticleGuideID"), ddlLine.SelectedItem.ToString, txtComment.Text.Trim, lblId, CheckList, DetailStatus, DetailComment)
                End If
            Next

            Response.Redirect("FirstArticle1.aspx", False)
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try


        ' End If
    End Sub




    Protected Sub GVCheckList_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVCheckList.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim txtBox As System.Web.UI.WebControls.TextBox

            Dim lblId As System.Web.UI.WebControls.Label
            Dim Myrepeater As System.Web.UI.WebControls.Repeater
            txtBox = CType(e.Row.FindControl("txtMcProg"), System.Web.UI.WebControls.TextBox)
            lblId = CType(e.Row.FindControl("Label1"), System.Web.UI.WebControls.Label)

            Myrepeater = CType(e.Row.FindControl("Repeater1"), System.Web.UI.WebControls.Repeater)
            Dim dsCheckListDetail As System.Data.DataSet

            dsCheckListDetail = FirstArticleDB.dsFirstArticleChecklistItem(Integer.Parse(lblId.Text))
            Myrepeater.DataSource = dsCheckListDetail.Tables(0)
            Myrepeater.DataBind()

            '   Dim RequiredFieldValidator3 As System.Web.UI.WebControls.RequiredFieldValidator = CType(e.Row.FindControl("RequiredFieldValidator3"), System.Web.UI.WebControls.RequiredFieldValidator)



        End If




    End Sub

    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
