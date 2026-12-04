'Imports Microsoft.VisualBasic
'Imports System.ComponentModel
'Imports System.Data
'Imports System.Data.SqlClient
'Imports System.Collections.Generic

'Public Class NewUser

'    <DataObjectMethod(DataObjectMethodType.Fill)>
'    Public Shared Function SELECT_USER_POSITION_TYPE() As DataSet
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)
'        Dim ds As New DataSet
'        Dim cmd As New SqlCommand("P_SELECT_USER_POSITION_TYPE", con)
'        cmd.CommandType = CommandType.StoredProcedure

'        Try
'            Dim daDB As New SqlDataAdapter(cmd)
'            daDB.Fill(ds)
'            Return ds
'        Catch
'            Throw
'        Finally
'            If cmd.Connection.State = ConnectionState.Open Then cmd.Connection.Close()
'        End Try
'    End Function

'    Public Shared Sub INSERT_USER_GROUP(ByVal USERID As String, ByVal GROUP_TYPE_ID As Integer, ByVal ACTIVE As Boolean)
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)
'        Dim cmd As New SqlCommand("P_INSERT_USER_GROUP", con)
'        cmd.CommandType = CommandType.StoredProcedure

'        cmd.Parameters.Add("@USERID", SqlDbType.NVarChar, 20).Value = USERID
'        cmd.Parameters.Add("@GROUP_TYPE_ID", SqlDbType.Int).Value = GROUP_TYPE_ID
'        cmd.Parameters.Add("@ACTIVE", SqlDbType.Bit).Value = ACTIVE

'        Try
'            con.Open()
'            cmd.ExecuteScalar()
'        Catch
'            Throw
'        Finally
'            If cmd.Connection.State = ConnectionState.Open Then cmd.Connection.Close()
'        End Try
'    End Sub

'    <DataObjectMethod(DataObjectMethodType.Fill)>
'    Public Shared Function SELECT_USER_GROUPD() As DataSet
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)
'        Dim ds As New DataSet
'        Dim cmd As New SqlCommand("P_SELECT_USER_GROUP", con)
'        cmd.CommandType = CommandType.StoredProcedure

'        Try
'            Dim daDB As New SqlDataAdapter(cmd)
'            daDB.Fill(ds)
'            Return ds
'        Catch
'            Throw
'        Finally
'            If cmd.Connection.State = ConnectionState.Open Then cmd.Connection.Close()
'        End Try
'    End Function

'    <DataObjectMethod(DataObjectMethodType.Select)>
'    Public Shared Function GetUsers() As List(Of TermUser)
'        Dim UserList As New List(Of TermUser)()
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)

'        Dim sel As String =
'            "SELECT UserID, UserName, Supervisor, pwd, [Level], ActiveStatus, Email, Position " &
'            "FROM UserTable ORDER BY UserID"

'        Dim cmd As New SqlCommand(sel, con)

'        Try
'            con.Open()
'            Using rdr As SqlDataReader = cmd.ExecuteReader()
'                While rdr.Read()
'                    Dim u As New TermUser()
'                    u.UserID = rdr("UserID").ToString()
'                    u.UserName = rdr("UserName").ToString()
'                    u.Supervisor = rdr("Supervisor").ToString()
'                    u.Password = rdr("pwd").ToString()
'                    u.Level = Convert.ToInt32(rdr("Level"))
'                    u.ActiveStatus = Convert.ToBoolean(rdr("ActiveStatus"))
'                    u.Email = rdr("Email").ToString()
'                    u.Position = rdr("Position").ToString()
'                    UserList.Add(u)
'                End While
'            End Using
'        Catch ex As SqlException
'            Throw
'        Finally
'            con.Close()
'        End Try

'        Return UserList
'    End Function

'    ' ===== SEARCH by UserID (ObjectDataSource SelectMethod) =====
'    <DataObjectMethod(DataObjectMethodType.Select)>
'    Public Shared Function GetUsersByUserID(ByVal userId As String) As List(Of TermUser)

'        If userId Is Nothing OrElse userId.Trim() = "" Then
'            Return GetUsers()
'        End If

'        Dim list As New List(Of TermUser)()
'        Using con As New SqlConnection(DataConnection.GetConnectionString)

'            Dim sel As String =
'                "SELECT UserID, UserName, Supervisor, pwd, [Level], ActiveStatus, Email, Position " &
'                "FROM UserTable " &
'                "WHERE UserID = @UserID " &
'                "ORDER BY UserID"

'            Using cmd As New SqlCommand(sel, con)
'                cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 20).Value = userId.Trim()

