Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

Public Class ControlNumber

    Public Shared Function GetControlNum() As String
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_GetControlNum", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_GetControlNum"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ControlNum", SqlDbType.NVarChar, 10))
        pmtemp.Direction = ParameterDirection.Output
        Try
            con.Open()
            cmd.ExecuteNonQuery()
            Return CType(cmd.Parameters("@ControlNum").Value, String)
            con.Close()
        Catch err As SqlClient.SqlException
            Throw err
        Finally
            con.Close()
        End Try
    End Function

End Class
