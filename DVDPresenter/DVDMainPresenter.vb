Imports LocalConfigModel

Public Class DVDMainPresenter

    Private mDVDMainView = Nothing
    Public ReadOnly Property DVDMainView() As DVDView.DVDMainView
        Get
            If mDVDMainView Is Nothing Then mDVDMainView = New DVDView.DVDMainView
            Return mDVDMainView
        End Get
    End Property

    Public Sub OpenForm()

        If DVDMainView.NewFormFlag Then
            DVDMainView.NewFormFlag = False
            AddHandler DVDMainView.LoadEvent, AddressOf DVDMainViewLoadEventHandler
            AddHandler DVDMainView.ScanDivaEvent, AddressOf DVDMainViewScanDivaEventHandler
            AddHandler DVDMainView.ScanDVDEvent, AddressOf DVDMainViewScanDVDEventHandler
            AddHandler DVDMainView.DivaRootChangeEvent, AddressOf DVDMainViewDivaRootChangeEventHandler
            AddHandler DVDMainView.DVDRootChangeEvent, AddressOf DVDMainViewDVDRootChangeEventHandler
            '            AddHandler DVDMainView.DivaValidateEvent, AddressOf DVDMainViewDivaValidateEventHandler
            '            AddHandler DVDMainView.OfflineCheckEvent, AddressOf DVDMainViewOfflineCheckEventHandler
            '            AddHandler DVDMainView.OfflineDeleteEvent, AddressOf DVDMainViewOfflineDeleteEventHandler
            '            AddHandler DVDMainView.DeleteRecordEvent, AddressOf DVDMainViewDeleteRecordEventHandler
            AddHandler DVDMainView.RefreshDBEvent, AddressOf DVDMainViewRefreshDBEventHandler
            AddHandler DVDMainView.RecalculateNameEvent, AddressOf DVDMainViewRecalculateNameEventHandler
            AddHandler DVDMainView.ShowAllEvent, AddressOf DVDMainViewShowAllEventHandler
            AddHandler DVDMainView.ShowUploadedEvent, AddressOf DVDMainViewShowUploadedEventHandler
            AddHandler DVDMainView.ResetEvent, AddressOf DVDMainViewResetEventHandler
            AddHandler DVDMainView.AssignedUsersEvent, AddressOf DVDMainViewAssignedUsersEventHandler
            AddHandler DVDMainView.RenameEvent, AddressOf DVDMainViewRenameEventHandler
            AddHandler DVDMainView.CheckUploadedEvent, AddressOf DVDMainViewCheckUploadedEventHandler
            AddHandler DVDMainView.ClearDatabaseEvent, AddressOf DVDMainViewClearDatabaseEventHandler
            AddHandler DVDMainView.OrganizeDVDEvent, AddressOf DVDMainViewOrganizeDVDEventHandler
            AddHandler DVDMainView.ShowDatabasesEvent, AddressOf DVDMainViewShowDatabasesEventHandler
            AddHandler DVDMainView.DeleteLocalEvent, AddressOf DVDMainViewDeleteLocalEventHandler
            AddHandler DVDMainView.ScanLocalEvent, AddressOf DVDMainViewScanLocalEventHandler
            AddHandler DVDMainView.BackupMediaEvent, AddressOf DVDMainViewBackupMediaEventHandler

            'AddHandler DVDMainView.DeleteLocalEvent, AddressOf DVDMainViewDeleteLocalEventHandler
            'AddHandler DVDMainView.DVDSettingEvent, AddressOf DVDMainViewDVDSettingEventHandler

            AddHandler DVDModel.DVDLocalDiva.RecordingDBEvent, AddressOf DVDModelDVDLocalDivaRecordingDBEventHandler
            AddHandler DVDModel.DVDLocalDatabase.RecordingDBEvent, AddressOf DVDModelDVDLocalDivaRecordingDBEventHandler
            AddHandler DVDModel.DVDLocalRefresh.RecordingDBEvent, AddressOf DVDModelDVDLocalDivaRecordingDBEventHandler
            AddHandler DVDModel.DVDLocalDiva.CheckUploadEvent, AddressOf DVDModelDVDLocalDivaCheckUploadEventHandler
            AddHandler DVDModel.DVDLocalDiva.CheckUploadDoneEvent, AddressOf DVDModelDVDLocalDivaCheckUploadDoneEventHandler

            AddHandler DVDModel.DVDLocalRename.RenamingEvent, AddressOf DVDModelDVDLocalRenameRenamingEventHandler
            AddHandler DVDModel.DVDLocalRename.RenamingDoneEvent, AddressOf DVDModelDVDLocalRenameRenamingDoneEventHandler
        Else
            ResetController()
        End If


        DVDMainView.DVDMax = DVDLocalController.DVDLocalTargets.DataSetMax

        DVDMainView.OpenForm()

    End Sub

    Private mLocalDeletePresenter As LocalDivaPresenter.LocalDeletePresenter
    Public Property LocalDeletePresenter() As LocalDivaPresenter.LocalDeletePresenter
        Get
            Return mLocalDeletePresenter
        End Get
        Set(ByVal value As LocalDivaPresenter.LocalDeletePresenter)
            mLocalDeletePresenter = value
        End Set
    End Property

    Private mLocalDivaPresenter As LocalDivaPresenter.LocalDivaPresenter
    Public Property LocalDivaPresenter() As LocalDivaPresenter.LocalDivaPresenter
        Get
            Return mLocalDivaPresenter
        End Get
        Set(ByVal value As LocalDivaPresenter.LocalDivaPresenter)
            mLocalDivaPresenter = value
        End Set
    End Property

    Private mBackupExperPresenter As BackupExperPresenter
    Public Property BackupExperPresenter() As BackupExperPresenter
        Get
            Return mBackupExperPresenter
        End Get
        Set(ByVal value As BackupExperPresenter)
            mBackupExperPresenter = value
        End Set
    End Property

    Private Sub DVDMainViewBackupMediaEventHandler()

        BackupExperPresenter = New BackupExperPresenter
        BackupExperPresenter.OpenPresenter()

    End Sub

    Private Sub DVDMainViewScanLocalEventHandler()

        LocalDivaPresenter = New LocalDivaPresenter.LocalDivaPresenter
        LocalDivaPresenter.OpenPresenter()

    End Sub

    Private Sub DVDMainViewDeleteLocalEventHandler()

        LocalDeletePresenter = New LocalDivaPresenter.LocalDeletePresenter
        LocalDeletePresenter.OpenPresenter()

    End Sub

    Private mXXX = Nothing
    Public ReadOnly Property XXX() As String
        Get
            If mXXX Is Nothing Then mXXX = ""
            Return mXXX
        End Get
    End Property

    Private mDeleteLocalPresenter As DeleteLocalPresenter
    Public Property DeleteLocalPresenter() As DeleteLocalPresenter
        Get
            Return mDeleteLocalPresenter
        End Get
        Set(ByVal value As DeleteLocalPresenter)
            mDeleteLocalPresenter = value
        End Set
    End Property

    Private mOrganizePresenter As OrganizePresenter
    Public Property OrganizePresenter() As OrganizePresenter
        Get
            Return mOrganizePresenter
        End Get
        Set(ByVal value As OrganizePresenter)
            mOrganizePresenter = value
        End Set
    End Property


    Private Sub DVDMainViewOrganizeDVDEventHandler()

        OrganizePresenter = New OrganizePresenter
        OrganizePresenter.OpenPresenter()

    End Sub

    Private Sub ShowCurrentDatabases()

        DVDMainView.TopList = DVDLocalController.DVDLocalDiva.RealtimeDBList

        DVDMainView.Form.ReflectTopList()

        DVDMainView.BottomList = DVDLocalController.DVDLocalDVD.RealtimeDBList

        DVDMainView.Form.ReflectBottomList()

    End Sub

    Private Sub DVDMainViewShowDatabasesEventHandler()

        CleanupAndDisplay()

    End Sub

    Private mValidTestFlag = Nothing
    Public ReadOnly Property ValidTestFlag() As SCMModel.BetaTester
        Get
            If mValidTestFlag Is Nothing Then mValidTestFlag = New SCMModel.BetaTester
            Return mValidTestFlag
        End Get
    End Property

    Private Sub DVDLocalScanDVDDrivePathFoundEventHandler(path As String)

        DVDMainView.CurrentPath = path
        DVDMainView.Form.ReflectNewPath()

    End Sub

    Private Sub DVDMainViewClearDatabaseEventHandler()

        DVDLocalController.DVDLocalPrune.ClearDVDDatatbase()
        DVDLocalController.DVDLocalPrune.ClearScanDatatbase()

        ShowCurrentRenameList()

    End Sub

    Private Sub DVDModelDVDLocalRenameRenamingDoneEventHandler()

        DVDMainView.Status = String.Format("Done Renaming")
        DVDMainView.Form.ReflectStatus()

        CleanupAndDisplay()

    End Sub

    Private Sub DVDModelDVDLocalRenameRenamingEventHandler(txt As String)

        DVDMainView.Status = String.Format("Renaming {0}", txt)
        DVDMainView.Form.ReflectStatus()

    End Sub

    Private Sub DVDModelDVDLocalDivaCheckUploadDoneEventHandler()

        DVDMainView.Status = String.Format("Done Checking Serve")
        DVDMainView.Form.ReflectStatus()

    End Sub

    Private Sub DVDModelDVDLocalDivaCheckUploadEventHandler(txt As String)

        DVDMainView.Status = String.Format("Checking Server {0}", txt)
        DVDMainView.Form.ReflectStatus()

    End Sub

    Private Sub DVDMainViewCheckUploadedEventHandler()

        DVDLocalController.DVDLocalDiva.ScanUploadedRun()

        ShowCurrentRenameList()

    End Sub

    Private Sub DVDModelDVDLocalDivaRecordingDBEventHandler(txt As String)

        DVDMainView.Status = String.Format("Recording {0}", txt)
        DVDMainView.Form.ReflectStatus()

    End Sub

    Private Sub DVDMainViewAssignedUsersEventHandler()

        '        assigned
        DVDMainView.TopList = DVDLocalController.DVDLocalDiva.DVDAssignedUserList
        DVDMainView.Form.ReflectTopList()

    End Sub

    Private Sub DVDMainViewResetEventHandler()

        ResetController()

    End Sub

    Private Sub DVDMainViewShowUploadedEventHandler()

        DVDMainView.TopList = DVDLocalController.DVDLocalDiva.DVDUploadedRunList

        DVDMainView.Form.ReflectTopList()

    End Sub

    Private Sub DVDMainViewShowAllEventHandler()

        DVDMainView.TopList = DVDLocalController.DVDLocalDiva.DVDScanList

        DVDMainView.Form.ReflectTopList()


    End Sub

    Private Sub DVDMainViewRenameEventHandler()

        DVDLocalController.DVDLocalTargets.DataSetMax = DVDMainView.DVDMax

        DVDLocalController.DVDLocalTargets.RecalculateDataSets()
        DVDLocalController.DVDLocalTargets.RecalculateTargets()

        DVDLocalController.DVDLocalRename.RenameExperiments()

        ShowCurrentDatabases()

    End Sub

    Private Sub ShowCurrentRenameList()

        DVDMainView.TopList = DVDModel.DVDLocalLiveDB.SourceLocationList
        DVDMainView.BottomList = DVDModel.DVDLocalLiveDB.TargetLocationList

        DVDMainView.Form.ReflectTopList()
        DVDMainView.Form.ReflectBottomList()

    End Sub

    Private Sub DVDMainViewRecalculateNameEventHandler()

        DVDLocalController.DVDLocalTargets.DataSetMax = DVDMainView.DVDMax

        DVDLocalController.DVDLocalTargets.RecalculateDataSets()
        DVDLocalController.DVDLocalTargets.RecalculateTargets()

        ShowCurrentRenameList()

    End Sub

    Private Sub DVDMainViewRefreshDBEventHandler()

        ' refresh diva location
        DVDLocalController.DVDLocalDiva.RefreshDB()
        ' reflect refreshed diva location in full list
        DVDLocalController.DVDLocalDVD.CurrentDivaDBList = DVDLocalController.DVDLocalDiva.RealtimeDBUploadedList
        DVDLocalController.DVDLocalDVD.RefreshDVDDatabase()

        ShowCurrentDatabases()

    End Sub

    'Private Sub DVDMainViewDeleteRecordEventHandler()

    '    DVDLocalController.DVDLocalDatabase.DeletePathRecord(DVDMainView.CurrentDBExper)
    '    DVDMainViewScanDVDEventHandler()

    'End Sub

    'Private Sub DVDMainViewOfflineDeleteEventHandler()

    '    DVDLocalController.DVDLocalDatabase.DeletePathRecords(DVDLocalController.DVDLocalLists.DBDivaMissingOnline)

    '    DVDMainViewScanDivaEventHandler()

    'End Sub

    'Private Sub DVDMainViewOfflineCheckEventHandler()

    '    DVDMainView.TopList = DVDLocalController.DVDLocalLists.DBDivaMissingOnline

    '    DVDMainView.Form.ReflectTopList()

    'End Sub

    'Private Sub DVDMainViewDivaValidateEventHandler()

    '    DVDLocalController.DVDLocalValidate.ValidateDB()

    '    ShowCurrentDatabase()

    '    '        DVDMainView.Form.ReflectFullDivaPathList()

    '    'DVDLocalController.DVDLocalDatabase.DeletePathRecords(DVDLocalController.DVDLocalLists.DVDDeleteList)

    '    'DVDLocalController.DVDLocalDatabase.RecordLocalDiva(DVDLocalController.DVDLocalLists.DBReadyList)

    'End Sub

    Private Sub DVDMainViewDVDRootChangeEventHandler()

        DVDModel.DVDLocalConfig.LocalDVDRoot = DVDMainView.LocalDVDRoot
        DVDMainView.Form.ReflectDVDRoot()

    End Sub

    Private Sub DVDMainViewDivaRootChangeEventHandler()

        DVDModel.DVDLocalConfig.LocalDivaRoot = DVDMainView.LocalDivaRoot
        DVDMainView.Form.ReflectDivaRoot()

    End Sub

    Private Sub DVDMainViewScanDVDEventHandler()

        DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
        DVDLocalController.DVDLocalScan.SourceRoot = DVDModel.DVDLocalConfig.LocalDVDRoot

        AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDPathFoundEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDScanDoneEventHandler

        DVDLocalController.DVDLocalScan.LaunchScanDivaThread()

    End Sub


    Private Sub DVDMainViewScanDivaEventHandler()

        DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
        DVDLocalController.DVDLocalScan.SourceRoot = DVDModel.DVDLocalConfig.LocalDivaRoot
        AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDivaPathFoundEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDivaScanDoneEventHandler

        DVDLocalController.DVDLocalScan.LaunchScanDivaThread()

    End Sub

    Private Sub DVDLocalScanDVDScanDoneEventHandler(flag As Boolean)

        DVDLocalController.DVDLocalDVD = New DVDModel.DVDLocalDVD(DVDLocalController.DVDLocalScan.FullScanPathList)

        DVDLocalController.DVDLocalDVD.Prune(DVDMainView.PruneDVDFlag)

        DVDMainView.BottomList = DVDLocalController.DVDLocalDVD.RealtimeDBList

        DVDMainView.Form.ReflectBottomList()

        DVDMainView.RefreshFlag = Not DVDMainView.TopList Is Nothing

        DVDMainView.Form.ReflectRefresh()

        DVDMainView.DivaScannedFlag = True

        '        DVDMainView.Form.ReflectListButtons()

    End Sub

    Private Sub DVDLocalScanDivaScanDoneEventHandler(flag As Boolean)

        '        DVDLocalController.DVDLocalScanAnalysis = New DVDModel.DVDLocalScanAnalysis(DVDLocalController.DVDLocalScan.FullScanPathList)

        DVDLocalController.DVDLocalDiva = New DVDModel.DVDLocalDiva(DVDLocalController.DVDLocalScan.FullScanPathList)

        DVDLocalController.DVDLocalDiva.Prune(DVDMainView.PruneDivaFlag)

        CleanupAndDisplay()

        'DVDMainView.RefreshFlag = Not DVDMainView.TopList Is Nothing

        'DVDMainView.Form.ReflectRefresh()

        DVDMainView.DivaScannedFlag = True

        'DVDMainView.Form.ReflectListButtons()

    End Sub

    Private Sub DVDLocalScanDivaPathFoundEventHandler(path As String)

        DVDMainView.CurrentPath = path
        DVDMainView.Form.ReflectNewPath()

    End Sub
    Private Sub DVDLocalScanDVDPathFoundEventHandler(path As String)

        DVDMainView.CurrentPath = path
        DVDMainView.Form.ReflectDVDNewPath()

    End Sub

    Private mDVDLocalController = Nothing
    Public ReadOnly Property DVDLocalController() As DVDModel.DVDLocalController
        Get
            If mDVDLocalController Is Nothing Then mDVDLocalController = New DVDModel.DVDLocalController
            Return mDVDLocalController
        End Get
    End Property

    Private Sub ResetController()

        mDVDLocalController = New DVDModel.DVDLocalController

    End Sub

    Public Sub CleanupAndDisplay()

        DVDLocalController.StartupClean()

        DVDMainView.TopList = DVDLocalController.DVDLocalDiva.RealtimeDBList

        DVDMainView.Form.ReflectTopList()

        DVDMainView.BottomList = DVDLocalController.DVDLocalDVD.RealtimeDBList

        DVDMainView.Form.ReflectBottomList()

    End Sub

    Private Sub DVDMainViewLoadEventHandler()

        DVDMainView.LocalDivaRoot = DVDModel.DVDLocalConfig.LocalDivaRoot
        If HelperClasses.Utility.Create_Tree(DVDMainView.LocalDivaRoot) Then

        End If

        DVDMainView.LocalDVDRoot = DVDModel.DVDLocalConfig.LocalDVDRoot
        If HelperClasses.Utility.Create_Tree(DVDMainView.LocalDVDRoot) Then

        End If

        CleanupAndDisplay()

    End Sub

End Class
