Imports Microsoft.VisualBasic

Public Class DataConnection
    Public Shared Function GetConnectionString() As String
        Return ConfigurationManager.ConnectionStrings _
            ("UnigenDataCollectionConnectionString").ConnectionString

    End Function


    Public Shared Function GetPanelConnectionString() As String
        Return ConfigurationManager.ConnectionStrings _
            ("UnigenBoardTraxconnectionString").ConnectionString
    End Function

    Public Shared Function GetConnectionString_66() As String
        Return ConfigurationManager.ConnectionStrings _
            ("strUniTrax").ConnectionString
    End Function

End Class
