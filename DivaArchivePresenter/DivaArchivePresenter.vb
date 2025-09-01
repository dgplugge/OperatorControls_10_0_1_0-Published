Imports System.Threading

Public Class DivaArchivePresenter

    Private mDivaArchiveView = Nothing
    Public Property DivaArchiveView() As DivaArchiveView.DivaArchiveView
        Get
            If mDivaArchiveView Is Nothing Then mDivaArchiveView = New DivaArchiveView.DivaArchiveView
            Return mDivaArchiveView
        End Get
        Set(value As DivaArchiveView.DivaArchiveView)
            mDivaArchiveView = value
        End Set
    End Property

    Private mLocalDatSettingView = Nothing
    Public ReadOnly Property LocalDatSettingView() As DivaArchiveView.LocalDataSettingView
        Get
            If mLocalDatSettingView Is Nothing Then mLocalDatSettingView = New DivaArchiveView.LocalDataSettingView
            Return mLocalDatSettingView
        End Get
    End Property

    Public Sub OpenPresenter()

        DivaArchiveView = New DivaArchiveView.DivaArchiveView

        AddHandler DivaArchiveView.LoadEvent, AddressOf DivaArchiveViewLoadEventHandler
        AddHandler DivaArchiveView.SettingsEvent, AddressOf DivaArchiveViewSettingsEventHandler
        AddHandler DivaArchiveView.CloseEvent, AddressOf DivaArchiveViewCloseEventHandler
        AddHandler DivaArchiveView.RestoreEvent, AddressOf DivaArchiveViewRestoreEventHandler
        AddHandler DivaArchiveView.DivaDVDEvent, AddressOf DivaArchiveViewDivaDVDEventHandler
        AddHandler DivaArchiveView.AssignUserEvent, AddressOf DivaArchiveViewAssignUserEventHandler
        AddHandler DivaArchiveView.ScanEvent, AddressOf DivaArchiveViewScanEventHandler
        AddHandler DivaArchiveView.ArchiveEvent, AddressOf DivaArchiveViewArchiveEventHandler
        AddHandler DivaArchiveView.CleanupEvent, AddressOf DivaArchiveViewCleanupEventHandler
        AddHandler DivaArchiveView.SelectionChangeEvent, AddressOf DivaArchiveViewSelectionChangeEventHandler
        AddHandler DivaArchiveView.DeleteServerCopyEvent, AddressOf DivaArchiveViewDeleteServerCopyEventHandler
        AddHandler DivaArchiveView.OperatorEvent, AddressOf DivaArchiveViewOperatorEventHandler
        AddHandler DivaArchiveView.ExperimentChangeEvent, AddressOf DivaArchiveViewExperimentChangeEventHandler
        AddHandler DivaArchiveView.RescanLocalEvent, AddressOf DivaArchiveViewRescanLocalEventHandler
        '        AddHandler DivaArchiveView.Form.Disposed, AddressOf DivaArchiveViewFormCloseEventHandler
        AddHandler DivaArchiveView.FormGotoServerEvent, AddressOf DivaArchiveViewGotoServerEventHandler
        AddHandler DivaArchiveView.ManagementEvent, AddressOf DivaArchiveViewManagementEventHandler
        AddHandler DivaArchiveView.ModifyEvent, AddressOf DivaArchiveViewModifyEventHandler

        AddHandler LocalDatSettingView.LoadEvent, AddressOf LocalDatSettingViewLoadEventHandler

        DivaArchiveView.AssemblyVersion = String.Format("Diva Archive {0}", HelperClasses.VerInfo.AssemblyVersion())
        HelperClasses.UnhandledExceptionManager.AddHandler()
        HelperClasses.UnhandledExceptionManager.AppVersion = HelperClasses.VerInfo.AssemblyVersion

        If Not System.IO.Directory.Exists(LocalConfigModel.DivaConfig.DivaRoot) Then
            DivaArchiveView.CurrentDivaSourceRoot = LocalConfigModel.DivaConfig.DivaRoot
            LocalDatSettingView.OpenForm()
            If System.IO.Directory.Exists(LocalDatSettingView.CurrentRoot) Then
                LocalConfigModel.DivaConfig.DivaRoot = LocalDatSettingView.CurrentRoot
            End If
        End If
        DivaArchiveView.CurrentDivaSourceRoot = LocalConfigModel.DivaConfig.DivaRoot
        DivaArchiveView.Status = DivaArchiveView.CurrentDivaSourceRoot

        If System.IO.Directory.Exists(DivaArchiveView.CurrentDivaSourceRoot) Then DivaArchiveView.OpenForm()

    End Sub

    Private mModifyExperView = Nothing
    Public ReadOnly Property ModifyExperView() As DivaArchiveView.ModifyExperView
        Get
            If mModifyExperView Is Nothing Then mModifyExperView = New DivaArchiveView.ModifyExperView
            Return mModifyExperView
        End Get
    End Property

    Private mCurrentModExper As DivaXmlModel.DivaInfo
    Public Property CurrentModExper() As DivaXmlModel.DivaInfo
        Get
            Return mCurrentModExper
        End Get
        Set(ByVal value As DivaXmlModel.DivaInfo)
            mCurrentModExper = value
        End Set
    End Property

    Private Function ParseRunNum(runstr As String) As Integer

        ParseRunNum = 0
        Try
            If runstr.Substring(0, 1).ToLower = "r" Then
                Dim runnum = 0
                If Long.TryParse(runstr.Substring(1, runstr.Length - 1), runnum) Then
                    ParseRunNum = runnum
                End If
            End If

        Catch ex As Exception

        End Try

    End Function

    Private Sub DivaArchiveViewModifyEventHandler()

        If DivaArchiveView.CurrentExperIndex = -1 Then Exit Sub
        ModifyExperView.ExperPath = DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).LocalPath
        CurrentModExper = New DivaXmlModel.DivaInfo(ModifyExperView.ExperPath)

        ModifyExperView.RunNum = ParseRunNum(CurrentModExper.Rxxxxx)

        ModifyExperView.OpenForm()

        If Not CurrentModExper.Rxxxxx = ModifyExperView.Rxxxxx Then
            MsgBox(String.Format("Change run to {0}", ModifyExperView.Rxxxxx))
        End If

    End Sub

    Public Sub DivaArchivePresenterManagementEventHandler()



    End Sub


    Private Sub LocalDatSettingViewLoadEventHandler()



    End Sub

    Public Event ManagementEvent()
    Public Sub TriggerManagementEvent()

        RaiseEvent ManagementEvent()

    End Sub

    Private mDivaRestorePackage = Nothing
    Public Property DivaRestorePackage() As SoftwarePackages.DivaRestorePackage
        Get
            If mDivaRestorePackage Is Nothing Then mDivaRestorePackage = New SoftwarePackages.DivaRestorePackage
            Return mDivaRestorePackage
        End Get
        Set(ByVal value As SoftwarePackages.DivaRestorePackage)
            mDivaRestorePackage = value
        End Set
    End Property

    'Private mRestorePresenter = Nothing
    'Public ReadOnly Property RestorePresenter() As RestorePresenter
    '    Get
    '        If mRestorePresenter Is Nothing Then mRestorePresenter = New RestorePresenter
    '        Return mRestorePresenter
    '    End Get
    'End Property

    'Private Sub RestoreOptionsII()

    '    If Not DivaRestorePackage.UpdateProcess() Then

    '        RestorePresenter.OpenRestoreForm()

    '    End If

    'End Sub

    Private mFormApplicationName = "SearchDivaDatabase"
    Public ReadOnly Property FormApplicationName() As String
        Get
            Return mFormApplicationName
        End Get
    End Property

    Private mDivaArchiveModel As DivaArchiveModel.DivaArchiveModel
    Public Property DivaArchiveModel() As DivaArchiveModel.DivaArchiveModel
        Get
            Return mDivaArchiveModel
        End Get
        Set(ByVal value As DivaArchiveModel.DivaArchiveModel)
            mDivaArchiveModel = value
        End Set
    End Property

    Private mCurrentUser As String = Environment.UserName
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Delegate Sub ArchiveEventHandler(ByVal Status As Boolean)
    Public Shared Event ArchiveDoneEvent As ArchiveEventHandler

    Private mAllArchivesSuccessList As ArrayList
    Public ReadOnly Property AllArchivesSuccessList() As ArrayList
        Get
            Return mAllArchivesSuccessList
        End Get
    End Property

    Private mLocalArchivedPathList As ArrayList
    Public ReadOnly Property LocalArchivedPathList() As ArrayList
        Get
            Return mLocalArchivedPathList
        End Get
    End Property

    Private mServerArchivedPathList As ArrayList
    Public ReadOnly Property ServerArchivedPathList() As ArrayList
        Get
            Return mServerArchivedPathList
        End Get
    End Property


    'Private Sub ArchiveThread()

    '    DivaArchiveView.Form.ReflectArchiveBegin(DivaArchiveView.TransferMax)
    '    If (DivaServerTransfer.ArchiveExper()) Then
    '        DivaServerTransfer.TransExper.MoveExper()
    '        MsgBox("Successful archive", MsgBoxStyle.Information)
    '        RaiseEvent ArchiveDoneEvent(True)
    '    Else
    '        MsgBox("Archive unsuccessful", MsgBoxStyle.Information)
    '        RaiseEvent ArchiveDoneEvent(False)
    '    End If
    '    DivaArchiveView.ArchiveLog = DivaServerTransfer.ArchiveLog
    '    DivaArchiveView.Form.ReflectArchiveLog()
    '    DivaArchiveView.ArchiveLog = DivaServerTransfer.TransExper.TransferStatusLog
    '    DivaArchiveView.Form.ReflectArchiveLog()

    'End Sub

    Private mDivaLocalScan As DivaLocalModel.DivaLocalScan
    Public Property DivaLocalScan() As DivaLocalModel.DivaLocalScan
        Get
            Return mDivaLocalScan
        End Get
        Set(ByVal value As DivaLocalModel.DivaLocalScan)
            mDivaLocalScan = value
        End Set
    End Property

    Private mDivaLocalValidate As DivaLocalModel.DivaLocalValidate
    Public Property DivaLocalValidate() As DivaLocalModel.DivaLocalValidate
        Get
            Return mDivaLocalValidate
        End Get
        Set(ByVal value As DivaLocalModel.DivaLocalValidate)
            mDivaLocalValidate = value
        End Set
    End Property

    ' dgp rev 8/31/2010 
    Public Sub ScanThread()

        DivaArchiveView.BusyFlag = True
        DivaArchiveView.Form.ReflectBusy()
        DivaArchiveView.Form.ReflectExperListClear()
        DivaLocalScan = New DivaLocalModel.DivaLocalScan(DivaArchiveView.CurrentDivaSourceRoot)
        DivaLocalScan.AllDaysFlag = DivaArchiveView.AllDaysFlag
        DivaLocalScan.DaysBack = DivaArchiveView.DaysBack
        AddHandler DivaLocalScan.FcsXmlFound, AddressOf DivaLocalScanFcsXmlFoundEventHandler
        AddHandler DivaLocalScan.ScanDoneEvent, AddressOf DivaLocalScanDoneEventHandler

        DivaLocalScan.LaunchScanThread()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanFcsXmlFoundEventHandler(path As String)

        DivaArchiveView.Status = String.Format("FcsXml {0}", path)
        DivaArchiveView.Form.ReflectStatus()

    End Sub


    Private Sub DivaLocalScanFcsXmlFoundEventHandler(idx As Integer)

        DivaArchiveView.Status = String.Format("FcsXml {0}", DivaLocalScan.FcsXmlList(idx))
        DivaArchiveView.Form.ReflectStatus()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanValidDivaFoundEventHandler(idx As Integer)

        DivaArchiveView.Status = DivaLocalScan.FullDivaList(idx)
        DivaArchiveView.Form.ReflectNewExper()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanArchivedDivaFoundEventHandler(idx As Integer)

        DivaArchiveView.Status = String.Format("Archived {0}", DivaLocalValidate.ArchivedList(idx))
        DivaArchiveView.Form.ReflectList()

    End Sub

    Private mDivaLocalInfo = Nothing
    Public ReadOnly Property DivaLocalInfo() As DivaLocalModel.DivaLocalInfo
        Get
            If mDivaLocalInfo Is Nothing Then mDivaLocalInfo = New DivaLocalModel.DivaLocalInfo
            Return mDivaLocalInfo
        End Get
    End Property

    ' xyzzy scan handler
    Private Sub DivaLocalScanDoneEventHandler()

        DivaArchiveView.Status = String.Format("Done - {0} Scanned", DivaLocalScan.FcsXmlList.Count)
        DivaArchiveView.Form.ReflectStatus()

        If DivaLocalScan.FcsXmlList.Count = 0 Then Exit Sub

        DivaLocalInfo.FullScanList = DivaLocalScan.FcsXmlList
        DivaLocalInfo.ProcessDivaList()

        If DivaLocalInfo.ErrorFlag Then
            DivaArchiveView.Status = String.Format("{0}", DivaLocalInfo.ErrorMessage)
            DivaArchiveView.Form.ReflectStatus()
        End If

        Dim info = DivaLocalInfo.ArchivedList
        Dim info2 = DivaLocalInfo.UnArchivedList

        DivaArchiveView.Status = String.Format("Done - {0} Unarchived", DivaLocalInfo.UnArchivedList.Count)
        DivaArchiveView.Form.ReflectStatus()
        DivaArchiveView.BusyFlag = False
        DivaArchiveView.Form.ReflectBusy()

        DivaArchiveView.OneOrMoreFlag = False
        For Each item In DivaLocalInfo.UnArchivedList
            AppendDisplayList(item)
        Next
        DivaArchiveView.Form.ReflectUnarchived()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanUnArchivedDivaFoundEventHandler(idx As Integer)

        DivaArchiveView.Status = String.Format("Unarchived {0}", DivaLocalValidate.UnArchivedList(idx))
        DivaArchiveView.Form.ReflectList()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanDisplayedDivaEventHandler(path As String)

        AppendDisplayList(path)

        DivaArchiveView.Form.ReflectExperItems()

    End Sub

    ' xyzzy scan handler
    Private Sub DivaLocalScanArchivedServerPathEventHandler(idx As Integer)

        DivaArchiveView.Status = String.Format("Server {0}", DivaLocalValidate.ServerPathList(idx))
        DivaArchiveView.Form.ReflectList()

    End Sub

    ' dgp rev 10/14/2010 Archive is finished
    Public Sub ArchiveDoneEventHandler(ByVal status As Boolean)

        If DivaArchiveView.ArchiveAllFlag Then

            For idx = 0 To LocalArchivedPathList.Count - 1

                Dim local = LocalArchivedPathList(idx)
                Dim server = ServerArchivedPathList(idx)

            Next

            DivaArchiveView.CurrentExperIndex = -1
            RefreshSelectedInfo()

            'Else

            '    Dim local = DivaArchiveView.PathList(DivaArchiveView.CurrentExperIndex)
            '    Dim server = DivaServerTransfer.TransExper.CurrentFullServerUploadTarget()

        End If

        DivaArchiveView.BusyFlag = False
        DivaArchiveView.Form.ReflectBusy()

    End Sub

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        DivaArchiveView.FlowUserPresistentList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        '        FlowLabUserPresistence.LoadList(DivaArchiveView.FlowUserPresistentList)
        DivaArchiveView.Form.ReflectNCIUsers()

    End Sub

    Private Sub DivaArchiveViewLoadEventHandler()

        DivaArchiveView.DivaInfoList = New List(Of DivaXmlModel.DivaInfo)

        DivaArchiveView.FlowUserPresistentList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        DivaArchiveView.Form.ReflectNCIUsers()

        AddHandler ArchiveDoneEvent, AddressOf ArchiveDoneEventHandler

        DivaArchiveModel = New DivaArchiveModel.DivaArchiveModel(CurrentUser)

        ScanThread()

        If SoftwarePackages.SoftwareInfo.CheckHelp() Then
            MsgBox(SoftwarePackages.SoftwareInfo.NewHelp, MsgBoxStyle.Information)
        End If

    End Sub

    Private mSelectProtocol = Nothing
    Public ReadOnly Property SelectProtocol() As DivaArchiveView.SelectProtocolView
        Get
            If mSelectProtocol Is Nothing Then mSelectProtocol = New DivaArchiveView.SelectProtocolView
            Return mSelectProtocol
        End Get
    End Property


    Private Sub DivaArchiveViewGotoServerEventHandler()


    End Sub




    ' dgp rev 3/23/2011 Scan of freespace done
    Private Sub ScanDone(ByVal SomeString As String)

    End Sub

    Private Sub DivaArchiveViewRestoreEventHandler()

        ' dgp rev 7/31/2020
        '        RestoreOptionsII()

    End Sub

    Private Sub DivaArchiveViewScanEventHandler()

        ScanThread()

    End Sub

    Private mDivaServerTransfer As DivaArchiveModel.DivaLocalToServerTransfer
    Public Property DivaServerTransfer() As DivaArchiveModel.DivaLocalToServerTransfer
        Get
            Return mDivaServerTransfer
        End Get
        Set(ByVal value As DivaArchiveModel.DivaLocalToServerTransfer)
            mDivaServerTransfer = value
        End Set
    End Property

    Private mDivaArchiveThread As DivaArchiveModel.DivaArchiveThread
    Public Property DivaArchiveThread() As DivaArchiveModel.DivaArchiveThread
        Get
            Return mDivaArchiveThread
        End Get
        Set(ByVal value As DivaArchiveModel.DivaArchiveThread)
            mDivaArchiveThread = value
        End Set
    End Property

    Private mDivaLocalArchiveToServers As DivaArchiveModel.DivaLocalArchiveToServers
    Public Property DivaLocalArchiveToServers() As DivaArchiveModel.DivaLocalArchiveToServers
        Get
            Return mDivaLocalArchiveToServers
        End Get
        Set(ByVal value As DivaArchiveModel.DivaLocalArchiveToServers)
            mDivaLocalArchiveToServers = value
        End Set
    End Property

    Private Sub DivaArchiveViewArchiveEventHandler()

        Dim UnarchivedList = New List(Of String)
        If DivaArchiveView.ArchiveAllFlag Then
            For idx = 0 To DivaLocalInfo.UnArchivedList.Count - 1
                If DivaArchiveView.DivaInfoList(idx).UserAssignedFlag Then
                    UnarchivedList.Add(DivaArchiveView.DivaInfoList(idx).LocalPath)
                End If
            Next
        Else
            UnarchivedList.Add(DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).LocalPath)
        End If

        DivaLocalArchiveToServers = New DivaArchiveModel.DivaLocalArchiveToServers(UnarchivedList)
        AddHandler DivaLocalArchiveToServers.DivaFoundEvent, AddressOf DivaLocalArchiveToServersDivaFoundEventHandler
        AddHandler DivaLocalArchiveToServers.DivaScanDoneEvent, AddressOf DivaLocalArchiveToServersDivaScanDoneEventHandler

        AddHandler DivaLocalArchiveToServers.InitTransferEvent, AddressOf DivaLocalArchiveToServersInitTransferEventHandler
        AddHandler DivaLocalArchiveToServers.InitLoopEvent, AddressOf DivaLocalArchiveToServersInitLoopEventHandler
        AddHandler DivaLocalArchiveToServers.UpdateTransferEvent, AddressOf DivaLocalArchiveToServersUpdateTransferEventHandler
        AddHandler DivaLocalArchiveToServers.UpdateLoopEvent, AddressOf DivaLocalArchiveToServersUpdateLoopEventHandler
        AddHandler DivaLocalArchiveToServers.UploadDoneEvent, AddressOf DivaLocalArchiveToServersUploadDoneEventHandler

        DivaLocalArchiveToServers.LaunchDivaArchive()

    End Sub


    Private Sub DivaLocalArchiveToServersUploadDoneEventHandler(count As Integer, total As Integer)

        DivaArchiveView.Status = String.Format("Archived {0} out of {1} files", count, total)
        DivaArchiveView.Form.ReflectStatus()

        DivaArchiveViewRescanLocalEventHandler()

    End Sub

    Private Sub DivaLocalArchiveToServersUpdateLoopEventHandler()

        DivaArchiveView.Form.ReflectLoopUpdate()

    End Sub

    Private Sub DivaLocalArchiveToServersUpdateTransferEventHandler()

        DivaArchiveView.Form.ReflectTransferUpdate()

    End Sub

    Private Sub DivaLocalArchiveToServersInitLoopEventHandler(cnt As Integer)

        DivaArchiveView.LoopCount = cnt
        DivaArchiveView.Form.ReflectLoopInit()

    End Sub

    Private Sub DivaLocalArchiveToServersInitTransferEventHandler(cnt As Integer)

        DivaArchiveView.TransferCount = cnt
        DivaArchiveView.Form.ReflectTransferInit()

    End Sub

    Private Sub DivaLocalArchiveToServersDivaScanDoneEventHandler(cnt As Integer)



    End Sub

    Private Sub DivaLocalArchiveToServersDivaFoundEventHandler(path As String)



    End Sub


    Private Sub DivaArchiveThreadArchiveDoneEventHandler(stts As Boolean)


    End Sub

    Private Sub DivaArchiveThreadArchiveCopyEventHandler(cnt As Integer)


    End Sub

    Private Sub DivaArchiveThreadArchiveLoopStartEventHandler(cnt As Integer)


    End Sub

    Private Sub DivaArchiveThreadArchiveStartEventHandler(cnt As Integer)


    End Sub

    '' dgp rev 10/19/2011 
    'Private Sub ResetCleanup()

    '    Dim Source = "G:\TestExperiments"
    '    Dim Target = "G:\Diva\Experiments"
    '    Dim Config = "C:\Documents and Settings\plugged\Application Data\Flow Control\DivaScan.xml"
    '    If System.IO.File.Exists(Config) Then
    '        System.IO.File.Delete(Config)
    '    End If
    '    If System.IO.Directory.Exists(Target) Then
    '        System.IO.Directory.Delete(Target, recursive:=True)
    '    End If
    '    If System.IO.Directory.Exists(Source) Then
    '        HelperClasses.Utility.DirectoryCopy(Source, Target, True)
    '    End If
    '    If System.IO.Directory.Exists(DivaLibrary.DivaExperTracker.LocalLogPath) Then
    '        System.IO.Directory.Delete(DivaLibrary.DivaExperTracker.LocalLogPath, recursive:=True)
    '    End If
    '    If System.IO.Directory.Exists(DivaLibrary.DivaScan.LocalUploadPath) Then
    '        System.IO.Directory.Delete(DivaLibrary.DivaScan.LocalUploadPath, recursive:=True)
    '    End If

    'End Sub

    Private Sub DivaArchiveViewCleanupEventHandler()

        'ResetCleanup()

    End Sub

    Private mNciDivaXml As NciDivaXmlModel.NciDivaXml
    Public Property NciDivaXml() As NciDivaXmlModel.NciDivaXml
        Get
            Return mNciDivaXml
        End Get
        Set(ByVal value As NciDivaXmlModel.NciDivaXml)
            mNciDivaXml = value
        End Set
    End Property
    ' dgp rev 10/18/2011 new experiment
    Private Sub ExperimentChange()

        NciDivaXml = New NciDivaXmlModel.NciDivaXml(DivaArchiveView.CurrentExperPath)
        If NciDivaXml.ValidNciXml() Then
            DivaArchiveView.NciXElement = NciDivaXml.OriginalNciXElement(0)
        Else
            DivaArchiveView.NciXElement = New XElement("NoNCI")
        End If
        DivaArchiveView.Form.ReflectNciXElement()

        DivaArchiveView.SaveFlag = NciDivaXml.UserAssignedFlag
        DivaArchiveView.Form.ReflectSaveFlag()


        NciDivaXml.AnalyzeNCI()

        DivaArchiveView.ExperInfoDataTable = NciDivaXml.ExperInfoDataTable
        DivaArchiveView.Form.ReflectExperInfoDataTable()

        NciDivaXml.IncorporateNCI()

        'For Each row As DictionaryEntry In NciDivaXml.ExperInfoHash

        '    Try
        '        If NciDivaXml.AddElement(row.Key, row.Value) Then
        '            Dim info5 = NciDivaXml.ModifiedNciXElement
        '        End If
        '    Catch ex As Exception

        '    End Try

        'Next

        DivaArchiveView.NciXElement = NciDivaXml.ModifiedNciXElement(0)
        DivaArchiveView.Form.ReflectNciXElement()

        DivaArchiveView.Form.ReflectArchiveButton()

    End Sub

    ' xyzzy
    Private Sub DivaArchiveViewExperimentChangeEventHandler()

        ExperimentChange()

        'DivaLibrary.DivaLogger.Log_Info(String.Format("Experiment Index: {0}", DivaArchiveView.CurrentExperIndex))
        DivaArchiveView.Form.ReflectCurExperiment()

    End Sub

    Private Sub DivaArchiveViewCloseEventHandler()

    End Sub

    Private Sub GlowThread()

        Thread.Sleep(5000)
        DivaArchiveView.Form.ReflectGlow()
        Dim objThread As New Thread(New ThreadStart(AddressOf GlowThread))
        objThread.Name = "ScanShares"
        objThread.Start()

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub LaunchGlow()

        Dim objThread As New Thread(New ThreadStart(AddressOf GlowThread))
        objThread.Name = "ScanShares"
        objThread.Start()

    End Sub

    Private Sub ExperimentCopyEventHandler(File As String)

        DivaArchiveView.Status = File
        DivaArchiveView.TransferCount += 1
        DivaArchiveView.Form.ReflectCopied()

    End Sub

    Private Sub ExperimentCopyErrorEventHandler(File As String)

        DivaArchiveView.Status = File
        DivaArchiveView.TransferCount += 1
        DivaArchiveView.Form.ReflectError()

    End Sub

    Private mDivaLocatePresenter As DivaLocatePresenter.DivaLocatePresenter
    Public ReadOnly Property DivaLocatePresenter() As DivaLocatePresenter.DivaLocatePresenter
        Get
            If mDivaLocatePresenter Is Nothing Then mDivaLocatePresenter = New DivaLocatePresenter.DivaLocatePresenter
            Return mDivaLocatePresenter
        End Get
    End Property

    Private Sub DivaArchiveViewOperatorEventHandler()

        DivaLocatePresenter.OpenForm()

    End Sub

    Private mSettingsView = Nothing
    Public ReadOnly Property SettingsView() As DivaArchiveView.SettingsView
        Get
            If mSettingsView Is Nothing Then mSettingsView = New DivaArchiveView.SettingsView
            Return mSettingsView
        End Get
    End Property

    Private mServerShareManageView = Nothing
    Public ReadOnly Property ServerShareManageView() As DivaArchiveView.ServerShareManageView
        Get
            If mServerShareManageView Is Nothing Then mServerShareManageView = New DivaArchiveView.ServerShareManageView
            Return mServerShareManageView
        End Get
    End Property

    Public Sub OpenSettingsForm()

        AddHandler SettingsView.LoadEvent, AddressOf SettingsViewLoadEventHandler
        AddHandler ServerShareManageView.LoadEvent, AddressOf ServerShareManageViewLoadEventHandler
        AddHandler ServerShareManageView.DeleteEvent, AddressOf ServerShareManageViewDeleteEventHandler
        AddHandler SettingsView.SaveEvent, AddressOf SettingsViewSaveEventHandler
        AddHandler SettingsView.ChangeLocalRootEvent, AddressOf SettingsViewChangeLocalRootEventHandler
        AddHandler SettingsView.SaveOrderEvent, AddressOf SettingsViewSaveOrderEventHandler

        SettingsView.CurrentDivaSourceRoot = DivaArchiveView.CurrentDivaSourceRoot

        Dim info1 = ServerShareConfigModel.ServerShareInfoList.FullList
        Dim info2 = FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
        Dim info4 = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
        Dim info3 = DivaExperConfigModel.DivaExperConfig.ServerDivaExperList
        Dim info5 = DivaExperConfigModel.DivaExperConfig.CurrentServerDivaExperUpload


        ServerShareManageView.LocalConfigList = New List(Of String)

        For Each item In System.IO.Directory.GetFiles(ServerShareConfigModel.ServerShareConfig.LocalConfigPath)
            ServerShareManageView.LocalConfigList.Add(System.IO.Path.GetFileName(item))
        Next

        ServerShareManageView.ServerConfigList = New List(Of String)
        '
        For Each item In System.IO.Directory.GetFiles(FcsRunConfigModel.FcsRunConfig.ServerConfigUploadPath)
            ServerShareManageView.ServerConfigList.Add(System.IO.Path.GetFileName(item))
        Next

        ServerShareManageView.LocalConfigPath = ServerShareConfigModel.ServerShareConfig.LocalConfigPath
        ServerShareManageView.ServerConfigPath = FcsRunConfigModel.FcsRunConfig.ServerConfigUploadPath

        ServerShareManageView.OpenForm()

    End Sub

    Private Sub ServerShareManageViewDeleteEventHandler()

        ServerShareManageView.LocalConfigList = New List(Of String)

        For Each item In System.IO.Directory.GetFiles(ServerShareConfigModel.ServerShareConfig.LocalConfigPath)
            ServerShareManageView.LocalConfigList.Add(System.IO.Path.GetFileName(item))
        Next

        ServerShareManageView.ServerConfigList = New List(Of String)
        '
        For Each item In System.IO.Directory.GetFiles(FcsRunConfigModel.FcsRunConfig.ServerConfigUploadPath)
            ServerShareManageView.ServerConfigList.Add(System.IO.Path.GetFileName(item))
        Next

        ServerShareManageView.Form.ReflectLocalList()

        ServerShareManageView.Form.ReflectServerList()


    End Sub

    Private Sub ServerShareManageViewLoadEventHandler()

        ServerShareManageView.Form.ReflectLocalList()

        ServerShareManageView.Form.ReflectServerList()

    End Sub

    Private Sub DivaArchiveViewSettingsEventHandler()

        OpenSettingsForm()

    End Sub

    'Private Sub InitSettings()

    '    SettingsView.LogFiles = New ArrayList
    '    If System.IO.Directory.GetFiles(System.IO.Directory.GetParent(DivaLibrary.DivaLogger.FilePath).ToString, "Diva Archive*.log").Count = 0 Then
    '        SettingsView.LogFiles.Add("No Log Files Found")
    '    Else
    '        For Each item In System.IO.Directory.GetFiles(System.IO.Directory.GetParent(DivaLibrary.DivaLogger.FilePath).ToString, "Diva Archive*.log")
    '            SettingsView.LogFiles.Add(System.IO.Path.GetFileNameWithoutExtension(item))
    '        Next
    '    End If
    '    SettingsView.Form.ReflectLogs()

    '    SettingsView.CurrentPath = DivaLibrary.DivaLogger.FilePath
    '    SettingsView.CurName = DivaLibrary.DivaExperTracker.CytName
    '    SettingsView.SaveEnabled = False

    '    If DivaLibrary.DivaScan.CurExper IsNot Nothing Then
    '        SettingsView.SerialNumber = String.Format("{0}", DivaLibrary.DivaScan.CurExper.SerialNumber())
    '    End If
    '    SettingsView.CytName = String.Format("{0}", DivaLibrary.DivaExperTracker.CytName)

    '    SettingsView.Form.ReflectInfo()
    '    SettingsView.Form.ReflectRoot()

    'End Sub

    Private Sub SettingsViewLoadEventHandler()

        '        InitSettings()

        'DivaListUpdate()



    End Sub

    Private Sub SettingsViewSaveEventHandler()

        'DivaLibrary.DivaExperTracker.CytName = SettingsView.CytName
        'SettingsView.Form.ReflectSave()

    End Sub

    Private Sub SettingsViewSaveOrderEventHandler()

    End Sub

    'Private Sub Flags()

    '    DivaLibrary.DivaScan.CurExper.ProtocolFlag = DivaArchiveView.ProtocolFlag
    '    DivaLibrary.DivaScan.OverwriteFlag = DivaArchiveView.ProtocolFlag
    '    DivaLibrary.DivaScan.CurExper.OverWrite = DivaArchiveView.ProtocolFlag

    'End Sub

    Private Sub DivaArchiveViewRescanLocalEventHandler()

        DivaArchiveView.BusyFlag = True
        DivaArchiveView.Form.ReflectBusy()

        DivaArchiveView.Form.ReflectClearCols()
        ClearViewLists()
        ScanThread()

    End Sub

    Private Sub DivaArchiveViewFormCloseEventHandler(sender As Object, e As EventArgs)

        '        DivaLibrary.DivaLogger.Clean_Up()

    End Sub

    Private mDivaInfo As DivaXmlModel.DivaInfo
    Public Property DivaInfo() As DivaXmlModel.DivaInfo
        Get
            Return mDivaInfo
        End Get
        Set(ByVal value As DivaXmlModel.DivaInfo)
            mDivaInfo = value
        End Set
    End Property

    Private Sub AppendDisplayList(path As String)

        Try
            'DivaArchiveView.PathList.Add(path)
            DivaInfo = New DivaXmlModel.DivaInfo(path)
            DivaArchiveView.DivaInfoList.Add(DivaInfo)
            'DivaArchiveView.UserList.Add(DivaInfo.User)
            'DivaArchiveView.NciUserList.Add(DivaInfo.NciUser)
            'DivaArchiveView.RunList.Add(DivaInfo.Rxxxxx)
            'DivaArchiveView.DateList.Add(DivaInfo.DivaDate)
            'DivaArchiveView.ServerFlag.Add(False)
            'DivaArchiveView.ReadyFlag.Add(DivaInfo.UserAssignedFlag)
            If DivaInfo.UserAssignedFlag Then DivaArchiveView.OneOrMoreFlag = True

        Catch ex As Exception
            'If DivaArchiveView.UserList.Count < DivaArchiveView.PathList.Count Then DivaArchiveView.UserList.Add("")
            'If DivaArchiveView.NciUserList.Count < DivaArchiveView.PathList.Count Then DivaArchiveView.NciUserList.Add("")
            'If DivaArchiveView.RunList.Count < DivaArchiveView.PathList.Count Then DivaArchiveView.RunList.Add("")
            'If DivaArchiveView.DateList.Count < DivaArchiveView.PathList.Count Then DivaArchiveView.DateList.Add("")
            'If DivaArchiveView.ServerFlag.Count < DivaArchiveView.PathList.Count Then DivaArchiveView.ServerFlag.Add(False)
        End Try

    End Sub

    Private Sub ClearViewLists()

        'DivaArchiveView.UserList = New ArrayList
        'DivaArchiveView.RunList = New ArrayList
        'DivaArchiveView.DateList = New ArrayList
        'DivaArchiveView.PathList = New ArrayList
        'DivaArchiveView.NciUserList = New ArrayList
        'DivaArchiveView.ServerFlag = New ArrayList
        'DivaArchiveView.ReadyFlag = New ArrayList
        DivaArchiveView.DivaInfoList = New List(Of DivaXmlModel.DivaInfo)
        DivaArchiveView.CurrentExperIndex = -1

    End Sub

    Private Sub Relist()

        ClearViewLists()
        Dim tmp = New ArrayList
        For Each item In DivaLocalValidate.UnArchivedList
            tmp.Add(item)
        Next

        If DivaArchiveView.IncludeArchivedFlag Then
            For Each item In DivaLocalValidate.ArchivedList
                tmp.Add(item)
            Next
        End If

        For Each item In tmp
            AppendDisplayList(item)
        Next
        DivaArchiveView.Form.ReflectExperItems()
        DivaArchiveView.Form.ReflectSyncCols()


    End Sub

    Private Sub DivaArchiveViewReListEventHandler()

        Relist()

    End Sub

    Private Sub DeleteServerCopy()

        If DivaArchiveView.DeleteString.Substring(0, 6).ToLower = "server" Then
            Dim path = DivaArchiveView.DeleteString.Substring(7)
            If System.IO.Directory.Exists(path) Then
                If MsgBox(String.Format("Delete {0}", path), MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    Try
                        System.IO.Directory.Delete(path, True)
                    Catch ex As Exception
                        MsgBox(ex.Message, MsgBoxStyle.Information)
                    End Try
                End If
            End If
        End If

    End Sub

    Private Sub DivaArchiveViewDeleteServerCopyEventHandler()

        DeleteServerCopy()

        DivaArchiveView.Form.ReflectClearCols()
        ClearViewLists()
        ScanThread()

    End Sub

    Private Sub RefreshSelectedInfo()

        DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).NciUser = DivaArchiveView.AssignUser
        DivaArchiveView.Form.ReflectExperItems()
        DivaArchiveView.Form.ReflectSyncCols()

    End Sub

    Private mCurrentPath As String
    Public Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

    ' xyzzy
    Private Sub AssignUser()

        CurrentPath = DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).LocalPath

        Dim tmp = New DivaArchiveModel.DivaExper(CurrentPath)
        If tmp.AddUser("User", DivaArchiveView.AssignUser) Then

            ' xyzzy set new user in view and enable ready flag, then reflect changes
            DivaArchiveView.UserAssignedFlag = True
            DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).ReadyFlag = True
            DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).NciUser = DivaArchiveView.AssignUser
            DivaArchiveView.OneOrMoreFlag = True

            DivaArchiveView.Form.ReflectNewUser()

        End If


    End Sub

    ' xyzzy
    Private Sub DivaArchiveViewAssignUserEventHandler()

        AssignUser()

    End Sub

    Private mDivaDVDPresenter = Nothing
    Public ReadOnly Property DivaDVDPresenter() As DivaDVDPresenter.DivaDVDPresenter
        Get
            If mDivaDVDPresenter Is Nothing Then mDivaDVDPresenter = New DivaDVDPresenter.DivaDVDPresenter
            Return mDivaDVDPresenter
        End Get
    End Property

    Private Sub DivaArchiveViewDivaDVDEventHandler()

        DivaDVDPresenter.OpenForm()

    End Sub

    Private Sub SettingsViewChangeLocalRootEventHandler()

        LocalConfigModel.DivaConfig.DivaRoot = SettingsView.CurrentDivaSourceRoot
        DivaArchiveView.CurrentDivaSourceRoot = SettingsView.CurrentDivaSourceRoot
        SettingsView.Form.ReflectLocalRoot()
        DivaArchiveView.Form.ReflectLocalRoot()

    End Sub

    ' xyzzy
    Private Sub DivaArchiveViewSelectionChangeEventHandler()

        If Not DivaArchiveView.CurrentExperIndex = -1 Then
            DivaArchiveView.Status = DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).LocalPath
            DivaArchiveView.UserAssignedFlag = DivaArchiveView.DivaInfoList(DivaArchiveView.CurrentExperIndex).ReadyFlag
            DivaArchiveView.Form.ReflectStatus()
        Else
            DivaArchiveView.UserAssignedFlag = False
        End If
        DivaArchiveView.Form.ReflectArchiveButton()

    End Sub

    Private Sub DivaArchiveViewManagementEventHandler()

        TriggerManagementEvent()

    End Sub

End Class
