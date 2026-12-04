Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.IO


Partial Class HQSNWIPTracking
    Inherits System.Web.UI.Page
    Dim ConnSQL As SqlConnection
    Dim dtr As SqlDataReader
    Private Function PopulateForm_11(ByVal Ten_Thu_tuc As String, ByVal ID As String) As SqlDataReader
        Dim SqlDr As SqlDataReader
        Try
            Dim Sqlcmd As SqlCommand = New SqlCommand(" " & Ten_Thu_tuc & "   '" & ID & "'", Me.ConnSQL)
            SqlDr = Sqlcmd.ExecuteReader
        Catch ex As SqlException
            MsgBox(ex.Message)
        End Try
        Return SqlDr
        SqlDr.Close()
        ConnSQL.Close()
    End Function
    Private Function PopulateForm_12(ByVal Ten_Thu_tuc As String, ByVal ID As String, ByVal ID1 As String) As SqlDataReader
        Dim SqlDr As SqlDataReader
        Try
            Dim Sqlcmd As SqlCommand = New SqlCommand(" " & Ten_Thu_tuc & "   '" & ID & "'" & "," & "'" & ID1 & "'", ConnSQL)
            SqlDr = Sqlcmd.ExecuteReader
        Catch ex As SqlException
            MsgBox(ex.Message)
        End Try
        Return SqlDr
        SqlDr.Close()
        ConnSQL.Close()
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'Begin Jay
            Dim strConnString As String = ConfigurationManager.ConnectionStrings("ShopfloorUQ").ConnectionString
            'Dim StrSql As String
            'StrSql = "HQ_Wip_Tracking_On_Web_Jay"
            Dim da As SqlDataAdapter
            Dim ds As DataSet
            Dim conn As New SqlConnection(strConnString)
            'Dim cmd As New SqlCommand(StrSql, conn)
            Dim cmd As New SqlCommand("HQ_Wip_Tracking_On_Web_Jay", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "HQ_Wip_Tracking_On_Web_Jay"
            Dim pmtemp As SqlParameter
            pmtemp = cmd.Parameters.Add(New SqlParameter("@StrWO", SqlDbType.NVarChar, 4000))
            pmtemp.Value = ""
            ds = New DataSet
            Dim dt As DataTable
            Try
                da = New SqlDataAdapter(cmd)
                da.Fill(ds, "TblSumaryProduction")
                dt = ds.Tables("TblSumaryProduction")
                dt.Columns.Add("PACKING")

                For Each dr As DataRow In dt.Rows
                    Dim gDs As New DataSet
                    gDs = GetProcessFQA(dr(1).ToString)
                    Dim FQC As Integer = dr(9).ToString
                    Dim FQA As Integer = dr(8).ToString
                    If gDs.Tables("ProcessFQA").Rows.Count > 0 Then
                        dr(33) = FQA
                    Else
                        dr(33) = FQC
                    End If
                Next

                If dt.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    Do While i < dt.Rows.Count - 1
                        If CInt(dt.Rows(i)(4).ToString()) = CInt(dt.Rows(i)(33).ToString()) Then
                            dt.Rows(i).Delete()
                        End If
                        i += 1
                    Loop
                    dt.AcceptChanges()
                End If

                GridView2.EmptyDataText = "No Records Found"
                GridView2.DataSource = dt
                GridView2.DataBind()

            Catch ex As Exception
                Response.Write("<script type=""text/javascript"">alert(""No Production."");</script")
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
            'End Jay
        End If
    End Sub

    Protected Function GetProcessFQA(ByVal strWO As String) As DataSet
        Dim strConnString As String = ConfigurationManager.ConnectionStrings("ShopfloorUQ").ConnectionString
        Dim con As New SqlConnection(strConnString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectProcessFQA_Jay", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectProcessFQA_Jay"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = strWO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProcessFQA")
            Return ds
        Catch ex As Exception
            Throw
        Finally
            With cmd.Connection
                If .State = ConnectionState.Open Then
                    .Close()
                End If
            End With
        End Try
    End Function

    Protected Sub GridView1_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView2.RowCreated
        'e.Row.Cells(20).Visible = False
        'e.Row.Cells(21).Visible = False
        'e.Row.Cells(22).Visible = False
        'e.Row.Cells(0).BackColor = Drawing.Color.LightGray
        'e.Row.Cells(1).BackColor = Drawing.Color.LightGray
        'e.Row.Cells(2).BackColor = Drawing.Color.LightGray
        'e.Row.Cells(3).BackColor = Drawing.Color.LightGray
        'e.Row.Cells(4).BackColor = Drawing.Color.LightGray
        'e.Row.Cells(32).BackColor = Drawing.Color.LightGray
    End Sub

    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"
        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub

    Protected Sub txtWO_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWO.TextChanged
        If IsPostBack Then
            Try
                If txtWO.Text.Trim <> "" Then
                    For i As Integer = 0 To lstSN.Items.Count - 1
                        If lstSN.Items(i).Value = txtWO.Text.Trim Then
                            MessageBox("Duplicated entry!")
                            txtWO.Text = ""
                            txtWO.Focus()
                            Exit Sub
                        End If
                    Next
                    lstSN.Items.Add(txtWO.Text.Trim)
                    lblCnt.Text = lstSN.Items.Count
                    txtWO.Text = ""
                    txtWO.Focus()

                End If
            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
        End If
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        If IsPostBack Then
            If lstSN.SelectedIndex > -1 Then
                lstSN.Items.Remove(lstSN.Items(lstSN.SelectedIndex))
                lblCnt.Text = lstSN.Items.Count
            Else
                MessageBox("Please select one item to remove!")
            End If

        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try
            Dim StrWO As String = ""
           
            Dim i As Integer
            For i = 0 To lstSN.Items.Count - 1
                If StrWO = "" Then
                    StrWO = lstSN.Items(0).ToString
                Else
                    StrWO = StrWO & "," & lstSN.Items.Item(i).ToString
                End If
            Next
            Dim s As String = StrWO
            ' Split string based on spaces.
            Dim words As String() = s.Split(New Char() {","c})
            Dim word As String
            Dim strsql As String = ""
            For Each word In words
                If strsql = "" Then
                    strsql = strsql & "'" & word & "'"
                Else
                    strsql = strsql & ",'" & word & "'"
                End If
            Next
           
            Dim strConnString As String = ConfigurationManager.ConnectionStrings("ShopfloorUQ").ConnectionString
            Dim da As SqlDataAdapter
            Dim ds As DataSet
            Dim SQL As String
            If StrWO <> "" Then
                SQL = "Select a.AssemblyNO,b.WO,d.customername,c.AssyDescription,a.KitQty,CONVERT(VARCHAR(10),a.ScheduledStart,111) as DateStarted,"
                SQL = SQL & "isnull(b.[66],0) as [66],isnull(b.[67],0) as [67],isnull(b.[11],0) as [11],isnull(b.[12],0) as [12],isnull(b.[13],0) as [13],isnull(b.[2],0) as [2],"
                SQL = SQL & "isnull(b.[44],0) as [44],isnull(b.[49],0) as [49],isnull(b.[50],0) as [50],isnull(b.[38],0) as [38],isnull(b.[162],0) as [162],isnull(b.[80],0) as [80],"
                SQL = SQL & "isnull(b.[57],0) as [57],isnull(b.[96],0) as [96],isnull(b.[178],0) as [178],isnull(b.[29],0) as [29],isnull(b.[131],0) as [131],isnull(b.[132],0) as [132],"
                SQL = SQL & "isnull(b.[199],0) as [199],isnull(b.[76],0) as [76],isnull(b.[9],0) as [9],isnull(b.[35],0) as [35],isnull(b.[45],0) as [45],isnull(b.[180],0) as [180],"
                SQL = SQL & "isnull(b.[143],0) as [143],isnull(b.[191],0) as [191],isnull(b.[27],0) as [27] "
                SQL = SQL & "From WO as a inner join (Select WO.WO,WO.AssemblyNO,SN_WO.CurrentProcessID, count(*) as qty from SN_WO Inner join WO on SN_WO.WO=WO.WO Group by WO.WO,WO.AssemblyNO,SN_WO.CurrentProcessID) AS SourceTable "
                SQL = SQL & "PIVOT (avg(qty) FOR CurrentProcessID IN ([2],[66], [67], [12], [11], [13],[44],[49],[50],[38],[162],[80],[57],[96],[178],[29],[131],[132],[199],[76],[9],[35],[45],[180],[143],[191],[27])"
                SQL = SQL & ") AS b on a.WO=b.WO inner join tblAssembly as c on  a.AssemblyNO=c.AssemblyNO inner join customer as d on a.CustomerCode=d.CustomerCode "
                SQL = SQL & "Where  status <>'Closed' and Status<>'Complete' and status <>'Failed Close' and Status <>'Complete - No Charges' and datediff(day,ScheduledStart,getdate())<=31 "
                SQL = SQL & "and a.wo in (" & strsql & ") "
                SQL = SQL & "order by DateStarted"
            Else
                SQL = "Select a.AssemblyNO,b.WO,d.customername,c.AssyDescription,a.KitQty,CONVERT(VARCHAR(10),a.ScheduledStart,111) as DateStarted,"
                SQL = SQL & "isnull(b.[66],0) as [66],isnull(b.[67],0) as [67],isnull(b.[11],0) as [11],isnull(b.[12],0) as [12],isnull(b.[13],0) as [13],isnull(b.[2],0) as [2],"
                SQL = SQL & "isnull(b.[44],0) as [44],isnull(b.[49],0) as [49],isnull(b.[50],0) as [50],isnull(b.[38],0) as [38],isnull(b.[162],0) as [162],isnull(b.[80],0) as [80],"
                SQL = SQL & "isnull(b.[57],0) as [57],isnull(b.[96],0) as [96],isnull(b.[178],0) as [178],isnull(b.[29],0) as [29],isnull(b.[131],0) as [131],isnull(b.[132],0) as [132],"
                SQL = SQL & "isnull(b.[199],0) as [199],isnull(b.[76],0) as [76],isnull(b.[9],0) as [9],isnull(b.[35],0) as [35],isnull(b.[45],0) as [45],isnull(b.[180],0) as [180],"
                SQL = SQL & "isnull(b.[143],0) as [143],isnull(b.[191],0) as [191],isnull(b.[27],0) as [27] "
                SQL = SQL & "From WO as a inner join (Select WO.WO,WO.AssemblyNO,SN_WO.CurrentProcessID, count(*) as qty from SN_WO Inner join WO on SN_WO.WO=WO.WO Group by WO.WO,WO.AssemblyNO,SN_WO.CurrentProcessID) AS SourceTable "
                SQL = SQL & "PIVOT (avg(qty) FOR CurrentProcessID IN ([2],[66], [67], [12], [11], [13],[44],[49],[50],[38],[162],[80],[57],[96],[178],[29],[131],[132],[199],[76],[9],[35],[45],[180],[143],[191],[27])"
                SQL = SQL & ") AS b on a.WO=b.WO inner join tblAssembly as c on  a.AssemblyNO=c.AssemblyNO inner join customer as d on a.CustomerCode=d.CustomerCode "
                SQL = SQL & "Where  status <>'Closed' and Status<>'Complete' and status <>'Failed Close' and Status <>'Complete - No Charges' and datediff(day,ScheduledStart,getdate())<=31 "
                SQL = SQL & "order by DateStarted"
            End If
            Dim conn As New SqlConnection(strConnString)
            Dim cmd As New SqlCommand(SQL, conn)
            ds = New DataSet
            Dim dt As DataTable
            Try
                da = New SqlDataAdapter(cmd)
                da.Fill(ds, "TblSumaryProduction")
                dt = ds.Tables("TblSumaryProduction")
                dt.Columns.Add("PACKING")

                'For Each dr As DataRow In dt.Rows
                '    Me.ConnSQL = New SqlConnection
                '    Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("ShopfloorUQ").ConnectionString
                '    Me.ConnSQL.Open()
                '    dtr = Me.PopulateForm_11("[UHAN_CountSN_Packing_Jay]", dr(1).ToString.Trim)
                '    Try
                '        While dtr.Read
                '            dr(32) = dtr.Item("Total").ToString().Trim
                '        End While
                '        dtr.Close()
                '        Me.ConnSQL.Close()
                '    Catch ex As Exception
                '        MsgBox(ex.Message)
                '    End Try
                'Next

                For Each dr As DataRow In dt.Rows
                    Dim gDs As New DataSet
                    gDs = GetProcessFQA(dr(1).ToString)
                    Dim FQC As Integer = dr(9).ToString
                    Dim FQA As Integer = dr(8).ToString
                    If gDs.Tables("ProcessFQA").Rows.Count > 0 Then
                        dr(33) = FQA
                    Else
                        dr(33) = FQC
                    End If
                Next

                If dt.Rows.Count > 0 Then
                    I = 0
                    Do While I < dt.Rows.Count - 1
                        If CInt(dt.Rows(i)(4).ToString()) = CInt(dt.Rows(i)(33).ToString()) Then
                            dt.Rows(i).Delete()
                        End If
                        I += 1
                    Loop
                    dt.AcceptChanges()
                End If

                GridView2.EmptyDataText = "No Records Found"
                GridView2.DataSource = dt
                GridView2.DataBind()

            Catch ex As Exception
                Response.Write("<script type=""text/javascript"">alert(""No Data for this WO#."");</script")
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
    Protected Sub ExportToExcel(ByVal sender As Object, ByVal e As EventArgs) Handles btnExport.Click
        Try
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls")
            Response.Charset = ""
            Response.ContentType = "application/vnd.ms-excel"
            Dim sw As New StringWriter()
            Dim hw As New HtmlTextWriter(sw)

            GridView2.AllowPaging = False
            'GridView2.DataBind()


            'Change the Header Row back to white color
            GridView2.HeaderRow.Style.Add("background-color", "#FFFFFF")


            'Apply style to Individual Cells
            GridView2.HeaderRow.Cells(0).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(1).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(2).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(3).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(4).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(5).Style.Add("background-color", "#C2D69B")
            GridView2.HeaderRow.Cells(33).Style.Add("background-color", "#C2D69B")

            For i As Integer = 0 To GridView2.Rows.Count - 1
                Dim row As GridViewRow = GridView2.Rows(i)
                'Change Color back to white
                row.BackColor = System.Drawing.Color.White
                'Apply text style to each Row
                row.Attributes.Add("class", "textmode")
                'Apply style to Individual Cells of Alternating Row
                'If i Mod 2 <> 0 Then
                row.Cells(0).Style.Add("background-color", "#C2D69B")
                row.Cells(1).Style.Add("background-color", "#C2D69B")
                row.Cells(2).Style.Add("background-color", "#C2D69B")
                row.Cells(3).Style.Add("background-color", "#C2D69B")
                row.Cells(4).Style.Add("background-color", "#C2D69B")
                row.Cells(5).Style.Add("background-color", "#C2D69B")
                row.Cells(33).Style.Add("background-color", "#C2D69B")
                'End If
            Next
            GridView2.RenderControl(hw)

            'style to format numbers to string
            Dim style As String = "<style>.textmode{mso-number-format:\@;}</style>"
            Response.Write(style)

            Response.Output.Write(sw.ToString())

            Response.Flush()

            Response.End()

        Catch ex As Exception
            MessageBox(ex.Message)
        End Try
    End Sub
    Public Overloads Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
    End Sub
End Class
