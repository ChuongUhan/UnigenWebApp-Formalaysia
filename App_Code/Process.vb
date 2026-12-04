Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
Public Class Process

    <DataObjectMethod(DataObjectMethodType.Select)> _
    Public Shared Function GetAllProcess() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAllProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAllProcess"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllProcess")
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
End Class
