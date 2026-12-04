Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic


Public Class NCR


    Public Shared Sub InsertQualityAttachment(ByVal DetailID As Integer, ByVal Path As String, _
         ByVal FileType As String, _
         ByVal FileName As String, _
         ByVal FileSize As String, ByVal user As String, ByVal SN As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertQualityAttachment", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertQualityAttachmentt"
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@DetailID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = DetailID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Path", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = Path
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileType
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 255, ParameterDirection.Input))
        pmtemp.Value = FileName
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = SN

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileSize


        pmtemp = cmd.Parameters.Add(New SqlParameter("@User", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = user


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
     Public Shared Sub InsertNCRAttachment(ByVal DetailID As Integer, ByVal Path As String, _
         ByVal FileType As String, _
         ByVal FileName As String, _
         ByVal FileSize As String, ByVal user As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_insertNCRAttachment", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_insertNCRAttachment"
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@DetailID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = DetailID
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Path", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = Path
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileType
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 255, ParameterDirection.Input))
        pmtemp.Value = FileName
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileSize



        pmtemp = cmd.Parameters.Add(New SqlParameter("@User", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = user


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
                Public Shared Function dsNCRAttachment(ByVal DetailID As Integer) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectNCRAttachment", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectNCRAttachment"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@DetailID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = DetailID
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "NCRAttachment")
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
