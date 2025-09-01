Public Class PlayGroundTest

    Private mFcsRunsWatcherTableTableAdapter As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable
    Public Property FcsRunsWatcherTableTableAdapter() As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable
        Get
            Return mFcsRunsWatcherTableTableAdapter
        End Get
        Set(ByVal value As TrackerMaintenanceDataSet.FcsRunsWatcherTableDataTable)
            mFcsRunsWatcherTableTableAdapter = value
        End Set
    End Property


End Class
