Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System
Imports System.Data.SqlClient

Public Class QCData

    <DataObjectMethod(DataObjectMethodType.Select)> _
       Public Shared Function UpdateAlertToQc(ByVal GuideID As String, ByVal ProcessID As Integer, ByVal Linkstring As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_UpdateAlertToQc", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateAlertToQc"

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





    <DataObjectMethod(DataObjectMethodType.Select)> _
    Public Shared Function dsAssyHistoryCrossTab(ByVal WO As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAssemblyHistoryCrossTab", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssemblyHistoryCrossTab"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID
        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyHistoryCrossTab")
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
                             Public Shared Function ProcessCntrlLimit(ByVal ProcessID As Integer) As Single
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectProcessCntrlLimit", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectProcessCntrlLimit"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@limit", SqlDbType.Float))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            Return CType((cmd.Parameters("@limit").Value), Single)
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


    '<DataObjectMethod(DataObjectMethodType.Select)> _
    '                         Public Shared Sub SendWebMail(ByVal Wo As String, ByVal ProcessID As String)
    '    Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '    Dim daDB As New SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim cmd As New SqlCommand("p_SendWebMail", con)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    cmd.CommandText = "p_SendWebMail"

    '    Dim pmtemp As SqlParameter

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
    '    pmtemp.Value = Wo

    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NVarChar, 3))
    '    pmtemp.Value = ProcessID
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



    <DataObjectMethod(DataObjectMethodType.Fill)> _
                           Public Shared Function dsMailList(ByVal ProcessID As Integer, Optional ByVal WO As String = "") As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMailList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMailList"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        If WO.Trim = "" Then

            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MailList")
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
                             Public Shared Function dsProcessDefectList(ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectProcessDefectList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectProcessDefectList"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProcessDefectList")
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
                          Public Shared Function ds5DXDefectList() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select5DXDefectList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select5DXDefectList"


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "5DXDefectList")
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
                          Public Shared Function GetQcInspectTotalByWOwSideProcess(ByVal Wo As String, ByVal Side As String, ByVal ProcessID As Integer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcInspectTotalByWOwSideProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcInspectTotalByWOwSideProcess"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo




        pmtemp = cmd.Parameters.Add(New SqlParameter("@Side", SqlDbType.NVarChar, 10))
        pmtemp.Value = Side

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Total", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            Return CType((cmd.Parameters("@Total").Value), Integer)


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
                          Public Shared Function GetQcInspectTotalByWOwSide(ByVal Wo As String, ByVal Side As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcInspectTotalByWOwSide", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcInspectTotalByWOwSide"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Side", SqlDbType.NVarChar, 10))
        pmtemp.Value = Side




        pmtemp = cmd.Parameters.Add(New SqlParameter("@Total", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            Return CType((cmd.Parameters("@Total").Value), Integer)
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
                        Public Shared Function GetQcInspectTotalByWO(ByVal Wo As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQcInspectTotalByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQcInspectTotalByWO"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Total", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            Return CType((cmd.Parameters("@Total").Value), Integer)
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
                        Public Shared Function GetPreSelectSN(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_PreSelectSN", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_PreSelectSN"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 20))
        pmtemp.Value = SN





        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "PreSelectSN")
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
                          Public Shared Function GetAssemblyYieldSumMonth(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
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
                          Public Shared Function GetMonthlyYieldAssemblyWOCustomerSummary(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMonthlyYieldAssemblyWOCustomerSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMonthlyYieldAssemblyWOCustomerSummary"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MonthlyYieldAssemblyWOCustomerSummary")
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
                      Public Shared Function GetWeeklyYieldAssemblyWOCustomerSummary(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyYieldAssemblyWOCustomerSummary1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyYieldAssemblyWOCustomerSummary1"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklyYieldAssemblyWOCustomerSummary")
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
                  Public Shared Function GetWeeklyYieldSummary(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectWeeklyYieldSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectWeeklyYieldSummary"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WeeklyYieldSummary")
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
               Public Shared Function GetDefectWeeklySummary(ByVal Sdate As String, ByVal Edate As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectDefectWeeklySummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectDefectWeeklySummary"


        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sdate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Edate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "DefectWeeklySummary")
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
           Public Shared Function GetQCDetail() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectEmptQCDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectEmptQCDetail"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "EmptQCDetail")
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
          Public Shared Function GetDefectDescByCheckpoint(ByVal CheckPointID As Integer) As DataSet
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
       Public Shared Function GetQCDefect() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectQCDefect", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectQCDefect"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "QCDefect")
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
    Public Shared Function SelectAssyCustByWo(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssyCustbyWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssyCustbyWo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyCustByWo")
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



    '   ALTER proc [dbo].[p_InsrtNewDefect]
    '@WO Nvarchar(50),
    '@PassBoardQty smallint,
    '@FailBoardQty smallint,
    '@ProcessID smallint,
    '@StationName nvarchar(20),
    '@Shift NVarchar(20),
    '@UserID  NVarchar(20),
    '@DefectID int,
    '@DefectLoc Nvarchar(50),
    '@DefectQty Smallint, 
    '@Comments Nvarchar(120), 
    '@Side Nvarchar(10),
    '@GuideID Nvarchar(50)
    'as





    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Sub InsrtNewDefect1(ByVal WO As String, _
      ByVal PassBoardQty As Integer, _
      ByVal FailBoardQty As Integer, _
      ByVal ProcessID As Integer, _
      ByVal StationName As String, _
      ByVal Shift As String, _
      ByVal UserID As String, _
      ByVal DefectID As Integer, _
      ByVal DefectLoc As String, _
      ByVal DefectQty As Integer, _
      ByVal Comments As String, _
      ByVal Side As String, _
      ByVal GuideId As String, _
      ByVal BSide As String, Optional ByVal Batch As String = "")


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertNewDefect1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewDefect1"
        'Dim pmtemp As SqlParameter

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = WO

        cmd.Parameters.AddWithValue("@WO", WO)


        cmd.Parameters.AddWithValue("@PassBoardQty", PassBoardQty)
        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@PassBoardQty", SqlDbType.SmallInt)).Value = PassBoardQty


        cmd.Parameters.AddWithValue("@FailBoardQty", FailBoardQty)

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@FailBoardQty", SqlDbType.SmallInt)).Value = FailBoardQty

        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt)).Value = ProcessID

        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@StationName", SqlDbType.NVarChar, 20))

        cmd.Parameters.AddWithValue("@StationName", StationName)



        cmd.Parameters.AddWithValue("@Shift", Shift)


        'pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20, ParameterDirection.Input)).Value = Shift
        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20, ParameterDirection.Input)).Value = UserID

        cmd.Parameters.AddWithValue("@UserID", UserID)


        'pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectID", SqlDbType.Int))

        cmd.Parameters.AddWithValue("@DefectID", DefectID)

        cmd.Parameters.AddWithValue("@DefectLoc", DefectLoc)
        cmd.Parameters.AddWithValue("@DefectQty ", DefectQty)



        ' cmd.Parameters.AddWithValue("@DefectQty", DefectQty)
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectQty", SqlDbType.SmallInt)).Value = DefectQty
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 120))
        'pmtemp.Value = Comments

        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@Side", Side)
        cmd.Parameters.AddWithValue("@GuideID", GuideId)

        cmd.Parameters.AddWithValue("@BSide", BSide)

        cmd.Parameters.AddWithValue("@Batch", Batch)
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




    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Sub InsrtNewDefect(ByVal WO As String, _
      ByVal PassBoardQty As Integer, _
      ByVal FailBoardQty As Integer, _
      ByVal ProcessID As Integer, _
      ByVal StationName As String, _
      ByVal Shift As String, _
      ByVal UserID As String, _
      ByVal DefectID As Integer, _
      ByVal DefectLoc As String, _
      ByVal DefectQty As Integer, _
      ByVal Comments As String, _
      ByVal Side As String, _
      ByVal GuideId As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsrtNewDefect", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsrtNewDefect"
        'Dim pmtemp As SqlParameter

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = WO

        cmd.Parameters.AddWithValue("@WO", WO)


        cmd.Parameters.AddWithValue("@PassBoardQty", PassBoardQty)
        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@PassBoardQty", SqlDbType.SmallInt)).Value = PassBoardQty


        cmd.Parameters.AddWithValue("@FailBoardQty", FailBoardQty)

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@FailBoardQty", SqlDbType.SmallInt)).Value = FailBoardQty

        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)

        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt)).Value = ProcessID

        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@StationName", SqlDbType.NVarChar, 20))

        cmd.Parameters.AddWithValue("@StationName", StationName)



        cmd.Parameters.AddWithValue("@Shift", Shift)


        'pmtemp = cmd.Parameters.Add(New SqlParameter("@Shift", SqlDbType.NVarChar, 20, ParameterDirection.Input)).Value = Shift
        '  pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20, ParameterDirection.Input)).Value = UserID

        cmd.Parameters.AddWithValue("@UserID", UserID)


        'pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectID", SqlDbType.Int))

        cmd.Parameters.AddWithValue("@DefectID", DefectID)

        cmd.Parameters.AddWithValue("@DefectLoc", DefectLoc)
        cmd.Parameters.AddWithValue("@DefectQty ", DefectQty)



        ' cmd.Parameters.AddWithValue("@DefectQty", DefectQty)
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@DefectQty", SqlDbType.SmallInt)).Value = DefectQty
        'pmtemp = cmd.Parameters.Add(New SqlParameter("@Comments", SqlDbType.NVarChar, 120))
        'pmtemp.Value = Comments

        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@Side", Side)
        cmd.Parameters.AddWithValue("@GuideID", GuideId)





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
              Public Shared Function GetSMTLine() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSMTLine", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSMTLine"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTLine")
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
                  Public Shared Function GetCheckpoint() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectCheckpoint", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectCheckpoint"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Checkpoint")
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
                 Public Shared Function UHAN_GetProcess() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_GetProcessWeb", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_GetProcessWeb"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Checkpoint")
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
                 Public Shared Function UHAN_GetLine() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_Line_View_WEB", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_Line_View_WEB"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Checkpoint")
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
                 Public Shared Function UHAN_GetAssembly() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_View_AssemblyNo_web", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_View_AssemblyNo_web"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Checkpoint")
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
                    Public Shared Function UHAN_GetWO() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_View_WO_web", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_View_WO_web"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WO")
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
                 Public Shared Function GetInstantQcSummary(ByVal GuideID As String, ByVal WO As String, ByVal CheckpointID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_selctInstantQcSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_selctInstantQcSummary"


        cmd.Parameters.AddWithValue("@GuideID", GuideID)

        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@CheckpointID ", CheckpointID)



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "InstantQcSummary")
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
                  Public Shared Function GetInspectionDefectGuideIDProcessCrossTab(ByVal GuideID As String, ByVal CheckpointID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectInspectionDefectGuideIDProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectInspectionDefectGuideIDProcess"


        cmd.Parameters.AddWithValue("@GuideID", GuideID)


        cmd.Parameters.AddWithValue("@ProcessID", CheckpointID)

        cmd.Parameters.AddWithValue("@Top ", "10")


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "InspectionDefectGuideIDProcessCrossTab")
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
