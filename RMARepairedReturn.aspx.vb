Imports System.Data
Partial Class RMARepairedReturn
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dsRMARepairReturn As DataSet
        dsRMARepairReturn = RmaDB.RMARepairReturn(txtRMANO.Text.Trim)
        GVReturn.DataSource = dsRMARepairReturn.Tables(0)
        GVReturn.DataBind()
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        For Each row As GridViewRow In GVReturn.Rows
            Dim myRMAID, myQtyRepaired, myQtyFailedRepaired, myQtyReplaced, MyQtyinFA, TotalQtyRepaired, TotalQtyFailRepaired, myTotalQtyReplaced, myQtyTOfa As Integer
            Dim myQtyRepaired1, myQtyFailedRepaired1, myQtyReplaced1, MyQtyinFA1, TotalQtyRepaired1, TotalQtyFailRepaired1, myTotalQtyReplaced1, myQtyTOfa1 As String


            myRMAID = CType(CType(CType(row.FindControl("Label4"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim, Integer)


            If myRMAID <> Nothing Then

                myQtyRepaired1 = CType(CType(row.FindControl("txtQtyRepaired"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                myQtyFailedRepaired1 = CType(CType(row.FindControl("txtQtyFail"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                myQtyReplaced1 = CType(CType(row.FindControl("txtQtyReplaced"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim


                MyQtyinFA1 = CType(CType(row.FindControl("Label2"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                TotalQtyRepaired1 = CType(CType(row.FindControl("Label3"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                TotalQtyFailRepaired1 = CType(CType(row.FindControl("Label5"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                myTotalQtyReplaced1 = CType(CType(row.FindControl("Label9"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                myQtyTOfa1 = CType(CType(row.FindControl("Label6"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim


                If myQtyTOfa1.Trim = "" Then

                    myQtyTOfa = 0
                Else
                    myQtyTOfa = CType(myQtyTOfa1, Integer)

                End If



                If myQtyRepaired1.Trim = "" Then
                    myQtyRepaired = 0
                Else
                    myQtyRepaired = CType(myQtyRepaired1, Integer)

                End If


                If myQtyFailedRepaired1.Trim = "" Then
                    myQtyFailedRepaired = 0
                Else
                    myQtyFailedRepaired = CType(myQtyFailedRepaired1.Trim, Integer)
                End If


                If myQtyReplaced1.Trim = "" Then
                    myQtyReplaced = 0
                Else
                    myQtyReplaced = CType(myQtyReplaced1, Integer)
                End If

                If MyQtyinFA1.Trim = "" Then
                    MyQtyinFA = 0
                Else
                    MyQtyinFA = CType(MyQtyinFA1, Integer)
                End If


                If TotalQtyRepaired1.Trim = "" Then
                    TotalQtyRepaired = 0
                Else
                    TotalQtyRepaired = CType(TotalQtyRepaired1, Integer)
                End If


                If TotalQtyFailRepaired1.Trim = "" Then
                    TotalQtyFailRepaired = 0
                Else
                    TotalQtyFailRepaired = CType(TotalQtyFailRepaired1, Integer)
                End If
                If myTotalQtyReplaced1.Trim = "" Then
                    myTotalQtyReplaced = 0
                Else
                    myTotalQtyReplaced = CType(myTotalQtyReplaced1, Integer)
                End If


                Response.Write("  TotalQtyRepaired " & TotalQtyRepaired & "<br>")

                Response.Write(" myQtyRepaired " & myQtyRepaired & "<br>")



                Response.Write(" TotalQtyFailRepaired " & TotalQtyFailRepaired & "<br>")
                Response.Write("  myQtyFailedRepaired " & myQtyFailedRepaired & "<br>")


                Response.Write("  myQtyTOfa() " & myQtyTOfa & "<br>")


                If TotalQtyRepaired + myQtyRepaired + myQtyFailedRepaired + TotalQtyFailRepaired > myQtyTOfa Then
                    lblErr1.Text = "TOTAL Replaced QTY AND Toatl Repaired Qty can't be greater than the Qty transfered to FA!"
                    Exit Sub
                Else
                    lblErr1.Text = ""
                End If

                If myTotalQtyReplaced + myQtyReplaced > myQtyFailedRepaired + TotalQtyFailRepaired Then
                    lblErr1.Text = "Replacement Qty can't greater than faired repaired Qty!"
                    Exit Sub
                Else
                    lblErr1.Text = ""
                End If
            End If
        Next
       



        For Each row As GridViewRow In GVReturn.Rows
            Dim myRMAID, myQtyRepaired, myQtyFailedRepaired, myQtyReplaced, MyQtyinFA, TotalQtyRepaired, TotalQtyFailRepaired, myTotalQtyReplaced As Integer
            Dim myQtyRepaired1, myQtyFailedRepaired1, myQtyReplaced1, ResaonFail, NCR, MyQtyinFA1, TotalQtyRepaired1, TotalQtyFailRepaired1, myTotalQtyReplaced1 As String


            myRMAID = CType(CType(CType(row.FindControl("Label4"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim, Integer)


            If myRMAID <> Nothing Then

                myQtyRepaired1 = CType(CType(row.FindControl("txtQtyRepaired"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                myQtyFailedRepaired1 = CType(CType(row.FindControl("txtQtyFail"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                myQtyReplaced1 = CType(CType(row.FindControl("txtQtyReplaced"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim


                MyQtyinFA1 = CType(CType(row.FindControl("Label2"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                TotalQtyRepaired1 = CType(CType(row.FindControl("Label3"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                TotalQtyFailRepaired1 = CType(CType(row.FindControl("Label5"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim
                myTotalQtyReplaced1 = CType(CType(row.FindControl("Label9"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim


                NCR = CType(CType(row.FindControl("txtNCR"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                ResaonFail = CType(CType(row.FindControl("txtReason"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim

                If myQtyRepaired1.Trim = "" Then
                    myQtyRepaired = 0
                Else
                    myQtyRepaired = CType(myQtyRepaired1, Integer)

                End If


                If myQtyFailedRepaired1.Trim = "" Then
                    myQtyFailedRepaired = 0
                Else
                    myQtyFailedRepaired = CType(myQtyFailedRepaired1.Trim, Integer)
                End If


                If myQtyReplaced1.Trim = "" Then
                    myQtyReplaced = 0
                Else
                    myQtyReplaced = CType(myQtyReplaced1, Integer)
                End If

                If MyQtyinFA1.Trim = "" Then
                    MyQtyinFA = 0
                Else
                    MyQtyinFA = CType(MyQtyinFA1, Integer)
                End If


                If TotalQtyRepaired1.Trim = "" Then
                    TotalQtyRepaired = 0
                Else
                    TotalQtyRepaired = CType(TotalQtyRepaired1, Integer)
                End If


                If TotalQtyFailRepaired1.Trim = "" Then
                    TotalQtyFailRepaired = 0
                Else
                    TotalQtyFailRepaired = CType(TotalQtyFailRepaired1, Integer)
                End If
                If myTotalQtyReplaced1.Trim = "" Then
                    myTotalQtyReplaced = 0
                Else
                    myTotalQtyReplaced = CType(myTotalQtyReplaced1, Integer)
                End If

                If NCR.Trim = "" Then
                    NCR = Nothing
                End If
                If ResaonFail.Trim = "" Then
                    ResaonFail = Nothing
                End If

               RmaDB.InsertRMAReapired(myRMAID, myQtyRepaired, myQtyFailedRepaired, ResaonFail, NCR, myQtyReplaced)
            End If
        Next



    End Sub
End Class
