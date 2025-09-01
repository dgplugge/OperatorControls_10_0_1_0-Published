Public Class ArchiveInfo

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

    Public Sub New(path As String, format As String)

        mRootPath = path.Trim
        mRootFormat = format.Trim

    End Sub

End Class
