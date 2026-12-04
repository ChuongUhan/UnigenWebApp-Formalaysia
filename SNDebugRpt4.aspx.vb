Imports System.Data

Partial Class SNDebugRpt4
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
      
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try



            Dim ds As DataSet
            ds = FALabDB.dsSnDebugDetail(txtSN.Text)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()

            GridView2.DataSource = ds.Tables(1)
            GridView2.DataBind()


        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub


    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    'Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GridView1.RowCommand

    '    Dim drwCurrentRow As System.Data.DataRow
    '    Dim TableCrossTable As System.Data.DataTable

    '    If e.CommandName = "Select" Then
    '        If IsPostBack Then
    '            Try
    '                Dim id As Integer
    '                TableCrossTable = CType(ViewState("Wo"), System.Data.DataTable)
    '                id = Convert.ToInt32(e.CommandArgument)
    '                drwCurrentRow = TableCrossTable.Rows(id)

    '                Dim dsSn As DataSet

    '                dsSn = BoardSNBarcode.GetdsSnSnListwithWOProcrssStatus(drwCurrentRow.Item("WO"), CType(drwCurrentRow.Item("CurrentProcessID"), Integer), drwCurrentRow.Item("CurrentStatus"))
    '                ViewState("SN") = dsSn.Tables(0)


    '                GDVSNList.DataSource = dsSn.Tables(0)
    '                GDVSNList.DataBind()
    '                gdvsnlOG.DataSource = Nothing
    '                gdvsnlOG.DataBind()


    '            Catch ex As Exception
    '                Session("Exception") = ex
    '                Response.Redirect("ErrorPage.aspx", False)
    '            End Try
    '        End If
    '    End If




    'End Sub
End Class
