Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System
<DataObject(True)> _
Public Class FALabDB

    <DataObjectMethod(DataObjectMethodType.Insert)> _
              Public Shared Sub InsertRepairReturnInfo(ByVal Wo As String, ByVal AssyNo As String, ByVal BatchID As String, _
                               ByVal Qty As Integer, ByVal Comment As String, ByVal Recipient As String, ByVal Sender As String, ByVal FromProcess As String, ByVal ToProcess As String, ByVal Shift As String, _
                                ByVal TransactionType As String, ByVal SnEnable As Boolean, ByVal FromProcessID As Integer, ByVal ToProcessID As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertRepairReturnInfo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRepairReturnInfo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int))
        pmtemp.Value = Qty


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150))
        pmtemp.Value = Comment


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipient", SqlDbType.NVarChar, 20))
        pmtemp.Value = Recipient


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sender", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sender



        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcess", SqlDbType.NVarChar, 50))
        pmtemp.Value = FromProcess


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcess", SqlDbType.NVarChar, 50))
        pmtemp.Value = ToProcess

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int))
        pmtemp.Value = FromProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int))
        pmtemp.Value = ToProcessID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        pmtemp.Value = Shift


        pmtemp = cmd.Parameters.Add(New SqlParameter("@TransactionType", SqlDbType.NVarChar, 20))
        pmtemp.Value = TransactionType


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SnEnable ", SqlDbType.Bit))
        pmtemp.Value = SnEnable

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


    <DataObjectMethod(DataObjectMethodType.Select)> _
       Public Shared Function dsRepairCenterRecvReturn(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRepairCenterRecvReturn", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRepairCenterRecvReturn"
        cmd.Parameters.AddWithValue("@WO", WO)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RepairCenterBalance")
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



    <DataObjectMethod(DataObjectMethodType.Select)> _
    Public Shared Function dsRepairCenterBalance() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRepairCenterBalance", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRepairCenterBalance"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RepairCenterBalance")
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


    <DataObjectMethod(DataObjectMethodType.Select)> _
                           Public Shared Function dsSnModuleWoHistory(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSnWoHistory", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnWoHistory"
        cmd.Parameters.AddWithValue("@SN", SN)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMAModuleRecvOrder")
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

    <DataObjectMethod(DataObjectMethodType.Select)> _
                        Public Shared Function dsRMAModuleRecvOrder(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMAModuleRecvOrder", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMAModuleRecvOrder"
        cmd.Parameters.AddWithValue("@SN", SN)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMAModuleRecvOrder")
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
                    Public Shared Sub InsertSNBatchSubRouteTransfer1( _
                   ByVal BatchID As String, _
                   ByVal WO As String, _
                   ByVal AssemblyNumber As String, _
                   ByVal QTY As Integer, _
                   ByVal Comments As String, _
                   ByVal Receipient As String, _
                   ByVal FromProcess As String, _
                   ByVal Shift As String, _
                   ByVal ToProcess As String, _
                   ByVal FromProcessID As Integer, _
                   ByVal ToProcessID As Integer, _
                   ByVal SNRouteEnable As Boolean, _
                   ByVal Sender As String, _
                   ByVal OriginalBatchID As String, _
                   ByVal SnStr As String, ByVal Status As String)

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertSNBatchSubRouteTransfer1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertSNBatchSubRouteTransfer1"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNumber", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If AssemblyNumber.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = AssemblyNumber

        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = QTY


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150, ParameterDirection.Input))

        If Comments.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Receipient", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Receipient


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FromProcess

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Shift

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = ToProcess


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = FromProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = ToProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SNRouteEnable", SqlDbType.Bit, ParameterDirection.Input))
        pmtemp.Value = SNRouteEnable

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sender", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Sender

        pmtemp = cmd.Parameters.Add(New SqlParameter("@OriginalBatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        If OriginalBatchID.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = OriginalBatchID
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SnStr", SqlDbType.NVarChar, 4000, ParameterDirection.Input))
        pmtemp.Value = SnStr


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Status", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Status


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





    <DataObjectMethod(DataObjectMethodType.Update)> _
                 Public Shared Sub InsertSNBatchSubRouteTransfer( _
                ByVal BatchID As String, _
                ByVal WO As String, _
                ByVal AssemblyNumber As String, _
                ByVal QTY As Integer, _
                ByVal Comments As String, _
                ByVal Receipient As String, _
                ByVal FromProcess As String, _
                ByVal Shift As String, _
                ByVal ToProcess As String, _
                ByVal FromProcessID As Integer, _
                ByVal ToProcessID As Integer, _
                ByVal SNRouteEnable As Boolean, _
                ByVal Sender As String, _
                ByVal OriginalBatchID As String, _
                ByVal SnStr As String)

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertSNBatchSubRouteTransfer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertSNBatchSubRouteTransfer"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If
     

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNumber", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If AssemblyNumber.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = AssemblyNumber

        End If
    
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = QTY


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150, ParameterDirection.Input))

        If Comments.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Receipient", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Receipient


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FromProcess

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Shift

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = ToProcess


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = FromProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = ToProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SNRouteEnable", SqlDbType.Bit, ParameterDirection.Input))
        pmtemp.Value = SNRouteEnable

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sender", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Sender

        pmtemp = cmd.Parameters.Add(New SqlParameter("@OriginalBatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        If OriginalBatchID.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = OriginalBatchID
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SnStr", SqlDbType.NVarChar, 4000, ParameterDirection.Input))
        pmtemp.Value = SnStr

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












    '<DataObjectMethod(DataObjectMethodType.Insert)> _
    '            Public Shared Sub InsertSubRouteTransferSummary( _
    '            ByVal BatchID As String, _
    '            ByVal WO As String, _
    '            ByVal AssemblyNumber As String, _
    '            ByVal QTY As Integer, _
    '            ByVal Comments As String, _
    '            ByVal Receipient As String, _
    '            ByVal FromProcess As String, _
    '            ByVal Shift As String, _
    '            ByVal ToProcess As String, _
    '            ByVal FromProcessID As Integer, _
    '            ByVal ToProcessID As Integer, _
    '            ByVal SNRouteEnable As Boolean, _
    '            ByVal Sender As String, _
    '            ByVal OriginalBatchID As String, _
    '            ByVal SnStr As String)




    '    Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '    Dim daDB As New SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim cmd As New SqlCommand("p_InsertSubRouteTransferSummary", con)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    cmd.CommandText = "p_InsertSubRouteTransferSummary"

    '    Dim pmtemp As SqlParameter
    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
    '    pmtemp.Value = BatchID

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
    '    pmtemp.Value = BatchID


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNumber", SqlDbType.NVarChar, 50, ParameterDirection.Input))
    '    pmtemp.Value = AssemblyNumber

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int, ParameterDirection.Input))
    '    pmtemp.Value = QTY


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150, ParameterDirection.Input))

    '    If Comments.Trim = "" Then
    '        pmtemp.Value = DBNull.Value
    '    Else
    '        pmtemp.Value = Comments
    '    End If


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Receipient", SqlDbType.NVarChar, 20, ParameterDirection.Input))
    '    pmtemp.Value = Receipient


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
    '    pmtemp.Value = FromProcess

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20, ParameterDirection.Input))
    '    pmtemp.Value = Shift

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcess", SqlDbType.NVarChar, 50, ParameterDirection.Input))
    '    pmtemp.Value = ToProcess


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int, ParameterDirection.Input))
    '    pmtemp.Value = FromProcessID

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int, ParameterDirection.Input))
    '    pmtemp.Value = ToProcessID

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@SNRouteEnable", SqlDbType.Bit, ParameterDirection.Input))
    '    pmtemp.Value = SNRouteEnable

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Sender", SqlDbType.NVarChar, 20, ParameterDirection.Input))
    '    pmtemp.Value = Sender

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@OriginalBatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
    '    If OriginalBatchID.Trim = "" Then
    '        pmtemp.Value = DBNull.Value
    '    Else
    '        pmtemp.Value = OriginalBatchID
    '    End If


    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@SnStr", SqlDbType.NVarChar, 4000, ParameterDirection.Input))
    '    pmtemp.Value = SnStr
    '    Try
    '        con.Open()
    '        cmd.ExecuteNonQuery()
    '        con.Close()
    '    Catch ex As Exception
    '        Throw
    '    Finally
    '        With cmd.Connection
    '            If .State = ConnectionState.Open Then
    '                .Close()
    '            End If
    '        End With
    '    End Try
    'End Sub













    <DataObjectMethod(DataObjectMethodType.Select)> _
                 Public Shared Function VerifySNSubRouteTransaction(ByVal SN As String, ByVal FromProcessID As Integer, ByVal ToProcessID As Integer) As String
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_VerifySNSubRouteTransaction", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_VerifySNSubRouteTransaction"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = SN

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = FromProcessID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = ToProcessID




        pmtemp = cmd.Parameters.Add(New SqlParameter("@Msg", SqlDbType.NVarChar, 50))
        pmtemp.Direction = ParameterDirection.Output







        Try
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
            Return CType(cmd.Parameters("@Msg").Value, String)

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
                          Public Shared Function dsDebugReceivedSNByDate(ByVal SDate As String, ByVal EDate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectDebugReceivedSNByDate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectDebugReceivedSNByDate"
        cmd.Parameters.AddWithValue("@SDate", SDate)

        cmd.Parameters.AddWithValue("@Edate", EDate)



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DebugReceivedSNByDate")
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




    <DataObjectMethod(DataObjectMethodType.Select)> _
                      Public Shared Function dsSnDebugDetail(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSnDebugDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnDebugDetail"
        cmd.Parameters.AddWithValue("@SN", SN)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnDebugDetail")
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
    <DataObjectMethod(DataObjectMethodType.Select)> _
                      Public Shared Function dsSNDebugRecvCloseStatus(ByVal Wo As String, ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSNDebugRecvCloseStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNDebugRecvCloseStatus"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If Wo.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = Wo

        End If



        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        If BatchID.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = BatchID
        End If
        pmtemp.Value = BatchID





        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNDebugRecvCloseStatus")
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






    <DataObjectMethod(DataObjectMethodType.Select)> _
                    Public Shared Function SelectSNDebugSummaryByWO(ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSNDebugReceivedQtyByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNDebugReceivedQtyByWO"
        cmd.Parameters.AddWithValue("@Wo", Wo)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNDebugReceivedQtyByWO")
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




    <DataObjectMethod(DataObjectMethodType.Select)> _
                 Public Shared Function SelectSNDebugReceivedQtyByWO(ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSNDebugReceivedQtyByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNDebugReceivedQtyByWO"
        cmd.Parameters.AddWithValue("@Wo", Wo)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNDebugReceivedQty")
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
              Public Shared Function dsSNDebuglogByWO(ByVal WO As String, ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSNDebuglogByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNDebuglogByWO"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = WO

        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        If BatchID.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = BatchID
        End If




        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNDebuglogByWO")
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
              Public Shared Sub updateSerilBoardDebugBatch(ByVal BatchID As String, ByVal UserID As String, ByVal Status As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_updateSerilBoardDebugBatch", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_updateSerilBoardDebugBatch"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Status", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = Status

        pmtemp = cmd.Parameters.Add(New SqlParameter("@User", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = UserID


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


    <DataObjectMethod(DataObjectMethodType.Update)> _
              Public Shared Sub UpdateSerilBoardDebugStatus(ByVal SN As String, ByVal BatchID As String, ByVal ReturnTo As String, ByVal UserID As String, ByVal NCR As String, ByVal Comments As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_UpdateSerilBoardDebugStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateSerilBoardDebugStatus"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = SN

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ReturnTo", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = ReturnTo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = UserID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 150, ParameterDirection.Input))
        If Comments.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@NCR", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        If NCR.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = NCR
        End If
        pmtemp.Value = NCR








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








    <DataObjectMethod(DataObjectMethodType.Select)> _
                               Public Shared Function dsFABatchReturnTo() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectFABatchReturnTo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectFABatchReturnTo"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FABatchReturnTo")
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
       Public Shared Function dsFailureBoardReturnTemplate(ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFailureBoardReturnTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFailureBoardReturnTemplate"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID ", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SerialBoardBatchInfos")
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

    <DataObjectMethod(DataObjectMethodType.Select)> _
                           Public Shared Function dsFAReceivingFrom() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectFAReceiveFrom", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectFAReceiveFrom"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FAReceivingFrom")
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
                        Public Shared Function dsSerialBoardBatchInfos(ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSerialBoardBatchInfos", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSerialBoardBatchInfos"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID ", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SerialBoardBatchInfos")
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
                        Public Shared Function dsSerialBoardDebugInfos(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSerialBoardDebugInfos", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSerialBoardDebugInfos"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SerialBoardDebugInfos")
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
                      Public Shared Function dsFailureModuleInfo(ByVal SN As String, ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFailureModuleInfo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFailureModuleInfo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FailureModuleInfo")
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
            Public Shared Sub InsertFailureAnalysisReceivedDetails(ByVal BatchID As String, ByVal SN As String, ByVal FailureDescription As String, ByVal Comments As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertFailureAnalysisReceivedDetails", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertFailureAnalysisReceivedDetails"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID.Trim

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = SN.Trim


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FailureDescription", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FailureDescription.Trim

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If Comments.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Comments.Trim
        End If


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





    <DataObjectMethod(DataObjectMethodType.Select)> _
                      Public Shared Function dsSerializedBoardDebugDetailTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSerializedBoardDebugDetailTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSerializedBoardDebugDetailTemplate"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SerializedBoardDebugDetailTemplate")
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


    <DataObjectMethod(DataObjectMethodType.Select)> _
                      Public Shared Function dsRevdSNBoardDebugTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRevdSNBoardDebugTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRevdSNBoardDebugTemplate"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RevdSNBoardDebugTemplate")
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

    <DataObjectMethod(DataObjectMethodType.Select)> _
                        Public Shared Function dsFailureMode() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFailureMode", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFailureMode"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FailureMode")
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
                     Public Shared Function dsFASReceivedWOStationStatus(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_selectFAReceivedWOStationStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_selectFAReceivedWOStationStatus"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NVarChar, 50))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FASReceivedWOStationStatus")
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
                  Public Shared Function dsSnReceivedWOStationStatus(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_selectSnReceivedWOStationStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_selectSnReceivedWOStationStatus"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnReceivedWOStationStatus")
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
            Public Shared Function GetdsFASNDebugdetailInfo(ByVal SN As String, ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectFASNDebugdetailInfo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectFASNDebugdetailInfo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 10))
        pmtemp.Value = BatchID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FASNDebugdetailInfo")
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
            Public Shared Function GetdsFaReceivedDetail(ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFaReceivedDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFaReceivedDetail"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 10))
        pmtemp.Value = BatchID



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivedDetail")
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
            Public Shared Function GetdsFaReturnDetail(ByVal ReturnID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFaReturnDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFaReturnDetail"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ReturnID", SqlDbType.Int))
        pmtemp.Value = ReturnID



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FaReturnDetail")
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
                Public Shared Function dsFALevel1InventoryDetail(ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFALevel1InventoryDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFALevel1InventoryDetail"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ALevel1InventoryDetail")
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
           Public Shared Function dsBalancedSn(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectBalancedSn", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectBalancedSn"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "BalancedSn")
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
       Public Shared Function dsFAInventorySummaryDetail(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFAInventorySummary2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFAInventorySummary2"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FAInventorySummary2")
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
        Public Shared Function dsFAInventorySummary(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFAInventorySummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFAInventorySummary"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO




        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FAInventorySummary")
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
     Public Shared Function dsFADebugLofDetail(ByVal BatchID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFADebugLofDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFADebugLofDetail"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FADebugLofDetail")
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
            Public Shared Sub UpdateFailureBatchStatus(ByVal BatchID As String, ByVal WO As String, ByVal UserID As String, ByVal OrderDebugStatus As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_UpdateFailureBatchStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateFailureBatchStatus"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = UserID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@OrderDebugStatus", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = OrderDebugStatus


        Try
            con.Open()
            cmd.ExecuteScalar()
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



    <DataObjectMethod(DataObjectMethodType.Select)> _
         Public Shared Function CheckFailureBatchID(ByVal BatchID As String, ByVal WO As String) As String
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_CheckFailureBatchID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_CheckFailureBatchID"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO




        pmtemp = cmd.Parameters.Add(New SqlParameter("@CheckStatus", SqlDbType.NVarChar, 10))
        pmtemp.Direction = ParameterDirection.Output
        Try
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
            Return CType(cmd.Parameters("@CheckStatus").Value, String)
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
    Public Shared Function dsFailureAnalysisTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFailureAnalysisTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFailureAnalysisTemplate"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FailureAnalysisTemplate")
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

    'Create proc [dbo].[p_InsertFailureModuleDebugDetail]
    '@SN nvarchar(50),
    '@BatchID  nvarchar(30) , 
    '@WO nvarchar(50), 
    '@Defect nvarchar(50), 
    '@Location nvarchar(20) , 
    '@Status nvarchar(10), 
    '@Comment nvarchar(150), 
    '@UserID nvarchar(20),
    '@ActionTaken	nvarchar(50),	
    '@BadDateCode nvarchar(50)	,
    '@NewComponentID nvarchar(50)

    <DataObjectMethod(DataObjectMethodType.Insert)> _
            Public Shared Sub InsertFailureModuleDebugDetail(ByVal Wo As String, ByVal SN As String, ByVal BatchID As String, ByVal Defect As String, _
                             ByVal Location As String, ByVal Comment As String, ByVal UserID As String, ByVal Status As String, ByVal ActionTaken As String, ByVal BadDateCode As String, ByVal NewComponentID As String, ByVal Shift As String, ByVal TesterID As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        'Dim daDB As New SqlClient.SqlDataAdapter
        'Dim ds As New System.Data.DataSet
        Dim cmd As New SqlCommand("p_InsertFailureModuleDebugDetail1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertFailureModuleDebugDetail1"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN



        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo





        pmtemp = cmd.Parameters.Add(New SqlParameter("@Defect", SqlDbType.NVarChar, 50))
        pmtemp.Value = Defect


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Location", SqlDbType.NVarChar, 20))
        pmtemp.Value = Location

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Status", SqlDbType.NVarChar, 10))
        pmtemp.Value = Status

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150))
        If Comment.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Comment
        End If





        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20))
        pmtemp.Value = UserID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ActionTaken", SqlDbType.NVarChar, 50))
        pmtemp.Value = ActionTaken


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BadDateCode", SqlDbType.NVarChar, 50))
        If BadDateCode.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = BadDateCode

        End If




        pmtemp = cmd.Parameters.Add(New SqlParameter("@NewComponentID", SqlDbType.NVarChar, 50))
        If NewComponentID.Trim = "" Then
            pmtemp.Value = DBNull.Value

        Else
            pmtemp.Value = NewComponentID

        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        pmtemp.Value = Shift


        pmtemp = cmd.Parameters.Add(New SqlParameter("@TesterID", SqlDbType.Int))
        pmtemp.Value = TesterID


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










    <DataObjectMethod(DataObjectMethodType.Insert)> _
         Public Shared Sub InsertFailureDetailInfo(ByVal Wo As String, ByVal SN As String, ByVal BatchID As String, ByVal Defect As String, _
                          ByVal Location As String, ByVal Comment As String, ByVal UserID As String, ByVal Status As String, ByVal ActionTaken As String, ByVal Failure As String, ByVal TesterID As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        'Dim daDB As New SqlClient.SqlDataAdapter
        'Dim ds As New System.Data.DataSet
        Dim cmd As New SqlCommand("p_InsertFailureDetail2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertFailureDetail2"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@Defect", SqlDbType.NVarChar, 50))
        pmtemp.Value = Defect


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Location", SqlDbType.NVarChar, 20))
        pmtemp.Value = Location

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Status", SqlDbType.NVarChar, 10))
        pmtemp.Value = Status

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150))
        pmtemp.Value = Comment


        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20))
        pmtemp.Value = UserID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ActionTaken", SqlDbType.NVarChar, 50))
        pmtemp.Value = ActionTaken


        pmtemp = cmd.Parameters.Add(New SqlParameter("@failure", SqlDbType.NVarChar, 50))
        If Failure = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Failure
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@TesterID", SqlDbType.Int))
        pmtemp.Value = TesterID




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

    'Create proc [dbo].[p_InsertRMAreceivingInfo3]
    '@WO Nvarchar(50),
    '@AssyNo Nvarchar(50),
    '@BatchID Nvarchar(30),
    '@Qty int,
    '@Comment  nvarchar(150),
    '@Recipient Nvarchar(20),
    '@Sender Nvarchar(20),
    '@ToProcess Nvarchar(50),
    '@FromProcess Nvarchar(50),
    '@Shift Nvarchar(20),
    '@TransactionType Nvarchar(20)




    <DataObjectMethod(DataObjectMethodType.Select)> _
         Public Shared Function ValidationRepairReturn(ByVal WO As String, ByVal BatchID As String, ByVal ToProcessID As Integer) As String
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectValidationRepairReturn", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectValidationRepairReturn"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int, 30, ParameterDirection.Input))
        pmtemp.Value = ToProcessID







        pmtemp = cmd.Parameters.Add(New SqlParameter("@Msg", SqlDbType.NVarChar, 150))
        pmtemp.Direction = ParameterDirection.Output
        Try
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
            Return CType(cmd.Parameters("@Msg").Value, String)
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
         Public Shared Sub InsertRMAreceivingInfo3(ByVal Wo As String, ByVal AssyNo As String, ByVal BatchID As String, _
                          ByVal Qty As Integer, ByVal Comment As String, ByVal Recipient As String, ByVal Sender As String, _
                          ByVal FromProcess As String, ByVal ToProcess As String, ByVal Shift As String, ByVal TransactionType As String, _
                          ByVal SnEnable As Boolean, ByVal FromID As Integer, ByVal ToID As Integer, ByVal RecipientID As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertRMAreceivingInfo3", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMAreceivingInfo3"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int))
        pmtemp.Value = Qty


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150))
        pmtemp.Value = Comment


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipient", SqlDbType.NVarChar, 20))
        pmtemp.Value = Recipient


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sender", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sender



        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcess", SqlDbType.NVarChar, 50))
        pmtemp.Value = FromProcess


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcess", SqlDbType.NVarChar, 50))
        pmtemp.Value = ToProcess




        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        pmtemp.Value = Shift


        pmtemp = cmd.Parameters.Add(New SqlParameter("@TransactionType", SqlDbType.NVarChar, 20))
        pmtemp.Value = TransactionType



        pmtemp = cmd.Parameters.Add(New SqlParameter("@FromProcessID", SqlDbType.Int))
        pmtemp.Value = FromID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ToProcessID", SqlDbType.Int))
        pmtemp.Value = ToID




        pmtemp = cmd.Parameters.Add(New SqlParameter("@SnEnable", SqlDbType.Bit))
        pmtemp.Value = SnEnable

        pmtemp = cmd.Parameters.Add(New SqlParameter("@RecipientID", SqlDbType.NVarChar, 20))
        pmtemp.Value = RecipientID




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







    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Sub InsertRMAreceivingInfo1(ByVal Wo As String, ByVal AssyNo As String, ByVal BatchID As String, ByVal ReceivingDate As String, _
                       ByVal Qty As Integer, ByVal Comment As String, ByVal User As String, ByVal ReceivedFrom As String, ByVal Shift As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        'Dim daDB As New SqlClient.SqlDataAdapter
        'Dim ds As New System.Data.DataSet
        Dim cmd As New SqlCommand("p_InsertRMAreceivingInfo2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMAreceivingInfo2"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@BatchID", SqlDbType.NVarChar, 30))
        pmtemp.Value = BatchID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ReceivingDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = ReceivingDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int))
        pmtemp.Value = Qty


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comment", SqlDbType.NVarChar, 150))
        pmtemp.Value = Comment


        pmtemp = cmd.Parameters.Add(New SqlParameter("@User", SqlDbType.NVarChar, 20))
        pmtemp.Value = User

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ReceivedFrom", SqlDbType.NVarChar, 50))
        pmtemp.Value = ReceivedFrom

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        pmtemp.Value = Shift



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
