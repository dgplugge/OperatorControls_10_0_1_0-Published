Public Class BackupRecord

    Public Sub New(serial As String, lst As List(Of String))

        mSerialNumber = serial
        mMissingPathLists = lst

    End Sub

    Private mSerialNumber As String
    Public ReadOnly Property SerialNumber() As String
        Get
            Return mSerialNumber
        End Get
    End Property


    Private mMissingPathLists As List(Of String)
    Public ReadOnly Property MissingPathLists() As List(Of String)
        Get
            Return mMissingPathLists
        End Get
    End Property

    Public Event RecordBackupPathEvent(file As String)

    Private mBackupExperInfo As BackupExperModel.BackupExperInfo
    Public Property BackupExperInfo() As BackupExperModel.BackupExperInfo
        Get
            Return mBackupExperInfo
        End Get
        Set(ByVal value As BackupExperModel.BackupExperInfo)
            mBackupExperInfo = value
        End Set
    End Property

    Private mBackupExperInfoTableAdapter = Nothing
    Public ReadOnly Property BackupExperInfoTableAdapter() As BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperInfoTableAdapter
        Get
            If mBackupExperInfoTableAdapter Is Nothing Then mBackupExperInfoTableAdapter = New BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperInfoTableAdapter
            Return mBackupExperInfoTableAdapter
        End Get
    End Property

    Public Function RecordList() As Integer

        RecordList = 0
        For Each item In MissingPathLists
            BackupExperInfo = New BackupExperModel.BackupExperInfo(item)
            Try
                If BackupExperInfoTableAdapter.ScalarQueryChecksumCount(BackupExperInfo.Checksum) = 0 Then
                    BackupExperInfoTableAdapter.Insert(SerialNumber, BackupExperInfo.NciUser, BackupExperInfo.Rxxxxx, BackupExperInfo.RunNum,
                                                   BackupExperInfo.SerialNumber, BackupExperInfo.Year, BackupExperInfo.DateYYYYMMDD, BackupExperInfo.ExperDate,
                                                   BackupExperInfo.LocalPath, BackupExperInfo.Checksum, BackupExperInfo.ExperDiskSpace)
                    RecordList += 1
                    RaiseEvent RecordBackupPathEvent(item)
                Else
                End If
            Catch ex As Exception

            End Try
        Next

    End Function

End Class
