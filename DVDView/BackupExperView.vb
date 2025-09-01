Public Class BackupExperView

    Private mForm As frmBackupExper
    Public Property Form() As frmBackupExper
        Get
            Return mForm
        End Get
        Set(ByVal value As frmBackupExper)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmBackupExper(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Property RemovableDriveList As List(Of String)
    Public Property SelectDrive As Object
    Public Property SelectDriveIndex As Integer
    Public Property Status As String
    Public Property ScanReadyFlag As Boolean
    Public Property SelectedPath As String
    Public Property DBPathList As List(Of String)
    Public Property FullScanPathList As List(Of String)
    Public Property RecordReadyFlag As Boolean
    Public Property MissingPathLists As List(Of String)
    Public Property AllDriveList As List(Of String)
    Public Property AllDriveIndex As Integer
    Public Event SelectDriveEvent()
    Friend Sub TriggerSelectDriveEvent()

        RaiseEvent SelectDriveEvent()

    End Sub

    Public Event LookupDriveEvent()
    Friend Sub TriggerLookupDriveEvent()

        RaiseEvent LookupDriveEvent()

    End Sub

    Public Event ScanDriveEvent()
    Friend Sub TriggerScanDriveEvent()

        RaiseEvent ScanDriveEvent()

    End Sub

    Public Event RecordNewDataEvent()
    Friend Sub TriggerRecordNewDataEvent()

        RaiseEvent RecordNewDataEvent()

    End Sub

    Public Event AbortScanEvent()
    Friend Sub TriggerAbortScanEvent()

        RaiseEvent AbortScanEvent()

    End Sub

    Public Event RecheckDrivesEvent()
    Friend Sub TriggerRecheckDrivesEvent()

        RaiseEvent RecheckDrivesEvent()

    End Sub
End Class
