Public Class LocalDivaView

    Private mForm As frmLocalDiva
    Public Property Form() As frmLocalDiva
        Get
            Return mForm
        End Get
        Set(ByVal value As frmLocalDiva)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmLocalDiva(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Property DVDRootPath As String
    Public Property StatusList As String
    Public Property FullScanPathList As List(Of String)
    Public Property ScanReadyFlag As Boolean = False
    Public Property DBPathList As List(Of String)
    Public Property RecordReadyFlag As Boolean = False
    Public Property MissingPathLists As List(Of String)
    Public Property ScanAllFlag As Boolean
    Public Property Status As String
    Public Property ExperSum As Integer
    Public Property RootList As List(Of String)
    Public Event ScanDivaEvent()
    Public Sub TriggerScanDivaEvent()

        RaiseEvent ScanDivaEvent()

    End Sub

    Public Event LookupDriveEvent()
    Friend Sub TriggerLookupDriveEvent()

        RaiseEvent LookupDriveEvent()

    End Sub

    Public Event RecordNewDataEvent()
    Friend Sub TriggerRecordNewDataEvent()

        RaiseEvent RecordNewDataEvent()

    End Sub

    Public Event AbortScanEvent()
    Friend Sub TriggerAbortScanEvent()

        RaiseEvent AbortScanEvent()

    End Sub

    Public Event ChangeDVDRootEvent()
    Friend Sub TriggerChangeDVDRootEvent()

        RaiseEvent ChangeDVDRootEvent()

    End Sub

    Public Event PurgeEvent()
    Friend Sub TriggerPurgeEvent()

        RaiseEvent PurgeEvent()

    End Sub

    Public Event ScanRootsEvent()
    Friend Sub TriggerScanRootsEvent()

        RaiseEvent ScanRootsEvent()

    End Sub

End Class
