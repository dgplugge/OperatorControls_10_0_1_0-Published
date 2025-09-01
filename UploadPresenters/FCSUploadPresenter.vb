Imports System.Threading
Imports HelperClasses
Imports FcsRunServerLibrary
Imports FcsRunDataLocatorModel
Imports UploadDatabase
Imports UploadViews

Public Class FCSUploadPresenter

    Private mUploadView = Nothing
    Public Property UploadView() As UploadViews.UploadView
        Get
            If mUploadView Is Nothing Then mUploadView = New UploadViews.UploadView
            Return mUploadView
        End Get
        Set(value As UploadViews.UploadView)
            mUploadView = value
        End Set
    End Property

    Private mFCSUpload As FCSUploadClass
    Public Property MyFCSUpload() As FCSUploadClass
        Get
            Return mFCSUpload
        End Get
        Set(ByVal value As FCSUploadClass)
            mFCSUpload = value
        End Set
    End Property

    '    Public objTransferRun As FCSRun

    Public Delegate Sub UploadEventHandler()
    Public Shared Event UploadEvent As UploadEventHandler

    ' dgp rev 10/13/2010 Upload Thread
    Private Sub UploadLauncher()

        AddHandler UploadEvent, AddressOf UploadDone

        Dim objThread As New Thread(New ThreadStart(AddressOf MasterUpload.UpLoadLoop))
        objThread.Name = "FCS Upload"
        objThread.Start()

    End Sub

    Public Sub OpenTransfer()

    End Sub

    Private mPostUploadReporting As UploadModels.PostFCSUploadReporting
    Public Property PostUploadReporting() As UploadModels.PostFCSUploadReporting
        Get
            Return mPostUploadReporting
        End Get
        Set(ByVal value As UploadModels.PostFCSUploadReporting)
            mPostUploadReporting = value
        End Set
    End Property

    Public Sub UploadThreadDoneEventHandler()

        If (MasterUpload.Good_Upload > 0) Then
            MsgBox("Successfully Downloaded " + CStr(MasterUpload.Good_Upload) + " out of " + CStr(MasterUpload.Total_Attempts))
        End If

        '        MasterUpload.SendEmail()

        MasterUpload.CheckNClear()

        ' dgp rev 8/18/2020
        '        RaiseEvent UploadThreadDoneEvent()

        Dim info = MasterUpload.ReserveList

    End Sub


    Private objThread As Thread

    ' dgp xyzzy launch transfer
    Private Sub LaunchUploadThread()

        AddHandler MasterUpload.UploadEventHandler, AddressOf MasterUploadUploadEventHandler
        AddHandler MasterUpload.TransferProgressEvent, AddressOf TransferPresenter.MasterUploadTransferProgressEventHandler
        AddHandler MasterUpload.UploadDoneEvent, AddressOf MasterUploadUploadDoneEvent

        AddHandler MasterUpload.InitTransferEvent, AddressOf MasterUploadInitTransferEventHandler
        AddHandler MasterUpload.InitLoopEvent, AddressOf MasterUploadInitLoopEventHandler
        AddHandler MasterUpload.UpdateTransferEvent, AddressOf MasterUploadUpdateTransferEventHandler
        AddHandler MasterUpload.UpdateLoopEvent, AddressOf MasterUploadUpdateLoopEventHandler


        objThread = New Thread(New ThreadStart(AddressOf MasterUpload.StartUpload))
        objThread.Name = "Upload"
        objThread.Start()

    End Sub

    'Private mTransferView = Nothing
    'Public ReadOnly Property TransferView() As UploadViews.TransferView
    '    Get
    '        If mTransferView Is Nothing Then mTransferView = New UploadViews.TransferView
    '        Return mTransferView
    '    End Get
    'End Property


    Private Sub MasterUploadUpdateLoopEventHandler()

        TransferPresenter.TransferView.Form.ReflectLoopUpdate()

    End Sub

    Private Sub MasterUploadUpdateTransferEventHandler()

        TransferPresenter.TransferView.Form.ReflectTransferUpdate()

    End Sub

    Private Sub MasterUploadInitLoopEventHandler(cnt As Integer)

        TransferPresenter.TransferView.LoopCount = cnt
        TransferPresenter.TransferView.Form.ReflectLoopInit()

    End Sub

    Private Sub MasterUploadInitTransferEventHandler(cnt As Integer)

        TransferPresenter.TransferView.TransferCount = cnt
        TransferPresenter.TransferView.Form.ReflectTransferInit()

    End Sub

    ' dgp xyzzy FCS Upload Transfer begins
    Private Sub StartUploadfromPresenter()

        LaunchUploadThread()

    End Sub

    Private Sub TransferViewLoadEventHandler()



    End Sub

    Private Sub TransferViewTransferEventHandler()



    End Sub


    Public Event ManagementEvent()
    Public Sub TriggerManagementEvent()

        RaiseEvent ManagementEvent()

    End Sub

    Private Sub FCSUploadPresenterManagementEventHandler()

        '        TestFcsUploadPresenter.OpenForm()

    End Sub

    ' dgp xyzzy FCS Upload form opened
    Public Sub OpenUploadForm()

        UnhandledExceptionManager.AddHandler()

        AddHandler ManagementEvent, AddressOf FCSUploadPresenterManagementEventHandler

        'InstallInfo.Analytics()
        '       AddHandler FcsDivaDataView.LoadEvent, AddressOf FcsDivaDataViewLoadEventHandler
        '        FcsDivaDataView.OpenForm()

        If UploadView.HandlersNeededFlag Then
            UploadView.FcsRoot = FcsUploadModel.FcsUploadConfig.FcsRoot

            ' dgp xyzzy event handlers
            AddHandler UploadView.LoadEvent, AddressOf UploadViewLoadEventHandler
            AddHandler UploadView.StoreEvent, AddressOf UploadViewStoreEventHandler
            AddHandler UploadView.WatchEvent, AddressOf UploadViewWatchEventHandler
            ' dgp rev 8/18/2020
            AddHandler UploadView.OpenTransferFormEvent, AddressOf UploadViewOpenTransferFormEventHandler
            AddHandler UploadView.RescanRunsEvent, AddressOf UploadViewRescanRunsEventHandler
            AddHandler UploadView.ReserveSelectEvent, AddressOf UploadViewReserveSelectEventHandler
            AddHandler UploadView.ClearRunEvent, AddressOf UploadViewClearRunEventHandler
            AddHandler UploadView.NewDataEvent, AddressOf UploadViewNewDataEventHandler
            AddHandler UploadView.NewUserEvent, AddressOf UploadViewNewUserEventHandler
            AddHandler UploadView.NoUserEvent, AddressOf UploadViewNoUserEventHandler
            AddHandler UploadView.ReportEvent, AddressOf UploadViewReportEventHandler
            AddHandler UploadView.ManagementEvent, AddressOf UploadViewManagementEventHandler
            AddHandler UploadView.SynchRunsEvent, AddressOf UploadViewSynchRunsEventHandler
            AddHandler UploadView.RootChangeEvent, AddressOf UploadViewRootChangeEventHandler

            AddHandler UploadView.RemoveUploadEvent, AddressOf UploadViewRemoveUploadEventHandler


            UploadView.HandlersNeededFlag = False

        End If

        UploadView.OpenForm()

    End Sub

    Private Sub UploadViewRootChangeEventHandler()

        FcsUploadModel.FcsUploadConfig.UpdateFcsRoot(UploadView.FcsRoot)

    End Sub

    Private mRemoveUpload As UploadModels.RemoveUpload
    Public Property RemoveUpload() As UploadModels.RemoveUpload
        Get
            Return mRemoveUpload
        End Get
        Set(ByVal value As UploadModels.RemoveUpload)
            mRemoveUpload = value
        End Set
    End Property

    Private Sub UploadViewRemoveUploadEventHandler()

        RemoveUpload = New UploadModels.RemoveUpload(UploadView.CurrentUser)
        RemoveUpload.RemoveFromDatabase()

    End Sub

    Private mSynchRunsView = Nothing
    Public ReadOnly Property SynchRunsView() As UploadViews.SynchRunsView
        Get
            If mSynchRunsView Is Nothing Then mSynchRunsView = New UploadViews.SynchRunsView
            Return mSynchRunsView
        End Get
    End Property

    'Private mUploadUserSynch As UploadDatabase.UploadUserSynch
    'Public Property UploadUserSynch() As UploadDatabase.UploadUserSynch
    '    Get
    '        Return mUploadUserSynch
    '    End Get
    '    Set(ByVal value As UploadDatabase.UploadUserSynch)
    '        mUploadUserSynch = value
    '    End Set
    'End Property

    Private Sub UploadViewSynchRunsEventHandler()

        UploadCheck.AnalyzeSynch()
        SynchRunsView.User = UploadCheck.User
        SynchRunsView.Run = UploadCheck.Run
        SynchRunsView.FullRunName = UploadCheck.FullRunName
        SynchRunsView.FcsServerPathList = UploadCheck.FcsServerPathList

        AddHandler SynchRunsView.LoadEvent, AddressOf SynchRunsViewLoadEventHandler
        AddHandler SynchRunsView.SelectServerPathEvent, AddressOf SynchRunsViewSelectServerPathEventHandler
        AddHandler SynchRunsView.SelectServerRootEvent, AddressOf SynchRunsViewSelectServerRootEventHandler
        AddHandler SynchRunsView.SynchEvent, AddressOf SynchRunsViewSynchEventHandler

        SynchRunsView.OpenForm()

    End Sub

    Private Sub SynchRunsViewSynchEventHandler()

        UploadCheck.LaunchSynchThread(SynchRunsView.CurrentServerPath)

    End Sub

    Private Sub SynchRunsViewSelectServerRootEventHandler()



    End Sub

    ' xyzzy
    Private Sub SynchRunsViewSelectServerPathEventHandler()

        If System.IO.Directory.Exists(SynchRunsView.CurrentServerPath) Then
            SynchRunsView.FileList = System.IO.Directory.GetFiles(SynchRunsView.CurrentServerPath).ToList
            SynchRunsView.Status = String.Format("{0} files in the run", SynchRunsView.FileList.Count)
            SynchRunsView.SynchOn = False
        Else
            SynchRunsView.FileList = New List(Of String)
            SynchRunsView.Status = String.Format("Missing - {0}", SynchRunsView.CurrentServerPath)
            SynchRunsView.SynchOn = True
        End If
        SynchRunsView.Form.ReflectFileList()
        SynchRunsView.Form.ReflectStatus()
        SynchRunsView.Form.ReflectSynchCommand()

    End Sub

    Private Sub SynchRunsViewLoadEventHandler()



    End Sub

    Private mTransferPresenter = Nothing
    Public Property TransferPresenter() As TransferPresenter
        Get
            If mTransferPresenter Is Nothing Then mTransferPresenter = New TransferPresenter
            Return mTransferPresenter
        End Get
        Set(value As TransferPresenter)
            mTransferPresenter = value
        End Set

    End Property
    Private Sub UploadViewOpenTransferFormEventHandler()
        ' dgp rev 8/18/2020 

        AddHandler UploadView.ClearRunEvent, AddressOf UploadViewClearRunEventHandler
        AddHandler UploadView.ProtocolEvent, AddressOf UploadViewProtocolEventHandler

        'AddHandler ClearRunView.LoadEvent, AddressOf ClearRunViewLoadEventHandler
        'AddHandler ClearRunView.ClearEvent, AddressOf ClearRunViewClearEventHandler
        'AddHandler ClearRunView.RemoveEvent, AddressOf ClearRunViewRemoveEventHandler
        'AddHandler ClearRunView.NewUserEvent, AddressOf ClearRunViewNewUserEventHandler

        TransferPresenter = New TransferPresenter
        TransferPresenter.TransferView.UploadFlag = (UploadModels.LocalCache.CurStage = FcsTypeLibrary.FcsUploadTypes.Stage.Ready)
        TransferPresenter.TransferView.StoreFlag = (UploadModels.LocalCache.CurStage = FcsTypeLibrary.FcsUploadTypes.Stage.Uploaded)

        TransferPresenter.TransferView.ReserveList = FcsRunUserTracker.UnusedReserveList
        TransferPresenter.TransferView.AssignedUser = MasterUpload.AssignedUser
        TransferPresenter.TransferView.AssignedRun = MasterUpload.AssignedRun

        '        TransferPresenter.TransferView.UploadTargetPath = MasterUpload.UploadTargetPath.UploadCurrentTargetPath
        AddHandler TransferPresenter.TransferView.StartUploadEvent, AddressOf TransferPresenterTransferViewStartUploadEventHandler

        TransferPresenter.OpenForm()

    End Sub

    Private Sub TransferPresenterTransferViewStartUploadEventHandler()

        StartUploadfromPresenter()

    End Sub

    Public objSC As ServiceProcess.ServiceController
    Public ServiceExists As Boolean

    Private Sub UploadViewWatchEventHandler()

        objSC = New ServiceProcess.ServiceController(UploadModels.FCSWatcher.ServiceName)
        Try
            Dim stat = objSC.Status
            ServiceExists = True
        Catch ex As Exception
            ServiceExists = False
        End Try

    End Sub

    Private mServerRunUserRoots As FcsRunDataLocatorModel.FcsServerRunUserRoots
    Public Property ServerRunUserRoots() As FcsRunDataLocatorModel.FcsServerRunUserRoots
        Get
            Return mServerRunUserRoots
        End Get
        Set(ByVal value As FcsRunDataLocatorModel.FcsServerRunUserRoots)
            mServerRunUserRoots = value
        End Set
    End Property

    Public Sub LaunchUserScan()

        ' dgp rev 8/18/2020
        ServerRunUserRoots = New FcsRunDataLocatorModel.FcsServerRunUserRoots(UploadView.CurrentUser)

        'FcsRunUserConfig = New FcsRunConfigModel.FcsRunUserConfig(UploadView.CurrentUser)
        'FcsRunConfigModel.FcsRunConfig.NciisFlag = False
        ' dgp rev 2020/1/24 
        'ServerUserRunList = New FcsRunDataLocatorModel.FcsUserRunList(FcsRunUserConfig.RunInfoList)
        'AddHandler ServerUserRunList.RunScanEvent, AddressOf UserRunListServerScanEventHandler
        'AddHandler ServerUserRunList.RunScanDoneEvent, AddressOf UserRunListServerScanDoneEventHandler
        '' dgp rev 2020/1/14 fetching work
        'UploadView.ServerStatus = String.Format("Fetching Runs for {0}", UploadView.CurrentUser)
        'UploadView.Form.ReflectServerStatus()
        '' dgp rev 2020/1/13 scan for server runs (perhaps include nciis device)
        'ServerUserRunList.UserRunScanLaunch()

    End Sub
    Private Sub UploadViewRescanRunsEventHandler()

        LaunchUserScan()

    End Sub

    Private Sub SaveScannedRuns()

        'FcsRunUserConfig = New FcsRunConfigModel.FcsRunUserConfig(UploadView.CurrentUser)

        'FcsRunUserConfig.FcsRunSimpleList = New List(Of String)
        'If ServerUserRunList IsNot Nothing Then
        '    For Each item In ServerUserRunList.FcsUserRunInfoListSortable
        '        FcsRunUserConfig.FcsRunSimpleList.Add(item.FullRunPath)
        '    Next
        'End If

        'FcsRunUserConfig.SaveUserRunList()

    End Sub
    Private Sub UserRunListServerScanDoneEventHandler(cnt As Integer)

        UploadView.ServerStatus = "Done Scanning"
        UploadView.Form.ReflectServerStatus()
        UploadView.ServerStatus = String.Format("{0} runs found", cnt)
        UploadView.Form.ReflectServerStatus()
        SaveScannedRuns()

    End Sub

    Private Sub UserRunListServerScanEventHandler(txt As String)



    End Sub

    Private mMasterUpload = Nothing
    Public Property MasterUpload() As UploadModels.FCSUpload
        Get
            If mMasterUpload Is Nothing Then mMasterUpload = New UploadModels.FCSUpload
            Return mMasterUpload
        End Get
        Set(value As UploadModels.FCSUpload)
            mMasterUpload = value
        End Set
    End Property

    ' dgp xyzzy reserve selected
    Private Sub UploadViewReserveSelectEventHandler()

        If (UploadView.ReservedIndex = 0) Then Exit Sub

        ' dgp xyzzy check for run and update transfer path instance
        'If (FcsRunTrackerUser.FcsRunNameInfoList.RxxxxxList.Contains(UploadView.ReservedItem)) Then
        '    MsgBox(String.Format("Run {0} already exists", UploadView.ReservedItem))
        'End If

        MasterUpload.AssignRxxxxx(UploadView.ReservedItem)

        UploadView.AssignedRun = UploadView.ReservedItem
        FcsRunUserTracker.ReservedItem = UploadView.ReservedItem
        MasterUpload.ReservedPath = FcsRunUserTracker.ReservedPath

        UploadView.RunSetFlag = MasterUpload.RunSetFlag


        '        objUploadRun.Calc_Stage()
        UploadView.Form.ReflectAssignedRun()
        'UploadView.Form.Reflect_Status()
        UploadView.IsReady = UploadModels.LocalCache.CurStage = FcsTypeLibrary.FcsUploadTypes.Stage.Ready And UploadView.RunSetFlag
        UploadView.Form.ReflectTransferStatus()


    End Sub

    Private Sub UploadViewStoreEventHandler()

        If (MasterUpload.Store_Away()) Then UploadView.Form.Reflect_Status()

    End Sub

    Dim Auth As AuthResource

    Private Sub ValidationThread(ByVal info As Object)

        'Threading.Thread.Sleep(0)
        AddHandler AuthResource.Event_Authorize, AddressOf AuthHand
        Auth = New AuthResource("\\NCI-01855598.nih.gov\downloads")

    End Sub

    Private Sub SpawnAuth()

        Threading.ThreadPool.QueueUserWorkItem(AddressOf ValidationThread)
        'AuthThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ValidationThread))
        'AuthThread.Start()

    End Sub

    ' dgp rev 11/21/08 Status information in private member
    Private _AuthState As Boolean

    ' dgp rev 11/21/08 the delegated routine sets local status, then calls log routine
    Public Sub Change_Status(ByVal onoff As Boolean)

        _AuthState = onoff
        UploadView.Form.Reflect_Auth()

    End Sub

    Public Property AuthState() As Boolean
        Get
            Return _AuthState
        End Get
        Set(ByVal value As Boolean)
            _AuthState = value
            UploadView.Form.Reflect_Auth()
        End Set
    End Property

    Private Sub AuthHand(ByVal info As Object)

        Me.Change_Status(Not info)

    End Sub

    Private Sub ScanDone()


    End Sub
    Private Sub ScanDone(ByVal SomeString As String)


    End Sub

    ' dgp rev 10/7/2010 
    Private Sub FcsDivaDataViewLoadEventHandler()

        AddHandler UploadView.FcsScanEvent, AddressOf FcsDivaDataViewFcsScanEventHandler

        LoadRootInfo()

        If LocalFcsScan.ScanRequired Then
            ScanRoot()
        Else
            UploadView.FullPathList = LocalFcsScan.StoredPathList.PathList
            UploadView.Form.ReflectLocalRuns()
        End If

    End Sub

    Private mUserContext = Nothing
    Public Property UserContext() As DirectoryServices.AccountManagement.PrincipalContext
        Get
            Return mUserContext
        End Get
        Set(ByVal value As DirectoryServices.AccountManagement.PrincipalContext)
            mUserContext = value
        End Set
    End Property

    Private mADGroup = Nothing
    Public ReadOnly Property ADGroup() As FlowLabGroupLibrary.ActiveDirectoryGroup
        Get
            If mADGroup Is Nothing Then
                mADGroup = New FlowLabGroupLibrary.ActiveDirectoryGroup
                '                mADGroup.UserContext = UserContext
            End If
            Return mADGroup
        End Get
    End Property

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property


    ' dgp rev 2020/1/17 Modify the upload init to use the new FcsRunConfig environment
    ' dgp xyzzy upload
    Private Sub UploadViewLoadEventHandler()

        UploadView.Form.ReflectIsUploaded()

        UploadModels.LocalCache.ClearCache()
        MasterUpload = New UploadModels.FCSUpload
        ' dgp rev 8/17/2020
        '        FCSUpload.UploadRoot = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
        ' AddHandler MasterUpload.UploadEventHandler, AddressOf MasterUploadUploadEventHandler
        ' AddHandler MasterUpload.CurrentLocalCache.CacheDataFileEvent, AddressOf MasterUploadCacheDataFileEventHandler
        ' AddHandler MasterUpload.CurrentLocalCache.CacheDataDoneEvent, AddressOf MasterUploadCacheDataDoneEventHandler

        UploadView.AdminFlag = True

        UploadView.Title = SoftwarePackages.VerInfo.AssemblyFullInfo
        'HelperClasses.InstallInfo.Analytics()
        UploadView.ProtocolFlag = False
        UploadView.ReserveListFlag = False

        If (MasterUpload.CurrentRun IsNot Nothing) Then
            UploadModels.LocalCache.ClearCache()
            MasterUpload.FlagLock = False
        End If

        UploadView.EmailFlag = MasterUpload.EmailFlag
        '        SpawnAuth()

        ' dgp rev 8/17/2020
        Try

            UploadView.FlowUserPresistentList = FlowLabUserPresistence.FlowUserPresistentList
            UploadView.CurrentUser = ""
            UploadView.Form.ReflectNCIUsers()

            AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
            FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

        Catch ex As Exception

        End Try

        '        UploadView.UploadServerOn = MasterUpload.UploadServerOn
        UploadView.UploadServerOn = True
        '        UploadView.FcsUploadServer = UploadModels.FCSUpload.FcsUploadServer
        '        UploadView.Form.ReflectServer()

        UploadView.CacheUserExists = UploadModels.LocalCache.CacheUserExists
        UploadView.CacheUser = UploadModels.LocalCache.CacheUser

        UploadView.Form.ReflectAssignedUser()

        UploadView.Form.ReflectOnload()

        'FreeSpaceThread()

        'SoftwareHandler.AnalyzeTracker()

        AddHandler UploadView.FcsScanEvent, AddressOf FcsDivaDataViewFcsScanEventHandler
        AddHandler UploadView.ProtocolEvent, AddressOf UploadViewProtocolEventHandler

        LoadRootInfo()

        If LocalFcsScan.ScanRequired Then
            ScanRoot()
        Else
            UploadView.FullPathList = LocalFcsScan.StoredPathList.PathList
            UploadView.Form.ReflectLocalRuns()
        End If

    End Sub

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        FlowLabUserPresistence.LoadList(FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList)

        If UploadView.FlowUserPresistentList.Count = 0 Then
            UploadView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
            UploadView.Form.ReflectNCIUsers()
        End If

    End Sub

    Private Sub MasterUploadUploadEventHandler(Xname As String)

        UploadView.NewFile = Xname
        UploadView.Form.ReflectTransferStatus()

    End Sub

    Private Sub MasterUploadTransferProgressEventHandler(idx As Integer, total As Integer)

        TransferPresenter.TransferView.CurrentIndex = idx
        TransferPresenter.TransferView.CurrentTotal = total

        TransferPresenter.TransferView.Form.ReflectUploadProgress()

    End Sub

    Private Sub MasterUploadUploadDoneEvent(count As Integer, total As Integer)

        ' dgp xyzzy record into database instead
        'FcsRunTrackerUser.FcsRunUserConfig.FcsRunSimpleList.Add(MasterUpload.UploadTargetPath.UploadCurrentTargetPath)
        'FcsRunTrackerUser.FcsRunUserConfig.SaveUserRunList()

        If (MasterUpload.Successful_Upload) Then
            MasterUpload.CurrentRun = Nothing
            MsgBox("Successfully Uploaded " + CStr(count) + " out of " + CStr(total))
        Else

        End If

        TransferPresenter.TransferView.Form.ReflectNotBusy()

        SendEmail()
        MasterUpload.CheckNClear()
        MasterUpload = New UploadModels.FCSUpload

        ' dgp xyzzy remove handlers
        'AddHandler MasterUpload.CurrentLocalCache.CacheDataFileEvent, AddressOf MasterUploadCacheDataFileEventHandler
        'AddHandler MasterUpload.CurrentLocalCache.CacheDataDoneEvent, AddressOf MasterUploadCacheDataDoneEventHandler

        UploadView.Form.ResetSelect()

        ClearTransferView()

    End Sub

    Private mEmailRunInfo As NetworkingClasses.EMailClass
    Public Property EmailRunInfo() As NetworkingClasses.EMailClass
        Get
            Return mEmailRunInfo
        End Get
        Set(ByVal value As NetworkingClasses.EMailClass)
            mEmailRunInfo = value
        End Set
    End Property

    Sub SendEmail()

        EmailRunInfo = New NetworkingClasses.EMailClass(MasterUpload.AssignedUser)
        EmailRunInfo.SubjectText = String.Format("Data {0} Uploaded", UploadModels.LocalCache.CacheRun.Unique_Prefix)
        EmailRunInfo.RunName = UploadModels.LocalCache.CacheRun.Unique_Prefix

        ' dgp xyzzy add Isilon and Branch99 link
        '        EmailRunInfo.Isilon_Path = MasterUpload.UploadTargetPath.DatabaseLogPath
        EmailRunInfo.Branch99_Path = MasterUpload.UploadTargetPath.Branch99Path
        EmailRunInfo.Branch99_Alias = MasterUpload.UploadTargetPath.Branch99AliasPath
        EmailRunInfo.Isilon_Alias = MasterUpload.UploadTargetPath.IsilonAliasPath

        EmailRunInfo.CreateBody()
        EmailRunInfo.SendEmail()

    End Sub

    Private Sub ClearTransferView()

        TransferPresenter.TransferView.Form.CloseForm()
        '        mTransferView = New TransferPresenter.TransferView
        UploadView.Form.Reflect_Reserve()

    End Sub

    ' xyzzy

    Private mClearRunPresenter As ClearRunPresenter
    Public Property ClearRunPresenter() As ClearRunPresenter
        Get
            Return mClearRunPresenter
        End Get
        Set(ByVal value As ClearRunPresenter)
            mClearRunPresenter = value
        End Set
    End Property
    Private Sub UploadViewClearRunEventHandler()

        ClearRunPresenter = New ClearRunPresenter
        ClearRunPresenter.FcsRunUserTracker = FcsRunUserTracker
        '        ClearRunPresenter.CurrentUser = UploadView.CurrentUser
        ClearRunPresenter.FlowUserPresistentList = UploadView.FlowUserPresistentList
        ClearRunPresenter.OpenPresenter()

        If UploadView.UserSetFlag Then
            UploadViewNewUserEventHandler()
        Else
            UploadViewNoUserEventHandler()
        End If

        'FcsRunUserTracker.ProcessReserveList()
        'UploadView.ReserveList = FcsRunUserTracker.UnusedReserveList
        'UploadView.Form.Reflect_Reserve()

    End Sub


    Private mLocalFcsScan As UtilityHubClass.LocalFcsScan
    Public Property LocalFcsScan() As UtilityHubClass.LocalFcsScan
        Get
            Return mLocalFcsScan
        End Get
        Set(ByVal value As UtilityHubClass.LocalFcsScan)
            mLocalFcsScan = value
        End Set
    End Property

    Private Sub LoadRootInfo()

        LocalFcsScan = New UtilityHubClass.LocalFcsScan(UploadView.FcsRoot)

        AddHandler LocalFcsScan.ScanFileFoundEvent, AddressOf ScanFileFoundEventHandler
        AddHandler LocalFcsScan.ScanFolderFoundEvent, AddressOf ScanFolderFoundEventHandler
        AddHandler LocalFcsScan.ScanDoneEvent, AddressOf ScanDoneEventHandler
        AddHandler LocalFcsScan.ScanFoundEvent, AddressOf ScanFoundEventHandler
        AddHandler LocalFcsScan.ScanFullSpecFoundEvent, AddressOf ScanFullSpecFoundEventHandler
        AddHandler LocalFcsScan.ProgressEvent, AddressOf LocalFcsScanProgressEventHandler

    End Sub

    Private Sub LocalFcsScanProgressEventHandler(idx As Integer, tot As Integer)

        UploadView.CurrentIndex = idx
        UploadView.CurrentTotal = tot

        UploadView.Form.ReflectProgress()

    End Sub

    Private Sub ScanFoundEventHandler(folder As String, file As String)
        Throw New NotImplementedException
    End Sub

    Private Sub ScanFullSpecFoundEventHandler(path As String)

        UploadView.CurrentPath = path
        UploadView.Form.ReflectStatus()

    End Sub

    Private Sub ScanFileFoundEventHandler(file As String)
        Throw New NotImplementedException
    End Sub

    Private Sub ScanFolderFoundEventHandler(folder As String)
        Throw New NotImplementedException
    End Sub

    Private Sub ScanDoneEventHandler()

        UploadView.Form.ReflectProgressDone()

        UploadView.FullPathList = LocalFcsScan.ScannedPathList
        UploadView.Form.ReflectLocalRuns()

        LocalFcsScan.SaveFullPathList()

    End Sub

    Private Sub ScanRoot()

        ' remove the Xml file
        LocalFcsScan.ClearList()
        ' save the new value
        '        SettingsInfo.PutSetting("FcsRoot", UploadView.FcsRoot)
        ' refresh the display
        UploadView.Form.ReflectStatus()
        ' rescan
        LocalFcsScan.LaunchLocalScan()

    End Sub

    Private Sub FcsDivaDataViewFcsScanEventHandler()

        LoadRootInfo()

        ScanRoot()

    End Sub

    'Private mLocalFcsData As UploadModels.LocalFcsData
    'Public Property LocalFcsData() As UploadModels.LocalFcsData
    '    Get
    '        Return mLocalFcsData
    '    End Get
    '    Set(ByVal value As UploadModels.LocalFcsData)
    '        mLocalFcsData = value
    '    End Set
    'End Property

    Private mValidRunReady As Boolean = True
    Public ReadOnly Property ValidRunReady() As Boolean
        Get
            Return mValidRunReady
        End Get
    End Property

    Private mUploadCheck As UploadModels.UploadCheck
    Public Property UploadCheck() As UploadModels.UploadCheck
        Get
            Return mUploadCheck
        End Get
        Set(ByVal value As UploadModels.UploadCheck)
            mUploadCheck = value
        End Set
    End Property
    ' dgp xyzzy upload
    Private Sub UploadViewNewDataEventHandler()


        UploadView.WaitingFlag = True
        mValidRunReady = True
        UploadView.Form.ReflectWaiting()
        UploadView.Prev_Path = UploadView.NewDataPath

        MasterUpload.CurrentLocalCache = New UploadModels.LocalCache(UploadView.NewDataPath)
        MasterUpload.CurrentLocalCache.CacheData()

        UploadCheck = New UploadModels.UploadCheck(UploadModels.LocalCache.CacheDataPath)
        AddHandler UploadCheck.SynchTransferStatusEvent, AddressOf UploadCheckSynchTransferStatusEventHandler
        AddHandler UploadCheck.SynchTransferDoneEvent, AddressOf UploadCheckSynchTransferDoneEventHandler
        ' xyzzy working on scan event

        UploadView.IsUploaded = False
        If UploadCheck.IsUploaded Then
            UploadView.IsUploaded = True
            Dim info = UploadCheck.ChecksumInfoList
        End If
        UploadView.Form.ReflectIsUploaded

        If Not UploadModels.LocalCache.CacheRun.FcsRunVersion.Contains("2") Then If MsgBox("Fcs Run is not version 2.0", MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then mValidRunReady = False

        If ValidRunReady Then
            UploadView.Unique_Prefix = UploadModels.LocalCache.CacheRun.Unique_Prefix
            UploadView.FormFCSRun = UploadModels.LocalCache.CacheRun.Unique_Prefix
            MasterUpload.UploadTargetPath.AssignUniqueDataName(UploadModels.LocalCache.CacheRun.Unique_Prefix)
            UploadView.Form.Reflect_Run()

            UploadView.Form.Reflect_Status()

            UploadView.WaitingFlag = False
            UploadView.Form.ReflectWaiting()

            RenameForm()

            UploadView.Valid_Run = MasterUpload.CurrentRun.Valid_Run
            UploadView.Form.Reflect_Run()

            If UploadModels.LocalCache.CacheUserExists Then
                ProtocolForm()
                UploadView.Form.Reflect_Protocol()
            End If

            UploadView.Form.ReflectProtocolButton()
        End If

        UploadView.IsReady = UploadModels.LocalCache.CurStage = FcsTypeLibrary.FcsUploadTypes.Stage.Ready And UploadView.RunSetFlag
        UploadView.Form.ReflectTransferStatus()

    End Sub

    Private Sub UploadCheckSynchTransferDoneEventHandler(flag As Boolean)

        SynchRunsView.Status = String.Format("Synch Done")
        SynchRunsView.Form.ReflectStatus()

        SynchRunsViewSelectServerPathEventHandler()

    End Sub

    Private Sub UploadCheckSynchTransferStatusEventHandler(file As String)

        SynchRunsView.Status = String.Format("{0}", file)
        SynchRunsView.Form.ReflectStatus()

    End Sub

    'Private mCurrentRun As UploadModels.FCSRun
    'Public Property CurrentRun() As UploadModels.FCSRun
    '    Get
    '        Return mCurrentRun
    '    End Get
    '    Set(ByVal value As UploadModels.FCSRun)
    '        mCurrentRun = value
    '    End Set
    'End Property

    Private mCheckRun As UploadModels.FcsCompareRunsByChecksum
    Public Property CheckRun() As UploadModels.FcsCompareRunsByChecksum
        Get
            Return mCheckRun
        End Get
        Set(ByVal value As UploadModels.FcsCompareRunsByChecksum)
            mCheckRun = value
        End Set
    End Property

    Private mFormFCSTable = Nothing
    Public Property FormFCSTable() As UploadModels.FCSTable
        Get
            Return mFormFCSTable
        End Get
        Set(ByVal value As UploadModels.FCSTable)
            mFormFCSTable = value
        End Set
    End Property

    Private mRunProtocolView = Nothing
    Public Property RunProtocolView() As UploadViews.RunProtocolView
        Get
            If mRunProtocolView Is Nothing Then mRunProtocolView = New UploadViews.RunProtocolView
            Return mRunProtocolView
        End Get
        Set(value As UploadViews.RunProtocolView)
            mRunProtocolView = value
        End Set
    End Property

    Private mActiveDirectoryGroup = Nothing
    Public ReadOnly Property ActiveDirectoryGroup() As FlowLabGroupLibrary.ActiveDirectoryGroup
        Get
            If mActiveDirectoryGroup Is Nothing Then mActiveDirectoryGroup = New FlowLabGroupLibrary.ActiveDirectoryGroup
            Return mActiveDirectoryGroup
        End Get
    End Property

    Private mFcsProtocolConfig = Nothing
    Public Property FcsProtocolConfig() As FcsProtocolLibrary.FcsProtocolConfig
        Get
            If mFcsProtocolConfig Is Nothing Then mFcsProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(MasterUpload.AssignedUser)
            Return mFcsProtocolConfig
        End Get
        Set(ByVal value As FcsProtocolLibrary.FcsProtocolConfig)
            mFcsProtocolConfig = value
        End Set
    End Property

    Private Sub OpenRunProtocol()

        AddHandler RunProtocolView.LoadEvent, AddressOf RunProtocolViewLoadEventHandler
        AddHandler RunProtocolView.SelectUserEvent, AddressOf RunProtocolViewSelectUserEventHandler
        AddHandler RunProtocolView.SelectProtocolEvent, AddressOf RunProtocolViewSelectProtocolEventHandler
        AddHandler RunProtocolView.EditProtocolEvent, AddressOf RunProtocolViewEditProtocolEventHandler

        RunProtocolView.FlowLabMembershipList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipList
        RunProtocolView.ProtocolFileList = FcsProtocolConfig.DynProtocolList
        If Not FcsProtocolConfig.DynProtocolList.Count = 0 Then
            'RunProtocolView.FormFCSProtocol = New FCSTable(System.IO.Path.Combine(FcsProtocolConfig.ServerProtocol.NewProtocolPath, RunProtocolView.SelectedProtocol + ".xml"))
            RunProtocolView.OpenForm()
        End If

        UploadView.MergedFlag = RunProtocolView.MergeFlag
        UploadView.ProtocolName = RunProtocolView.SelectedProtocol
        UploadView.Form.ReflectMergeFlag()

    End Sub

    Private Function AssignProtocol() As Boolean

        AssignProtocol = False
        RunProtocolView.FormFCSProtocol = New UploadModels.FCSTable(System.IO.Path.Combine(FcsProtocolConfig.ServerProtocol.SelectedProtocolPath, RunProtocolView.SelectedProtocol + ".xml"))

        'cmdMerge.Enabled = (CurRun.FCS_cnt = objFCSTable.Tubes)
        If RunProtocolView.FormFCSRun IsNot Nothing Then
            RunProtocolView.Form.RebuildProtocol()
            RunProtocolView.Form.ReflectMergeActive()
            RunProtocolView.MatchLabel = RunProtocolView.FormFCSProtocol.ProKeys.Count.ToString + " match(es)"
            RunProtocolView.ProtocolCount = RunProtocolView.FormFCSProtocol.Tubes.ToString + " Protocol Tubes "
            RunProtocolView.Form.ReflectMatches()
            If RunProtocolView.FormFCSRun IsNot Nothing Then
                RunProtocolView.FormFCSRun.Protocol = RunProtocolView.FormFCSProtocol
                RunProtocolView.FormFCSRun.IncorporateProtocol()
                AssignProtocol = True
            End If
        End If

    End Function


    Private Sub RunProtocolViewSelectProtocolEventHandler()

        RunProtocolView.ProtocolFlag = AssignProtocol()
        RunProtocolView.Form.ReflectProtocol()

    End Sub

    Private Function ProtocolScan() As Boolean

        ProtocolScan = False
        RunProtocolView.CurFilename = RunProtocolView.CurrentUser + "_" + RunProtocolView.CurrentDate
        RunProtocolView.TablesFlag = False
        RunProtocolView.SelectedProtocol = RunProtocolView.CurFilename

    End Function

    ' dgp xyzzy protocol merge
    Private Sub RunProtocolViewSelectUserEventHandler()

        FcsProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(RunProtocolView.CurrentUser)

        ProtocolScan()

        RunProtocolView.ProtocolFileList = FcsProtocolConfig.DynProtocolList
        RunProtocolView.Form.ReflectProtocolFileList()

    End Sub

    Private Sub RunProtocolViewLoadEventHandler()



    End Sub

    ' dgp rev 6/10/09 Protocol Form
    Public Sub ProtocolForm()

        ' edit the protocol
        RunProtocolView = New UploadViews.RunProtocolView
        RunProtocolView.CurrentUser = UploadModels.LocalCache.CacheUser

        If MasterUpload.CurrentRun IsNot Nothing Then
            RunProtocolView.Valid_Run = MasterUpload.CurrentRun.Valid_Run
            If RunProtocolView.Valid_Run Then RunProtocolView.FormFCSRun = MasterUpload.CurrentRun
        End If
        If FormFCSTable IsNot Nothing Then RunProtocolView.FormFCSProtocol = FormFCSTable

        '        insProtocol.ShowDialog()
        OpenRunProtocol()
        If RunProtocolView.FormFCSProtocol IsNot Nothing Then FormFCSTable = RunProtocolView.FormFCSProtocol
        If RunProtocolView.FormFCSRun IsNot Nothing Then MasterUpload.CurrentRun = RunProtocolView.FormFCSRun

    End Sub


    ' dgp rev 6/3/09 Rename form
    Public Sub RenameForm()

        If (UploadModels.LocalCache.CacheDataExists) Then
            Dim objRename As New UploadViews.frmRename
            objRename.objRenameRun = UploadModels.LocalCache.CacheRun
            objRename.ShowDialog()
            MasterUpload.CurrentRun = New UploadModels.FCSRun(UploadModels.LocalCache.CacheDataPath)
        End If

    End Sub

    Private mReportView = Nothing
    Public Property ReportView() As UploadViews.ReportView
        Get
            If mReportView Is Nothing Then mReportView = New UploadViews.ReportView
            Return mReportView
        End Get
        Set(value As UploadViews.ReportView)
            mReportView = value
        End Set
    End Property

    Private Sub RunReport()

        ReportView.RunOrder = LocalFcsScan.StoredPathList.PathList.Cast(Of List(Of String))
        If UploadModels.LocalCache.CacheDataExists Then
            ReportView.Form.Report_Run = New UploadModels.FCSRun(UploadModels.LocalCache.CacheDataPath)
        Else
            ReportView.Form.Report_Run = MasterUpload.CurrentRun
        End If
        ReportView.OpenForm()

    End Sub

    ' dgp xyzzy select user 
    Private Sub UserSelection(name As String)

        UploadModels.LocalCache.ProcessNewUser(name)
        'AddHandler MasterUpload.CurrentLocalCache.CacheDataFileEvent, AddressOf MasterUploadCacheDataFileEventHandler
        'AddHandler MasterUpload.CurrentLocalCache.CacheDataDoneEvent, AddressOf MasterUploadCacheDataDoneEventHandler

        MasterUpload.CurrentRun = New UploadModels.FCSRun(UploadModels.LocalCache.CacheUserPath)
        MasterUpload.AssignUser(UploadView.CurrentUser)
        UploadView.AssignedUser = UploadView.CurrentUser
        UploadView.UserSetFlag = True

        UploadView.ReserveList = FcsRunUserTracker.UnusedReserveList

        ' dgp xyzzy todays runs
        MasterUpload.UploadUserPaths = New UploadDatabase.UploadUserPaths(name)
        UploadView.TodaysRuns = MasterUpload.UploadUserPaths.OrmUploadUser.RecentUserRuns
        UploadView.Form.ReflectTodaysRuns()

        ' dgp rev 5/28/09 if data has been set, then assign user and prompt for renaming
        If (Not MasterUpload.CurrentRun Is Nothing) Then
            MasterUpload.CurrentRun.NCIUser = UploadModels.LocalCache.CacheUser
        End If

        If UploadModels.LocalCache.CacheDataExists Then ProtocolForm()

        UploadView.Form.Reflect_Reserve()

        UploadView.Form.Reflect_Status()

        UploadView.Form.Reflect_Protocol()

    End Sub

    Private mLaunchScanFlag As Boolean
    Public Property LaunchScanFlag() As Boolean
        Get
            Return mLaunchScanFlag
        End Get
        Set(ByVal value As Boolean)
            mLaunchScanFlag = value
        End Set
    End Property

    Private mLastRunName As String
    Public Property LastRunName() As String
        Get
            Return mLastRunName
        End Get
        Set(ByVal value As String)
            mLastRunName = value
        End Set
    End Property

    Private mLastNum As Integer
    Public Property LastNum() As Integer
        Get
            Return mLastNum
        End Get
        Set(ByVal value As Integer)
            mLastNum = value
        End Set
    End Property

    Public ReadOnly Property LastRxxxxx() As String
        Get
            Return String.Format("R{0:D5}", LastNum)
        End Get
    End Property

    Private Sub LoadFcsRunList()

        'Dim LastRunName = FcsRunTrackerUser.FcsRunNameInfoList.FcsRunOriginalList(FcsRunTrackerUser.FcsRunNameInfoList.FcsRunOriginalList.Count - 1)
        'Dim LastRxxxxx = FcsRunTrackerUser.FcsRunNameInfoList.RxxxxxList(FcsRunTrackerUser.FcsRunNameInfoList.RxxxxxList.Count - 1)
        LastRunName = FcsRunUserTracker.LastRun
        LastNum = FcsRunUserTracker.LastNum
        UploadView.ServerStatus = String.Format("Last Uploaded Run {0}", LastRxxxxx)
        UploadView.Form.ReflectServerStatus()
        UploadView.ServerStatus = String.Format("{0}", LastRunName)
        UploadView.Form.ReflectServerStatus()

    End Sub


    ' dgp xyzzy the run tracker to use
    Private mFcsRunUserTracker As RunTrackerModel.FcsRunUserTracker
    Public Property FcsRunUserTracker() As RunTrackerModel.FcsRunUserTracker
        Get
            Return mFcsRunUserTracker
        End Get
        Set(ByVal value As RunTrackerModel.FcsRunUserTracker)
            mFcsRunUserTracker = value
        End Set
    End Property

    Private mFcsRunUserScanDBUpdate As RunTrackerModel.FcsRunUserScanDBUpdate
    Public Property FcsRunUserScanDBUpdate() As RunTrackerModel.FcsRunUserScanDBUpdate
        Get
            Return mFcsRunUserScanDBUpdate
        End Get
        Set(ByVal value As RunTrackerModel.FcsRunUserScanDBUpdate)
            mFcsRunUserScanDBUpdate = value
        End Set
    End Property

    Private Sub UploadViewNewUserEventHandler()

        FcsRunUserScanDBUpdate = New RunTrackerModel.FcsRunUserScanDBUpdate(UploadView.CurrentUser)

        FcsRunUserTracker = New RunTrackerModel.FcsRunUserTracker(UploadView.CurrentUser, FcsRunUserScanDBUpdate.DBUserFcsRunPathList)

        Dim info = FcsRunUserTracker.LastRun

        LoadFcsRunList()
        UserSelection(UploadView.CurrentUser)
        UploadView.ClearFlag = True
        UploadView.Form.ReflectClear()
        UploadView.Form.ReflectAssignedUser()
        If LaunchScanFlag Then LaunchUserScan()

    End Sub

    ' dgp xyzzy upload
    Private Sub UploadViewNoUserEventHandler()

        UploadModels.LocalCache.ClearCache()
        UploadView.UserSetFlag = False
        UploadView.Form.Reflect_Run()

    End Sub

    Private mProtocolEditorPresenter As ProtocolEditorPresenter.ProtocolEditorPresenter
    Public Property ProtocolEditorPresenter() As ProtocolEditorPresenter.ProtocolEditorPresenter
        Get
            Return mProtocolEditorPresenter
        End Get
        Set(value As ProtocolEditorPresenter.ProtocolEditorPresenter)
            mProtocolEditorPresenter = value
        End Set
    End Property

    Private Sub UploadViewProtocolEventHandler()

        ProtocolEditorPresenter = New ProtocolEditorPresenter.ProtocolEditorPresenter
        ProtocolEditorPresenter.CurrentUser = UploadView.CurrentUser
        ProtocolEditorPresenter.ProtocolEditorView.CacheDataExists = UploadModels.LocalCache.CacheDataExists

        ProtocolEditorPresenter.OpenPresenter()

        UploadView.Form.Reflect_Protocol()

    End Sub

    Private Sub MasterUploadCacheDataFileEventHandler(idx As Integer, total As Integer)

        UploadView.CurrentIndex = idx
        UploadView.CurrentTotal = total

        UploadView.Form.ReflectProgress()

    End Sub

    Private Sub MasterUploadCacheDataDoneEventHandler(total As Integer)

        UploadView.CurrentTotal = total
        UploadView.Form.ReflectProgressDone()

    End Sub

    Private Sub UploadViewReportEventHandler()

        RunReport()

    End Sub


    Public Sub UploadDone()

        PostUploadReporting = New UploadModels.PostFCSUploadReporting(MasterUpload.AssignedUser)
        AddHandler PostUploadReporting.VerificationThreadDoneEvent, AddressOf PostUploadReportingVerificationThreadDoneEventHandler
        PostUploadReporting.LocalPath = UploadModels.LocalCache.CacheUserPath
        '        PostUploadReporting.LocalPath = MasterUpload.UploadTargetPath.UploadCurrentTargetPath
        PostUploadReporting.LaunchVerification()

    End Sub

    Private Sub PostUploadReportingVerificationThreadDoneEventHandler()



    End Sub

    Private Sub TransferViewProtocolEditorEventHandler()
    End Sub

    Private Sub UploadViewManagementEventHandler()

        TriggerManagementEvent()

    End Sub

    Private Sub RunProtocolViewEditProtocolEventHandler()


        ProtocolEditorPresenter.OpenPresenter()
        UploadView.Form.Reflect_Protocol()

    End Sub

End Class
