Module PlayGroundMain

    Private mFcsRunsWatcherTableTableAdapter As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable
    Public Property FcsRunsWatcherTableTableAdapter() As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable
        Get
            Return mFcsRunsWatcherTableTableAdapter
        End Get
        Set(ByVal value As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable)
            mFcsRunsWatcherTableTableAdapter = value
        End Set
    End Property

    Public Sub Main()

        FcsRunsWatcherTableTableAdapter = New TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable
        Dim info = FcsRunsWatcherTableTableAdapter

        Dim form = New frmPlayGround
        form.ShowDialog()

    End Sub

End Module
