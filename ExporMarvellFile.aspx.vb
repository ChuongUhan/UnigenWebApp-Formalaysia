Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports System
'Imports System.Configuration
'Imports System.Collections

'Imports System.Web

'Imports System.Web.Security

Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls

Partial Class ExporMarvellFile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim SO As String = Request.QueryString("SO").ToString.Trim
            Dim DeliveryID As String = Request.QueryString("DeliveryID").ToString.Trim
            ViewState("SO") = SO
            ViewState("DeliveryID") = DeliveryID
            Dim dsSummary As System.Data.DataSet
            dsSummary = MarvellDB.dsMarvellShippingSummary(SO, DeliveryID)
            ViewState("dt") = dsSummary.Tables(0)
            GDVSummary.DataSource = dsSummary.Tables(0)
            GDVSummary.DataBind()
        End If

    End Sub



    Public Sub ExportToSpreadsheet(ByVal table As System.Data.DataTable, ByVal name As String)
        Dim context As HttpContext = HttpContext.Current

        context.Response.Clear()
        context.Response.Buffer = True
        For Each column As DataColumn In table.Columns
            context.Response.Write(column.ColumnName + ";")
        Next

        context.Response.Write(Environment.NewLine)
        For Each row As DataRow In table.Rows
            For i As Integer = 0 To table.Columns.Count - 1
                context.Response.Write(row(i).ToString().Replace(";", String.Empty) + ";")
            Next
            context.Response.Write(Environment.NewLine)
        Next
        Response.ContentType = "application/vnd.ms-excel" ' "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" ''
        context.Response.AppendHeader("Content-Disposition", "attachment; filename=" + name + ".xls")
        Response.Flush()
        context.Response.End()
    End Sub



    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click

        Dim dsSummary As System.Data.DataSet
        dsSummary = MarvellDB.dsMarvellShippingSummary(ViewState("SO"), ViewState("DeliveryID"))
        Dim dt As DataTable = dsSummary.Tables(0)

        '   ExportToSpreadsheet(dt, "test")
        ' Create a dummy GridView 
        Dim GridView1 As New GridView()
        GridView1.AllowPaging = False
        GridView1.DataSource = dt
        GridView1.DataBind()

        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename= Order#" & ViewState("SO") & "_Summary.html")
        Response.ContentEncoding = System.Text.Encoding.UTF7
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250")
        Response.Charset = ""
        Response.ContentType = "application/vnd.xls"
        Dim sw As New System.IO.StringWriter()
        Dim hw As New System.Web.UI.HtmlTextWriter(sw)
        For i As Integer = 0 To GridView1.Rows.Count - 1
            'Apply text style to each Row 
            GridView1.Rows(i).Attributes.Add("class", "textmode")
        Next
        GridView1.RenderControl(hw)

        'style to format numbers to string 

        Dim style As String = "<style>.textmode{mso-number-format:\@;}</style>"
        Response.Write(style)
        Response.Output.Write(sw.ToString())
        Response.Flush()
        Response.End()
    End Sub




    Protected Sub GvAssy_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GDVSummary.RowCommand
        If IsPostBack Then
            Dim drwCurrentRow As System.Data.DataRow
            Dim TableAssyRoute As System.Data.DataTable
            If e.CommandName = "Select" Then
                If IsPostBack Then
                    Dim id As Integer
                    id = Convert.ToInt32(e.CommandArgument)

                    TableAssyRoute = CType(ViewState("dt"), System.Data.DataTable)


                    drwCurrentRow = TableAssyRoute.Rows(id)
                    Dim TrayID As String = drwCurrentRow.Item("TrayID")
                    Response.Write(TrayID)


                    ' BindGridView(TravellerID)
                    ' Dim NewWindow As String = "window.open('MarvellTrayItem.aspx?TrayID=" & TrayID & "','_blank','width=10, height=10,location=0, resizable=0, scrollbars=0, toolbar=0');"

                    '   Dim NewWindow As String = "window.open('MarvellTrayItem.aspx?TrayID=" & TrayID & "','_blank','width=1, height=1,location=0' );" ', resizable=0, scrollbars=0, toolbar=0');"

                    'Response.Write(TrayID)
                    exportDetail(TrayID)






                    '  ScriptManager.RegisterStartupScript(Me, Me.GetType(), "nothing", NewWindow, True)
                End If
            End If
        End If
    End Sub


    Private Sub exportDetail(ByVal TrayID As String)




        '  Dim TrayID As String = Request.QueryString("TrayID").ToString.Trim





        Dim dsSummary As System.Data.DataSet
        Dim dsModuleyTraySummary As System.Data.DataSet


        dsSummary = MarvellDB.GetdsModuleSNByTrayID(TrayID)
        dsModuleyTraySummary = MarvellDB.GetdsModuleyTraySummary(TrayID)

        Dim dt1 As DataTable = dsSummary.Tables(0)
        Dim dt2 As DataTable = dsModuleyTraySummary.Tables(0)
        '   ExportToSpreadsheet(dt, "test")
        ' Create a dummy GridView 
        Dim GridView1 As New GridView()
        Dim GridView2 As New GridView()



        GridView1.AllowPaging = False
        GridView1.DataSource = dt1
        GridView1.DataBind()


        GridView2.AllowPaging = False
        GridView2.DataSource = dt2
        GridView2.DataBind()

        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=" & TrayID & ".html")
        Response.ContentEncoding = System.Text.Encoding.UTF7
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250")
        Response.Charset = ""
        Response.ContentType = "application/vnd.xls"
        Dim sw As New System.IO.StringWriter()
        Dim hw As New System.Web.UI.HtmlTextWriter(sw)
        For i As Integer = 0 To GridView1.Rows.Count - 1
            'Apply text style to each Row 
            GridView1.Rows(i).Attributes.Add("class", "textmode")
        Next


        For i As Integer = 0 To GridView2.Rows.Count - 1
            'Apply text style to each Row 
            GridView2.Rows(i).Attributes.Add("class", "textmode")
        Next
        GridView2.RenderControl(hw)
        GridView1.RenderControl(hw)

        'style to format numbers to string 

        Dim style As String = "<style>.textmode{mso-number-format:\@;}</style>"
        Response.Write(style)
        Response.Output.Write(sw.ToString())


        Response.Flush()
        Response.End()
    End Sub

    Protected Sub GridView2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView2.SelectedIndexChanged

    End Sub
End Class

