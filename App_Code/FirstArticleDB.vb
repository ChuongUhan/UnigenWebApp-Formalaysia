Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
Public Class FirstArticleDB




    'Create proc p_SelectFirstArticleCheckResultDetail
    '@PostFirstArticleCheckID int
    'as
    'set nocount on 
    'SELECT    ChecklistID, Checklist,  [Status], Comments
    'FROM         dbo.FirstArticleCheckResultDetail
    'Where PostFirstArticleCheckID=@PostFirstArticleCheckID
    'order by ChecklistID
    <DataObjectMethod(DataObjectMethodType.Fill)> _
              Public Shared Function dsgetFirstArticleCheckResultDetail(ByVal ID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFirstArticleCheckResultDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFirstArticleCheckResultDetail"


        'cmd.Parameters.AddWithValue("@Sdate", Sdate)
        'cmd.Parameters.AddWithValue("@EDate", EDate)
        cmd.Parameters.AddWithValue("@PostFirstArticleCheckID", ID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CheckResultDetail")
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
           Public Shared Function dsgetFirstArticleCheckResult(ByVal Wo As String, ByVal Sdate As String, ByVal EDate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFirstArticleCheckResult", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFirstArticleCheckResult"
        cmd.Parameters.AddWithValue("@WO", Wo)
        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@EDate", EDate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleCheckResult")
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
            Public Shared Function ds1stArticalStatusDetail(ByVal CheckID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select1stArticleStatusDetail", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select1stArticleStatusDetail"
        cmd.Parameters.AddWithValue("@CheckID", CheckID)
        
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "1stArticleStatusDetail")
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
        Public Shared Function ds1stArticalStatus(ByVal Sdate As String, ByVal EDate As String, ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select1stArticalStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select1stArticalStatus"


        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@EDate", EDate)
        cmd.Parameters.AddWithValue("@Wo", Wo)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "1stArticalStatus")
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
       Public Shared Function ds1stArticleByTimeRange(ByVal Sdate As String, ByVal EDate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select1stArticleByTimeRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select1stArticleByTimeRange"


        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@EDate", EDate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ArticleByTimeRange")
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
     Public Shared Function ds1stArticalByTimeRange(ByVal Sdate As String, ByVal EDate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_select1stArticalByTimeRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_select1stArticalByTimeRange"


        cmd.Parameters.AddWithValue("@Sdate", Sdate)
        cmd.Parameters.AddWithValue("@EDate", EDate)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ArticalByTimeRange")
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
      Public Shared Function InsertFirstArticleAll1(ByVal WO As String, _
                                                  ByVal User As String, _
                                                  ByVal CheckList As String, _
                                                  ByVal Comments As String, _
                                                  ByVal CheckListID As Integer, _
                                                  ByVal FirstArticleChecklistItem As String, _
                                                  ByVal PcbSide As String, _
                                                  ByVal InspectionStatus As String, _
                                                  ByVal Status As String, _
                                                  ByVal Seq As Integer, _
                                                  ByVal GuidID As String, _
                                                  ByVal ProgName As String, _
                                                  ByVal line As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_insertFirstArticleAll1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_insertFirstArticleAll1"
        cmd.Parameters.AddWithValue("@WO ", WO)
        cmd.Parameters.AddWithValue("@User", User)
        cmd.Parameters.AddWithValue("@CheckList", CheckList)
        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)
        cmd.Parameters.AddWithValue("@FirstArticleChecklistItem", FirstArticleChecklistItem)
        cmd.Parameters.AddWithValue("@PcbSide", PcbSide)
        cmd.Parameters.AddWithValue("@InspectionStatus", InspectionStatus)
        cmd.Parameters.AddWithValue("@Status", Status)
        cmd.Parameters.AddWithValue("@Seq", Seq)
        cmd.Parameters.AddWithValue("@GuidID", GuidID)
        cmd.Parameters.AddWithValue("@ProgName", ProgName)
        cmd.Parameters.AddWithValue("@line", line)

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

    'Alter  proc [dbo].[p_InsertFirstArticleResults]
    '@WO nvarchar(50),
    '@User nvarchar(50),
    '@PcbSide nchar(10),
    '@Status nvarchar(20), 
    '@GuidID Nvarchar(50),
    '@line nvarchar(20),
    '@Comments nvarchar(150),
    '@CheckListID int,
    '@CheckList nvarchar(50) ,
    '@DetailStatus nvarchar(20), 
    '@DetailComment nvarchar(150)
    'with recompile

    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Function InsertFirstArticleResults(ByVal WO As String, _
                                                  ByVal User As String, _
                                                  ByVal PcbSide As String, _
                                                  ByVal Status As String, _
                                                  ByVal GuidID As String, _
                                                  ByVal line As String, _
                                                  ByVal Comments As String, _
                                                  ByVal CheckListID As Integer, _
                                                  ByVal CheckList As String, _
                                                  ByVal DetailStatus As String, _
                                                  ByVal DetailComment As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertFirstArticleResults", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertFirstArticleResults"
        cmd.Parameters.AddWithValue("@WO ", WO)
        cmd.Parameters.AddWithValue("@User", User)
        cmd.Parameters.AddWithValue("@PcbSide", PcbSide)
        cmd.Parameters.AddWithValue("@Status", Status)
        cmd.Parameters.AddWithValue("@GuidID", GuidID)
        cmd.Parameters.AddWithValue("@line", line)
        cmd.Parameters.AddWithValue("@Comments", Comments)

        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)
        cmd.Parameters.AddWithValue("@CheckList", CheckList)
        cmd.Parameters.AddWithValue("@DetailStatus", DetailStatus)
        cmd.Parameters.AddWithValue("@DetailComment", DetailComment)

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
    Public Shared Function InsertFirstArticleAll(ByVal WO As String, _
                                                ByVal User As String, _
                                                ByVal CheckList As String, _
                                                ByVal Comments As String, _
                                                ByVal CheckListID As Integer, _
                                                ByVal FirstArticleChecklistItem As String, _
                                                ByVal PcbSide As String, _
                                                ByVal InspectionStatus As String, _
                                                ByVal Status As String, _
                                                ByVal Seq As Integer, _
                                                ByVal GuidID As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_insertFirstArticleAll", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_insertFirstArticleAll"
        cmd.Parameters.AddWithValue("@WO ", WO)
        cmd.Parameters.AddWithValue("@User", User)
        cmd.Parameters.AddWithValue("@CheckList", CheckList)
        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)
        cmd.Parameters.AddWithValue("@FirstArticleChecklistItem", FirstArticleChecklistItem)
        cmd.Parameters.AddWithValue("@PcbSide", PcbSide)
        cmd.Parameters.AddWithValue("@InspectionStatus", InspectionStatus)
        cmd.Parameters.AddWithValue("@Status", Status)
        cmd.Parameters.AddWithValue("@Seq", Seq)
        cmd.Parameters.AddWithValue("@GuidID", GuidID)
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

    'Public Shared Function InsertFirstArticleAll(ByVal WO As String, _
    '                                                ByVal User As String, _
    '                                                ByVal CheckList As String, _
    '                                                ByVal Comments As String, _
    '                                                ByVal CheckListID As Integer, _
    '                                                ByVal FirstArticleChecklistItem As String, _
    '                                                ByVal PcbSide As String, _
    '                                                ByVal InspectionStatus As String, _
    '                                                ByVal Status As String, _
    '                                                ByVal Seq As Integer) As Integer



    '        Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '        Dim daDB As New SqlClient.SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim cmd As New SqlCommand("p_insertFirstArticleAll", con)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.CommandText = "p_insertFirstArticleAll"

    '        cmd.Parameters.AddWithValue("@WO ", WO)
    '        cmd.Parameters.AddWithValue("@User", User)
    '        cmd.Parameters.AddWithValue("@CheckList", CheckList)
    '        cmd.Parameters.AddWithValue("@Comments", Comments)
    '        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)
    '        cmd.Parameters.AddWithValue("@FirstArticleChecklistItem", FirstArticleChecklistItem)
    '        cmd.Parameters.AddWithValue("@PcbSide", PcbSide)
    '        cmd.Parameters.AddWithValue("@InspectionStatus", InspectionStatus)
    '        cmd.Parameters.AddWithValue("@Status", Status)
    '        cmd.Parameters.AddWithValue("@Seq", Seq)
    '        Try
    '            con.Open()
    '            cmd.ExecuteNonQuery()
    '            con.Close()
    '        Catch ex As Exception
    '            Throw
    '        Finally
    '            With cmd.Connection
    '                If .State = ConnectionState.Open Then
    '                    .Close()
    '                End If
    '            End With
    '        End Try
    '    End Function


    '
    <DataObjectMethod(DataObjectMethodType.Fill)> _
 Public Shared Function dsFirstArticleList(ByVal CheckListID As Integer, ByVal Wo As String, ByVal PCBSide As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectFirstArticleList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectFirstArticleList"
        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)

        cmd.Parameters.AddWithValue("@Wo", Wo)
        cmd.Parameters.AddWithValue("@PCBSide", PCBSide)

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleList")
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
Public Shared Function dsFirstArticleKittingList(ByVal CheckListID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectFirstArticleKittingList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectFirstArticleKittingList"
        cmd.Parameters.AddWithValue("@CheckListID", CheckListID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleKittingList")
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
  Public Shared Function dsFirstArticleChecklistItem(ByVal CheckListID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFirstArticleChecklistItem", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFirstArticleChecklistItem"
        cmd.Parameters.AddWithValue("@ChecklistID", CheckListID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleChecklistItem")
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
     Public Shared Function dsFirstArticleChecklist() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFirstArticleChecklist1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFirstArticleChecklist1"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleChecklist")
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
   Public Shared Function dsFirstArticleProcessList() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFirstArticleChecklist", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFirstArticleChecklist"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FirstArticleProcesslist")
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


