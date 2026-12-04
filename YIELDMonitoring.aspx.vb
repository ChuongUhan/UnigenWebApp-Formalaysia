Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Partial Class YIELDMonitoring
    Inherits System.Web.UI.Page
    Dim dr As SqlDataReader
    Dim cmd As SqlCommand
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim ds As DataSet
  
    Dim StrSql As String = ""
 
    Dim ConnSQL As SqlConnection
    Dim ds1 As DataSet
    Dim ds2 As DataSet
 
    Private Sub CreatDataSet()
        Dim strConnString As String = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
        Dim StrSql As String
        StrSql = "UHAN_PatternTest_Yield_Web"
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
            dt.Columns.Add("Total")
            dt.Columns.Add("Yield%")

            For Each dr As DataRow In dt.Rows
                
                dr(3) = CInt(dr(1)) + CInt(dr(2))

                dr(4) = FormatNumber(Math.Round(dr(2) / dr(3), 4) * 100, 2) & "%"

            Next


            GridView1.EmptyDataText = "No Records Found"
            GridView1.DataSource = dt
            GridView1.DataBind()

        Catch ex As Exception
            Throw
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    Private Sub CreatDataSet_FCT()
        Dim strConnString As String = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
        Dim StrSql As String
        StrSql = "UHAN_PatternTest_Yield_FCT_Web"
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
            dt.Columns.Add("Total")
            dt.Columns.Add("Yield%")

            For Each dr As DataRow In dt.Rows

                dr(3) = CInt(dr(1)) + CInt(dr(2))

                dr(4) = FormatNumber(Math.Round(dr(2) / dr(3), 4) * 100, 2) & "%"

            Next


            GridView2.EmptyDataText = "No Records Found"
            GridView2.DataSource = dt
            GridView2.DataBind()

        Catch ex As Exception
            Throw
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CreatDataSet()
            CreatDataSet_FCT()
        End If
    End Sub

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        Dim J As Integer = 0
        For J = 0 To GridView1.Rows.Count - 1
            Dim Percent As Integer
            Percent = Replace(GridView1.Rows(J).Cells(4).Text.ToString.Trim, "%", "")
            If Percent <= 95 Then
                GridView1.Rows(J).ForeColor = System.Drawing.Color.Red
            End If

        Next
    End Sub

    Protected Sub GridView2_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView2.RowDataBound
        Dim J As Integer = 0
        For J = 0 To GridView2.Rows.Count - 1
            Dim Percent As Integer
            Percent = Replace(GridView2.Rows(J).Cells(4).Text.ToString.Trim, "%", "")
            If Percent <= 97 Then
                GridView2.Rows(J).ForeColor = System.Drawing.Color.Red
            End If

        Next
    End Sub
End Class
