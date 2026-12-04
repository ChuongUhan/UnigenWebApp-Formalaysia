Imports Microsoft.VisualBasic

Public Class Temperature
    Private m_Temp As Decimal

    Public Sub New(ByVal temperature As Decimal)
        Me.m_Temp = temperature
    End Sub

    Public ReadOnly Property Celsius() As Decimal
        Get
            Return Me.m_Temp
        End Get
    End Property

    Public ReadOnly Property Kelvin() As Decimal
        Get
            Return Me.m_Temp + 273.15D
        End Get
    End Property

    Public ReadOnly Property Fahrenheit() As Decimal
        Get
            Return Math.Round(CDec(Me.m_Temp * 9 / 5 + 32), 2)
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return Me.ToString("C")
    End Function

    Public Overloads Function ToString(ByVal format As String) As String
        ' Handle null or empty string.
        If String.IsNullOrEmpty(format) Then format = "C"
        ' Remove spaces and convert to uppercase.
        format = format.Trim().ToUpperInvariant()

        ' Convert temperature to Fahrenheit and return string.
        Select Case format
            Case "F"
                Return Me.Fahrenheit.ToString("N2") & " °F"
                ' Convert temperature to Kelvin and return string.
            Case "K"
                Return Me.Kelvin.ToString("N2") & " K"
                ' Return temperature in Celsius.
            Case "C"
                Return Me.Celsius.ToString("N2") & " °C"
            Case Else
                Throw New FormatException(String.Format("The '{0}' format string is not supported.", format))
        End Select
    End Function



End Class
