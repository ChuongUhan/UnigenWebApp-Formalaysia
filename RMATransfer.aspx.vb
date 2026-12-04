Imports System.Data
Partial Class RMATransfer
    Inherits System.Web.UI.Page


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            lblUser.Text = "philip"
            Dim dsRMA_Transfer As DataSet
            dsRMA_Transfer = RmaDB.GetRMA2Transfer(txtRMANO.Text.Trim)
            If dsRMA_Transfer.Tables(0).Rows.Count = 0 Then
                lblErr1.Text = "Given RMA# not ready for transfering !"

            Else
                lblErr1.Text = ""
            End If
            gvRMATransfer.DataSource = dsRMA_Transfer.Tables(0)
            gvRMATransfer.DataBind()




        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        ' Try

        For Each row As GridViewRow In gvRMATransfer.Rows
            Dim RMAID1 As String
            Dim RMAID As Integer
            Dim QtytoFG1 As String
            Dim QtytoFG As Integer = 0
            Dim QtytoFA1 As String
            Dim QtytoFA As Integer = 0

            Dim QtyRevc1 As String
            Dim QtyRevc As Integer
            Dim QTY_IN_FA1 As String
            Dim QTY_IN_FG1 As String
            Dim Qty_IN_FA As Integer
            Dim QTY_IN_FG As Integer


            RMAID1 = CType(CType(row.FindControl("Label4"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim

            If RMAID1.Trim <> "" Then
                QtyRevc1 = CType(CType(row.FindControl("lblRevcQty"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                QTY_IN_FA1 = CType(CType(row.FindControl("lblQtyInFA"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                QTY_IN_FG1 = CType(CType(row.FindControl("lblQtyInFG"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim


                QtytoFG1 = CType(CType(row.FindControl("txtQtytoFG"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                QtytoFA1 = CType(CType(row.FindControl("txtQtytoFA"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                RMAID = CType(RMAID1, Integer)

                If QTY_IN_FA1 = "" Then
                    Qty_IN_FA = 0

                Else
                    Qty_IN_FA = CType(QTY_IN_FA1, Integer)

                End If

                If QTY_IN_FG1 = "" Then
                    QTY_IN_FG = 0
                Else
                    QTY_IN_FG = CType(QTY_IN_FG1, Integer)

                End If





                If QtyRevc1 = "" Then
                    QtyRevc = 0
                Else
                    QtyRevc = CType(QtyRevc1, Integer)

                End If

                If QtytoFG1.Trim = "" Then
                    QtytoFG = 0
                Else

                    QtytoFG = CType(QtytoFG1, Integer)
                End If


                If QtytoFA1.Trim = "" Then
                    QtytoFA = 0
                Else

                    QtytoFA = CType(QtytoFA1, Integer)

                End If
            End If

            Response.Write(QtyRevc & "<br>")


            If QtytoFA + QtytoFG + Qty_IN_FA + QTY_IN_FG > QtyRevc Then
                lblErr1.Text = "Transfered Qty can't be greater than received Qty!"
                Exit Sub

            End If
        Next








        For Each row As GridViewRow In gvRMATransfer.Rows
            Dim RMAID1 As String
            Dim RMAID As Integer
            Dim QtytoFG1 As String
            Dim QtytoFG As Integer
            Dim QtytoFA1 As String
            Dim QtytoFA As Integer
            Dim myNOTE As String
            RMAID1 = CType(CType(row.FindControl("Label4"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim

            If RMAID1.Trim = "" Then
                lblErr1.Text = "Nothing to save!"
            Else
                RMAID = CType(RMAID1, Integer)
                QtytoFG1 = CType(CType(row.FindControl("txtQtytoFG"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                QtytoFA1 = CType(CType(row.FindControl("txtQtytoFA"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                myNOTE = CType(CType(row.FindControl("txtNOTE"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim


                If QtytoFG1.Trim = "" Then
                    QtytoFG = 0
                Else
                    QtytoFG = CType(QtytoFG1, Integer)
                End If


                If QtytoFA1.Trim = "" Then
                    QtytoFA = 0
                Else
                    QtytoFA = CType(QtytoFA1, Integer)
                End If

                Response.Write(myNOTE)

                RmaDB.InsertRMATransfer(RMAID, QtytoFG, QtytoFA, myNOTE, lblUser.Text)
            End If




        Next
        'Catch ex As Exception
        '    Session("Exception") = ex
        '    Response.Redirect("ErrorPage.aspx", False)
        'End Try

    End Sub

    Protected Sub gvRMATransfer_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvRMATransfer.RowDataBound

    End Sub


    Protected Sub gvRMATransfer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvRMATransfer.SelectedIndexChanged

    End Sub
End Class
