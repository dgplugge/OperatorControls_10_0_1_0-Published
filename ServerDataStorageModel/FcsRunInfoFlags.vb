Public Class FcsRunInfoFlags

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

    Private mFcsRunInfoFlag As Boolean
    Public ReadOnly Property FcsRunInfoFlag() As Boolean
        Get
            Return mFcsRunInfoFlag
        End Get
    End Property

    Private mFcsUserFlag As Boolean
    Public ReadOnly Property FcsUserFlag() As Boolean
        Get
            Return mFcsUserFlag
        End Get
    End Property

    Private mChecksumFlag As Boolean
    Public ReadOnly Property ChecksumFlag() As Boolean
        Get
            Return mChecksumFlag
        End Get
    End Property

    Public Sub New(path As String, divainfoflag As Boolean, checksumflag As Boolean, userflag As Boolean)

        mServerPath = path
        mDriveLetter = path.Substring(0, 1).ToUpper
        mFcsRunInfoFlag = divainfoflag
        mChecksumFlag = checksumflag
        mFcsUserFlag = userflag

    End Sub

End Class