'                con.Open()
'                Using rdr As SqlDataReader = cmd.ExecuteReader()
'                    While rdr.Read()
'                        Dim u As New TermUser()
'                        u.UserID = rdr("UserID").ToString()
'                        u.UserName = rdr("UserName").ToString()
'                        u.Supervisor = rdr("Supervisor").ToString()
'                        u.Password = rdr("pwd").ToString()
'                        u.Level = Convert.ToInt32(rdr("Level"))
'                        u.ActiveStatus = Convert.ToBoolean(rdr("ActiveStatus"))
'                        u.Email = rdr("Email").ToString()
'                        u.Position = rdr("Position").ToString()
'                        list.Add(u)
'                    End While
'                End Using
'            End Using
'        End Using

'        Return list
'    End Function

'    <DataObjectMethod(DataObjectMethodType.Insert)>
'    Public Shared Sub InsertUsers(ByVal User As TermUser)
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)

'        Dim Ins As String =
'            "INSERT INTO UserTable (UserID, UserName, Supervisor, pwd, [Level], ActiveStatus, Email, Position) " &
'            "VALUES (@UserID, @UserName, @Supervisor, @pwd, @Level, @ActiveStatus, @Email, @Position)"

'        Dim cmd As New SqlCommand(Ins, con)
'        cmd.Parameters.AddWithValue("@UserID", User.UserID)
'        cmd.Parameters.AddWithValue("@UserName", User.UserName)
'        cmd.Parameters.AddWithValue("@Supervisor", User.Supervisor)
'        cmd.Parameters.AddWithValue("@pwd", User.Password)
'        cmd.Parameters.AddWithValue("@Level", User.Level)
'        cmd.Parameters.AddWithValue("@ActiveStatus", User.ActiveStatus)
'        cmd.Parameters.AddWithValue("@Email", User.Email)
'        cmd.Parameters.AddWithValue("@Position", User.Position)

'        Try
'            con.Open()
'            cmd.ExecuteNonQuery()
'        Catch
'            Throw
'        Finally
'            con.Close()
'        End Try
'    End Sub

'    ' ===== DELETE ổn định theo UserID (không CompareAllValues) =====
'    <DataObjectMethod(DataObjectMethodType.Delete)>
'    Public Shared Function DeleteTerms(ByVal User As TermUser) As Integer
'        Return DeleteUserByUserID(User.UserID)
'    End Function

'    <DataObjectMethod(DataObjectMethodType.Delete)>
'    Public Shared Function DeleteUserByUserID(ByVal userId As String) As Integer
'        If userId Is Nothing OrElse userId.Trim() = "" Then
'            Throw New ArgumentException("UserID is required.")
'        End If

'        Using con As New SqlConnection(DataConnection.GetConnectionString)
'            Dim del As String = "DELETE FROM UserTable WHERE UserID = @UserID"
'            Using cmd As New SqlCommand(del, con)
'                cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 20).Value = userId.Trim()
'                con.Open()
'                Return cmd.ExecuteNonQuery()
'            End Using
'        End Using
'    End Function

'    <DataObjectMethod(DataObjectMethodType.Update)>
'    Public Shared Function UpdateTerms(ByVal original_User As TermUser, ByVal User As TermUser) As Integer
'        Dim con As New SqlConnection(DataConnection.GetConnectionString)

'        Dim up As String =
'            "UPDATE [UserTable] SET [UserName] = @UserName, [Supervisor] = @Supervisor, [pwd] = @pwd, " &
'            "[Level] = @Level, [ActiveStatus] = @ActiveStatus, [Email] = @Email, [Position] = @Position " &
'            "WHERE [UserID] = @original_UserID"

'        Dim cmd As New SqlCommand(up, con)
'        cmd.Parameters.AddWithValue("@UserName", User.UserName)
'        cmd.Parameters.AddWithValue("@Supervisor", User.Supervisor)
'        cmd.Parameters.AddWithValue("@pwd", User.Password)
'        cmd.Parameters.AddWithValue("@Level", User.Level)
'        cmd.Parameters.AddWithValue("@ActiveStatus", User.ActiveStatus)
'        cmd.Parameters.AddWithValue("@Email", User.Email)
'        cmd.Parameters.AddWithValue("@Position", User.Position)
'        cmd.Parameters.AddWithValue("@original_UserID", original_User.UserID)

'        Try
'            con.Open()
'            Return cmd.ExecuteNonQuery()
'        Catch
'            Throw
'        Finally
'            con.Close()
'        End Try
'    End Function

