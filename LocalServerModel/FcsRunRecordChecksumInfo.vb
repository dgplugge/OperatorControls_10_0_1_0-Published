Public Class FcsRunRecordChecksumInfo

    Private mChecksumFull = Nothing
    Public ReadOnly Property ChecksumFull As String
        Get
            Return mChecksumFull
        End Get
    End Property

    Private mFcsRunPath = Nothing
    Public ReadOnly Property FcsRunPath As String
        Get
            Return mFcsRunPath
        End Get
    End Property

    Private mChecksumQuick = Nothing
    Public ReadOnly Property ChecksumQuick As String
        Get
            Return mChecksumQuick
        End Get
    End Property

    Private mChecksumRetro = Nothing
    Public ReadOnly Property ChecksumRetro As String
        Get
            Return mChecksumRetro
        End Get
    End Property

    Public Sub New(path As String, chksumretro As String, chksumquick As String, chksumfull As String)

        mFcsRunPath = path
        mChecksumRetro = chksumretro
        mChecksumQuick = chksumquick
        mChecksumFull = chksumfull

    End Sub

End Class
