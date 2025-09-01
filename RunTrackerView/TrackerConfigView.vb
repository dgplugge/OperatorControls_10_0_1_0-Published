Public Class TrackerConfigView

    Private mForm As frmTrackerConfig
    Public Property Form() As frmTrackerConfig
        Get
            Return mForm
        End Get
        Set(ByVal value As frmTrackerConfig)
            mForm = value
        End Set
    End Property

    Private mResultsList As List(Of String)
    Public Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
        Set(ByVal value As List(Of String))
            mResultsList = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmTrackerConfig(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ProcessWatcher1Event()
    Public Sub TriggerProcessWatcher1Event()

        RaiseEvent ProcessWatcher1Event()

    End Sub

    Public Event ScanWatcher1Event()
    Public Sub TriggerScanWatcher1Event()

        RaiseEvent ScanWatcher1Event()

    End Sub

    Private mWatcher1ProcessFlag As Boolean = False
    Public Property Watcher1ProcessFlag() As Boolean
        Get
            Return mWatcher1ProcessFlag
        End Get
        Set(ByVal value As Boolean)
            mWatcher1ProcessFlag = value
        End Set
    End Property

End Class