'End Class
Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class NewUser
    <DataObjectMethod(DataObjectMethodType.Select)>
    Public Shared Function GetUsers() As List(Of TermUser)
        Dim UserList As New List(Of TermUser)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim sel As String _
            = "SELECT UserID, UserName, Supervisor, pwd, [Level], ActiveStatus FROM UserTable"
        Dim cmd As New SqlCommand(sel, con)
        Try
            con.Open()
            Dim rdr As SqlDataReader = cmd.ExecuteReader()
            Dim USers As TermUser
            Do While rdr.Read
                USers = New TermUser
                USers.UserID = rdr("UserID").ToString
                USers.UserName = rdr("UserName").ToString
                USers.Supervisor = rdr("Supervisor").ToString
                USers.Password = rdr("pwd").ToString
                USers.Level = CType(rdr("Level"), Int32)
                USers.ActiveStatus = CType(rdr("ActiveStatus"), Boolean)
                UserList.Add(USers)
            Loop
            rdr.Close()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
        Return UserList
    End Function

    <DataObjectMethod(DataObjectMethodType.Insert)>
    Public Shared Sub InsertUsers(ByVal User As TermUser)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim Ins As String
        Ins = "Insert into   UserTable (UserID, UserName, Supervisor, pwd, [Level], ActiveStatus) " _
                  & "Values(@UserID, @UserName, @Supervisor, @pwd, @Level, @ActiveStatus)"

        Dim cmd As New SqlCommand(Ins, con)
        cmd.Parameters.AddWithValue("UserID", User.UserID)
        cmd.Parameters.AddWithValue("UserName", User.UserName)
        cmd.Parameters.AddWithValue("Supervisor", User.Supervisor)
        cmd.Parameters.AddWithValue("pwd", User.Password)
        cmd.Parameters.AddWithValue("Level", User.Level)
        cmd.Parameters.AddWithValue("ActiveStatus", User.ActiveStatus)
        Try
            con.Open()
            cmd.ExecuteNonQuery()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    <DataObjectMethod(DataObjectMethodType.Delete)>
    Public Shared Function DeleteTerms(ByVal User As TermUser) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim del As String _
            = "DELETE FROM  UserTable WHERE UserID = @UserID " _
        & "  And UserName = @UserName" _
        & "  AND Supervisor = @Supervisor" _
        & "  AND pwd = @pwd " _
        & "  AND Level = @Level" _
        & "  AND ActiveStatus = @ActiveStatus"

        Dim cmd As New SqlCommand(del, con)
        cmd.Parameters.AddWithValue("UserID", User.UserID)
        cmd.Parameters.AddWithValue("UserName", User.UserName)
        cmd.Parameters.AddWithValue("Supervisor", User.Supervisor)
        cmd.Parameters.AddWithValue("pwd", User.Password)
        cmd.Parameters.AddWithValue("Level", User.Level)
        cmd.Parameters.AddWithValue("ActiveStatus", User.ActiveStatus)

        Try
            con.Open()
            Dim i As Integer = cmd.ExecuteNonQuery
            Return i
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Function

    <DataObjectMethod(DataObjectMethodType.Update)>
    Public Shared Function UpdateTerms(ByVal original_User As TermUser, ByVal User As TermUser) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim up As String

        up = "UPDATE [UserTable] SET [UserName] = @UserName, [Supervisor] = @Supervisor, [pwd] = @pwd, [Level] = @Level, [ActiveStatus] = @ActiveStatus WHERE [UserID] = @original_UserID AND [UserName] = @original_UserName AND [Supervisor] = @original_Supervisor AND [pwd] = @original_pwd AND [Level] = @original_Level AND [ActiveStatus] = @original_ActiveStatus"



        Dim cmd As New SqlCommand(up, con)

        cmd.Parameters.AddWithValue("UserName", User.UserName)
        cmd.Parameters.AddWithValue("Supervisor", User.Supervisor)
        cmd.Parameters.AddWithValue("pwd", User.Password)
        cmd.Parameters.AddWithValue("Level", User.Level)
        cmd.Parameters.AddWithValue("ActiveStatus", User.ActiveStatus)


        cmd.Parameters.AddWithValue("original_UserID", original_User.UserID)
        cmd.Parameters.AddWithValue("original_UserName", original_User.UserName)
        cmd.Parameters.AddWithValue("original_Supervisor", original_User.Supervisor)
        cmd.Parameters.AddWithValue("original_pwd", original_User.Password)
        cmd.Parameters.AddWithValue("original_Level", original_User.Level)
        cmd.Parameters.AddWithValue("original_ActiveStatus", original_User.ActiveStatus)



        Try
            con.Open()
            Dim i As Integer = cmd.ExecuteNonQuery
            Return i
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Function







End Class
