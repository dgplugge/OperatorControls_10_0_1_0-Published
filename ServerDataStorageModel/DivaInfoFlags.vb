Public Class DivaInfoFlags

    Private mServerPath As String
    Public ReadOnly Property ServerPath() As String
        Get
            Return mServerPath
        End Get
    End Property

    Private mDriveLetter As String
    Public ReadOnly Property DriveLetter() As String
        Get
            Return mDriveLetter
        End Get
    End Property

    Private mDivaInfoFlag As Boolean
    Public ReadOnly Property DivaInfoFlag() As Boolean
        Get
            Return mDivaInfoFlag
        End Get
    End Property

    Private mChecksumFlag As Boolean
    Public ReadOnly Property ChecksumFlag() As Boolean
        Get
            Return mChecksumFlag
        End Get
    End Property

    Public Sub New(path As String, divainfoflag As Boolean, checksumflag As Boolean)

        mServerPath = path
        mDriveLetter = path.Substring(0, 1).ToUpper
        mDivaInfoFlag = divainfoflag
        mChecksumFlag = checksumflag

    End Sub

End Class
