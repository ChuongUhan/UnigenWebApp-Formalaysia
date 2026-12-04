Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
Public Class ComponentCompare


    <DataObjectMethod(DataObjectMethodType.Fill)> _
                          Public Shared Function dsDebugReceivedSNByDate(ByVal Wo As String, ByVal BOMID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Dim cmd As New SqlCommand("p_SelectScanedComponentOnWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectScanedComponentOnWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BOMID", SqlDbType.Int))
        pmtemp.Value = BOMID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ScanedComponentOnWO")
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

    <DataObjectMethod(DataObjectMethodType.Update)> _
    Public Sub SendScanedComponentOnWO(ByVal Wo As String, ByVal BOMID As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SendScanedComponentOnWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SendScanedComponentOnWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BOMID", SqlDbType.Int))
        pmtemp.Value = BOMID

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        Catch ex As Exception
            Throw
        Finally
            With cmd.Connection
                If .State = ConnectionState.Open Then
                    .Close()
                End If
            End With
        End Try
    End Sub
End Class
