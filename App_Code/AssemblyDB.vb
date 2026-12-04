Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System
Public Class AssemblyDB



    <DataObjectMethod(DataObjectMethodType.Fill)> _
        Public Shared Function dsSNOptionList(Optional ByVal ChkSN As Boolean = False, Optional ByVal ChkAlias As Boolean = False) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("P_SelectSNOptionList", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_SelectSNOptionList"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ChkSN", SqlDbType.Bit))
        pmtemp.Value = ChkSN
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ChkAlias", SqlDbType.Bit))
        pmtemp.Value = ChkAlias
        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNOptionList")
            Return ds

        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function






    <DataObjectMethod(DataObjectMethodType.Fill)> _
              Public Shared Function dsSNTypeMatrix() As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("P_SelectSNTypeMatrix", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_SelectSNTypeMatrix"


        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNTypeMatrix")
            Return ds

        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function



    <DataObjectMethod(DataObjectMethodType.Delete)> _
              Public Shared Function DeleteTravellerSFRoute(ByVal TravellerID As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_DeleteTravellerSFRoute", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_DeleteTravellerSFRoute"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        Try
            con.Open()
            Return cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function







    <DataObjectMethod(DataObjectMethodType.Insert)> _
            Public Shared Function InsertTravellerSFRoute(ByVal TravellerID As String, ByVal Route As Integer, ByVal ProcessID As Integer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_InsertTravellerSFRoutek", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertTravellerSFRoute"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Route", SqlDbType.Int))
        pmtemp.Value = Route


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID
        Try
            con.Open()
            Return cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function




    <DataObjectMethod(DataObjectMethodType.Update)> _
        Public Shared Function updateWoTravellerLink(ByVal TravellerID As String, ByVal WO As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_updateWoTravellerLink", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_updateWoTravellerLink"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO


        Try
            con.Open()
            Return cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function







    <DataObjectMethod(DataObjectMethodType.Fill)> _
             Public Shared Function dsAssyRouteLinkWO(ByVal WO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_SelectAssyRouteLinkWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssyRouteLinkWO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyRouteLinkWO")
            Return ds

        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function







    <DataObjectMethod(DataObjectMethodType.Fill)> _
          Public Shared Function dsAssemblyTravellerInstruction(ByVal TravellerID As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_SelectAssemblyTravellerInstruction", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyTravellerInstruction"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        Dim daDB As SqlClient.SqlDataAdapter
        Dim ds As New DataSet


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "TravellerInstruction")
            Return ds

        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function



    <DataObjectMethod(DataObjectMethodType.Update)> _
      Public Shared Function UpdateAssemblyTravellerInstruction(ByVal TravellerID As String, ByVal Instruction As String, ByVal Stauts As String, ByVal user As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_updateAssemblyTravellerInstruction", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_updateAssemblyTravellerInstruction"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Instruction", SqlDbType.NVarChar, 2000))
        If Instruction.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else

            pmtemp.Value = Instruction
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@user", SqlDbType.NVarChar, 20))
        pmtemp.Value = user


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Stauts", SqlDbType.NVarChar, 20))
        pmtemp.Value = Stauts







        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function





    <DataObjectMethod(DataObjectMethodType.Fill)> _
   Public Shared Function dsFuzzyAssyTravellerRoute(ByVal AssyNO As String, ByVal ClassID As Integer) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectFuzzyAssyTravellerRoute2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFuzzyAssyTravellerRoute2"

        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet



        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50))
        If AssyNO = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNO
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ClassID", SqlDbType.Int))
        pmtemp.Value = ClassID








        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FuzzyAssyRoute")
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
    Public Function dsFuzzyAssyRoute(ByVal AssyNO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectFuzzyAssyRoute1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectFuzzyAssyRoute1"

        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet



        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50))
        If AssyNO = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNO
        End If
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FuzzyAssyRoute")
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
    Public Shared Function dsAllAssyNo() As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllAssyNo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllAssyNo"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllAssyNo")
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

    <DataObjectMethod(DataObjectMethodType.Delete)> _
     Public Shared Function DeleteAssyTravellerRoute(ByVal TravellerID As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_DeleteAssyTravellerRoute", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_DeleteAssyTravellerRoute"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function



    <DataObjectMethod(DataObjectMethodType.Delete)> _
    Public Shared Function DeleteAssemblyProcess(ByVal AssyNO As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)


        Dim cmd As New SqlCommand("p_DeleteAssemblyProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_DeleteAssemblyProcess"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50))
        If AssyNO = "" Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNO
        End If
        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try
    End Function

    <DataObjectMethod(DataObjectMethodType.Fill)> _
  Public Shared Function dsAllProcess() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_selectAllProcess1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_selectAllProcess1"
       
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllProcess1")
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
      Public Shared Sub InsertUpdateNewAssemblyAndRoute(ByVal AssyName As String, _
      ByVal AssyNO As String, _
      ByVal AssyNoRev As String, _
      ByVal AssyRoute As Integer, _
      ByVal ProcessID As Integer, _
      ByVal Sides As Integer, ByVal ClassID As Integer)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertUpdateNewAssemblyAndRoute", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertUpdateNewAssemblyAndRoute"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNoRev", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        If AssyNoRev Is Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNoRev
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyName", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyName


        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyRoute", SqlDbType.SmallInt))
        pmtemp.Value = AssyRoute

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SideCnt", SqlDbType.SmallInt))
        pmtemp.Value = Sides

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ClassID", SqlDbType.Int))
        pmtemp.Value = ClassID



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








    <DataObjectMethod(DataObjectMethodType.Update)> _
          Public Shared Sub UpdateAssemblyRoute(ByVal AssyName As String, _
          ByVal AssyNO As String, _
          ByVal AssyNoRev As String, _
          ByVal CustomerCode As String, _
          ByVal AssyRoute As Integer, _
          ByVal ProcessID As Integer)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_UpdateAssemblyRoute", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateAssemblyRoute"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNoRev", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        If AssyNoRev Is Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNoRev
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyName", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyName



        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = CustomerCode

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyRoute", SqlDbType.SmallInt))
        pmtemp.Value = AssyRoute

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID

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
           Public Shared Sub InsertUpdateAssyTravellerInstruction(ByVal Instr As String, _
           ByVal AssyNO As String, ByVal ClassID As Integer, ByVal SideCnt As Integer, Optional ByVal HasMac As Boolean = False, Optional ByVal TrkSNType As Integer = 0, Optional ByVal NonTrkSNType As Integer = 0)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertUpdateAssyTravellerInstruction2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertUpdateAssyTravellerInstruction2"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Instr", SqlDbType.NVarChar, 2000, ParameterDirection.Input))
        If Instr Is Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Instr
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ClassID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = ClassID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SideCnt", SqlDbType.SmallInt, ParameterDirection.Input))
        pmtemp.Value = SideCnt

        pmtemp = cmd.Parameters.Add(New SqlParameter("@HasMac", SqlDbType.Bit, ParameterDirection.Input))
        pmtemp.Value = HasMac

        pmtemp = cmd.Parameters.Add(New SqlParameter("@TrkSnType", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = TrkSNType
        pmtemp = cmd.Parameters.Add(New SqlParameter("@NonTrkSnType", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = NonTrkSNType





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
          Public Shared Sub InsertAssyInstruction(ByVal Instr As String, _
          ByVal AssyNO As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertUpdateAssyInstruction", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertUpdateAssyInstruction"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Instr", SqlDbType.NVarChar, 2000, ParameterDirection.Input))
        If Instr Is Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = Instr
        End If

      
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
      Public Shared Sub InsertNewAssembly(ByVal AssyName As String, _
      ByVal AssyNO As String, _
      ByVal AssyNoRev As String, _
      ByVal CustomerCode As String, _
      ByVal AssyRoute As Integer, _
      ByVal ProcessID As Integer, _
      ByVal Sides As Integer)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertNewAssembly1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewAssembly1"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNoRev", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        If AssyNoRev Is Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = AssyNoRev
        End If

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyName", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyName



        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = CustomerCode

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyRoute", SqlDbType.SmallInt))
        pmtemp.Value = AssyRoute

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.SmallInt))
        pmtemp.Value = ProcessID


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sides", SqlDbType.SmallInt))
        pmtemp.Value = Sides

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
    Public Shared Sub InsertNewNewMPI(ByVal StoreDirectory As String, _
        ByVal FileType As String, _
        ByVal FileName As String, _
        ByVal FileSize As String, ByVal AssemblyNO As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertNewMPI", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewMPI"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@StoreDirectory", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = StoreDirectory
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileType
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileName
        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = FileSize

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssemblyNO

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
Public Shared Function dsCustomerAssembly(ByVal CustomerCode As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectCustAssy", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectCustAssy"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = CustomerCode
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CustAssy")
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


    'Create proc p_selectMPIID
    '@AssemblyNO nvarchar(50)
    'as
    'SELECT    dbo.tblAssembly.PMIID, dbo.MPI.StoreDirectory, dbo.MPI.[FileName]
    'FROM         dbo.tblAssembly INNER JOIN
    '                      dbo.MPI ON dbo.tblAssembly.PMIID = dbo.MPI.MPIID
    'WHERE     (dbo.tblAssembly.AssemblyNO =@AssemblyNO)
    'go



    <DataObjectMethod(DataObjectMethodType.Fill)> _
Public Shared Function dsMPIID(ByVal AssemblyNO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectMPIID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectMPIID"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssemblyNO
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "MPIID")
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
