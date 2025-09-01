Public Class UploadInfo

    Private mRootPath As String
    Public ReadOnly Property RootPath() As String
        Get
            Return mRootPath
        End Get
    End Property

    Private mRootFormat As String
    Public ReadOnly Property RootFormat() As String
        Get
            Return mRootFormat
        End Get
    End Property

    Private mAliasRoot As String
    Public ReadOnly Property AliasRoot() As String
        Get
            Return mAliasRoot
        End Get
    End Property

    Public Sub New(path As String, format As String, nick As String)

        mRootPath = path
        mRootFormat = format
        mAliasRoot = nick

    End Sub

End Class
