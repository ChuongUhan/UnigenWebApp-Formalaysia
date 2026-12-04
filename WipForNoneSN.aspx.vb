Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Partial Class WipForNoneSN
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim strConnString As String = ConfigurationManager.ConnectionStrings("WipForNoneSN").ConnectionString
            Dim StrSql As String
            StrSql = "UHAN_Wip_ForNoneSN_Web"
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
                GridView1.EmptyDataText = "No Records Found"
                GridView1.DataSource = dt 'ds.Tables("TblSumaryProduction")
                GridView1.DataBind()
            Catch ex As Exception
                Response.Write("<script type=""text/javascript"">alert(""No Production."");</script") 'MsgBox("No Production ", MsgBoxStyle.Information, "WIP System")
            Finally
                conn.Close()
                conn.Dispose()
            End Try
        End If
      
    End Sub
End Class
