Public Class LocalServerStates

    Public Enum LocalFlagState

        NoFlag = 0

        PathFlag = 1

        FcsInfoFlag = 2

        ChecksumFlag = 3

        UserFlag = 4

    End Enum


    Public Enum LocalServerState

        NoAction = 0

        ScanDevice = 1

        RecordPath = 2

        ScanFcsInfo = 3

        RecordFcsInfo = 4

        ScanChecksum = 5

        RecordChecksum = 6

        ScanUser = 7

        RecordUser = 8

        ShowDatabase = 9

        Validate = 10

        PurgeDB = 11

    End Enum

    Private Shared mCurrentLocalServerState As LocalServerState = LocalServerState.NoAction
    Public Shared Property CurrentLocalServerState() As LocalServerState
        Get
            Return mCurrentLocalServerState
        End Get
        Set(ByVal value As LocalServerState)
            mCurrentLocalServerState = value
        End Set
    End Property

End Class
