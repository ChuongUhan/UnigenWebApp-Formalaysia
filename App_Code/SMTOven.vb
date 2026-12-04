Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

Public Class SMTOven




    <DataObjectMethod(DataObjectMethodType.Update)> _
      Public Shared Sub UpdateAssemblySMTProfile(ByVal ID As Integer, _
            ByVal TID As Integer, _
            ByVal BID As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_UpdateAssemblySMTProfile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateAssemblySMTProfile"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ID", SqlDbType.Int))
        pmtemp.Value = ID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@TID", SqlDbType.Int))
        pmtemp.Value = TID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@BID", SqlDbType.Int))
        pmtemp.Value = BID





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
           Public Shared Function dsSMTOvenTempSettingByWO(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSMTOvenTempSettingByWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSMTOvenTempSettingByWO"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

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
               Public Shared Function dsSMTProfileRecipName() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSMTProfileRecipName", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSMTProfileRecipName"


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTProfileRecipName")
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
            Public Shared Function dsAssySMTProfile(ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSMTProfileByAssyNo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSMTProfileByAssyNo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Assy", SqlDbType.NVarChar, 50))
        pmtemp.Value = Assy

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "LinkAssySMTProfile")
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
           Public Shared Function dsLinkAssySMTProfile(ByVal Assy As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectLinkAssySMTProfile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectLinkAssySMTProfile"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Assy", SqlDbType.NVarChar, 50))
        pmtemp.Value = Assy

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "LinkAssySMTProfile")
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
      Public Shared Sub UpdateSmtProfile(ByVal Recipe_Name As String, _
            ByVal Recipe_Notes As String, _
            ByVal Speed_Setpoint As String, _
            ByVal SMT_LName As String, _
            ByVal OvenName As String, _
            ByVal Zone_Number As String, _
            ByVal Top_Setpoint As String, _
            ByVal Bottom_Setpoint As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_UpdateSmtProfile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateSmtProfile"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipe_Name", SqlDbType.NVarChar, 50))
        pmtemp.Value = Recipe_Name

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipe_Notes", SqlDbType.NVarChar, 150))
        pmtemp.Value = Recipe_Notes


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Speed_Setpoint", SqlDbType.NVarChar, 20))
        pmtemp.Value = Speed_Setpoint

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SMT_LName", SqlDbType.NVarChar, 10))
        pmtemp.Value = SMT_LName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@OvenName", SqlDbType.NVarChar, 20))
        pmtemp.Value = OvenName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Zone_Number", SqlDbType.NVarChar, 40))
        pmtemp.Value = Zone_Number

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Top_Setpoint", SqlDbType.NVarChar, 400))
        pmtemp.Value = Top_Setpoint

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Bottom_Setpoint", SqlDbType.NVarChar, 400))
        pmtemp.Value = Bottom_Setpoint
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
                                 Public Shared Function dsSMTOvenTempSetting(ByVal RecipeID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSMTOvenTempSettingByRecipeID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSMTOvenTempSettingByRecipeID"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@RecipeID", SqlDbType.Int))
        pmtemp.Value = RecipeID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTOvenTempSetting")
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
                             Public Shared Function dsSMTOvenTempSetting(ByVal LName As String, ByVal RecipeName As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("SelectSMTOvenTempSetting", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "SelectSMTOvenTempSetting"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@LName", SqlDbType.NVarChar, 10))
        pmtemp.Value = LName


        pmtemp = cmd.Parameters.Add(New SqlParameter("@RecipeName", SqlDbType.NVarChar, 50))
        pmtemp.Value = RecipeName




        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTOvenTempSetting")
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
                             Public Shared Function dsSMTOvenRecipeNameByLine(ByVal LName As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSMTOvenRecipeNameByLine", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSMTOvenRecipeNameByLine"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@LName", SqlDbType.NVarChar, 10))
        pmtemp.Value = LName

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTOvenRecipeName")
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
      Public Shared Function InsertNewSmtProfile(ByVal Recipe_Name As String, _
            ByVal Recipe_Notes As String, _
            ByVal Speed_Setpoint As String, _
            ByVal SMT_LName As String, _
            ByVal OvenName As String, _
            ByVal Zone_Number As String, _
            ByVal Top_Setpoint As String, _
            ByVal Bottom_Setpoint As String) As String


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertNewSmtProfile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewSmtProfile"

        Dim pmtemp As SqlParameter

        'cmd.Parameters.AddWithValue("@Recipe_Name", Recipe_Name)
        'cmd.Parameters.AddWithValue("@Recipe_Notes", Recipe_Notes)
        'cmd.Parameters.AddWithValue("@Speed_Setpoint", Speed_Setpoint)
        'cmd.Parameters.AddWithValue("@SMT_LName", SMT_LName)
        'cmd.Parameters.AddWithValue("@OvenName", OvenName)
        'cmd.Parameters.AddWithValue("@Zone_Number", Zone_Number)
        'cmd.Parameters.AddWithValue("@Top_Setpoint", Top_Setpoint)
        'cmd.Parameters.AddWithValue("@Bottom_Setpoint", Bottom_Setpoint)
        'cmd.Parameters.AddWithValue("@Bottom_Setpoint", Bottom_Setpoint)




        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipe_Name", SqlDbType.NVarChar, 50))
        pmtemp.Value = Recipe_Name

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Recipe_Notes", SqlDbType.NVarChar, 150))
        pmtemp.Value = Recipe_Notes


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Speed_Setpoint", SqlDbType.NVarChar, 20))
        pmtemp.Value = Speed_Setpoint

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SMT_LName", SqlDbType.NVarChar, 10))
        pmtemp.Value = SMT_LName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@OvenName", SqlDbType.NVarChar, 20))
        pmtemp.Value = OvenName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Zone_Number", SqlDbType.NVarChar, 40))
        pmtemp.Value = Zone_Number

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Top_Setpoint", SqlDbType.NVarChar, 400))
        pmtemp.Value = Top_Setpoint

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Bottom_Setpoint", SqlDbType.NVarChar, 400))
        pmtemp.Value = Bottom_Setpoint

        pmtemp = cmd.Parameters.Add(New SqlParameter("@msg", SqlDbType.NVarChar, 150))
        pmtemp.Direction = ParameterDirection.Output




        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            Return CType((cmd.Parameters("@msg").Value), String)




        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Function


















    Public Shared Function dsSMTOvenTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectSMTOvenTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSMTOvenTemplate"
        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTOvenTemplate")
            Return ds

        Catch err As SqlClient.SqlException
            Throw err
        Finally
            con.Close()
        End Try
    End Function

    Public Shared Function dsSMTProfileHeader() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_selectSMTProfileHeaderTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSMTProfileHeaderTemplate"
        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMTProfileHeader")
            Return ds

        Catch err As SqlClient.SqlException
            Throw err
        Finally
            con.Close()
        End Try
    End Function
End Class
