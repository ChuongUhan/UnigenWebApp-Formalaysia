Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System

Public Class BoardSNBarcode




   



    <DataObjectMethod(DataObjectMethodType.Fill)> _
                                 Public Shared Function dsCurrentSnWIPProcess(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectCurrentSnWIPProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectCurrentSnWIPProcess"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP6")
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
                              Public Shared Function dsSubTransHistory(ByVal SubTransactionID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_selectSubTransHistory", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSubTransHistory"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SubTransactionID", SqlDbType.Int))
        pmtemp.Value = SubTransactionID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP5")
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
                           Public Shared Function dsSNWIPSubDetail(ByVal WO As String, ByVal ProcessID As Integer, ByVal ProcessName As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSNWIPSubDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNWIPSubDetail"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 30))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessName", SqlDbType.NVarChar, 50))
        pmtemp.Value = ProcessName


     

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP4")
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
                            Public Shared Function dsSnBoardProcessScanedGroup(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSnBoardProcessScanedGroup", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnBoardProcessScanedGroup"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 30))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnBoardProcessScaned")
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
                        Public Shared Function dsSNWIPDetail(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSNWIPDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNWIPDetail"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 30))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP3")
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
                      Public Shared Function dsGivenWOSNWIP(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectGivenWOSNWIP1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectGivenWOSNWIP1"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 30))
        pmtemp.Value = WO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP2")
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
                         Public Shared Function GetdsProcessClassID(ByVal ProcessID As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectProcessClassID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectProcessClassID"
    
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessClassID", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            Return CType(cmd.Parameters("@ProcessClassID").Value, Integer)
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
                      Public Shared Function GetdsGeneralSNWIP(ByVal StrWO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectGeneralSNWIP1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectGeneralSNWIP1"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@StrWO", SqlDbType.NVarChar, 4000))
        pmtemp.Value = StrWO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWIP")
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
                      Public Shared Function GetdsSNBoardStatusInAllProcess(ByVal SN As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSNBoardStatusInAllProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNBoardStatusInAllProcess"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BoardSN", SqlDbType.NVarChar, 30))
        If SN.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = SN
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNBoardStatusInAllProcess")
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
                  Public Shared Function GetdsSnlOG(ByVal SN As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSnLOG", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnLOG"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        If SN.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = SN
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnLOG")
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
                   Public Shared Function GetdsSnSnListwithWOProcrssStatus(ByVal WO As String, ByVal ProcessID As Integer, ByVal Status As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSnListwithWOProcrssStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnListwithWOProcrssStatus"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Status", SqlDbType.NVarChar, 50))
        If Status.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = Status
        End If





        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnList")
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
               Public Shared Function GetdsSnPFQtyAtEachProcessWo(ByVal WO As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("SelectSnPFQtyAtEachProcessWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "SelectSnPFQtyAtEachProcessWo"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnPFQtyAtEachProcessWo")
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
                 Public Shared Function GetdsCrossTableSnPFQtyAtEachProcess() As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("SelectCrossTableSnPFQtyAtEachProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "SelectCrossTableSnPFQtyAtEachProcess"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CrossTableSnPFQtyAtEachProcess")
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
             Public Shared Function GetdsCrossTableSnPFQtyAtEachProcessWo(ByVal WO As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("SelectCrossTableSnPFQtyAtEachProcessWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "SelectCrossTableSnPFQtyAtEachProcessWo"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CrossTableSnPFQtyAtEachProcessWo")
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
          Public Shared Function GetdsBoardPassFailStatus(ByVal SN As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectBoardPassFailStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectBoardPassFailStatus"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BoardSN", SqlDbType.NVarChar, 50))
        If SN.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = SN
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "BoardPassFailStatus")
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
         Public Shared Function InsertBoardPassFailStatus2(ByVal BoardSN As String, ByVal ProcessID As String, ByVal PFStatus As String, _
         ByVal Side As String, ByVal DefectID As String, ByVal SymptomID As String, _
         ByVal user As String, ByVal DefectLoc As String, _
         ByVal FailureModeID As String, ByVal Comments As String, ByVal LineName As String, ByVal Shift As String) As String

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_InsertBoardPassFailStatus2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertBoardPassFailStatus2"

        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BoardSN", SqlDbType.NVarChar, 30))
        If BoardSN = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = BoardSN.Trim
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@PFStatus", SqlDbType.NVarChar, 10))
        pmtemp.Value = PFStatus

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Side", SqlDbType.NVarChar, 10))
        If Side = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Side

        End If




        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectID", SqlDbType.Int))
        If DefectID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SymptomID", SqlDbType.Int))
        If SymptomID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = SymptomID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@user", SqlDbType.NVarChar, 20))
        If user = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = user
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectLoc", SqlDbType.NVarChar, 20))
        If DefectLoc = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectLoc
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FailureModeID", SqlDbType.NVarChar, 20))
        If FailureModeID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = FailureModeID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 50))
        If Comments = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@StationName", SqlDbType.NVarChar, 20))
        If LineName = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = LineName
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        If Shift = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Shift
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Msg", SqlDbType.NVarChar, 50))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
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
       Public Shared Function InsertBoardPassFailStatus1(ByVal BoardSN As String, ByVal ProcessID As String, ByVal PFStatus As String, _
       ByVal Side As String, ByVal DefectID As String, ByVal SymptomID As String, _
       ByVal user As String, ByVal DefectLoc As String, _
       ByVal FailureModeID As String, ByVal Comments As String, ByVal LineName As String, ByVal Shift As String) As String

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_InsertBoardPassFailStatus1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertBoardPassFailStatus1"

        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BoardSN", SqlDbType.NVarChar, 30))
        If BoardSN = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = BoardSN.Trim
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@PFStatus", SqlDbType.NVarChar, 10))
        pmtemp.Value = PFStatus

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Side", SqlDbType.NVarChar, 10))
        If Side = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Side

        End If




        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectID", SqlDbType.Int))
        If DefectID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SymptomID", SqlDbType.Int))
        If SymptomID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = SymptomID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@user", SqlDbType.NVarChar, 20))
        If user = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = user
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectLoc", SqlDbType.NVarChar, 20))
        If DefectLoc = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectLoc
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FailureModeID", SqlDbType.NVarChar, 20))
        If FailureModeID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = FailureModeID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 50))
        If Comments = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@StationName", SqlDbType.NVarChar, 20))
        If LineName = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = LineName
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        If Shift = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Shift
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Msg", SqlDbType.NVarChar, 50))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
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
    Public Shared Sub InsertBoardPassFailStatus(ByVal BoardSN As String, ByVal ProcessID As String, ByVal PFStatus As String, _
    ByVal Side As String, ByVal DefectID As String, ByVal SymptomID As String, _
    ByVal user As String, ByVal DefectLoc As String, _
    ByVal FailureModeID As String, ByVal Comments As String, ByVal LineName As String, ByVal Shift As String)

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_InsertBoardPassFailStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertBoardPassFailStatus"

        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@BoardSN", SqlDbType.NVarChar, 30))
        If BoardSN = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = BoardSN.Trim
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@PFStatus", SqlDbType.NVarChar, 10))
        pmtemp.Value = PFStatus

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Side", SqlDbType.NVarChar, 10))
        If Side = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Side

        End If




        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectID", SqlDbType.Int))
        If DefectID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SymptomID", SqlDbType.Int))
        If SymptomID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = SymptomID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@user", SqlDbType.NVarChar, 20))
        If user = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = user
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectLoc", SqlDbType.NVarChar, 20))
        If DefectLoc = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = DefectLoc
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FailureModeID", SqlDbType.NVarChar, 20))
        If FailureModeID = 0 Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = FailureModeID
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 50))
        If Comments = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Comments
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@StationName", SqlDbType.NVarChar, 20))
        If LineName = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = LineName
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20))
        If Shift = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Shift
        End If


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

    <DataObjectMethod(DataObjectMethodType.Fill)> _
        Public Shared Function GetdsAssyWoBySN(ByVal SN As String) As DataSet


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_selectAssyWoBySN", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssyWoBySN"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        If SN.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = SN
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyWoBySN")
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
