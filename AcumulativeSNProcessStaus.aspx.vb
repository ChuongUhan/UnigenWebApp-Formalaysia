Imports System.data
Partial Class AcumulativeSNProcessStaus
    Inherits System.Web.UI.Page

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then


            Try
                Dim dsCrossTableSnPFQtyAtEachProcess As DataSet
                If txtWO.Text.Trim = "" Then
                    dsCrossTableSnPFQtyAtEachProcess = BoardSNBarcode.GetdsCrossTableSnPFQtyAtEachProcess()
                Else
                    dsCrossTableSnPFQtyAtEachProcess = BoardSNBarcode.GetdsCrossTableSnPFQtyAtEachProcessWo(txtWO.Text.Trim)
                End If
                ViewState("Wo") = dsCrossTableSnPFQtyAtEachProcess.Tables(0)
                GDVSNCrossTable.DataSource = dsCrossTableSnPFQtyAtEachProcess.Tables(0)
                GDVSNCrossTable.DataBind()
                Label1.Visible = True
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub


    Protected Sub GDVSNCrossTable_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GDVSNCrossTable.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim TableCrossTable As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    TableCrossTable = CType(ViewState("Wo"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableCrossTable.Rows(id) ''.Item("FQAdataID")
                    Response.Redirect("SNQTYMovingStatus.aspx?WO=" & drwCurrentRow.Item("WO"), False)




                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If
    End Sub

    

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
