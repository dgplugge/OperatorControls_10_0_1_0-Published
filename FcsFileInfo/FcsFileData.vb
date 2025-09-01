Imports System.Security.Cryptography

Public Class FcsFileData

    Private mMD5hash As MD5CryptoServiceProvider
    Public Property MD5hash() As MD5CryptoServiceProvider
        Get
            Return mMD5hash
        End Get
        Set(ByVal value As MD5CryptoServiceProvider)
            mMD5hash = value
        End Set
    End Property

    Private mChecksum() As Byte

    Private Sub Read_Data()

    End Sub

    Private mDatablock() As Byte
    Public Property Datablock() As Byte()
        Get
            If (mDatablock Is Nothing) Then Read_Data()
            Return mDatablock
        End Get
        Set(ByVal Value() As Byte)
            If (Not Value Is Nothing) Then
                If (Not mDatablock Is Nothing) Then
                    If (Not mDatablock.Length = Value.Length) Then ReDim mDatablock(Value.Length - 1)
                End If
                mChecksum = mMD5hash.ComputeHash(Value)
            End If
            mDatablock = Value
        End Set
    End Property

    Public Sub New(file As String)

        mMD5hash = New MD5CryptoServiceProvider

    End Sub

End Class
