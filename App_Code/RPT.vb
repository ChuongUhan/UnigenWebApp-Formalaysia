'Imports Microsoft.VisualBasic
'Imports System.ComponentModel
'Imports System.Data
'Imports System.Data.SqlClient
'<DataObject(True)> _
'Public Class RPT
Imports System
Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
<DataObject(True)> _
Public Class RPT



    <DataObjectMethod(DataObjectMethodType.Fill)> _
          Public Shared Function dsDailyAssyTestYield(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As String, ByVal AssyNO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectDailyAssyTestYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectDailyAssyTestYield"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@AssyNo", AssyNO)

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
             Public Shared Function dsTestingEntryInqury(ByVal WO As String, ByVal ProcessID As Integer, ByVal SelectdDate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestingEntryInqury", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestingEntryInqury"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Date", SqlDbType.NVarChar, 30))
        pmtemp.Value = SelectdDate

        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestingEntryInqury")
            con.Close()
            Return ds
        Catch ex As System.Exception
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
                          Public Shared Function GetdsWoTestingYileds(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWoTestingYileds", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWoTestingYileds"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WoTestingYileds")
            Return ds
        Catch ex As System.Exception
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
             Public Shared Function dsQcInstantQcInquiry(ByVal WO As String, ByVal SelectdDate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcInstantQcInquiry", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcInstantQcInquiry"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Date", SqlDbType.NVarChar, 30))
        pmtemp.Value = SelectdDate


        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QcInstantQcInquiry")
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
                       Public Shared Function GetdsWoDailyYields(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWoDailyYields", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWoDailyYields"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WoDailyYields")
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
                    Public Shared Function GetdsDailyTestYield(ByVal Sdate As String, ByVal Edate As String, ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectDailyTestYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectDailyTestYield"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestdataByTimeProcessID")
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
              Public Shared Function DsTop10SNDebugDloc(ByVal WO As String, ByVal Sdate As String, ByVal Edate As String, ByVal From As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTop10SNDebugDloc", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTop10SNDebugDloc"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@From", From)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Top10SNDebugDefects")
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
           Public Shared Function DsTop10SNDebugDefects(ByVal WO As String, ByVal Sdate As String, ByVal Edate As String, ByVal From As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTop10SNDebugDefects", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTop10SNDebugDefects"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@From", From)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Top10SNDebugDefects")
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
            Public Shared Function DsTop10SNDebugDefectCrossTable(ByVal WO As String, ByVal Sdate As String, ByVal Edate As String, ByVal From As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTop10SNDebugDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTop10SNDebugDefectCrossTable"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@From", From)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Top10SNDebugDefectCrossTable")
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
        Public Shared Function DsSnDebugSummaryByRecevDate(ByVal Sdate As String, ByVal Edate As String, ByVal From As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSnDebugSummaryByDate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSnDebugSummaryByDate"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        cmd.Parameters.AddWithValue("@From", From)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnDebugSummaryByDate")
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
                Public Shared Function GetdsTrunkEarsByTrunkWO(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTrunkEarsByTrunkWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTrunkEarsByTrunkWO"
        cmd.Parameters.AddWithValue("@WO", WO)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TrunkEarsElephant")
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
                Public Shared Function GetdsElephantByBOX(ByVal BOX As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectElephantByBOX", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectElephantByBOX"
        cmd.Parameters.AddWithValue("@BOX", BOX)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ElephantBOX")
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
                Public Shared Function GetdsElephantBySO(ByVal SO As String, ByVal SDate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectElephantBySO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectElephantBySO"
        cmd.Parameters.AddWithValue("@SO", SO)

        cmd.Parameters.AddWithValue("@SDate", SDate)
        cmd.Parameters.AddWithValue("@Edate", Edate)





        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ElephantBySO")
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
            Public Shared Function GetdsTestdataByTime(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTestdataByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTestdataByTime"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TestdataByTime")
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
         Public Shared Function Get1stAndLstDayOfQWeek(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select1stAndLstDayOfQWeek", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select1stAndLstDayOfQWeek"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FstAndLstDayOfQWeek")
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
       Public Shared Function GetWeeklyReceivingSummaryRptChart(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyReceivingSummaryRptChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyReceivingSummaryRptChart"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingSummaryRptChart")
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
       Public Shared Function GetQcWoRawDataDetail(ByVal QCdataID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcWoRawDataDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcWoRawDataDetail"

        cmd.Parameters.AddWithValue("@QCdataID", QCdataID)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QcWoRawDataDetail")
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
      Public Shared Function GetdsQcInquryWoRawData(ByVal Wo As String, ByVal processID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcInquryWoRawData", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcInquryWoRawData"
        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@ProcesID", processID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QcInquryWoRawData")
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
    Public Shared Function GetSelectQcWoRawData(ByVal Sdate As String, ByVal Edate As String, ByVal processID As Integer, ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcWoRawData", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcWoRawData"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcesID", processID)
        cmd.Parameters.AddWithValue("@WO", Wo)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SelectQcWoRawData")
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
                                Public Shared Function GetAssemblyDefectCrossTableTimeRange(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyDefectCrossTableTimeRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyDefectCrossTableTimeRange"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyDefectCrossTable")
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
                                 Public Shared Function GetBarChartByGivenWOTimeRenage(ByVal Sdate As String, ByVal Edate As String, ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectBarChartByGivenWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectBarChartByGivenWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate





        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "BarChartByGivenWO")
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

    'Create  Proc [dbo].[p_SelectBarChartInGivenTimeRangeAssy]
    '@SDate Nvarchar(20),
    '@EDate Nvarchar(20),
    '@ProcessID Int,
    '@Assy Nvarchar(50)


    <DataObjectMethod(DataObjectMethodType.Fill)> _
                              Public Shared Function GetBarChartInGivenTimeRangeAssy(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectBarChartInGivenTimeRangeAssy", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectBarChartInGivenTimeRangeAssy"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Assy", SqlDbType.NVarChar, 50))
        pmtemp.Value = Assy

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "BarChartInGivenTimeRenage")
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
                             Public Shared Function GetBarChartInGivenTimeRenage(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectBarChartInGivenTimeRenage", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectBarChartInGivenTimeRenage"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "BarChartInGivenTimeRenage")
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
                           Public Shared Function GetWeeklySummaryTotalRpt(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWeeklySummaryTotalRpt", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWeeklySummaryTotalRpt"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklySummaryRptTotal")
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
                    Public Shared Function GetdsAttachement(ByVal ID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAttachement1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAttachement1"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ID", SqlDbType.Int))
        pmtemp.Value = ID



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "download")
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
 Public Shared Function GetdsReceivingdDetail(ByVal ReceivingID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectReceivingbyID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectReceivingbyID"
        cmd.Parameters.AddWithValue("@ReceivingID", ReceivingID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingDetail")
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
 Public Shared Function GetdsReceivingRecordDetail(ByVal ReceivingID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectReceivingRecordDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectReceivingRecordDetail"
        cmd.Parameters.AddWithValue("@ReceivingID", ReceivingID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingRecordDetail")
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
Public Shared Function GetdsReceivingRecord1(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectReceivingRecord1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectReceivingRecord1"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        ''  cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingRecord")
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
    Public Shared Function Get_List_IQA_Need_Check(ByVal Sdate As String, ByVal Edate As String) As DataTable
        Dim con As New SqlConnection(DataConnection.GetConnectionString_66)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim dt As New DataTable
        Dim cmd As New SqlCommand("Component_ID_GetList_IQA_NeedCheckByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "Component_ID_GetList_IQA_NeedCheckByTime"
        cmd.Parameters.AddWithValue("@FromTime", Sdate)
        cmd.Parameters.AddWithValue("@ToTime", Edate)
        ''  cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(dt)
            Return dt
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
Public Shared Function GetdsReceivingRecord(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectReceivingRecord", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectReceivingRecord"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        ''  cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingRecord")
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
        Public Shared Function GetdsFQADefectbyID(ByVal FQAdataID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQADefectbyID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQADefectbyID"


        cmd.Parameters.AddWithValue("@FQAdataID", FQAdataID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQADefect")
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
        Public Shared Function GetdsFQADefectCrossTabByID(ByVal FQAdataID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQADefectCrossTabByID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQADefectCrossTabByID"


        cmd.Parameters.AddWithValue("@FQAdataID", FQAdataID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQADefectCrossTab")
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
                               Public Shared Function GetdsFQALogWWO(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQALogWWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQALogWWO"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQALog")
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
                            Public Shared Function GetdsFQALog(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQALog", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQALog"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQALog")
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
                                         Public Shared Function GetGivenWeekAssemblyYield(ByVal YWeek As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectGivenWeekAssemblyYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectGivenWeekAssemblyYield"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@YWeek", SqlDbType.NVarChar, 20))
        pmtemp.Value = YWeek

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "GivenWeekAssemblyYield")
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
                                     Public Shared Function GetGivenMonthAssemblyYield(ByVal Ymonth As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectGivenMonthAssemblyYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectGivenMonthAssemblyYield"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@YMonth", SqlDbType.NVarChar, 20))
        pmtemp.Value = Ymonth




        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "GivenMonthAssemblyYield")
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
                                         Public Shared Function GetAssemblyYieldInAMonth(ByVal Month As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAssemblyYieldInAMonth", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssemblyYieldInAMonth"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("Month", SqlDbType.NVarChar, 20))
        pmtemp.Value = Month

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyYieldInAMonth")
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
                                        Public Shared Function GetAssemblyDefectWeekRangeChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal AssyNo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyDefectWeekRangeChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyDefectWeekRangeChart"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyDefectWeekRangeChart")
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
                                     Public Shared Function GetAssemblyDefectMonthRangeChart(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal AssyNo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyDefectMonthRangeChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyDefectMonthRangeChart"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyDefectMonthRangeChart")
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
                              Public Shared Function GetNews() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectNews", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectNews"



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "p_SelectNews")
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
                                   Public Shared Function GetAssemblyDefectCrossWeekRange(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal AssyNo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyDefectCrossWeekRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyDefectCrossWeekRange"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyDefectCrossWeekRange")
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
                                 Public Shared Function GetAssemblyDefectCrossMonthRange(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal AssyNo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyDefectCrossMonthRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyDefectCrossMonthRange"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNo", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssyNo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyDefectCrossMonthRange")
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
                                 Public Shared Function GetAssemblyYieldSumWeek(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAssemblyYieldSumWeek", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssemblyYieldSumWeek"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyYieldSumWeek")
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
                                 Public Shared Function UHAN_FPYRpt(ByVal Sdate As Date, ByVal Edate As Date, ByVal ProcessID As String, ByVal AssemblyNo As String, ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_FPY_PatternTest_Web", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_FPY_PatternTest_Web"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyYieldSumWeek")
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
                               Public Shared Function UHAN_RTYRpt(ByVal Sdate As Date, ByVal Edate As Date, ByVal ProcessID As String, ByVal AssemblyNo As String, ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_RTY_PatternTest", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_RTY_PatternTest"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RTY")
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
                                Public Shared Function UHAN_DefectHistory(ByVal Sdate As Date, ByVal Edate As Date, ByVal ProcessID As String, ByVal AssemblyNo As String, ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_AssyDefectDebugRework", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_AssyDefectDebugRework"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Begin_Date", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@End_date", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectHistory")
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
                              Public Shared Function UHAN_HistorybySN(ByVal Sdate As Date, ByVal Edate As Date, ByVal ProcessID As String, ByVal AssemblyNo As String, ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_SP_FirstPassFail_Inspection", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_SP_FirstPassFail_Inspection"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        pmtemp.Value = AssemblyNo
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNHistory")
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
                             Public Shared Function UHAN_ReportDebugRework(ByVal Sdate As Date, ByVal Edate As Date, ByVal CustomerID As String, ByVal AssemblyNo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_ReportSumarizeDebugRework", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_ReportSumarizeDebugRework"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerID", SqlDbType.NChar, 10))
        pmtemp.Value = CustomerID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        pmtemp.Value = AssemblyNo
       


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DebugRework")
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
                            Public Shared Function UHAN_ReportDebugReworkDetail(ByVal Sdate As Date, ByVal Edate As Date, ByVal WO As String, ByVal AssemblyNo As String, ByVal ProcessID As String, ByVal Conclusion As String, ByVal IsSN As Boolean) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_HistoryTransactionDebugRework", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_HistoryTransactionDebugRework"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        pmtemp.Value = AssemblyNo
        pmtemp = cmd.Parameters.Add(New SqlParameter("@DubugSuccess", SqlDbType.NChar, 10))
        pmtemp.Value = Conclusion
        pmtemp = cmd.Parameters.Add(New SqlParameter("@IsSN", SqlDbType.Bit))
        pmtemp.Value = IsSN
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NChar, 50))
        pmtemp.Value = ""

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DebugRework")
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
                            Public Shared Function UHAN_PlanTracking(ByVal Sdate As Date, ByVal Edate As Date, ByVal WO As String, ByVal AssemblyNo As String, ByVal LineID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_SchedulePlan_History_WEB", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_SchedulePlan_History_WEB"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = WO
        pmtemp = cmd.Parameters.Add(New SqlParameter("@LineID", SqlDbType.NChar, 30))
        pmtemp.Value = LineID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        pmtemp.Value = AssemblyNo

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DebugRework")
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
                            Public Shared Function GetdsSnHistory(ByVal SN As String) As DataSet
        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSnHistory", sqlcon)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSnHistory"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnHistory")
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
                           Public Shared Function UHAN_GetSNDebugReworkHistory(ByVal SN As String) As DataSet
        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("UHAN_HistoryDebugReworkbySN", sqlcon)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_HistoryDebugReworkbySN"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnHistory")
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
    Public Function UHAN_GetWO(ByVal SP_Name As String, ByVal ID As String) As SqlDataReader
        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)
        Dim SqlDr As SqlDataReader
        Try

            sqlcon.Open()
            Dim Sqlcmd As SqlCommand = New SqlCommand(" " & SP_Name & "   '" & ID & "'", sqlcon)
            SqlDr = Sqlcmd.ExecuteReader
        Catch ex As SqlException
            MsgBox(ex.Message)
        End Try
        Return SqlDr
        SqlDr.Close()
        sqlcon.Close()
    End Function

    <DataObjectMethod(DataObjectMethodType.Fill)> _
                            Public Shared Function UHAN_HistorybySNFFail(ByVal Sdate As Date, ByVal Edate As Date, ByVal ProcessID As String, ByVal AssemblyNo As String, ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_HistorySNFail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_HistorySNFail"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = ProcessID
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        'pmtemp.Value = AssemblyNo
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        'pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNHistory")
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
                           Public Shared Function UHAN_FCTYieldForStegodon(ByVal Sdate As Date, ByVal Edate As Date) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_PatternTest_Yield_FCT_Stegodon", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_PatternTest_Yield_FCT_Stegodon"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.Date))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.Date))
        pmtemp.Value = Edate


        'pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        'pmtemp.Value = ProcessID
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNo", SqlDbType.NChar, 50))
        'pmtemp.Value = AssemblyNo
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        'pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNHistory")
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
                              Public Shared Function GeAssemblyYieldSumMonth(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAssemblyYieldSumMonth", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssemblyYieldSumMonth"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyYieldSumMonth")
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
                           Public Shared Function GetWeekYielyRow(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeekYielyRow", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeekYielyRow"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklyYielyRow")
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
                           Public Shared Function GetMonthlyYielyRow(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMonthlyYielyRow", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMonthlyYielyRow"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MonthlyYielyRow")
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
                       Public Shared Function GetSummaryDefectCrossTable(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectMonthlySummaryDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectMonthlySummaryDefectCrossTable"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MonhtlySummaryDefectCrossTable")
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
                   Public Shared Function GetDefectMonthChartSummary(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectDefectMonthChartSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectDefectMonthChartSummary"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectMonthChartSummary")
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
                               Public Shared Function GetAssyCustByProcessDefect(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal DefectID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssyCustByProcessDefect", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssyCustByProcessDefect"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@DefectID", DefectID)



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyCustByProcessDefect")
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
                           Public Shared Function GetAllProcessDefectPatternByTime(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllProcessDefectPatternByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllProcessDefectPatternByTime"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProcessDefectPatternByTime")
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
                           Public Shared Function GetAllDefectPatternByTime(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllDefectPatternByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllDefectPatternByTime"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllYieldByTime")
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
                               Public Shared Function GetAllProcessYieldByTime(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllProcessYieldByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllProcessYieldByTime"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllProcessYieldByTime")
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
                           Public Shared Function GetAllYieldByTime(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllYieldByTime", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllYieldByTime"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllYieldByTime")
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
                                   Public Shared Function GetTOp10DefectlocByWoProcessBarChart(ByVal Wo As String, ByVal processID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTOp10DefectlocByWoProcessBarChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTOp10DefectlocByWoProcessBarChart"
        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@ProcesID", processID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectlocBarChart")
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
                               Public Shared Function GetTOP10DefectByWoProcessBarChart(ByVal Wo As String, ByVal processID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTOP10DefectByWoProcessBarChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTOP10DefectByWoProcessBarChart"
        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@ProcesID", processID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectlocBarChart")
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
                           Public Shared Function GetTOP10TOp10DefectlocByWoProcessTimeBarChart(ByVal Sdate As String, ByVal Edate As String, ByVal processID As Integer, ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTOp10DefectlocByWoProcessTimeBarChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTOp10DefectlocByWoProcessTimeBarChart"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcesID", processID)
        cmd.Parameters.AddWithValue("@WO", Wo)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectlocBarChart")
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
                              Public Shared Function GetTOP10DefectByWoProcessTimeBarChart(ByVal Sdate As String, ByVal Edate As String, ByVal processID As Integer, ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTOP10DefectByWoProcessTimeBarChart", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTOP10DefectByWoProcessTimeBarChart"



        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcesID", processID)
        cmd.Parameters.AddWithValue("@WO", Wo)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectBarChart")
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
                          Public Shared Function GetMonthSummaryRpt(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectMonthlySummaryRpt", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectMonthlySummaryRpt"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MonthlySummaryRpt")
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
                           Public Shared Function GetWeeklySummaryDefectCrossTable(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWeeklySummaryDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWeeklySummaryDefectCrossTable"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklySummaryDefectCrossTable")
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
                       Public Shared Function GetWeeklySummaryRpt(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWeeklySummaryRpt", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWeeklySummaryRpt"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklySummaryRpt")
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
                       Public Shared Function GetQcQcAssemblySummaryTimeRangeAssy(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer, ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcAssemblySummaryTimeRangeAssy", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcAssemblySummaryTimeRangeAssy"

        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Assy", Assy)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QcAssemblySummaryTimeRangeAssy")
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
                    Public Shared Function GetQcAssemblySummaryTimeRange(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcAssemblySummaryTimeRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcAssemblySummaryTimeRange"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QcAssemblySummaryTimeRange")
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
                           Public Shared Function GetSummaryQualitySummaryDataByWO(ByVal Sdate As String, ByVal Edate As String, ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQualitySummaryDataByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQualitySummaryDataByWO"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SummaryDataByWO")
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
                       Public Shared Function GetSummaryDataByTimeRangeProcess(ByVal Sdate As String, ByVal Edate As String, ByVal processID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQualitySummaryDataByTimeRangeProcess1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQualitySummaryDataByTimeRangeProcess1"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)
        cmd.Parameters.AddWithValue("@ProcessID", processID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SummaryDataByTimeRange")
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
                    Public Shared Function GetSummaryDataByTimeRange(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQualitySummaryDataByTimeRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQualitySummaryDataByTimeRange"
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SummaryDataByTimeRange")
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
                          Public Shared Function GetWOTopNDefectCrossTable(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWOTopNDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWOTopNDefectCrossTable"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Top10WODefectCrossTableWithSummary")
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
                      Public Shared Function GetTopNDefectCrossTable(ByVal WO As String, ByVal ProcessID As Integer, ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectTopNDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectTopNDefectCrossTable"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Top", "10")
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TopNDefectCrossTable")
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
                    Public Shared Function GetWeekRangeAssemblyDefectCrossTable(ByVal CustomerCode As String, ByVal AssemblyNO As String, ByVal ProcessID As Integer, ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWeekRangeAssemblyDefectCrossTable", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWeekRangeAssemblyDefectCrossTable"
        cmd.Parameters.AddWithValue("@CustomerCode", CustomerCode)
        cmd.Parameters.AddWithValue("@AssemblyNO", AssemblyNO)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@Edate", Edate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeekRangeAssemblyDefectCrossTable")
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
