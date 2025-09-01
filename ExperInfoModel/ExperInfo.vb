Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Xml

Public Class ExperInfo

    Public Sub New(ByVal path As String)

        If System.IO.Directory.Exists(path) Then
            mLocalPath = path
        End If

    End Sub

    Private mLocalPath As String
    Public ReadOnly Property LocalPath As String
        Get
            Return mLocalPath
        End Get
    End Property

    Private mDivaTime = Nothing
    Public ReadOnly Property DivaTime() As DivaXmlModel.DivaTime
        Get
            If mDivaTime Is Nothing Then mDivaTime = New DivaXmlModel.DivaTime(LocalPath)
            Return mDivaTime
        End Get
    End Property

    Private mDivaExper = Nothing
    Public ReadOnly Property DivaExper() As DivaArchiveModel.DivaExper
        Get
            If mDivaExper Is Nothing Then mDivaExper = New DivaArchiveModel.DivaExper(LocalPath)
            Return mDivaExper
        End Get
    End Property

End Class
