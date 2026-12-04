Imports System.data
Partial Class RMAReceived

    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then

      
            Try
                Dim dsRMA_ISSUED As DataSet
                Dim dsRMA_ISSUED_received As DataSet
                dsRMA_ISSUED = RmaDB.GetRMA_ISSUED(txtRMANO.Text.Trim)
                dsRMA_ISSUED_received = RmaDB.GetRMA_ISSUED_Received(txtRMANO.Text.Trim)


                If dsRMA_ISSUED.Tables(0).Rows.Count = 0 Then
                    lblErr1.Text = "No info found with given RMA#!"

                Else
                    lblErr1.Text = ""
                End If
                GVRMAISSUED.DataSource = dsRMA_ISSUED.Tables(0)
                GVRMAISSUED.DataBind()


                GVRMAReceived.DataSource = dsRMA_ISSUED_received.Tables(0)
                GVRMAReceived.DataBind()

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click


        Try


            For Each row As GridViewRow In GVRMAReceived.Rows
                Dim RMAID1 As String
                Dim RMAID As Integer
                Dim UGPN As String
                Dim Description As String
                Dim Qty1 As String
                '  Dim myDate As String

                Dim Qty As Integer
                '  Dim myDate As String



                RMAID1 = CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim

                If RMAID1.Trim = "" Then


                    lblErr1.Text = "Nothing to save!"

                Else
                    RMAID = CType(RMAID1, Integer)
                    UGPN = CType(CType(row.FindControl("txtUGPN"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    Description = CType(CType(row.FindControl("txtDes"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    Qty1 = CType(CType(row.FindControl("txtQty"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim


                    If Qty1.Trim = "" Then
                        Qty = 0
                    Else
                        Qty = CType(Qty1, Integer)
                    End If
                    '   myDate = CType(CType(row.FindControl("txtDate"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    RmaDB.InsertRMAReceived(RMAID, UGPN, Description, Qty, lblUser.Text)
                End If




            Next
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub GVRMAReceived_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVRMAReceived.RowDataBound





        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myPMN As System.Web.UI.WebControls.TextBox
            myPMN = CType(e.Row.FindControl("txtUGPN"), System.Web.UI.WebControls.TextBox)
            Dim MyDes As System.Web.UI.WebControls.TextBox
            MyDes = CType(e.Row.FindControl("txtDes"), System.Web.UI.WebControls.TextBox)


            'If InStr(myDate.Text, "1900", CompareMethod.Text) > 0 Then

            '    myDate.Text = Date.Today.ToShortDateString
            'Else
            '    myDate.Text = CType(myDate.Text, Date).ToShortDateString


            If Len(myPMN.Text.Trim) > 0 Then
                myPMN.ReadOnly = True
            End If
            'End If

            If Len(MyDes.Text.Trim) > 0 Then
                MyDes.ReadOnly = True
            End If
        End If


    End Sub
End Class
