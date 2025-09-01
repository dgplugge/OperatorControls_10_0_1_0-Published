Public Class CustomTypes

    Public Enum OnlineState
        [All] = 0
        Restore = 1
        InSync = 2
        Backup = 3
    End Enum

    Public Enum AppointmentState
        ExperNothing = 0
        ExperNew = 1
        ExperUpdate = 2
        ExperDelete = 3
    End Enum

    Public Enum DatabaseSearchState

        FCSRunLocation = 0
        BackupExperInfo = 1
        DivaArchiveLog = 2
        LocalServerDivaInfo = 3
        FullFcsRunsTable = 4

    End Enum


End Class
