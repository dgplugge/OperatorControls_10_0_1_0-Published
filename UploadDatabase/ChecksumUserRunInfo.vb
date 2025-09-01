Public Class ChecksumUserRunInfo

    Public Sub New(chk As String, user As String, run As String, path As String)

        mChecksum = chk.Trim
        mUsername = user.Trim
        mRXXXXX = run.Trim
        mServerPath = path.Trim

    End Sub

    Private mFullRunName = Nothing
    Public ReadOnly Property FullRunName() As String
        Get
            If mFullRunName Is Nothing Then mFullRunName = System.IO.Path.GetFileNameWithoutExtension(ServerPath)
            Return mFullRunName
        End Get
    End Property

    Private mServerPath As String
    Public Property ServerPath() As String
        Get
            Return mServerPath
        End Get
        Set(ByVal value As String)
            mServerPath = value
        End Set
    End Property

    Private mChecksum As String
    Public Property Checksum() As String
        Get
            Return mChecksum
        End Get
        Set(ByVal value As String)
            mChecksum = value
        End Set
    End Property

    Private mUsername As String
    Public Property Username() As String
        Get
            Return mUsername
        End Get
        Set(ByVal value As String)
            mUsername = value
        End Set
    End Property

    Private mRXXXXX As String
    Public Property RXXXXX() As String
        Get
            Return mRXXXXX
        End Get
        Set(ByVal value As String)
            mRXXXXX = value
        End Set
    End Property

End Class
