Imports DivaXmlModel

Public Class ArchiveValidateFiles

    Private mArchivePath As String
    Public ReadOnly Property ArchivePath() As String
        Get
            Return mArchivePath
        End Get
    End Property

    Public Sub New(path As String)

        mArchivePath = path

    End Sub

    Private mDivaXmlApi = Nothing
    Public ReadOnly Property DivaXmlApi() As DivaXmlApi
        Get
            If mDivaXmlApi Is Nothing Then mDivaXmlApi = New DivaXmlApi(ArchivePath)
            Return mDivaXmlApi
        End Get
    End Property

    Private Sub VerifyFiles()

        mFcsFilesExistFlag = Not DivaXmlApi.FcsFileList.Count = 0
        For Each item In DivaXmlApi.FcsFileList
            If Not System.IO.File.Exists(System.IO.Path.Combine(ArchivePath, item)) Then mFcsFilesExistFlag = False
        Next

    End Sub

    Private mFcsFilesExistFlag = Nothing
    Public ReadOnly Property FcsFilesExistFlag() As Boolean
        Get
            If mFcsFilesExistFlag Is Nothing Then VerifyFiles()
            Return mFcsFilesExistFlag
        End Get
    End Property


End Class
