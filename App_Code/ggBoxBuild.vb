Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data.SqlClient
Imports System.Data

<WebService(Namespace:="http://www.unigen.com/intrenet")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class ggBoxBuild
    Inherits System.Web.Services.WebService

    <WebMethod(Description:="GG Box Build Info")> _
Public Function GetBoxBuildData(ByVal TopLvlSN As String) As DataSet
        If Context.Cache("BoxBuildDataSet") Is Nothing Then
            SetDataSet(TopLvlSN)
        End If
        Return CType(Context.Cache("BoxBuildDataSet"), DataSet)

        'Dim dsBox As DataSet = DataConnection.dsGGBoxInfo(TopLvlSN)
        'Return dsBox
    End Function


    Private Function SetDataSet(ByVal SN As String) As Boolean
        Dim dsBox As DataSet
        dsBox = dsGGBoxInfo(SN)
        Context.Cache.Insert("BoxBuildDataSet", dsBox, Nothing, Cache.NoAbsoluteExpiration, TimeSpan.FromSeconds(2))
        Return True
    End Function


    Public Shared Function dsGGBoxInfo(ByVal SN As String) As DataSet
        Dim con As SqlConnection = New SqlConnection(DataConnection.GetConnectionString)
        Dim cmd As New SqlCommand("p_SelectBoxBuild4GG", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "p_SelectBoxBuild4GG"
        Dim daDB As New SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        Dim pmtemp As SqlParameter
        pmtemp = cmd.Parameters.Add(New SqlParameter("@SN", SqlDbType.NVarChar, 50))
        If SN = Nothing Then
            pmtemp.Value = System.DBNull.Value
        Else
            pmtemp.Value = SN
        End If

        Try
            con.Open()
            daDB = New SqlDataAdapter(cmd)
            daDB.Fill(ds, "GGBoxBuildInfo")
            con.Close()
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
