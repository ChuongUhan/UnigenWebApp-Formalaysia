Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient
Partial Class TRIAOI
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim strConnString As String = ConfigurationManager.ConnectionStrings("TRIAOI").ConnectionString
        Dim StrSql As String
        Dim dt As New DataTable
        dt.Columns.Add("hourday")
        dt.Columns.Add("qty")
        If Not IsPostBack Then
            Try
                StrSql = "Select count(*), TestTime,HourTestTime "
                StrSql = StrSql + "From( "
                StrSql = StrSql + "Select count(*) as icount,convert(date,TestTime,103) as TestTime, DATEPART(Hour,TestTime) as HourTestTime "
                StrSql = StrSql + "FROM          [dbo].[UHAN_TRI_AOI_HEADER] "
                StrSql = StrSql + "WHERE        (format(TestTime,'yyyy-MM-dd') >= "
                StrSql = StrSql + "(SELECT        TOP (1) DATEADD(day, - 2, format(MAX(TestTime), 'yyyy-MM-dd')) AS Expr1 "
                StrSql = StrSql + "FROM           [dbo].[UHAN_TRI_AOI_HEADER] where Line_No='2B' GROUP BY Line_No)) "
                StrSql = StrSql + "and Line_No='2B' and Status='pass' "
                StrSql = StrSql = ")A Group by TestTime,HourTestTime order by TestTime,HourTestTime"
                Dim conn As New SqlConnection(strConnString)
                Dim cmd As New SqlCommand(StrSql, conn)
                cmd.CommandType = CommandType.Text
                Dim rs As SqlDataReader

                rs = cmd.ExecuteReader
                If rs.HasRows = True Then
                    While rs.Read()
                        Dim r As DataRow = dt.NewRow
                        r("hourday") = rs("TestTime").ToString + "-" + rs("HourTestTime").ToString
                        r("qty") = rs("icount").ToString
                        dt.Rows.Add(r)
                    End While
                End If

            Catch ex As Exception

            End Try
        End If

    End Sub
End Class
