Imports Microsoft.VisualBasic

Public Class TermUser
    Private m_UserID As String
    Private m_UserName As String
    Private m_Supervisor As String
    Private m_Password As String
    Private m_level As Int32
    Private m_Status As Boolean = True
    Private m_Email As String
    Private m_Position As String

    Public Sub New()

    End Sub


    Public Property Email() As String

        Get
            Return m_Email
        End Get
        Set(ByVal value As String)
            If value Is Nothing Or value = "" Then
                m_Email = "qcdata@unigen.com"
            Else
                m_Email = value
            End If

        End Set
    End Property


    Public Property Position() As String

        Get
            Return m_Position
        End Get
        Set(ByVal value As String)
            m_Position = value
        End Set
    End Property

    Public Property UserID() As String

        Get
            Return m_UserID
        End Get
        Set(ByVal value As String)
            m_UserID = value
        End Set
    End Property

    Public Property UserName() As String
        Get
            Return m_UserName
        End Get
        Set(ByVal value As String)
            m_UserName = value
        End Set
    End Property

    Public Property Supervisor() As String
        Get
            Return m_Supervisor
        End Get
        Set(ByVal value As String)
            m_Supervisor = value
        End Set
    End Property
    Public Property Password() As String
        Get
            Return m_Password
        End Get
        Set(ByVal value As String)
            m_Password = value
        End Set
    End Property
    Public Property Level() As Int32
        Get
            Return m_level
        End Get
        Set(ByVal value As Int32)
            m_level = value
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
