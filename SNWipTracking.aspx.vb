Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Partial Class SNWipTracking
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
            'Begin Karik
            'Dim strConnString As String = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
            'Dim StrSql As String
            'StrSql = "SP_Productivity_Model_Web"
            'Dim da As SqlDataAdapter
            'Dim conn As New SqlConnection(strConnString)
            'Dim cmd As New SqlCommand(StrSql, conn)
            'Dim ds As DataSet
            'cmd.CommandType = CommandType.StoredProcedure
            'ds = New DataSet
            'Dim dt As DataTable
            'Try
            '    da = New SqlDataAdapter(cmd)
            '    da.Fill(ds, "TblSumaryProduction")
            '    dt = ds.Tables("TblSumaryProduction")
            '    dt.Columns.Add("Packed")

            '    dt.Columns("66").SetOrdinal(7)
            '    dt.Columns("67").SetOrdinal(8)
            '    dt.Columns("162").SetOrdinal(9)
            '    dt.Columns("2").SetOrdinal(10)
            '    dt.Columns("44").SetOrdinal(11)
            '    dt.Columns("80").SetOrdinal(12)
            '    dt.Columns("49").SetOrdinal(13)
            '    dt.Columns("38").SetOrdinal(14)
            '    dt.Columns("50").SetOrdinal(15)
            '    dt.Columns("57").SetOrdinal(16)
            '    dt.Columns("13").SetOrdinal(17)
            '    dt.Columns("12").SetOrdinal(18)
            '    dt.Columns("11").SetOrdinal(19)

            '    For Each dr As DataRow In dt.Rows
            '        Select Case dr(5)
            '            Case 1
            '                Me.ConnSQL = New SqlConnection
            '                Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
            '                Me.ConnSQL.Open()
            '                dtr = Me.PopulateForm_11("UHAN_CountSN_Packing", dr(2).ToString.Trim)
            '                Try
            '                    While dtr.Read
            '                        dr(20) = dtr.Item("Total").ToString().Trim '"99999"
            '                    End While
            '                    dtr.Close()
            '                    Me.ConnSQL.Close()
            '                Catch ex As Exception
            '                    MsgBox(ex.Message)
            '                End Try
            '            Case 0
            '                Me.ConnSQL = New SqlConnection
            '                Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("CheckSerial").ConnectionString
            '                Me.ConnSQL.Open()
            '                dtr = Me.PopulateForm_11("SP_Count_Serial_1", dr(2).ToString.Trim)
            '                Try
            '                    While dtr.Read
            '                        dr(20) = dtr.Item("Total").ToString().Trim '"99999"
            '                    End While
            '                    dtr.Close()
            '                    Me.ConnSQL.Close()
            '                Catch ex As Exception
            '                    MsgBox(ex.Message)
            '                End Try
            '            Case 2
            '                dr(20) = "0"
            '        End Select
            '    Next

            '    For Each dr As DataRow In dt.Rows
            '        Select Case dr(6)
            '            Case 0
            '                dr(18) = CInt(dr(18)) - CInt(dr(20))
            '            Case 1
            '                dr(19) = CInt(dr(19)) - CInt(dr(20))
            '        End Select
            '    Next
            'End Karik
            'Begin Jay
            Dim strConnString As String = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
            Dim StrSql As String
            StrSql = "UHAN_Wip_Tracking_On_Web_Jay_1"
            Dim da As SqlDataAdapter
            Dim conn As New SqlConnection(strConnString)
            Dim cmd As New SqlCommand(StrSql, conn)
            Dim ds As DataSet
            cmd.CommandType = CommandType.StoredProcedure
            ds = New DataSet
            Dim dt As DataTable
            Try
                da = New SqlDataAdapter(cmd)
                da.Fill(ds, "TblSumaryProduction")
                dt = ds.Tables("TblSumaryProduction")
                dt.Columns.Add("Packed")

                dt.Columns("66").SetOrdinal(7)
                dt.Columns("67").SetOrdinal(8)
                dt.Columns("162").SetOrdinal(9)
                dt.Columns("2").SetOrdinal(10)
                dt.Columns("44").SetOrdinal(11)
                dt.Columns("80").SetOrdinal(12)
                dt.Columns("49").SetOrdinal(13)
                dt.Columns("38").SetOrdinal(14)
                dt.Columns("50").SetOrdinal(15)
                dt.Columns("57").SetOrdinal(16)
                dt.Columns("206").SetOrdinal(17)
                dt.Columns("13").SetOrdinal(18)
                dt.Columns("96").SetOrdinal(19)
                dt.Columns("207").SetOrdinal(20)
                dt.Columns("178").SetOrdinal(21)
                dt.Columns("12").SetOrdinal(22)
                dt.Columns("11").SetOrdinal(23)

               

                For Each dr As DataRow In dt.Rows
                    Select Case dr(5)
                        Case 1
                            Me.ConnSQL = New SqlConnection
                            Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
                            Me.ConnSQL.Open()
                            dtr = Me.PopulateForm_11("UHAN_CountSN_Packing", dr(2).ToString.Trim)
                            Try
                                While dtr.Read
                                    dr(24) = dtr.Item("Total").ToString().Trim '"99999"
                                End While
                                dtr.Close()
                                Me.ConnSQL.Close()
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        Case 0
                            Me.ConnSQL = New SqlConnection
                            Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("CheckSerial").ConnectionString
                            Me.ConnSQL.Open()
                            dtr = Me.PopulateForm_11("SP_Count_Serial_1", dr(2).ToString.Trim)
                            Try
                                While dtr.Read
                                    dr(24) = dtr.Item("Total").ToString().Trim '"99999"
                                End While
                                dtr.Close()
                                Me.ConnSQL.Close()
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        Case 2
                            dr(24) = "0"
                    End Select
                Next

                For Each dr As DataRow In dt.Rows
                    Select Case dr(6)
                        Case 0
                            dr(22) = CInt(dr(22)) - CInt(dr(24))
                        Case 1
                            dr(23) = CInt(dr(23)) - CInt(dr(24))
                            If dr(23) < 0 Then
                                'An gia tri Am
                                dr(23) = 0
                            End If
                    End Select
                Next
                'To Blank out if WO has not route
                'For Each dr As DataRow In dt.Rows
                '    Me.ConnSQL = New SqlConnection
                '    Me.ConnSQL.ConnectionString = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
                '    Me.ConnSQL.Open()                
                '    dtr = Me.PopulateForm_12("UHAN_Get_ProcessID_jay", dr(2).ToString.Trim, "66")
                '    Try
                '        'If dtr.HasRows = True Then
                '        '    If dtr.Read Then
                '        '        If dtr.Item("ProcessID").ToString().Trim <> "66" Then
                '        '            dr(7) = ""
                '        '        End If
                '        '    End If
                '        'Else
                '        '    dr(7) = ""
                '        'End If
                '        If dtr.HasRows = True Then
                '            If dtr.Read Then
                '            End If
                '        Else

                '        End If
                '        dtr.Close()
                '        Me.ConnSQL.Close()
                '    Catch ex As Exception
                '        MsgBox(ex.Message)
                '    End Try
                'Next
                'End Jay
                GridView1.EmptyDataText = "No Records Found"
                GridView1.DataSource = dt
                GridView1.DataBind()

              

            Catch ex As Exception
            Response.Write("<script type=""text/javascript"">alert(""No Production."");</script")
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        End If
      
    End Sub
    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then           
            
            e.Row.Cells(23).Text = "FQA"
            e.Row.Cells(22).Text = "FQC"
            e.Row.Cells(21).Text = "BI"
            e.Row.Cells(20).Text = "BI-INI"
            e.Row.Cells(19).Text = "ATE TEST"
            e.Row.Cells(18).Text = "FCT"
            e.Row.Cells(17).Text = "FCT-INI"
            e.Row.Cells(16).Text = "REWORK"
            e.Row.Cells(15).Text = "VERIFY2"
            e.Row.Cells(14).Text = "VERIFY"
            e.Row.Cells(13).Text = "ICT"
            e.Row.Cells(12).Text = "HIPOT"
            e.Row.Cells(11).Text = "WAVE"
            e.Row.Cells(10).Text = "AXI"
            e.Row.Cells(9).Text = "VPD"
            e.Row.Cells(8).Text = "AOI B"
            e.Row.Cells(7).Text = "AOI T"
        End If
    End Sub

    Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GridView1.RowCommand
      
    End Sub

    Protected Sub GridView1_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowCreated
        e.Row.Cells(5).Visible = False
        e.Row.Cells(6).Visible = False
        e.Row.Cells(14).Visible = False
        e.Row.Cells(15).Visible = False
        e.Row.Cells(19).Visible = False
    End Sub

End Class
