Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
<DataObject(True)> _
Public Class FQAData


    <DataObjectMethod(DataObjectMethodType.Fill)> _
            Public Shared Function GetFQAQCProcess() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQAQCProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQAQCProcess"


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQAQC")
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
         Public Shared Function GetProcessStation1() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectProcessStation1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectProcessStation1"


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProcessStation1")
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
                  Public Shared Function GetFQAAcceptQty(ByVal Wo As String, ByVal ProcessID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQAAcceptQty", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQAAcceptQty"
        cmd.Parameters.AddWithValue("@Wo", Wo)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQAAcceptQty")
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
              Public Shared Function GetFQAAcceptQty(ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQAAcceptQty", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQAAcceptQty"
        cmd.Parameters.AddWithValue("@Wo", Wo)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQAAcceptQty")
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
             Public Shared Function GetFQAReceivingQty(ByVal Wo As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectFQAReceivingQty", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFQAReceivingQty"
        cmd.Parameters.AddWithValue("@Wo", Wo)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FQAReceivingQty")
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









    <DataObjectMethod(DataObjectMethodType.Insert)> _
      Public Shared Sub InsertAllFQASample(ByVal WO As String, _
            ByVal UserID As String, _
            ByVal ReceivedQty As Integer, _
            ByVal RejectedQty As Integer, _
            ByVal VisualAQLQty As Integer, _
            ByVal VisualQtyAcc As Integer, _
            ByVal VisualQtyReject As Integer, _
            ByVal SPDTestQtyAcc As Integer, _
            ByVal SPDFailQtyReject As Integer, _
            ByVal NCRNumber As String, _
            ByVal ReworkLogID As String, _
            ByVal DefectID As Integer, _
            ByVal DefectLoc As String, _
            ByVal ProcessID As Integer, _
            ByVal DefectQty As Integer, _
            ByVal Comments As String, _
            ByVal Side As String, _
            ByVal GuideID As String, _
            ByVal ReworkQty As Integer, _
            ByVal Deviation As String, _
            ByVal BrdComments As String, _
            ByVal TestOption As String, _
            ByVal FromProcessID As Integer, ByVal SamplingStatus As String, ByVal LineName As String, ByVal KitNum As String)

        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertAllFQASample2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertAllFQASample2"
        cmd.Parameters.AddWithValue("@WO", WO)
        cmd.Parameters.AddWithValue("@UserID", UserID)
        cmd.Parameters.AddWithValue("@ReceivedQty", ReceivedQty)
        cmd.Parameters.AddWithValue("@RejectedQty", RejectedQty)
        cmd.Parameters.AddWithValue("@VisualAQLQty", VisualAQLQty)
        cmd.Parameters.AddWithValue("@VisualQtyAcc", VisualQtyAcc)
        cmd.Parameters.AddWithValue("@VisualQtyReject", VisualQtyReject)
        cmd.Parameters.AddWithValue("@SPDTestQtyAcc", SPDTestQtyAcc)
        cmd.Parameters.AddWithValue("@SPDFailQtyReject", SPDFailQtyReject)
        cmd.Parameters.AddWithValue("@NCRNumber", NCRNumber)
        cmd.Parameters.AddWithValue("@ReworkLogID", ReworkLogID)
        cmd.Parameters.AddWithValue("@GuideID", GuideID)
        cmd.Parameters.AddWithValue("@DefectID", DefectID)
        cmd.Parameters.AddWithValue("@DefectLoc", DefectLoc)
        cmd.Parameters.AddWithValue("@DefectQty", DefectQty)
        cmd.Parameters.AddWithValue("@Comments", Comments)
        cmd.Parameters.AddWithValue("@Side", Side)
        cmd.Parameters.AddWithValue("@ProcessID", ProcessID)
        cmd.Parameters.AddWithValue("@Qty", ReworkQty)
        cmd.Parameters.AddWithValue("@Deviation", Deviation)
        cmd.Parameters.AddWithValue("@BrdComments", BrdComments)
        cmd.Parameters.AddWithValue("@TestOption", TestOption)
        cmd.Parameters.AddWithValue("@FromProcessID", FromProcessID)
        cmd.Parameters.AddWithValue("@SamplingStatus", SamplingStatus)

        cmd.Parameters.AddWithValue("@LineName", LineName)
        cmd.Parameters.AddWithValue("@KitNum", KitNum)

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
End Class
