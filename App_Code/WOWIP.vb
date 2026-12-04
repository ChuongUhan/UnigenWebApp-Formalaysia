Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

Public Class WOWIP




    Public Shared Function dsPure83_Progress(ByVal WO As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_select_Pure83_Progress", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_select_Pure83_Progress"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WOSTR", SqlDbType.NVarChar, 4000))
        If WO.Trim = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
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
                Public Shared Function SelectNoShowSNByWo(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_SelectNoShowSNByWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_SelectNoShowSNByWo"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 20))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "NoShowSN")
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
                  Public Shared Function dsSNWO(ByVal SN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSNWO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSNWO"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SNWO")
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
              Public Shared Function dsSnRange(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectSnRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectSnRange"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 20))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SnRange")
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
             Public Shared Function dsCheckPointWORoute(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectCheckPointWORoute", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectCheckPointWORoute"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CheckPointWORoute")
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
            Public Function dsElephantAssyNamelist() As DataSet
        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("P_SelectAssyNickNamelist", sqlcon)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_SelectAssyNickNamelist"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Namelist")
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
                    Public Sub InsertWOProcess(ByVal WO As String, _
                    ByVal StrProcessID As String)

        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)



        Dim cmd As New SqlCommand("p_InsertWebWOProcess", sqlcon)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertWebWOProcess"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@StrProcessID", SqlDbType.NVarChar, 150))
        pmtemp.Value = StrProcessID



        Try

            sqlcon.Open()
            cmd.ExecuteNonQuery()
            sqlcon.Close()

        Catch err As SqlClient.SqlException
            Throw
        Finally
            If sqlcon.State = ConnectionState.Open Then
                sqlcon.Close()
            End If

        End Try
    End Sub



    <DataObjectMethod(DataObjectMethodType.Insert)> _
                       Public Function InsertNewSNWO(ByVal WO As String, _
                       ByVal SN As String, ByVal Name As String) As String

        Dim sqlcon As New SqlConnection(DataConnection.GetConnectionString)

        Dim cmd As New SqlCommand("p_InsertNewSNWO", sqlcon)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewSNWO"
        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Sn", SqlDbType.NVarChar, 50))
        pmtemp.Value = SN


        pmtemp = cmd.Parameters.Add(New SqlParameter("@Name", SqlDbType.NVarChar, 30))
        pmtemp.Value = Name

        pmtemp = cmd.Parameters.Add(New SqlParameter("@msg", SqlDbType.NVarChar, 100))

        pmtemp.Direction = ParameterDirection.Output

        Try
            sqlcon.Open()
            cmd.ExecuteNonQuery()
            sqlcon.Close()
            Return CType(cmd.Parameters("@msg").Value, String) ' correct order
        Catch err As SqlClient.SqlException
            Throw
        Finally
            If sqlcon.State = ConnectionState.Open Then
                sqlcon.Close()
            End If

        End Try
    End Function

    <DataObjectMethod(DataObjectMethodType.Fill)> _
          Public Shared Function dsWOSNMACRange(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWOSNMACRange", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWOSNMACRange"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WOSNMACRange")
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
       Public Shared Function DsElephantSubWIP(ByVal WOS As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("ElephantSubWIP", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "ElephantSubWIP"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WOS", SqlDbType.NVarChar, 4000))
        pmtemp.Value = WOS



        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ElephantSubWIP")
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
       Public Shared Function SelectWoEntryTemplate() As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectWoEntryTemplatet", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectWoEntryTemplate"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "WoEntryTemplate")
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
       Public Shared Function SelectElephantUnit(ByVal EnePhantSn As String) As DataSet

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectElephentUnit", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectElephentUnit"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ElephentSn", SqlDbType.NVarChar, 30))
        pmtemp.Value = EnePhantSn

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ElephentSn")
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
       Public Shared Sub UpdateWOQty(ByVal WO As String, ByVal Qty As Integer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_UpdateWOQty", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateWOQty"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Qty", SqlDbType.Int))
        pmtemp.Value = Qty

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
    End Sub



    <DataObjectMethod(DataObjectMethodType.Fill)> _
          Public Shared Function GetAssemblyInstruction(ByVal TravellerID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyInstruction1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyInstruction1"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyInstruction")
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
          Public Shared Function dsAllWo(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAllWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAllWo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 20))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllWo")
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
     Public Shared Function CheckExistingWo(ByVal Wo As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectCheckExistingWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectCheckExistingWo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Wo", SqlDbType.NVarChar, 50))
        pmtemp.Value = Wo

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Cnt", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            Return CType((cmd.Parameters("@Cnt").Value), Integer)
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
          Public Shared Function GetCustomerAssembly(ByVal CustomerCode As String) As DataTable
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectCustomerAssembly", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectCustomerAssembly"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = CustomerCode
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CustomerAssembly")

            Return ds.Tables("CustomerAssembly")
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
             Public Shared Function GetOrderClass1() As DataTable
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectOrderClass1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectOrderClass1"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "OrderClass")
            Return ds.Tables("OrderClass")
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
          Public Shared Function GetOrderClass() As DataTable
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectOrderClass", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectOrderClass"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "OrderClass")
            Return ds.Tables("OrderClass")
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
        Public Shared Function GetAssyProcess(ByVal AssyID As Integer) As DataTable
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAssyProcess", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAssyProcess"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyID", SqlDbType.Int))
        pmtemp.Value = AssyID
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyProcess")
            Return ds.Tables("AssyProcess")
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
      Public Shared Sub InsertNewWO(ByVal WO As String, _
      ByVal AssyNO As String, _
      ByVal CustomerCode As String, _
      ByVal DateReleased As String, _
      ByVal KitQty As Integer, _
      ByVal ClassID As Integer, _
      ByVal DueDate As String, _
      ByVal SnEnable As Boolean, _
      ByVal UserID As String, _
      ByVal Description As String, _
      ByVal SideCnt As Integer, _
      ByVal REV As String)


        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_InsertNewWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertNewWo"
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyNO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = AssyNO


        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 30, ParameterDirection.Input))
        pmtemp.Value = CustomerCode

        pmtemp = cmd.Parameters.Add(New SqlParameter("@DateReleased ", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = DateReleased

        pmtemp = cmd.Parameters.Add(New SqlParameter("@KitQty", SqlDbType.Int))
        pmtemp.Value = KitQty


        pmtemp = cmd.Parameters.Add(New SqlParameter("@ClassID", SqlDbType.Int, ParameterDirection.Input))
        pmtemp.Value = ClassID



        pmtemp = cmd.Parameters.Add(New SqlParameter("@DueDate", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = DueDate



        pmtemp = cmd.Parameters.Add(New SqlParameter("@SnEnable", SqlDbType.Bit))
        pmtemp.Value = SnEnable

        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserID", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = UserID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssyDescription", SqlDbType.NVarChar, 150, ParameterDirection.Input))
        pmtemp.Value = Description


        pmtemp = cmd.Parameters.Add(New SqlParameter("@SideCnt", SqlDbType.SmallInt, ParameterDirection.Input))
        pmtemp.Value = SideCnt

        pmtemp = cmd.Parameters.Add(New SqlParameter("@REV", SqlDbType.NVarChar, 10, ParameterDirection.Input))
        pmtemp.Value = REV




        'ALTER Proc [dbo].[p_InsertNewWo]
        '@WO nvarchar(50),
        '@AssyNO nvarchar(50),
        '@AssyDescription nvarchar(150),

        '@CustomerCode nvarchar(30),
        '@DateReleased nvarchar(20),
        '@KitQty int, 
        '@ClassID int, 
        '@DueDate nvarchar(20),
        '@SnEnable bit,
        '@UserID nvarchar(20)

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
                 Public Shared Function GetdsElephantPassQA(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectElephantPassQA", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectElephantPassQA"
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ElephantPassQA")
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
                 Public Shared Function GetdsCurrentElephantFamilyStatus(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectCurrentElephantFamilyStatus", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectCurrentElephantFamilyStatus"
        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = WO


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "CurrentElephantFamilyStatus")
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
                  Public Shared Function GetProductionTraveller(ByVal TravellerID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectProductionTraveller", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectProductionTraveller"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150, ParameterDirection.Input))
        pmtemp.Value = TravellerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProductionTraveller")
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
              Public Shared Function GetProductionTraveller3(ByVal TravellerID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectProductionTraveller3", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectProductionTraveller3"

        Dim pmtemp As SqlParameter


        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150, ParameterDirection.Input))
        pmtemp.Value = TravellerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ProductionTraveller")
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
