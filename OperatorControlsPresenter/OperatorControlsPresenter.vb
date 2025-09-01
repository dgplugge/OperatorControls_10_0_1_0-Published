Public Class OperatorControlsPresenter


    Private mOperatorControlsView = Nothing
    Public ReadOnly Property OperatorControlsView() As OperatorControlsView.OperatorControlsView
        Get
            If mOperatorControlsView Is Nothing Then mOperatorControlsView = New OperatorControlsView.OperatorControlsView
            Return mOperatorControlsView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

        If FastScanFcsRun.ScanRequiredFlag Then
            AddHandler FastScanFcsRun.FcsRunScanDoneEvent, AddressOf FastScanFcsRunFcsRunScanDoneEventHandler
            ' xyzzy relaunch after debug
            '            If Not Environment.UserName.ToLower.Contains("plugged") Then FastScanFcsRun.LaunchScanFcsRuns()
            FastScanFcsRun.LaunchScanFcsRuns()
        End If

        AddHandler OperatorControlsView.LoadEvent, AddressOf OperatorControlsViewLoadEventHandler
        AddHandler OperatorControlsView.DivaRestoreEvent, AddressOf OperatorControlsViewDivaRestoreEventHandler
        AddHandler OperatorControlsView.ServerDataEvent, AddressOf OperatorControlsViewServerDataEventHandler
        AddHandler OperatorControlsView.DVDUploadEvent, AddressOf OperatorControlsViewDVDUploadEventHandler
        AddHandler OperatorControlsView.RunTrackerEvent, AddressOf OperatorControlsViewRunTrackerEventHandler
        AddHandler OperatorControlsView.DivaArchiveEvent, AddressOf OperatorControlsViewDivaArchiveEventHandler
        '        AddHandler OperatorControlsView.DBArchiveEvent, AddressOf OperatorControlsViewDBArchiveEventHandler
        AddHandler OperatorControlsView.DBArchiveEvent, AddressOf OperatorControlsViewDivaArchiveEventHandler
        AddHandler OperatorControlsView.TeamIssuesEvent, AddressOf OperatorControlsViewTeamIssuesEventHandler
        AddHandler OperatorControlsView.DVDBackupEvent, AddressOf OperatorControlsViewDVDBackupEventHandler
        AddHandler OperatorControlsView.AppointmentsEvent, AddressOf OperatorControlsViewAppointmentsEventHandler
        AddHandler OperatorControlsView.DBRestoreEvent, AddressOf OperatorControlsViewDBRestoreEventHandler
        AddHandler OperatorControlsView.FcsUploadEvent, AddressOf OperatorControlsViewFcsUploadEventHandler
        AddHandler OperatorControlsView.ReportsEvent, AddressOf OperatorControlsViewReportsEventHandler
        AddHandler OperatorControlsView.AppsEvent, AddressOf OperatorControlsViewAppsEventHandler

        OperatorControlsView.Version = String.Format("{0} - {1}", HelperClasses.VerInfo.AssemblyName, HelperClasses.VerInfo.AssemblyVersion)
        OperatorControlsView.OpenForm()

    End Sub

    Private Sub OperatorControlsViewAppsEventHandler()



    End Sub

    Private mExcelExportPresenter = Nothing
    Public ReadOnly Property ExcelExportPresenter() As ExcelExportPresenter.ExcelExportPresenter
        Get
            If mExcelExportPresenter Is Nothing Then mExcelExportPresenter = New ExcelExportPresenter.ExcelExportPresenter
            Return mExcelExportPresenter
        End Get
    End Property

    Private Sub OperatorControlsViewReportsEventHandler()

        ExcelExportPresenter.OpenPresenter()

    End Sub

    Private mFastScanFcsRun = Nothing
    Public ReadOnly Property FastScanFcsRun() As FastScanModel.FastScanFcsRun
        Get
            If mFastScanFcsRun Is Nothing Then mFastScanFcsRun = New FastScanModel.FastScanFcsRun
            Return mFastScanFcsRun
        End Get
    End Property


    Private mFastDivaScan = Nothing
    Public ReadOnly Property FastDivaScan() As FastScanModel.FastScanDiva
        Get
            If mFastDivaScan Is Nothing Then mFastDivaScan = New FastScanModel.FastScanDiva
            Return mFastDivaScan
        End Get
    End Property

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        'RunTrackerView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        FlowLabUserPresistence.LoadList(FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList)
        'RunTrackerView.Form.Reflect_NCIUsers()

    End Sub

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mActiveReservedRunsTableAdapter = Nothing
    Public ReadOnly Property ActiveReservedRunsTableAdapter() As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
        Get
            If mActiveReservedRunsTableAdapter Is Nothing Then mActiveReservedRunsTableAdapter = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
            Return mActiveReservedRunsTableAdapter
        End Get
    End Property



    Private mCytometerSchedulePresenter = Nothing
    Public ReadOnly Property CytometerSchedulePresenter() As CytometerSchedulePresenter.CytometerSchedulePresenter
        Get
            If mCytometerSchedulePresenter Is Nothing Then mCytometerSchedulePresenter = New CytometerSchedulePresenter.CytometerSchedulePresenter
            Return mCytometerSchedulePresenter
        End Get
    End Property

    Private Sub OperatorControlsViewAppointmentsEventHandler()

        CytometerSchedulePresenter.OpenPresenter()

    End Sub

    Private mDVDMainPresenter = Nothing
    Public ReadOnly Property DVDMainPresenter() As DVDPresenter.DVDMainPresenter
        Get
            If mDVDMainPresenter Is Nothing Then mDVDMainPresenter = New DVDPresenter.DVDMainPresenter
            Return mDVDMainPresenter
        End Get
    End Property

    Private Sub OperatorControlsViewDVDBackupEventHandler()

        DVDMainPresenter.OpenForm()

    End Sub

    Private Sub FastScanFcsRunFcsRunScanDoneEventHandler(cnt As Integer)

        Dim info = (From row In FastScanFcsRun.ResultsList Select row.FullSpec).ToList
        Dim info4 = (From row In FastScanFcsRun.FastScanDatabaseAccess.FullFcsRunsTableRows Select row.FullSpec).ToList
        Dim info2 = FastScanFcsRun.ScanStopWatch.Elapsed.TotalSeconds
        Dim info3 = (From row In FastScanFcsRun.RunMissingInfoList Select row.FullSpec).ToList

        FastScanFcsRun.UpdateDatabase()
        FastScanFcsRun.RecheckDatabase()
        Dim info5 = (From row In FastScanFcsRun.RunMissingInfoList Select row.FullSpec).ToList

        FastScanFcsRun.LogScan

    End Sub

    Private mIssueReportingPresenter As IssueReportingPresenter.IssueReportingPresenter
    Public ReadOnly Property IssueReportingPresenter() As IssueReportingPresenter.IssueReportingPresenter
        Get
            If mIssueReportingPresenter Is Nothing Then mIssueReportingPresenter = New IssueReportingPresenter.IssueReportingPresenter
            Return mIssueReportingPresenter
        End Get
    End Property

    Private Sub OperatorControlsViewTeamIssuesEventHandler()

        IssueReportingPresenter.OpenForm()

    End Sub

    Private Sub FastDivaScanDivaScanDoneEventHandler(cnt As Integer)

        Dim info = FastDivaScan.ResultsList
        Dim info2 = FastDivaScan.ScanStopWatch.Elapsed.TotalSeconds
        FastDivaScan.CompareWithDatabase()
        Dim info3 = FastDivaScan.MissingList
        FastDivaScan.UpdateDatabase()
        FastDivaScan.CompareWithDatabase()
        Dim info4 = FastDivaScan.MissingList

    End Sub

    Private mSoftwareUsage = Nothing
    Public ReadOnly Property SoftwareUsage() As SoftwareDatabase.SoftwareUsage
        Get
            If mSoftwareUsage Is Nothing Then mSoftwareUsage = New SoftwareDatabase.SoftwareUsage
            Return mSoftwareUsage
        End Get
    End Property

    Private Sub OperatorControlsViewDBRestoreEventHandler()

        SoftwareUsage.RecordRoutine("Diva Restore", SoftwarePackages.VerInfo.AssemblyFullInfo)
        DivaRestorePresenter.OpenForm()

    End Sub

    Private mIsilonArchivePresenter = Nothing
    Public ReadOnly Property IsilonArchivePresenter() As IsilonArchivePresenter.IsilonArchivePresenter
        Get
            If mIsilonArchivePresenter Is Nothing Then mIsilonArchivePresenter = New IsilonArchivePresenter.IsilonArchivePresenter
            Return mIsilonArchivePresenter
        End Get
    End Property

    Private Sub OperatorControlsViewDBArchiveEventHandler()

        SoftwareUsage.RecordRoutine("Diva Archive", SoftwarePackages.VerInfo.AssemblyFullInfo)

        AddHandler IsilonArchivePresenter.ManagementEvent, AddressOf IsilonArchivePresenter.IsilonArchivePresenterManagementEventHandler

        DivaLibrary.DivaLogger.Start_Logging(String.Format("Diva Archive {0}", HelperClasses.VerInfo.AssemblyVersion))

        IsilonArchivePresenter.OpenForm()

    End Sub

    Private Sub OperatorControlsViewDVDUploadEventHandler()

        ServerDataPresenter.OpenFormDVDUpload()

    End Sub

    Private mServerDataPresenter = Nothing
    Public ReadOnly Property ServerDataPresenter() As ServerDataPresenter.ServerDataPresenter
        Get
            If mServerDataPresenter Is Nothing Then mServerDataPresenter = New ServerDataPresenter.ServerDataPresenter
            Return mServerDataPresenter
        End Get
    End Property

    Private Sub OperatorControlsViewServerDataEventHandler()

        ServerDataPresenter.OpenForm()

    End Sub

    Private mDivaArchivePresenter = Nothing
    Public ReadOnly Property DivaArchivePresenter() As DivaArchivePresenter.DivaArchivePresenter
        Get
            If mDivaArchivePresenter Is Nothing Then mDivaArchivePresenter = New DivaArchivePresenter.DivaArchivePresenter
            Return mDivaArchivePresenter
        End Get
    End Property

    Private mFcsUploadPresenter = Nothing
    Public ReadOnly Property FcsUploadPresenter() As UploadPresenters.FCSUploadPresenter
        Get
            If mFcsUploadPresenter Is Nothing Then mFcsUploadPresenter = New UploadPresenters.FCSUploadPresenter
            Return mFcsUploadPresenter
        End Get
    End Property

    Private Sub OperatorControlsViewFcsUploadEventHandler()

        SoftwareUsage.RecordRoutine("Fcs Upload", SoftwarePackages.VerInfo.AssemblyFullInfo)

        FcsUploadPresenter.OpenUploadForm()

    End Sub

    Private Sub OperatorControlsViewDivaArchiveEventHandler()

        SoftwareUsage.RecordRoutine("Diva Archive", SoftwarePackages.VerInfo.AssemblyFullInfo)

        AddHandler DivaArchivePresenter.ManagementEvent, AddressOf DivaArchivePresenter.DivaArchivePresenterManagementEventHandler

        DivaLibrary.DivaLogger.Start_Logging(String.Format("Diva Archive {0}", HelperClasses.VerInfo.AssemblyVersion))

        DivaArchivePresenter.OpenPresenter()

    End Sub

    Private mRunTrackerPresenter = Nothing
    Public ReadOnly Property RunTrackerPresenter() As RunTrackerPresenter.RunTrackerPresenter
        Get
            If mRunTrackerPresenter Is Nothing Then mRunTrackerPresenter = New RunTrackerPresenter.RunTrackerPresenter
            Return mRunTrackerPresenter
        End Get
    End Property

    Private mDBRunTrackerPresenter = Nothing
    Public ReadOnly Property DBRunTrackerPresenter() As RunTrackerPresenter.DBRunTrackerPresenter
        Get
            If mDBRunTrackerPresenter Is Nothing Then mDBRunTrackerPresenter = New RunTrackerPresenter.DBRunTrackerPresenter
            Return mDBRunTrackerPresenter
        End Get
    End Property

    Private mValidTestFlag = Nothing
    Public ReadOnly Property ValidTestFlag() As SCMModel.BetaTester
        Get
            If mValidTestFlag Is Nothing Then mValidTestFlag = New SCMModel.BetaTester
            Return mValidTestFlag
        End Get
    End Property

    Private mTrackerConfigPresenter = Nothing
    Public ReadOnly Property TrackerConfigPresenter() As RunTrackerPresenter.TrackerConfigPresenter
        Get
            If mTrackerConfigPresenter Is Nothing Then mTrackerConfigPresenter = New RunTrackerPresenter.TrackerConfigPresenter
            Return mTrackerConfigPresenter
        End Get
    End Property


    Private Sub OperatorControlsViewRunTrackerEventHandler()

        ' remove beta testing code

        'If OperatorControlsView.ForcedBetaTesterFlag Then
        '    '            DBRunTrackerPresenter.OpenForm()
        '    SoftwareUsage.RecordRoutine("Run Tracker Test")
        '    TrackerConfigPresenter.OpenForm()
        'Else
        '    If ValidTestFlag.ValidTester Then
        '        '               DBRunTrackerPresenter.OpenForm()
        '        SoftwareUsage.RecordRoutine("Run Tracker Test")
        '        TrackerConfigPresenter.OpenForm()
        '    Else
        '        'TrackerConfigPresenter.OpenForm()
        '        SoftwareUsage.RecordRoutine("Run Tracker Original")
        '        RunTrackerPresenter.OpenForm()
        '    End If
        'End If

        SoftwareUsage.RecordRoutine("Run Tracker", SoftwarePackages.VerInfo.AssemblyFullInfo)
        TrackerConfigPresenter.OpenForm()


    End Sub

    Private mMainDivaFullRestorePresenter = Nothing
    Public ReadOnly Property MainDivaFullRestorePresenter() As DivaRestorePresenter.DivaFullRestorePresenter
        Get
            If mMainDivaFullRestorePresenter Is Nothing Then mMainDivaFullRestorePresenter = New DivaRestorePresenter.DivaFullRestorePresenter
            Return mMainDivaFullRestorePresenter
        End Get
    End Property

    '    Private MainDivaDownloadPresenter As DivaRestorePresenter.DivaDownloadPresenter
    Private mMainDivaDownloadPresenter As DivaRestorePresenter.DivaDownloadPresenter
    Public ReadOnly Property MainDivaDownloadPresenter() As DivaRestorePresenter.DivaDownloadPresenter
        Get
            If mMainDivaDownloadPresenter Is Nothing Then mMainDivaDownloadPresenter = New DivaRestorePresenter.DivaDownloadPresenter
            Return mMainDivaDownloadPresenter
        End Get
    End Property


    Private Sub DivaDownloadFormEventHandler()

        MainDivaDownloadPresenter.SourcePath = MainDivaFullRestorePresenter.SourcePath
        MainDivaDownloadPresenter.OpenForm()

    End Sub

    Private mDivaRestorePresenter = Nothing
    Public ReadOnly Property DivaRestorePresenter() As DivaRestorePresenter.DivaRestorePresenter
        Get
            If mDivaRestorePresenter Is Nothing Then mDivaRestorePresenter = New DivaRestorePresenter.DivaRestorePresenter
            Return mDivaRestorePresenter
        End Get
    End Property


    Private Sub OperatorControlsViewDivaRestoreEventHandler()

        SoftwareUsage.RecordRoutine("Diva Restore", SoftwarePackages.VerInfo.AssemblyFullInfo)

        DivaRestorePresenter.OpenForm()
        '        AddHandler MainDivaFullRestorePresenter.DivaDownloadFormEvent, AddressOf DivaDownloadFormEventHandler
        '        MainDivaFullRestorePresenter.OpenForm()

    End Sub

    Private Sub OperatorControlsViewLoadEventHandler()



    End Sub

    Public Event DivaDownloadFormEvent()
    Public Sub TriggerDivaDownloadFormEvent()

        RaiseEvent DivaDownloadFormEvent()

    End Sub

End Class
