
Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

Public Class RmaDB

    'Create proc p_InsertRMAReapired
    '@RMAID int,
    '@QtyRepaired int, 
    '@QtyFailedRepaired int,
    '@ResaonFail nvarchar(50), 
    '@NCR nvarchar(20), 
    '@QtyReplaced int

    <DataObjectMethod(DataObjectMethodType.Insert)> _
                 Public Shared Function InsertRMAReapired(ByVal RMAID As Integer, _
                                                                 ByVal QtyRepaired As Integer, _
                                                                 ByVal QtyFailedRepaired As Integer, _
                                                                 ByVal ResaonFail As String, _
                                                                 ByVal NCR As String, _
                                                                 ByVal QtyReplaced As Integer) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertRMAReapired", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMAReapired"



        cmd.Parameters.AddWithValue("@RMAID", RMAID)
        cmd.Parameters.AddWithValue("@QtyRepaired", QtyRepaired)
        cmd.Parameters.AddWithValue("@QtyFailedRepaired", QtyFailedRepaired)
        cmd.Parameters.AddWithValue("@QtyReplaced ", QtyReplaced)




        Dim pmtemp As SqlParameter

        'cmd.Parameters.AddWithValue("@ResaonFail", ResaonFail)
        'cmd.Parameters.AddWithValue("@NCR", NCR)




        pmtemp = cmd.Parameters.Add(New SqlParameter("@ResaonFail", SqlDbType.NVarChar, 50))
        If ResaonFail = Nothing Then

            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = ResaonFail
        End If



        pmtemp = cmd.Parameters.Add(New SqlParameter("@NCR", SqlDbType.NVarChar, 50))
        If NCR Is Nothing Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = NCR
        End If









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







    <DataObjectMethod(DataObjectMethodType.Fill)> _
                            Public Shared Function RMARepairReturn(ByVal RMA As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMARepairReturn", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMARepairReturn"

        cmd.Parameters.AddWithValue("@RMA", RMA)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMARepairReturn")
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
              Public Shared Function InsertRMATransfer(ByVal RMAID As Integer, _
                                                              ByVal QTY_TO_FG As Integer, _
                                                              ByVal QTY_TO_FA As Integer, _
                                                              ByVal NOTE As String, _
                                                              ByVal User As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertRMATransfer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMATransfer"
        cmd.Parameters.AddWithValue("@RMAID", RMAID)
        cmd.Parameters.AddWithValue("@QTY_TO_FG", QTY_TO_FG)
        cmd.Parameters.AddWithValue("@QTY_TO_FA", QTY_TO_FA)
        cmd.Parameters.AddWithValue("@NOTE", NOTE)
        cmd.Parameters.AddWithValue("@User", User)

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




    <DataObjectMethod(DataObjectMethodType.Fill)> _
                         Public Shared Function GetRMA2Transfer(ByVal RMA As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectRMA2Transfer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectRMA2Transfer"

        cmd.Parameters.AddWithValue("@RMA", RMA)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMA2Transfer")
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
                         Public Shared Function GetRMA_ISSUED_Received(ByVal RMA As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMA_ISSUED_Received", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMA_ISSUED_Received"

        cmd.Parameters.AddWithValue("@RMA", RMA)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMA_ISSUED_Received")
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
          Public Shared Function InsertRMAReceived(ByVal RMAID As Integer, _
                                                          ByVal UG_PN As String, _
                                                          ByVal DESCRIPTION As String, _
                                                          ByVal QtyRevc As Integer, _
                                                          ByVal UserRecv As String) As Integer
        ''ByVal DateRevc As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertRMAReceived", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMAReceived"
        cmd.Parameters.AddWithValue("@RMAID", RMAID)
        cmd.Parameters.AddWithValue("@UG_PN", UG_PN)
        cmd.Parameters.AddWithValue("@DESCRIPTION", DESCRIPTION)
        cmd.Parameters.AddWithValue("@QtyRevc", QtyRevc)
        cmd.Parameters.AddWithValue("@UserRecv", UserRecv)
        ''  cmd.Parameters.AddWithValue("@DateRevc", DateRevc)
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








    <DataObjectMethod(DataObjectMethodType.Fill)> _
                     Public Shared Function GetRMA_ISSUED(ByVal RMA As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMA_ISSUED", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMA_ISSUED"

        cmd.Parameters.AddWithValue("@RMA", RMA)
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMA_ISSUED")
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
                  Public Shared Function GetSaleMan() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSaleMan", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSaleMan"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SaleMan")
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
              Public Shared Function GetRMATYPE() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMATYPE", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMATYPE"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMATYPE")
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
          Public Shared Function GetRMA_ISS_Template() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectRMA_ISS_Template", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectRMA_ISS_Template"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "RMA_ISS_Template")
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
        Public Shared Function InsertRMA_ISSUED(ByVal RMA As String, _
                                                        ByVal SALE As String, _
                                                        ByVal SALESMAN As String, _
                                                        ByVal RetrunType As String, _
                                                        ByVal ReturnReason As String, _
                                                        ByVal DateIssued As String, _
                                                        ByVal User As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertRMA_ISSUED", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertRMA_ISSUED"
        cmd.Parameters.AddWithValue("@RMA ", RMA)
        cmd.Parameters.AddWithValue("@SALE", SALE)
        cmd.Parameters.AddWithValue("@SALESMAN", SALESMAN)
        cmd.Parameters.AddWithValue("@RetrunType", RetrunType)
        cmd.Parameters.AddWithValue("@ReturnReason", ReturnReason)
        cmd.Parameters.AddWithValue("@User", User)
        cmd.Parameters.AddWithValue("@DateIssued", DateIssued)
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

End Class
