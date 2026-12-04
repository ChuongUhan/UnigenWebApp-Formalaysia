Imports Microsoft.VisualBasic
Imports System
Imports System.Collections
Imports System.Text
Imports System.Security.Cryptography
Public Class Common

    Public Shared Function GetUniqueKey() As String
        'Dim MaxSize As Integer = 8
        'Dim MinSize As Integer = 8
        'Dim Chars(64) As Char
        '' ReDim Chars(64)
        'Dim a As String
        'a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"
        'Chars = a.ToCharArray()
        'Dim size As Integer = MaxSize
        'Dim data As Byte()
        'ReDim data(1)
        'Dim crypto As RNGCryptoServiceProvider = New RNGCryptoServiceProvider()

        'crypto.GetNonZeroBytes(data)
        'size = MaxSize
        ''data = New Byte(size)
        'ReDim data(size)
        'crypto.GetNonZeroBytes(data)
        'Dim result As StringBuilder = New StringBuilder(size)
        'For Each b As Byte In data
        '    result.Append(b Mod (Chars.Length - 1))

        'Next
        'Return result.ToString()

        Dim maxSize As Integer = 8
        Dim minSize As Integer = 5
        Dim chars(62) As Char
        Dim a As String = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"
        chars = a.ToCharArray()
        Dim size As Integer = maxSize
        Dim data(0) As Byte
        Dim crypto As New RNGCryptoServiceProvider()
        crypto.GetNonZeroBytes(data)
        size = maxSize
        data = New Byte(size - 1) {}
        crypto.GetNonZeroBytes(data)
        Dim result As New StringBuilder(size)
        For Each b As Byte In data
            result.Append(chars(b Mod (chars.Length - 1)))
        Next
        Return result.ToString()


    End Function

    '    private string RNGCharacterMask()
    '		{
    '		int maxSize  = 8 ;
    '		int minSize = 5 ;
    '		char[] chars = new char[62];
    '		string a;
    '		a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
    '		chars = a.ToCharArray();
    '		int size  = maxSize ;
    '		byte[] data = new byte[1];
    '		RNGCryptoServiceProvider  crypto = new RNGCryptoServiceProvider();
    '		crypto.GetNonZeroBytes(data) ;
    '		size =  maxSize ;
    '		data = new byte[size];
    '		crypto.GetNonZeroBytes(data);
    '		StringBuilder result = new StringBuilder(size) ;
    '		foreach(byte b in data )
    '		{ result.Append(chars[b % (chars.Length - 1)]); }
    '			return result.ToString();
    '		}
End Class
