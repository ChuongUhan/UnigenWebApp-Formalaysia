Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

<DataObject(True)> _
Public Class TestingBD

    <DataObjectMethod(DataObjectMethodType.Select)> _
       Public Shared Function UpdateAlertToTesting(ByVal GuideID As String, ByVal ProcessID As Integer, ByVal LinkString As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_UpdateAlertToTesting", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateAlertToTesting"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@GuideID", SqlDbType.NVarChar, 50))
        pmtemp.Value = GuideID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@LinkString", SqlDbType.NVarChar, 200))
        pmtemp.Value = LinkString





        Try
            con.Open()
            cmd.ExecuteNonQuery()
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
                         Public Shared Function GetDailyTestDataSummary(ByVal Sdate As String, ByVal Edate As String, ByVal RptType As String, Optional ByVal ProcessID As String = "", Optional ByVal WO As String = "", Optional ByVal AssemblyNO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectDailyTestDataSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectDailyTestDataSummary"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@RptType", RptType)

        If ProcessID.Trim = "" Then
            cmd.Parameters.AddWithValue("@ProcessID", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        End If


        If WO.Trim = "" Then
            cmd.Parameters.AddWithValue("@WO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@WO", WO)
        End If


        If AssemblyNO.Trim = "" Then
            cmd.Parameters.AddWithValue("@AssemblyNO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@AssemblyNO", AssemblyNO)
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
                      Public Shared Function GetMonthlyTestingRptAssyChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, Optional ByVal AssemblyNO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMonthlyTestingRptAssyChart2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMonthlyTestingRptAssyChart2"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        If AssemblyNO.Trim = "" Then
            cmd.Parameters.AddWithValue("@AssemblyNO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@AssemblyNO", AssemblyNO)
        End If
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
                      Public Shared Function GetMonthlyTestingRptWOChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, Optional ByVal WO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Dim cmd As New SqlCommand("p_selectMonthlyTestingRptWOChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMonthlyTestingRptWOChart"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        If WO.Trim = "" Then
            cmd.Parameters.AddWithValue("@WO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@WO", WO)
        End If

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
                    Public Shared Function GetMonthlyTestingRpt2AssyChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMonthlyTestingRpt2AssyChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMonthlyTestingRpt2AssyChart"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Assy", Assy)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
                 Public Shared Function GetWeeklyTestingRpt2AssyChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyTestingRpt2AssyChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyTestingRpt2AssyChart"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Assy", Assy)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
              Public Shared Function GetWeeklyTestingRptAssyChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, Optional ByVal AssemblyNO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyTestingRptAssyChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyTestingRptAssyChart"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)


        If AssemblyNO.Trim = "" Then
            cmd.Parameters.AddWithValue("@AssemblyNO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@AssemblyNO", AssemblyNO)

        End If


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
               Public Shared Function GetWeeklyTestingRptAssyChart2(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, Optional ByVal AssemblyNO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyTestingRptAssyChart2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyTestingRptAssyChart2"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)


        If AssemblyNO.Trim = "" Then
            cmd.Parameters.AddWithValue("@AssemblyNO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@AssemblyNO", AssemblyNO)

        End If


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
                   Public Shared Function GetWeeklyTestingRptWOChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, Optional ByVal WO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyTestingRptWOChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyTestingRptWOChart" ''

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        If WO.Trim = "" Then
            cmd.Parameters.AddWithValue("@WO", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@WO", WO)
        End If


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds)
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
             Public Shared Function GetTesters() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTester", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTester"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Tester")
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
           Public Shared Function GetTestdataByTimeWOProcessID(ByVal Sdate As String, ByVal Edate As String, ByVal Wo As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestdataByTimeWOProcessID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestdataByTimeWOProcessID"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestdataByTimeWOProcessID")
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
                Public Shared Function GetFQA(ByVal CheckPointID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectDefectDescByCheckpoint", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectDefectDescByCheckpoint"
        cmd.Parameters.AddWithValue("@CheckPointID", CheckPointID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectDescByCheckpoint")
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
            Public Shared Function GetdsFailureMode() As DataSet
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
            Public Shared Function GetTestdataByTimeWO(ByVal Sdate As String, ByVal Edate As String, ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestdataByTimeWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestdataByTimeWO"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@WO", Wo)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestdataByTimeWO")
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
          Public Shared Function GetFaLabDebuglog(ByVal WO As String, ByVal BatcHID As String, ByVal Logic As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFaLabDebuglog", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFaLabDebuglog"

        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@BatcHID", BatcHID)
        cmd.Parameters.AddWithValue("@Logic", Logic)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FaLabDebuglog")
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
             Public Shared Function Get1stTestPassFailedQty(ByVal Wo As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_Select1stTestPassFailedQty1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_Select1stTestPassFailedQty1"

        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@ProcessID ", ProcessID)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestPassFailedQty")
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
                               Public Shared Function GetTestPassQtyByWOTestID(ByVal Wo As String, ByVal TestTypeID As Integer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_Select1stTestPassQty1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_Select1stTestPassQty1"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@TestTypeID", SqlDbType.Int))
        pmtemp.Value = TestTypeID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Tpass", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            Return CType((cmd.Parameters("@Tpass").Value), Integer)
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
    End Function












    <DataObjectMethod(DataObjectMethodType.Select)> _
                            Public Shared Function GetTestPassQtyByWO(ByVal Wo As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_Select1stTestPassQty", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_Select1stTestPassQty"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Tpass", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            Return CType((cmd.Parameters("@Tpass").Value), Integer)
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
    End Function








    <DataObjectMethod(DataObjectMethodType.Fill)> _
     Public Shared Function GetTestStation() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectTestStation", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectTestStation"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestStation")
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

    'Create  proc [dbo].[p_InsertTestingDate1]
    '@WO Nvarchar(50), 
    '@userID Nvarchar(20),
    '@Shift Nvarchar(10),
    '@TestType Nvarchar(20),
    '@ReceivedQty int,
    '@PassQty int,
    '@FailedQty int,
    '@Disposition Nvarchar(20),
    '@DispositionQty int, 
    '@SubBatchID Nvarchar(10),
    '@GuidID Nvarchar(50),
    '--@Symptom nvarchar(50), 
    '--@Comments Nvarchar(150),
    '--@Qty int,
    '@ReceivedFrom Nvarchar(20)


    <DataObjectMethod(DataObjectMethodType.Insert)> _
     Public Shared Function InsertTestingDate1(ByVal WO As String, _
                                                     ByVal UserID As String, _
                                                     ByVal Shift As String, _
                                                     ByVal ProcessID As Integer, _
                                                     ByVal ReceivedQty As Integer, _
                                                     ByVal PassQty As Integer, _
                                                     ByVal FailedQty As Integer, _
                                                     ByVal Disposition As String, _
                                                     ByVal DispositionQty As Integer, _
                                                     ByVal SubBatchID As String, _
                                                     ByVal GuidID As String, _
                                                     ByVal ReceivedFrom As String, ByVal TesterID As Integer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertTestingDate3", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertTestingDate3"

        cmd.Parameters.AddWithValue("@WO ", WO)
        cmd.Parameters.AddWithValue("@userID", UserID)
        cmd.Parameters.AddWithValue("@Shift", Shift)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@ReceivedQty", ReceivedQty)
        cmd.Parameters.AddWithValue("@PassQty", PassQty)
        cmd.Parameters.AddWithValue("@FailedQty", FailedQty)
        cmd.Parameters.AddWithValue("@Disposition", Disposition)
        cmd.Parameters.AddWithValue("@DispositionQty", DispositionQty)
        cmd.Parameters.AddWithValue("@SubBatchID", SubBatchID)
        cmd.Parameters.AddWithValue("@GuidID", GuidID)

        cmd.Parameters.AddWithValue("@ReceivedFrom", ReceivedFrom)
        cmd.Parameters.AddWithValue("@TesterID", TesterID)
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
    End Function




    <DataObjectMethod(DataObjectMethodType.Insert)> _
   Public Shared Function InsertTestingDate(ByVal WO As String, _
                                                   ByVal UserID As String, _
                                                   ByVal Shift As String, _
                                                   ByVal TestType As String, _
                                                   ByVal ReceivedQty As Integer, _
                                                   ByVal PassQty As Integer, _
                                                   ByVal FailedQty As Integer, _
                                                   ByVal Disposition As String, _
                                                   ByVal DispositionQty As Integer, _
                                                   ByVal SubBatchID As String, _
                                                   ByVal GuidID As String, _
                                                   ByVal Symptom As String, _
                                                   ByVal Comments As String, _
                                                   ByVal Qty As String, _
                                                   ByVal ReceivedFrom As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertTestingDate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertTestingDate"

        cmd.Parameters.AddWithValue("@WO ", WO)
        cmd.Parameters.AddWithValue("@userID", UserID)
        cmd.Parameters.AddWithValue("@Shift", Shift)
        cmd.Parameters.AddWithValue("@TestType", TestType)
        cmd.Parameters.AddWithValue("@ReceivedQty", ReceivedQty)
        cmd.Parameters.AddWithValue("@PassQty", PassQty)
        cmd.Parameters.AddWithValue("@FailedQty", FailedQty)
        cmd.Parameters.AddWithValue("@Disposition", Disposition)
        cmd.Parameters.AddWithValue("@DispositionQty", DispositionQty)
        cmd.Parameters.AddWithValue("@SubBatchID", SubBatchID)
        cmd.Parameters.AddWithValue("@GuidID", GuidID)


        cmd.Parameters.AddWithValue("@Symptom", Symptom)
        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@Qty", Qty)

        cmd.Parameters.AddWithValue("@ReceivedFrom", ReceivedFrom)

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
    End Function




    <DataObjectMethod(DataObjectMethodType.Fill)> _
     Public Shared Function GetTestingDetailTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestingDetailTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestingDetailTemplate"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestingDetailTemplate")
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
 Public Shared Function GetTestingType1() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestingType1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestingType1"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestingType")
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
 Public Shared Function GetTestingType() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestingType", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestingType"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestingType")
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
Public Shared Function GetTestingDispositionType() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestingDispositionType", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestingDispositionType"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestingDispositionType")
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
