Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System

Public Class HDDSN





    <DataObjectMethod(DataObjectMethodType.Fill)> _
                            Public Shared Function dsHDDStatusByWO(ByVal WO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDStatusByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDStatusByWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 20))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "HDDStatusByWO")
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
                            Public Shared Function dsHDDMRBperWO(ByVal WO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDMRBperWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDMRBperWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 20))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Discrpency")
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
                         Public Shared Function dsHDDSerialNumberDiscrpency(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDSerialNumberDiscrpencyBetweenMORFileAndReceivedConfirmed", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDSerialNumberDiscrpencyBetweenMORFileAndReceivedConfirmed"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@MOR", SqlDbType.NVarChar, 20))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Discrpency")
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
                     Public Shared Function dsMORSummarybySo(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectMORSummarybySo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectMORSummarybySo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 20))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MORSummarybySo")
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
                  Public Shared Function dsMORModelSummarybySo(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectMORModelSummarybySo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectMORModelSummarybySo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 20))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MORModelSummarybySo")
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
                  Public Shared Function dsHDDReceivedConfirmedHDDBoxByMORPallet(ByVal MOR As String, ByVal Pallet As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDReceivedConfirmedHDDBoxByMORPallet", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDReceivedConfirmedHDDBoxByMORPallet"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@MOR", SqlDbType.NVarChar, 20))
        pmtemp.Value = MOR



        pmtemp = cmd.Parameters.Add(New SqlParameter("@Pallet", SqlDbType.NVarChar, 40))
        pmtemp.Value = Pallet


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "HDDReceivedConfirmedHDDByMOR")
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
               Public Shared Function dsReceivedVerifiedHDDDetail(ByVal Pallet As String, ByVal Model As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectReceivedVerifiedHDDDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectReceivedVerifiedHDDDetail"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Pallet", SqlDbType.NVarChar, 20))
        pmtemp.Value = Pallet



        pmtemp = cmd.Parameters.Add(New SqlParameter("@Model", SqlDbType.NVarChar, 20))
        pmtemp.Value = Model


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivedVerifiedHDDDetail")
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
                 Public Shared Function dsHDDDiscrepancySummary(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDDiscrepancySummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDDiscrepancySummary"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 20))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DiscrepancySummary")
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
             Public Shared Function dsVerifiedMORBoxSummary(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectVerifiedMORBoxSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectVerifiedMORBoxSummary"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 20))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "VerifiedMORBoxSummary")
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




    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Sub InsertHDDSO(ByVal StoreDirectory As String, _
          ByVal FileType As String, _
          ByVal FileName As String, _
          ByVal FileSize As String, ByVal SONumber As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertHDDSO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertHDDSO"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@StoreDirectory", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = StoreDirectory
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileType
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileName
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileSize

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SONumber", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = SONumber

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub
    <DataObjectMethod(DataObjectMethodType.Fill)> _
          Public Shared Function DsHDDSO(ByVal SO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDSO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDSO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SO", SqlDbType.NVarChar, 40))
        pmtemp.Value = SO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "HDDSO")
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
                   Public Shared Function GetdsHDDProcessDetail(ByVal SO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDProcessDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDProcessDetail"
        cmd.Parameters.AddWithValue("@SO", SO)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "HDDProcessDetail")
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
                Public Shared Function GetdsHDDProcessDetailSummary(ByVal SO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectHDDProcessDetailSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectHDDProcessDetailSummary"
        cmd.Parameters.AddWithValue("@SO", SO)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "HDDProcessDetailSummary")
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
