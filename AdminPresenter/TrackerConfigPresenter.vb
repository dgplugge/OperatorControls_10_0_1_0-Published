Imports OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters

Public Class TrackerConfigPresenter

    Private mTrackerConfigView = Nothing
    Public ReadOnly Property TrackerConfigView() As AdminView.TrackerConfigView
        Get
            If mTrackerConfigView Is Nothing Then mTrackerConfigView = New AdminView.TrackerConfigView
            Return mTrackerConfigView
        End Get
    End Property


    Private mNewFcsRunRoot As ORMFcsRunsModel.OrmFcsRunRootInfo
    Public Property NewFcsRunRoot() As ORMFcsRunsModel.OrmFcsRunRootInfo
        Get
            Return mNewFcsRunRoot
        End Get
        Set(ByVal value As ORMFcsRunsModel.OrmFcsRunRootInfo)
            mNewFcsRunRoot = value
        End Set
    End Property


    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Private mRunTrackerConfigView = Nothing
    Public ReadOnly Property RunTrackerConfigView() As AdminView.RunTrackerConfigView
        Get
            If mRunTrackerConfigView Is Nothing Then mRunTrackerConfigView = New AdminView.RunTrackerConfigView
            Return mRunTrackerConfigView
        End Get
    End Property


    Public Sub OpenForm()

        AddHandler RunTrackerConfigView.LoadEvent, AddressOf RunTrackerConfigViewLoadEventHandler
        AddHandler RunTrackerConfigView.UserSelectEvent, AddressOf RunTrackerConfigViewUserSelectEventHandler
        AddHandler RunTrackerConfigView.MachineSelectEvent, AddressOf RunTrackerConfigViewMachineSelectEventHandler
        AddHandler RunTrackerConfigView.ReserveEvent, AddressOf RunTrackerConfigViewReserveEventHandler
        AddHandler RunTrackerConfigView.ScheduleEvent, AddressOf RunTrackerConfigViewScheduleEventHandler

        RunTrackerConfigView.FlowUserPresistentList = FlowLabUserPresistence.FlowUserPresistentList
        RunTrackerConfigView.Form.Reflect_NCIUsers()

        RunTrackerConfigView.OpenForm()

    End Sub

    Private mScheduleView = Nothing
    Public ReadOnly Property ScheduleView() As AdminView.ScheduleView
        Get
            If mScheduleView Is Nothing Then mScheduleView = New AdminView.ScheduleView
            Return mScheduleView
        End Get
    End Property
    Private Sub RunTrackerConfigViewScheduleEventHandler()

        ActiveReservedRunsTableAdapter = New ActiveReservedRunsTableAdapter
        Dim FcsWatcherLogRows = ActiveReservedRunsTableAdapter.GetDataByReserveJoinCyto
        Dim FcsWatcherLogPathList = (From row In FcsWatcherLogRows Select row.Table).ToList


        ScheduleView.OpenForm()

    End Sub

    Private mActiveReservedRunsAdapter As ReservedRunsModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
    Public Property ActiveReservedRunsAdapter() As ReservedRunsModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
        Get
            Return mActiveReservedRunsAdapter
        End Get
        Set(ByVal value As ReservedRunsModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter)
            mActiveReservedRunsAdapter = value
        End Set
    End Property

    Private mFCSRunsSamplesDataSetTableAdapters As ORMFcsRunsModel.FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
    Public Property FCSRunsSamplesDataSetTableAdapters() As ORMFcsRunsModel.FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
        Get
            Return mFCSRunsSamplesDataSetTableAdapters
        End Get
        Set(ByVal value As ORMFcsRunsModel.FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter)
            mFCSRunsSamplesDataSetTableAdapters = value
        End Set
    End Property

    Private mReserveRoot = Nothing
    Public ReadOnly Property ReserveRoot() As String
        Get
            If mReserveRoot Is Nothing Then
                FCSRunsSamplesDataSetTableAdapters = New ORMFcsRunsModel.FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
                Dim FcsRunsWatcherTableRows = FCSRunsSamplesDataSetTableAdapters.GetDataByReserveFlag
                Dim FcsRunsWatcherTablePathList = (From row In FcsRunsWatcherTableRows Select row.FcsRunRootPath).ToList
                mReserveRoot = FcsRunsWatcherTablePathList(0)
            End If
            Return mReserveRoot
        End Get
    End Property

    Private mUserReservePath As String
    Public ReadOnly Property UserReservePath() As String
        Get
            Return System.IO.Path.Combine(System.IO.Path.Combine(ReserveRoot, RunTrackerConfigView.CurrentUser), String.Format("Reserved_{0}", RunTrackerConfigView.NewReserve))
        End Get
    End Property

    Private mOrmCytometerInfo = Nothing
    Public ReadOnly Property OrmCytometerInfo() As OrmCytometerInfoModel.OrmCytometerInfo
        Get
            If mOrmCytometerInfo Is Nothing Then mOrmCytometerInfo = New OrmCytometerInfoModel.OrmCytometerInfo
            Return mOrmCytometerInfo
        End Get
    End Property

    Private Sub RunTrackerConfigViewReserveEventHandler()

        Dim info = OrmCytometerInfo.CytometerInfoList(RunTrackerConfigView.CurrentMachineIndex - 1)
        ActiveReservedRunsAdapter = New ReservedRunsModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
        ActiveReservedRunsAdapter.InsertReservedRunQuery(RunTrackerConfigView.NewReserve, RunTrackerConfigView.CurrentUser, UserReservePath, Now, info.CytometerId, Environment.GetEnvironmentVariable("ComputerName"))

        RunTrackerConfigViewUserSelectEventHandler()

    End Sub

    Private Sub RunTrackerConfigViewMachineSelectEventHandler()

        If RunTrackerConfigView.CurrentMachineIndex = 0 Then
            RunTrackerConfigView.CytoLocation = ""
            RunTrackerConfigView.CytoDescription = ""
            RunTrackerConfigView.CytoSerial = ""
        Else
            Dim info = OrmCytometerInfo.CytometerInfoList(RunTrackerConfigView.CurrentMachineIndex - 1)
            RunTrackerConfigView.CytoLocation = info.CytometerLocation
            RunTrackerConfigView.CytoDescription = info.CytometerDescription
            RunTrackerConfigView.CytoSerial = info.CytometerSerial
        End If
        RunTrackerConfigView.Form.ReflectCytoInfo()
        RunTrackerConfigView.Form.ReflectReserverOn()


    End Sub

    Private mFcsRunUserTracker As RunTrackerModel.FcsRunUserTracker
    Public Property FcsRunUserTracker() As RunTrackerModel.FcsRunUserTracker
        Get
            Return mFcsRunUserTracker
        End Get
        Set(ByVal value As RunTrackerModel.FcsRunUserTracker)
            mFcsRunUserTracker = value
        End Set
    End Property

    Private Sub RunTrackerConfigViewUserSelectEventHandler()

        FcsRunUserTracker = New RunTrackerModel.FcsRunUserTracker(RunTrackerConfigView.CurrentUser)
        FcsRunUserTracker.GatherUserFromDB()

        'RunTrackerConfigView.SortReserveList = FcsRunUserTracker.SortReserveList
        'RunTrackerConfigView.Form.ReflectSortReserveList()

        RunTrackerConfigView.UnusedReserveList = FcsRunUserTracker.UnusedReserveList
        RunTrackerConfigView.Form.ReflectUnusedReserveList

        RunTrackerConfigView.LastRunName = FcsRunUserTracker.LastRun
        RunTrackerConfigView.LastRunNum = FcsRunUserTracker.LastNum
        RunTrackerConfigView.NextRxxxxx = FcsRunUserTracker.NextNum
        RunTrackerConfigView.ReserveNumList = FcsRunUserTracker.ReserveNumList
        RunTrackerConfigView.Form.ReflectLastRun()

        RunTrackerConfigView.RecentRunsList = FcsRunUserTracker.SortRunList
        RunTrackerConfigView.Form.ReflectRecentRuns()

        RunTrackerConfigView.Form.Reflect_Run()

    End Sub

    Private Sub RunTrackerConfigViewLoadEventHandler()

        RunTrackerConfigView.CytometerList = OrmCytometerInfo.CytoNameList
        RunTrackerConfigView.Form.ReflectCytometerList()

    End Sub

    Private mAdminTrackerLog As AdminModel.AdminTrackerLog
    Public Property AdminTrackerLog() As AdminModel.AdminTrackerLog
        Get
            Return mAdminTrackerLog
        End Get
        Set(ByVal value As AdminModel.AdminTrackerLog)
            mAdminTrackerLog = value
        End Set
    End Property
    Private Sub TrackerConfigViewProcessWatcher1EventHandler()

        AdminTrackerLog = New AdminModel.AdminTrackerLog(OrmTrackerScanWatcher1.ResultsList)
        AdminTrackerLog.ProcessList()

    End Sub

    Private mOrmTrackerScanWatcher1 As OrmTrackerModel.OrmTrackerScanWatcher1
    Public Property OrmTrackerScanWatcher1() As OrmTrackerModel.OrmTrackerScanWatcher1
        Get
            Return mOrmTrackerScanWatcher1
        End Get
        Set(ByVal value As OrmTrackerModel.OrmTrackerScanWatcher1)
            mOrmTrackerScanWatcher1 = value
        End Set
    End Property

    Private Function LoadAllDBPathList() As List(Of String)

        OrmTrackerScanWatcher1 = New OrmTrackerModel.OrmTrackerScanWatcher1
        OrmTrackerScanWatcher1.ScanWatcherLog()
        LoadAllDBPathList = OrmTrackerScanWatcher1.ResultsList

        OrmTrackerScanWatcher1 = New OrmTrackerModel.OrmTrackerScanWatcher1
        OrmTrackerScanWatcher1.ScanWatcherLog()
        LoadAllDBPathList = OrmTrackerScanWatcher1.ResultsList


    End Function

    Private mAllDBPathList = Nothing
    Public ReadOnly Property AllDBPathList() As List(Of String)
        Get
            If mAllDBPathList Is Nothing Then mAllDBPathList = LoadAllDBPathList()
            Return mAllDBPathList
        End Get
    End Property

    Private mFcsRunsWatcherTableTableAdapter As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
    Public Property FcsRunsWatcherTableTableAdapter() As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
        Get
            Return mFcsRunsWatcherTableTableAdapter
        End Get
        Set(ByVal value As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter)
            mFcsRunsWatcherTableTableAdapter = value
        End Set
    End Property

    Private mFcsWatcherLogTableAdapter As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
    Public Property FcsWatcherLogTableAdapter() As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
        Get
            Return mFcsWatcherLogTableAdapter
        End Get
        Set(ByVal value As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter)
            mFcsWatcherLogTableAdapter = value
        End Set
    End Property

    Private mFullFcsRunsTableTableAdapter As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
    Public Property FullFcsRunsTableTableAdapter() As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            Return mFullFcsRunsTableTableAdapter
        End Get
        Set(ByVal value As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter)
            mFullFcsRunsTableTableAdapter = value
        End Set
    End Property

    Private mCurrentFullFcsRunsTable As DBTableClasses.FullFcsRunsTable
    Public Property CurrentFullFcsRunsTable() As DBTableClasses.FullFcsRunsTable
        Get
            Return mCurrentFullFcsRunsTable
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunsTable)
            mCurrentFullFcsRunsTable = value
        End Set
    End Property



    Private Sub Watcher1Info()


        OrmTrackerScanWatcher1 = New OrmTrackerModel.OrmTrackerScanWatcher1

        OrmTrackerScanWatcher1.ScanWatcherLog()
        TrackerConfigView.ResultsList = OrmTrackerScanWatcher1.ResultsList
        TrackerConfigView.Form.ReflectResultsList()

        TrackerConfigView.Watcher1ProcessFlag = Not OrmTrackerScanWatcher1.ResultsList.Count = 0
        TrackerConfigView.Form.ReflectProcessWatcher1Flag()

    End Sub

    Private Sub TrackerConfigViewScanWatcher1EventHandler()

        FcsRunUserTracker = New RunTrackerModel.FcsRunUserTracker("Taix")
        FcsRunUserTracker.GatherUserFromDB()

    End Sub

    Private mActiveReservedRunsTableAdapter As ActiveReservedRunsTableAdapter
    Public Property ActiveReservedRunsTableAdapter() As ActiveReservedRunsTableAdapter
        Get
            Return mActiveReservedRunsTableAdapter
        End Get
        Set(ByVal value As ActiveReservedRunsTableAdapter)
            mActiveReservedRunsTableAdapter = value
        End Set
    End Property

    Private Sub TrackerConfigViewLoadEventHandler()

        ActiveReservedRunsTableAdapter = New ActiveReservedRunsTableAdapter
        Dim FcsWatcherLogRows = ActiveReservedRunsTableAdapter.GetDataByReserveJoinCyto
        Dim FcsWatcherLogPathList = (From row In FcsWatcherLogRows Select row.Table).ToList

    End Sub
End Class
