Public Class DivaRecordChecksumInfo

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum As String
        Get
            Return mChecksum
        End Get
    End Property

    Private mDivaExperPath = Nothing
    Public ReadOnly Property DivaExperPath As String
        Get
            Return mDivaExperPath
        End Get
    End Property

    Private mExperDiskSpace = Nothing
    Public ReadOnly Property ExperDiskSpace As Integer
        Get
            Return mExperDiskSpace
        End Get
    End Property

    Private mExperFileCnt = Nothing
    Public ReadOnly Property ExperFileCnt As Integer
        Get
            Return mExperFileCnt
        End Get
    End Property

    Public Sub New(path As String, cnt As Integer, sz As Integer, chksum As String)

        mDivaExperPath = path
        mExperFileCnt = cnt
        mExperDiskSpace = sz
        mChecksum = chksum

    End Sub

End Class
