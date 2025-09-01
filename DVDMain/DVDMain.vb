Imports DVDPresenter
Imports HelperClasses

Module DVDMain

    Private mDriveSettingPresenter As DriveSettingPresenter
    Public Property DriveSettingPresenter() As DriveSettingPresenter
        Get
            Return mDriveSettingPresenter
        End Get
        Set(ByVal value As DriveSettingPresenter)
            mDriveSettingPresenter = value
        End Set
    End Property

    Private mBackupExperPresenter As BackupExperPresenter
    Public Property BackupExperPresenter() As BackupExperPresenter
        Get
            Return mBackupExperPresenter
        End Get
        Set(ByVal value As BackupExperPresenter)
            mBackupExperPresenter = value
        End Set
    End Property

    Public Sub Main()

        UnhandledExceptionManager.AddHandler()

        'DriveSettingPresenter = New DriveSettingPresenter
        'DriveSettingPresenter.OpenPresenter()

        BackupExperPresenter = New BackupExperPresenter
        BackupExperPresenter.OpenPresenter()

    End Sub

End Module
