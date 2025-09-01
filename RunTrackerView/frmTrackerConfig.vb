Public Class frmTrackerConfig

    Private mTrackerConfigView = Nothing
    Public ReadOnly Property TrackerConfigView As TrackerConfigView
        Get
            If mTrackerConfigView Is Nothing Then mTrackerConfigView = New TrackerConfigView
            Return mTrackerConfigView
        End Get
    End Property

    Public Sub New(view As TrackerConfigView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mTrackerConfigView = view

    End Sub
    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub
    Private Sub cmdScanLogs_Click(sender As Object, e As EventArgs) Handles cmdScanLogs.Click



    End Sub

    Private Sub frmTrackerConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdProcessWatcher1.Enabled = False
        TrackerConfigView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScanWatcher1_Click(sender As Object, e As EventArgs) Handles cmdScanWatcher1.Click

        TrackerConfigView.TriggerScanWatcher1Event()

    End Sub

    Public Sub ReflectResultsList()

        lstWatcherRuns.Items.Clear()

        For Each item In TrackerConfigView.ResultsList
            lstWatcherRuns.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectProcessWatcher1Flag()

        cmdProcessWatcher1.Enabled = TrackerConfigView.Watcher1ProcessFlag

    End Sub

    Private Sub cmdProcessWatcher1_Click(sender As Object, e As EventArgs) Handles cmdProcessWatcher1.Click

        TrackerConfigView.TriggerProcessWatcher1Event()

    End Sub
End Class