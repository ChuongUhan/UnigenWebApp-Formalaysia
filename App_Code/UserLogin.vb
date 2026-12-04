Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
Public Class UserLogin




    <DataObjectMethod(DataObjectMethodType.Fill)> _
       Public Shared Function SelectShift() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectShift", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectShift"


        ' pmtemp = cmd.Parameters.Add(New SqlParameter("@Pwd", SqlDbType.NVarChar, 20))
        ' pmtemp.Value = PWD

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Shift")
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
    <DataObjectMethod(DataObjectMethodType.Fill)>
    Public Shared Function SelectUser(ByVal UserID As String) As DataSet
        Dim ds As New DataSet()

        Using con As New SqlConnection(DataConnection.GetConnectionString())
            Using cmd As New SqlCommand("dbo.p_SelectUser", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 20).Value = UserID

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(ds, "AllowedUser")
                End Using
            End Using
        End Using

        Return ds
    End Function
    '<DataObjectMethod(DataObjectMethodType.Fill)> _
    '   Public Shared Function SelectUser(ByVal UserID As String) As DataSet
    '    Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '    Dim daDB As New SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim cmd As New SqlCommand("p_SelectUser", con)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    cmd.CommandText = "p_SelectUser"

    '    Dim pmtemp As SqlParameter
    '    pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20))
    '    pmtemp.Value = UserID

    '    ' pmtemp = cmd.Parameters.Add(New SqlParameter("@Pwd", SqlDbType.NVarChar, 20))
    '    ' pmtemp.Value = PWD

    '    Try
    '        daDB = New SqlDataAdapter(cmd)
    '        daDB.Fill(ds, "AllowedUser")
    '        Return ds
    '    Catch ex As Exception
    '        Throw
    '    Finally
    '        With cmd.Connection
    '            If .State = ConnectionState.Open Then
    '                .Close()
    '            End If
    '        End With
    '    End Try
    'End Function

    <DataObjectMethod(DataObjectMethodType.Fill)> _
       Public Shared Function SelectUserProcess(ByVal UserID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectUserProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectUserProcess"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20))
        pmtemp.Value = UserID
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllowedUserProcess")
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
         Public Shared Function getAssyCustbyWo(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssyCustbyWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssyCustbyWo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO ", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyCustbyWo")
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
