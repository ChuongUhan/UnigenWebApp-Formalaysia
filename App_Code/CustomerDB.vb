Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System

<DataObject(True)> _
Public Class CustomerDB

    <DataObjectMethod(DataObjectMethodType.Update)> _
               Public Shared Sub UpdateAssemblyProcessTravellerDoc(ByVal SEQ As Integer, ByVal DOC As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_updateAssemblyProcessTravellerDoc", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_updateAssemblyProcessTravellerDoc"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SEQ", SqlDbType.Int))
        pmtemp.Value = SEQ

        pmtemp = cmd.Parameters.Add(New SqlParameter("@Doc", SqlDbType.NVarChar, 150))
        pmtemp.Value = DOC


        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch err As SqlClient.SqlException
            Throw
        Finally
            con.Close()
        End Try



    End Sub



    <DataObjectMethod(DataObjectMethodType.Fill)> _
             Public Shared Function GetdsAssyInfoByWo(ByVal WO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssyInfoByWo", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssyInfoByWo"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50))
        pmtemp.Value = WO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssyInfoByWo")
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
                  Public Shared Function GetdsAssemblyRouteByTravellerIDForDocument(ByVal TravellerID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyRouteByTravellerID1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyRouteByTravellerID1"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ssemblyRouteByTraveller")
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
                  Public Shared Function GetdsAssemblyRouteByTravellerID(ByVal TravellerID As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyRouteByTravellerID2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyRouteByTravellerID2"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@TravellerID", SqlDbType.NVarChar, 150))
        pmtemp.Value = TravellerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ssemblyRouteByTraveller")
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
               Public Shared Function GetdsAssemblyRouteByByAssemblyNO1(ByVal AssemblyNO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyRouteByByAssemblyNO1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyRouteByByAssemblyNO1"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNO", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssemblyNO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyRouteByByAssemblyNO")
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
           Public Shared Function GetdsAssemblyRouteByByAssemblyNO(ByVal AssemblyNO As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyRouteByByAssemblyNO", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyRouteByByAssemblyNO"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@AssemblyNO", SqlDbType.NVarChar, 50))
        pmtemp.Value = AssemblyNO

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyRouteByByAssemblyNO")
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
        Public Shared Function GetdsAssemblyByCustomer(byval CustomerCode as String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectAssemblyByCustomer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectAssemblyByCustomer"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@CustomerCode", SqlDbType.NVarChar, 20))
        pmtemp.Value = CustomerCode

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AssemblyByCustomer")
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
           Public Shared Function GetLastCustomerCode() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectLastEntryedCustomerCode", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectLastEntryedCustomerCode"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "LastEntryedCustomerCode")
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
          Public Shared Function GetCustomer() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectActiveCustomer1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectActiveCustomer1"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ActiveCustomer")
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
       Public Shared Function GetActiveCustomer() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectActiveCustomer1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectActiveCustomer1"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ActiveCustomer")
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
       Public Shared Function GetMainCustomer() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_SelectActiveCustomer1", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_SelectActiveCustomer1"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ActiveCustomer")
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
       Public Shared Function UHAN_GetConclustion() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_GetDebugStatusForDebugRework", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_GetDebugStatusForDebugRework"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@DebugID", SqlDbType.Int))
        pmtemp.Value = 0
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ActiveCustomer")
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
      Public Shared Function UHAN_GetMainProcess() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_GetProcessForDebugRework", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_GetProcessForDebugRework"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.NChar, 10))
        pmtemp.Value = 0
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ActiveCustomer")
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
     Public Shared Function UHAN_GetMainWO() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("UHAN_WO_View_Debug", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "UHAN_WO_View_Debug"
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NChar, 10))
        pmtemp.Value = ""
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
         Public Shared Function dsAllCustomer() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAllCustomer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAllCustomer"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "AllCustomer")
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

    ' <DataObjectMethod(DataObjectMethodType.Update)> _
    '  Public Shared Function UpdateCustomer(ByVal CustomerName As String, ByVal ActiveStatus As Boolean, ByVal original_CustomerCode As String, ByVal original_CustomerName As String, ByVal original_ActiveStatus As Boolean) As Integer
    '     Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '     Dim Upds As String
    '     Upds = "UPDATE [Customer] SET [CustomerName] = @CustomerName, [ActiveStatus] = @ActiveStatus WHERE [CustomerCode] = @original_CustomerCode AND [CustomerName] = @original_CustomerName AND [ActiveStatus] = @original_ActiveStatus"
    '     Dim cmd As New SqlCommand(Upds, con)

    '     cmd.Parameters.AddWithValue("original_CustomerCode", original_CustomerCode)
    '     cmd.Parameters.AddWithValue("original_CustomerName", original_CustomerName)
    '     cmd.Parameters.AddWithValue("original_ActiveStatus", original_ActiveStatus)
    '     cmd.Parameters.AddWithValue("CustomerName", CustomerName)
    '     cmd.Parameters.AddWithValue("ActiveStatus", ActiveStatus)
    '     Try
    '         con.Open()
    '         Dim i As Integer
    '         i = cmd.ExecuteNonQuery()
    '         Return i

    '     Catch ex As SqlException
    '         Throw ex
    '     Finally
    '         con.Close()
    '     End Try
    ' End Function



    ' <DataObjectMethod(DataObjectMethodType.Insert)> _
    'Public Shared Sub InsertCustomer(ByVal CustomerName As String, ByVal CustomerCode As String)
    '     Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '     Dim ins As String _
    '         = "INSERT INTO Customer (CustomerCode, CustomerName) VALUES(@CustomerCode, @CustomerName)"
    '     Dim cmd As New SqlCommand(ins, con)
    '     cmd.Parameters.AddWithValue("CustomerCode", CustomerCode)
    '     cmd.Parameters.AddWithValue("CustomerName", CustomerName)
    '     Try
    '         con.Open()
    '         cmd.ExecuteNonQuery()
    '         con.Close()
    '     Catch ex As SqlException
    '         Throw ex
    '     Finally
    '         con.Close()
    '     End Try
    ' End Sub
    '  <DataObjectMethod(DataObjectMethodType.Delete)> _
    'Public Shared Function DeleteCustomer(ByVal original_CustomerCode As String, ByVal original_CustomerName As String, ByVal original_ActiveStatus As Boolean) As Integer
    '      Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '      Dim Dels As String
    '      Dels = "DELETE FROM [Customer] WHERE [CustomerCode] = @original_CustomerCode AND [CustomerName] = @original_CustomerName AND [ActiveStatus] = @original_ActiveStatus"
    '      Dim cmd As New SqlCommand(Dels, con)
    '      cmd.Parameters.AddWithValue("CustomerCode", original_CustomerCode)
    '      cmd.Parameters.AddWithValue("CustomerName", original_CustomerName)
    '      cmd.Parameters.AddWithValue("ActiveStatus", original_ActiveStatus)
    '      Try
    '          con.Open()
    '          Dim i As Integer
    '          i = cmd.ExecuteNonQuery()
    '          Return i
    '      Catch ex As SqlException
    '          Throw ex
    '      Finally
    '          con.Close()
    '      End Try
    '  End Function




    <DataObjectMethod(DataObjectMethodType.Select)> _
    Public Shared Function GetCusomer() As List(Of TermCustomer)
        Dim CustomerList As New List(Of TermCustomer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim sel As String
        sel = "SELECT CustomerCode, CustomerName, ActiveStatus FROM Customer  where CustomerCode <> '0001' Order by CustomerName"
        Dim cmd As New SqlCommand(sel, con)
        Try
            con.Open()
            Dim rdr As SqlDataReader = cmd.ExecuteReader()
            Dim Customer As TermCustomer
            Do While rdr.Read
                Customer = New TermCustomer
                Customer.CustomerCode = rdr("CustomerCode").ToString
                Customer.CustomerName = rdr("CustomerName").ToString
                Customer.ActiveStatus = rdr("ActiveStatus")

                CustomerList.Add(Customer)
            Loop
            rdr.Close()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
        Return CustomerList
    End Function
    Private Shared CustomerList As List(Of TermCustomer)


    Public Shared Function SelectCount() As Integer
        Return CustomerList.Count

    End Function

    <DataObjectMethod(DataObjectMethodType.Select)> _
    Public Shared Function GetCusomerpage(ByVal startIndex As Integer, ByVal maxRows As Integer) As List(Of TermCustomer)
        CustomerList = New List(Of TermCustomer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim sel As String
        sel = "SELECT CustomerCode, CustomerName, ActiveStatus FROM Customer order by CustomerName"
        Dim cmd As New SqlCommand(sel, con)
        Try
            con.Open()
            Dim rdr As SqlDataReader = cmd.ExecuteReader()
            Dim Customer As TermCustomer
            Do While rdr.Read
                Customer = New TermCustomer
                Customer.CustomerCode = rdr("CustomerCode").ToString
                Customer.CustomerName = rdr("CustomerName").ToString
                Customer.ActiveStatus = rdr("ActiveStatus")
                CustomerList.Add(Customer)
            Loop
            rdr.Close()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
        Dim Rowcount As Integer = CustomerList.Count
        If startIndex + maxRows > Rowcount Then
            maxRows = Rowcount - startIndex
        End If

        Dim PageList As New List(Of TermCustomer)
        Dim RowIndex As Integer
        For i As Integer = 0 To maxRows - 1
            RowIndex = i + startIndex
            PageList.Add(CustomerList(RowIndex))

        Next



        Return PageList
    End Function





    <DataObjectMethod(DataObjectMethodType.Insert)> _
    Public Shared Sub InsertCustomer(ByVal Customer As TermCustomer)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim Ins As String
        Ins = "Insert into   Customer (CustomerCode, CustomerName, ActiveStatus)" _
                  & "Values(@CustomerCode, @CustomerName, @ActiveStatus)"

        Dim cmd As New SqlCommand(Ins, con)
        cmd.Parameters.AddWithValue("CustomerCode", Customer.CustomerCode)
        cmd.Parameters.AddWithValue("CustomerName", Customer.CustomerName)
        cmd.Parameters.AddWithValue("ActiveStatus", Customer.ActiveStatus)
        Try
            con.Open()
            cmd.ExecuteNonQuery()
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    <DataObjectMethod(DataObjectMethodType.Delete)> _
    Public Shared Function DeleteCustomer(ByVal Customer As TermCustomer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim del As String _
            = "DELETE FROM  [Customer] WHERE CustomerCode = @CustomerCode" _
        & "  AND CustomerName = @CustomerName" _
        & "  AND ActiveStatus = @ActiveStatus"

        Dim cmd As New SqlCommand(del, con)
        cmd.Parameters.AddWithValue("CustomerCode", Customer.CustomerCode)
        cmd.Parameters.AddWithValue("CustomerName", Customer.CustomerName)
        cmd.Parameters.AddWithValue("ActiveStatus", Customer.ActiveStatus)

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

    <DataObjectMethod(DataObjectMethodType.Update)> _
    Public Shared Function UpdateCustomer(ByVal original_Customer As TermCustomer, ByVal Customer As TermCustomer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim up As String

        up = "UPDATE [Customer] SET [CustomerCode] = @CustomerCode, [CustomerName] = @CustomerName,[ActiveStatus] = @ActiveStatus WHERE [CustomerCode] = @original_CustomerCode AND [CustomerName] = @original_CustomerName AND [ActiveStatus] = @original_ActiveStatus"
        Dim cmd As New SqlCommand(up, con)

        cmd.Parameters.AddWithValue("CustomerCode", Customer.CustomerCode)
        cmd.Parameters.AddWithValue("CustomerName", Customer.CustomerName)
        cmd.Parameters.AddWithValue("ActiveStatus", Customer.ActiveStatus)


        cmd.Parameters.AddWithValue("original_CustomerCode", original_Customer.CustomerCode)
        cmd.Parameters.AddWithValue("original_CustomerName", original_Customer.CustomerName)
        cmd.Parameters.AddWithValue("original_ActiveStatus", original_Customer.ActiveStatus)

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
Public Class TermCustomer
    Private m_CustomerCode As String
    Private m_CustomerName As String
    Private m_Status As Boolean = True

    Public Sub New()

    End Sub

    Public Property CustomerCode() As String

        Get
            Return m_CustomerCode.ToUpper
        End Get
        Set(ByVal value As String)
            m_CustomerCode = value.ToUpper
        End Set
    End Property

    Public Property CustomerName() As String
        Get
            Return m_CustomerName.ToUpper
        End Get
        Set(ByVal value As String)
            m_CustomerName = value.ToUpper
        End Set
    End Property

    Public Property ActiveStatus() As Boolean
        Get
            Return m_Status
        End Get
        Set(ByVal value As Boolean)
            m_Status = value
        End Set
    End Property


End Class

