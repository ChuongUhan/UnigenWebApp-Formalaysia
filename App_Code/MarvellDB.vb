Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System
<DataObject(True)> _
Public Class MarvellDB


    <DataObjectMethod(DataObjectMethodType.Fill)> _
              Public Shared Function dsMarvellShippingSummary(ByVal SO As String, ByVal DeliveryID As String) As DataSet

        Dim con As SqlConnection = New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("P_SelectMarvellShippingSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_SelectMarvellShippingSummary"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 20))
        If SO = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = SO
        End If




        pmtemp = cmd.Parameters.Add(New SqlParameter("@DeliveryID", SqlDbType.NVarChar, 20))

        If DeliveryID = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DeliveryID
        End If




        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MarvellShippingSummary")
            con.Close()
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





    <DataObjectMethod(DataObjectMethodType.Fill)> _
              Public Shared Function GetdsModuleyTraySummary(ByVal TrayID As String) As DataSet

        Dim con As SqlConnection = New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_selectQAScanSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectQAScanSummary"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TrayID", SqlDbType.NVarChar, 40))
        If TrayID = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = TrayID
        End If
        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SummaryByTrayID")
            con.Close()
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




    <DataObjectMethod(DataObjectMethodType.Fill)> _
             Public Shared Function GetdsModuleSNByTrayID(ByVal TrayID As String) As DataSet


        Dim con As SqlConnection = New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_SelectModuleSNByTrayID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectModuleSNByTrayID"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@TrayID", SqlDbType.NVarChar, 40))
        If TrayID = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = TrayID
        End If
        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNByTrayID")
            con.Close()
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
