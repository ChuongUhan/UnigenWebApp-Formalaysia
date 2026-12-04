Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Data
Imports System
Imports System.ComponentModel
Public Class LaserBarcode


    <DataObjectMethod(DataObjectMethodType.Insert)> _
                 Public Shared Function InsertPanelBarcodeComponentID(ByVal PanelBarcode As String, ByVal ComponentID As String, ByVal WO As String, ByVal user As String) As Integer
        Dim con As New SqlConnection(DataConnection.GetPanelConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertPanelBarcodeComponentID", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertPanelBarcodeComponentID"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@PanelBarcode", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = PanelBarcode

        pmtemp = cmd.Parameters.Add(New SqlParameter("@ComponentID", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        pmtemp.Value = ComponentID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@WO", SqlDbType.NVarChar, 50, ParameterDirection.Input))
        If WO = "" Then
            pmtemp.Value = DBNull.Value
        Else
            pmtemp.Value = WO
        End If


        pmtemp = cmd.Parameters.Add(New SqlParameter("@User", SqlDbType.NVarChar, 20, ParameterDirection.Input))
        pmtemp.Value = user

        pmtemp = cmd.Parameters.Add(New SqlParameter("@test", SqlDbType.SmallInt))
        pmtemp.Direction = ParameterDirection.Output


        Try
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
            Return CType(cmd.Parameters("@test").Value, Integer)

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
