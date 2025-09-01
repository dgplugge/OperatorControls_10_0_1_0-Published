Public Class OrmTrackerScanWatcher1


    Public Sub New()



    End Sub

    Private mResultsList As List(Of String)
    Public Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
        Set(ByVal value As List(Of String))
            mResultsList = value
        End Set
    End Property

    Private mDBScanTrackerWatcherLog As DBTrackerModel.DBScanTrackerWatcherLog
    Public Property DBScanTrackerWatcherLog() As DBTrackerModel.DBScanTrackerWatcherLog
        Get
            Return mDBScanTrackerWatcherLog
        End Get
        Set(ByVal value As DBTrackerModel.DBScanTrackerWatcherLog)
            mDBScanTrackerWatcherLog = value
        End Set
    End Property

    Public Sub ScanWatcherLog()

        DBScanTrackerWatcherLog = New DBTrackerModel.DBScanTrackerWatcherLog
        ResultsList = DBScanTrackerWatcherLog.PathList

    End Sub
End Class
