Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Guid
Imports System

Public Class ReceivingDB

    <DataObjectMethod(DataObjectMethodType.Fill)> _
                     Public Shared Function GetReceivingInspectionByPN(ByVal PN As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("P_Select_ReceivingInspectionByPN", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "P_Select_ReceivingInspectionByPN"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@PN", SqlDbType.NVarChar, 50))
        pmtemp.Value = PN


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingInspection")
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
                    Public Shared Function GetAttachedFile(ByVal FileName As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectAttachedFile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectAttachedFile"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 255))
        pmtemp.Value = FileName


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "FileName")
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
              Public Shared Function updateAttachedFile(ByVal StoreDirectory As String, ByVal FileType As String, ByVal FileName As String, ByVal FileSize As String, ByVal UserName As String, ByVal FileID As Integer, ByVal SaveAsFileName As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_updateAttachedFile", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_updateAttachedFile"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@StoreDirectory", SqlDbType.NVarChar, 255))
        pmtemp.Value = StoreDirectory

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50))
        pmtemp.Value = FileType


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 255))
        pmtemp.Value = FileName


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50))
        pmtemp.Value = FileSize

        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserName", SqlDbType.NVarChar, 50))
        pmtemp.Value = UserName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AttachmentID", SqlDbType.Int))
        pmtemp.Value = FileID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SaveAs", SqlDbType.NVarChar, 240))
        pmtemp.Value = SaveAsFileName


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






    <DataObjectMethod(DataObjectMethodType.Insert)> _
           Public Shared Function InsertAttachment(ByVal StoreDirectory As String, ByVal FileType As String, ByVal FileName As String, ByVal FileSize As String, ByVal UserName As String, ByVal ProcessID As Integer, ByVal SaveAsFileName As String) As Integer

        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertAttachment", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertAttachment"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@StoreDirectory", SqlDbType.NVarChar, 255))
        pmtemp.Value = StoreDirectory

        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileType", SqlDbType.NVarChar, 50))
        pmtemp.Value = FileType


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileName", SqlDbType.NVarChar, 255))
        pmtemp.Value = FileName


        pmtemp = cmd.Parameters.Add(New SqlParameter("@FileSize", SqlDbType.NVarChar, 50))
        pmtemp.Value = FileSize

        pmtemp = cmd.Parameters.Add(New SqlParameter("@UserName", SqlDbType.NVarChar, 50))
        pmtemp.Value = UserName



        pmtemp = cmd.Parameters.Add(New SqlParameter("@ProcessID", SqlDbType.Int))
        pmtemp.Value = ProcessID

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SaveAs", SqlDbType.NVarChar, 240))
        pmtemp.Value = SaveAsFileName

        pmtemp = cmd.Parameters.Add(New SqlParameter("@AttachmentID", SqlDbType.Int))
        pmtemp.Direction = ParameterDirection.Output

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            Return CType((cmd.Parameters("@AttachmentID").Value), Integer)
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
                Public Shared Function GetReceivingReject(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectReceivingReject", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectReceivingReject"



        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "ReceivingReject")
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
              Public Shared Function GetManufacturer() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectManufacturer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectManufacturer"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Manufacturer")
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
             Public Shared Sub InsertManufacturer(ByVal Manufacturer As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        'Dim daDB As New SqlClient.SqlDataAdapter
        'Dim ds As New System.Data.DataSet
        Dim cmd As New SqlCommand("p_InsertManufacturer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertManufacturer"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Manufacturer", SqlDbType.NVarChar, 50))
        pmtemp.Value = Manufacturer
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
             Public Shared Function GetMfgerForRpt(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectMfgerForRpt", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectMfgerForRpt"



        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Sdate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = Edate


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Mfger")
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
           Public Shared Function GetSupplierForRpt(ByVal Sdate As String, ByVal Edate As String) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSupplierForRpt", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSupplierForRpt"



        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = SDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = EDate


        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Supplier")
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
                  Public Shared Function dsIncomingManufacturerYield(ByVal SDate As String, ByVal EDate As String, ByVal MfgerID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectIncomingManufacturerYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectIncomingManufacturerYield"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = SDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = EDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@MfgerID", SqlDbType.Int))
        pmtemp.Value = MfgerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "IncomingMfgerYield")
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
              Public Shared Function dsIncomingSuplierYield(ByVal SDate As String, ByVal EDate As String, ByVal SupplierID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectIncomingSuplierYield", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectIncomingSuplierYield"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = SDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = EDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SupplierID", SqlDbType.Int))
        pmtemp.Value = SupplierID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "IncomingSuplierYield")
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
              Public Shared Function dsIncomingMfgerInfoSummary(ByVal SDate As String, ByVal EDate As String, ByVal MfgerID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectIncomingMfgerInfoSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectIncomingMfgerInfoSummary"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = SDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = EDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@MfgerID", SqlDbType.Int))
        pmtemp.Value = MfgerID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "IncomingMfgerInfoSummary")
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
           Public Shared Function dsIncomingSuplierInfoSummary(ByVal SDate As String, ByVal EDate As String, ByVal SupplierID As Integer) As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectIncomingSuplierInfoSummary", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectIncomingSuplierInfoSummary"

        Dim pmtemp As SqlParameter

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = SDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@EDate", SqlDbType.NVarChar, 20))
        pmtemp.Value = EDate

        pmtemp = cmd.Parameters.Add(New SqlParameter("@SupplierID", SqlDbType.Int))
        pmtemp.Value = SupplierID

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "IncomingSuplierInfoSummary")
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
             Public Shared Sub InsertSupplier(ByVal Supplier As String)
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        'Dim daDB As New SqlClient.SqlDataAdapter
        'Dim ds As New System.Data.DataSet
        Dim cmd As New SqlCommand("p_UpdateSupplier", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_UpdateSupplier"

        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@Supplier", SqlDbType.NVarChar, 50))
        pmtemp.Value = Supplier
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
           Public Shared Function GetSupplier() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSupplier", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSupplier"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "Supplier")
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
       Public Shared Function GetIncomingDefectType() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectIncomingDefectType", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectIncomingDefectType"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "IncomingDefectType")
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
       Public Shared Function GetSMDPackage() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_SelectSMDPackage", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectSMDPackage"
        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "SMDPackage")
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
           Public Shared Function InsertReceivingInspectionALL(ByVal UserID As String, _
                ByVal ReceivedDate As String, _
                ByVal PO As String, _
                ByVal POQty As Integer, _
                ByVal UnigenPN As String, _
                ByVal Rev As String, _
                ByVal Description As String, _
                ByVal Value As String, _
                ByVal InspectedDate As String, _
                ByVal ReceivedQty As Integer, _
                ByVal Package As String, _
                ByVal AQLQty As Integer, _
                ByVal PassFail As String, _
                ByVal MfgerID As Integer, _
                ByVal SupplierID As Integer, _
                ByVal MfgerPN As String, _
                ByVal DateCode As String, _
                ByVal RoHS As Boolean, _
                ByVal NCR As String, _
                ByVal NCRComments As String, _
                ByVal RejectReason As String, _
                ByVal dataSheet As String, _
                ByVal purchasetype As String, _
                ByVal GuideID As String, _
                ByVal TotalRejectedQty As Integer, _
                ByVal Demension As String, _
                ByVal TolPlus As String, _
                ByVal TolMinus As String, _
                ByVal sample1 As String, _
                ByVal sample2 As String, _
                ByVal sample3 As String, _
                ByVal sample4 As String, _
                ByVal sample5 As String, _
                ByVal sample6 As String, _
                ByVal sample7 As String, _
                ByVal sample8 As String, _
                ByVal sample9 As String, _
                ByVal sample10 As String, _
                ByVal AcceptOrReject As String, ByVal LotCode As String, ByVal EquimentMeasurement As String) As Integer



        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_InsertReceivingInspectionALL2", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_InsertReceivingInspectionALL2"

        cmd.Parameters.AddWithValue("@UserID", UserID)
        cmd.Parameters.AddWithValue("@ReceivedDate", ReceivedDate)
        cmd.Parameters.AddWithValue("@PO", PO)
        cmd.Parameters.AddWithValue("@POQty", POQty)
        cmd.Parameters.AddWithValue("@UnigenPN", UnigenPN)


        If Rev.Trim = "" Then
            cmd.Parameters.AddWithValue("@Rev", DBNull.Value)

        Else
            cmd.Parameters.AddWithValue("@Rev", Rev.Trim)

        End If


        If Description.Trim = "" Then
            cmd.Parameters.AddWithValue("@Description", DBNull.Value)

        Else
            cmd.Parameters.AddWithValue("@Description", Description)

        End If

        If Value.Trim = "" Then
            cmd.Parameters.AddWithValue("@Value", DBNull.Value)

        Else
            cmd.Parameters.AddWithValue("@Value", Value)
        End If



        cmd.Parameters.AddWithValue("@InspectedDate", InspectedDate)
        cmd.Parameters.AddWithValue("@ReceivedQty", ReceivedQty)
        cmd.Parameters.AddWithValue("@Package", Package)
        cmd.Parameters.AddWithValue("@AQLQty", AQLQty)
        cmd.Parameters.AddWithValue("@PassFail", PassFail)

        'If Mfger.Trim = "" Then
        '    cmd.Parameters.AddWithValue("@Mfger", DBNull.Value)
        'Else
        cmd.Parameters.AddWithValue("@MfgerID", MfgerID)
        ' End If


        cmd.Parameters.AddWithValue("SupplierID", SupplierID)


        If MfgerPN.Trim = "" Then
            cmd.Parameters.AddWithValue("@MfgerPN", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@MfgerPN", MfgerPN)
        End If

        'If ProductionPhase.Trim = "" Then
        '    cmd.Parameters.AddWithValue("@PDPhase", DBNull.Value)
        'Else
        '    cmd.Parameters.AddWithValue("@PDPhase", ProductionPhase)
        'End If


        cmd.Parameters.AddWithValue("@DateCode", DateCode)

        If LotCode.Trim = "" Then
            cmd.Parameters.AddWithValue("@LotCode", DBNull.Value)

        Else
            cmd.Parameters.AddWithValue("@LotCode", LotCode)

        End If



        cmd.Parameters.AddWithValue("@RoHS", RoHS)


        If NCR.Trim = "" Then
            cmd.Parameters.AddWithValue("@NCR", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@NCR", NCR)
        End If




        If NCRComments.Trim = "" Then
            cmd.Parameters.AddWithValue("@NCRComments", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@NCRComments", NCRComments)
        End If






        If RejectReason.Trim = "" Then
            cmd.Parameters.AddWithValue("@RejectReason", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@RejectReason", RejectReason)
        End If



        cmd.Parameters.AddWithValue("@DataSheet", dataSheet)




        cmd.Parameters.AddWithValue("@purchasetype", purchasetype)

        cmd.Parameters.AddWithValue("@GuideID", GuideID)


        cmd.Parameters.AddWithValue("@TotalRejectedQty", TotalRejectedQty)




        If Demension.Trim = "" Then
            cmd.Parameters.AddWithValue("@Demension", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@Demension", Demension)
        End If

        If TolPlus.Trim = "" Then
            cmd.Parameters.AddWithValue("@TolPlus", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@TolPlus", TolPlus)
        End If

        If TolMinus.Trim = "" Then
            cmd.Parameters.AddWithValue("@TolMinus", DBNull.Value)


        Else
            cmd.Parameters.AddWithValue("@TolMinus", TolMinus)

        End If

        If sample1.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample1", sample1)
        End If

        If sample2.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample2", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample2", sample2)

        End If


        If sample3.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample3", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample3", sample3)
        End If


        If sample4.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample4", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample4", sample4)
        End If


        If sample5.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample5", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample5", sample5)
        End If

        If sample6.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample6", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample6", sample6)
        End If



        If sample7.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample7", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample7", sample7)
        End If

        If sample8.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample8", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample8", sample8)
        End If

        If sample9.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample9", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample9", sample9)
        End If




        If sample10.Trim = "" Then
            cmd.Parameters.AddWithValue("@sample10", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@sample10", sample10)
        End If

        cmd.Parameters.AddWithValue("@AcceptOrReject", AcceptOrReject)

        cmd.Parameters.AddWithValue("@EquimentMeasurement", EquimentMeasurement) 'Jerry addd
        cmd.Parameters.Add("@Ret_ID", SqlDbType.Int).Direction = ParameterDirection.Output 'Jerry addd
        Dim ID_insert As Integer = -1 'Jerry addd
        Try
            con.Open()
            Dim i As Integer
            i = cmd.ExecuteNonQuery()
            ID_insert = Convert.ToInt32(cmd.Parameters("@Ret_ID").Value) 'Jerry addd
            con.Close()
            Return ID_insert 'Jerry addd
            'Return i
        Catch ex As SqlException
            Throw ex
        Finally
            con.Close()
        End Try
    End Function

    '<DataObjectMethod(DataObjectMethodType.Insert)> _
    '     Public Shared Function InsertReceivingInspectionALL(ByVal UserID As String, _
    '          ByVal ReceivedDate As String, _
    '          ByVal PO As String, _
    '          ByVal POQty As Integer, _
    '          ByVal UnigenPN As String, _
    '          ByVal Rev As String, _
    '          ByVal Description As String, _
    '          ByVal Value As String, _
    '          ByVal InspectedDate As String, _
    '          ByVal ReceivedQty As Integer, _
    '          ByVal Package As String, _
    '          ByVal AQLQty As Integer, _
    '          ByVal PassFail As String, _
    '          ByVal Vendor As String, _
    '          ByVal Supplier As String, _
    '          ByVal SupplierPN As String, _
    '          ByVal DateCode As String, _
    '          ByVal RoHS As Boolean, _
    '          ByVal NCR As String, _
    '          ByVal NCRComments As String, _
    '          ByVal GuideID As String, _
    '          ByVal Demension As String, _
    '          ByVal TolPlus As String, _
    '          ByVal TolMinus As String, _
    '          ByVal sample1 As String, _
    '          ByVal sample2 As String, _
    '          ByVal sample3 As String, _
    '          ByVal AcceptOrReject As String)


    '    Dim con As New SqlConnection(DataConnection.GetConnectionString)
    '    Dim daDB As New SqlClient.SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim cmd As New SqlCommand("p_InsertReceivingInspectionALL", con)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    cmd.CommandText = "p_InsertReceivingInspectionALL"

    '    cmd.Parameters.AddWithValue("@UserID", UserID)
    '    cmd.Parameters.AddWithValue("@ReceivedDate", ReceivedDate)
    '    cmd.Parameters.AddWithValue("@PO", PO)
    '    cmd.Parameters.AddWithValue("@POQty", POQty)
    '    cmd.Parameters.AddWithValue("@UnigenPN", UnigenPN)


    '    If Rev.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Rev", DBNull.Value)

    '    Else
    '        cmd.Parameters.AddWithValue("@Rev", Rev.Trim)

    '    End If


    '    If Description.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Description", DBNull.Value)

    '    Else
    '        cmd.Parameters.AddWithValue("@Description", Description)

    '    End If

    '    If Value.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Value", DBNull.Value)

    '    Else
    '        cmd.Parameters.AddWithValue("@Value", Value)
    '    End If



    '    cmd.Parameters.AddWithValue("@InspectedDate", InspectedDate)
    '    cmd.Parameters.AddWithValue("@ReceivedQty", ReceivedQty)
    '    cmd.Parameters.AddWithValue("@Package", Package)
    '    cmd.Parameters.AddWithValue("@AQLQty", AQLQty)
    '    cmd.Parameters.AddWithValue("@PassFail", PassFail)

    '    If Vendor.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Vendor", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@Vendor", Vendor)
    '    End If

    '    If Supplier.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Supplier", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@Supplier", Supplier)
    '    End If


    '    If SupplierPN.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@SupplierPN", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@SupplierPN", SupplierPN)
    '    End If

    '    cmd.Parameters.AddWithValue("@DateCode", DateCode)




    '    cmd.Parameters.AddWithValue("@RoHS", RoHS)


    '    If NCR.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@NCR", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@NCR", NCR)
    '    End If




    '    If NCRComments.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@NCRComments", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@NCRComments", NCRComments)
    '    End If


    '    cmd.Parameters.AddWithValue("@GuideID", GuideID)


    '    If Demension.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@Demension", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@Demension", Demension)
    '    End If

    '    If TolPlus.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@TolPlus", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@TolPlus", TolPlus)
    '    End If

    '    If TolMinus.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@TolMinus", DBNull.Value)


    '    Else
    '        cmd.Parameters.AddWithValue("@TolMinus", TolMinus)

    '    End If

    '    If sample1.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@sample1", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@sample1", sample1)
    '    End If

    '    If sample2.Trim = "" Then
    '        cmd.Parameters.AddWithValue("@sample2", DBNull.Value)

    '    Else
    '        cmd.Parameters.AddWithValue("@sample2", sample2)

    '    End If


    '    If sample3.Trim = "" Then

    '        cmd.Parameters.AddWithValue("@sample3", DBNull.Value)
    '    Else
    '        cmd.Parameters.AddWithValue("@sample3", sample3)
    '    End If





    '    cmd.Parameters.AddWithValue("@AcceptOrReject", AcceptOrReject)
    '    Try
    '        con.Open()
    '        Dim i As Integer
    '        i = cmd.ExecuteNonQuery()
    '        Return i
    '    Catch ex As SqlException
    '        Throw ex
    '    Finally
    '        con.Close()
    '    End Try
    'End Function

    <DataObjectMethod(DataObjectMethodType.Select)> _
          Public Shared Function GetReceivingInspectionDetailTemplate() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectReceivingInspectionDetailTemplate", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectReceivingInspectionDetailTemplate"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "InspectionDetailTemplate")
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
        Public Shared Function GetBroker() As DataSet
        Dim con As New SqlConnection(DataConnection.GetConnectionString)
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim cmd As New SqlCommand("p_selectbroker", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_selectbroker"

        Try
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "brocker")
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
