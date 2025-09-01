Imports System.Threading

Public Class IsilonArchivePresenter

    Private mIsilonArchiveView = Nothing
    Public ReadOnly Property IsilonArchiveView() As IsilonArchiveView.IsilonArchiveView
        Get
            If mIsilonArchiveView Is Nothing Then mIsilonArchiveView = New IsilonArchiveView.IsilonArchiveView
            Return mIsilonArchiveView
        End Get
    End Property

    Private mLocalDatSettingView = Nothing
    Public ReadOnly Property LocalDatSettingView() As IsilonArchiveView.LocalDataSettingView
        Get
            If mLocalDatSettingView Is Nothing Then mLocalDatSettingView = New IsilonArchiveView.LocalDataSettingView
            Return mLocalDatSettingView
        End Get
    End Property

    Private mIsilonArchiveLocation = Nothing
    Public ReadOnly Property IsilonArchiveLocation() As IsilonModel.IsilonLocation
        Get
            If mIsilonArchiveLocation Is Nothing Then mIsilonArchiveLocation = New IsilonModel.IsilonLocation
            Return mIsilonArchiveLocation
        End Get
    End Property
    Public Sub OpenForm()

        AddHandler IsilonArchiveView.LoadEvent, AddressOf IsilonArchiveViewLoadEventHandler
        AddHandler IsilonArchiveView.SettingsEvent, AddressOf IsilonArchiveViewSettingsEventHandler
        AddHandler IsilonArchiveView.CloseEvent, AddressOf IsilonArchiveViewCloseEventHandler
        AddHandler IsilonArchiveView.RestoreEvent, AddressOf IsilonArchiveViewRestoreEventHandler
        AddHandler IsilonArchiveView.DivaDVDEvent, AddressOf IsilonArchiveViewDivaDVDEventHandler
        AddHandler IsilonArchiveView.AssignUserEvent, AddressOf IsilonArchiveViewAssignUserEventHandler
        AddHandler IsilonArchiveView.ScanEvent, AddressOf IsilonArchiveViewScanEventHandler
        AddHandler IsilonArchiveView.ArchiveEvent, AddressOf IsilonArchiveViewArchiveEventHandler
        AddHandler IsilonArchiveView.CleanupEvent, AddressOf IsilonArchiveViewCleanupEventHandler
        AddHandler IsilonArchiveView.SelectionChangeEvent, AddressOf IsilonArchiveViewSelectionChangeEventHandler
        AddHandler IsilonArchiveView.DeleteServerCopyEvent, AddressOf IsilonArchiveViewDeleteServerCopyEventHandler
        AddHandler IsilonArchiveView.OperatorEvent, AddressOf IsilonArchiveViewOperatorEventHandler
        AddHandler IsilonArchiveView.ExperimentChangeEvent, AddressOf IsilonArchiveViewExperimentChangeEventHandler
        AddHandler IsilonArchiveView.RescanLocalEvent, AddressOf IsilonArchiveViewRescanLocalEventHandler
        '        AddHandler IsilonArchiveView.Form.Disposed, AddressOf IsilonArchiveViewFormCloseEventHandler
        AddHandler IsilonArchiveView.FormGotoServerEvent, AddressOf IsilonArchiveViewGotoServerEventHandler
        AddHandler IsilonArchiveView.ManagementEvent, AddressOf IsilonArchiveViewManagementEventHandler

        AddHandler LocalDatSettingView.LoadEvent, AddressOf LocalDatSettingViewLoadEventHandler

        IsilonArchiveView.AssemblyVersion = String.Format("Isilon Archive {0}", HelperClasses.VerInfo.AssemblyVersion())
        HelperClasses.UnhandledExceptionManager.AddHandler()
        HelperClasses.UnhandledExceptionManager.AppVersion = HelperClasses.VerInfo.AssemblyVersion



        If DivaLibrary.DivaScan.DivaRootFlag Then
            IsilonArchiveView.CurrentDivaSourceRoot = DivaLibrary.DivaScan.DivaRoot
        Else
            LocalDatSettingView.OpenForm()
            If System.IO.Directory.Exists(LocalDatSettingView.CurrentRoot) Then
                '                DivaLibrary.DivaScan.XMLInfo.PutSetting("DivaRoot", LocalDatSettingView.CurrentRoot)
                DivaLibrary.DivaScan.DivaRoot = LocalDatSettingView.CurrentRoot
                IsilonArchiveView.CurrentDivaSourceRoot = LocalDatSettingView.CurrentRoot
            End If
        End If
        'IsilonArchiveView.CurrentDivaSourceRoot = "\\Nci-01855598\dvd\Experiment"
        IsilonArchiveView.Status = DivaLibrary.DivaLogger.FilePath

        If System.IO.Directory.Exists(IsilonArchiveView.CurrentDivaSourceRoot) Then IsilonArchiveView.OpenForm()

    End Sub

    Public Sub IsilonArchivePresenterManagementEventHandler()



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

    Private mRestorePresenter = Nothing
    Public ReadOnly Property RestorePresenter() As RestorePresenter
        Get
            If mRestorePresenter Is Nothing Then mRestorePresenter = New RestorePresenter
            Return mRestorePresenter
        End Get
    End Property

    Private Sub RestoreOptionsII()

        If Not DivaRestorePackage.UpdateProcess() Then

            RestorePresenter.OpenRestoreForm()

        End If

    End Sub

    Private mFormApplicationName = "SearchDivaDatabase"
    Public ReadOnly Property FormApplicationName() As String
        Get
            Return mFormApplicationName
        End Get
    End Property

    Private mDivaArchiveModel As IsilonModel.DivaArchiveModel
    Public Property DivaArchiveModel() As IsilonModel.DivaArchiveModel
        Get
            Return mDivaArchiveModel
        End Get
        Set(ByVal value As IsilonModel.DivaArchiveModel)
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

    Private Sub ArchiveThreadAll()

        mAllArchivesSuccessList = New ArrayList
        mServerArchivedPathList = New ArrayList
        mLocalArchivedPathList = New ArrayList
        Dim attempts = 0
        Dim success = 0

        For idx = 0 To IsilonArchiveView.ReadyFlag.Count - 1
            If IsilonArchiveView.ReadyFlag(idx) Then

                attempts += 1
                DivaServerTransfer = New DivaArchiveModel.DivaLocalToServerTransfer(New DivaLibrary.DivaExper(IsilonArchiveView.PathList(idx)))
                DivaServerTransfer.TransExper.CurrentServerUploadRoot = DivaArchiveLocation.CurrentDivaArchiveRoot
                IsilonArchiveView.TransferMax = DivaServerTransfer.TransExper.AllFileCount

                IsilonArchiveView.Form.ReflectArchiveBegin(IsilonArchiveView.TransferMax)
                IsilonArchiveView.TransferCount = 0
                If (DivaServerTransfer.ArchiveExper()) Then
                    DivaServerTransfer.TransExper.MoveExper()
                    mAllArchivesSuccessList.Add(True)
                    mLocalArchivedPathList.Add(IsilonArchiveView.PathList(idx))
                    mServerArchivedPathList.Add(DivaServerTransfer.TransExper.CurrentFullServerUploadTarget)
                    success += 1
                Else
                    mAllArchivesSuccessList.Add(False)
                End If

            End If
        Next

        MsgBox(String.Format("{0} out of {1} successful", success, attempts), MsgBoxStyle.Information)
        RaiseEvent ArchiveDoneEvent(True)

    End Sub


    Private Sub ArchiveThread()

        IsilonArchiveView.Form.ReflectArchiveBegin(IsilonArchiveView.TransferMax)
        If (DivaServerTransfer.ArchiveExper()) Then
            DivaServerTransfer.TransExper.MoveExper()
            MsgBox("Successful archive", MsgBoxStyle.Information)
            RaiseEvent ArchiveDoneEvent(True)
        Else
            MsgBox("Archive unsuccessful", MsgBoxStyle.Information)
            RaiseEvent ArchiveDoneEvent(False)
        End If
        IsilonArchiveView.ArchiveLog = DivaServerTransfer.ArchiveLog
        IsilonArchiveView.Form.ReflectArchiveLog()
        IsilonArchiveView.ArchiveLog = DivaServerTransfer.TransExper.TransferStatusLog
        IsilonArchiveView.Form.ReflectArchiveLog()

    End Sub

    Private mDivaLocalScan As DivaLibrary.DivaLocalScan
    Public Property DivaLocalScan() As DivaLibrary.DivaLocalScan
        Get
            Return mDivaLocalScan
        End Get
        Set(ByVal value As DivaLibrary.DivaLocalScan)
            mDivaLocalScan = value
        End Set
    End Property

    ' dgp rev 8/31/2010 
    Public Sub ScanThread()

        IsilonArchiveView.BusyFlag = True
        IsilonArchiveView.Form.ReflectBusy()
        IsilonArchiveView.Form.ReflectExperListClear()
        '        DivaLibrary.DivaScan.ScanThread()
        DivaLocalScan = New DivaLibrary.DivaLocalScan(IsilonArchiveView.CurrentDivaSourceRoot)
        DivaLocalScan.AllDaysFlag = IsilonArchiveView.AllDaysFlag
        DivaLocalScan.DaysBack = IsilonArchiveView.DaysBack
        AddHandler DivaLocalScan.FcsXmlFound, AddressOf DivaLocalScanFcsXmlFoundEventHandler
        AddHandler DivaLocalScan.ValidDivaFound, AddressOf DivaLocalScanValidDivaFoundEventHandler
        AddHandler DivaLocalScan.ArchivedServerPathFound, AddressOf DivaLocalScanArchivedServerPathEventHandler
        AddHandler DivaLocalScan.ArchivedDivaFound, AddressOf DivaLocalScanArchivedDivaFoundEventHandler
        AddHandler DivaLocalScan.UnArchivedDivaFound, AddressOf DivaLocalScanUnArchivedDivaFoundEventHandler
        AddHandler DivaLocalScan.DisplayedDivaEvent, AddressOf DivaLocalScanDisplayedDivaEventHandler
        AddHandler DivaLocalScan.ScanDoneEvent, AddressOf DivaLocalScanDoneEventHandler

        DivaLocalScan.LaunchScanThread()

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub UpdateRoot()

        Dim arr() = Split(DivaServerTransfer.TransExper.LocalPath, System.IO.Path.DirectorySeparatorChar)
        DivaLibrary.DivaScan.DivaRoot = System.IO.Path.GetPathRoot(DivaServerTransfer.TransExper.LocalPath)
        If arr.Length > 1 Then
            DivaLibrary.DivaScan.DivaRoot = System.IO.Path.Combine(DivaLibrary.DivaScan.DivaRoot, arr.ElementAt(1))
        End If
        LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", DivaLibrary.DivaScan.DivaRoot)

    End Sub
    ' dgp rev 10/14/2010 Archive is finished
    Public Sub ArchiveDoneEventHandler(ByVal status As Boolean)

        If IsilonArchiveView.ArchiveAllFlag Then

            For idx = 0 To LocalArchivedPathList.Count - 1

                Dim local = LocalArchivedPathList(idx)
                Dim server = ServerArchivedPathList(idx)

                DivaLocalScan.PathToDivaInfo(local).AbsoluteScanServer()
                If DivaLocalScan.PathToDivaInfo(local).ServerPath = server Then

                End If

            Next

            IsilonArchiveView.FilteredIndex = -1
            RefreshSelectedInfo()

        Else

            Dim local = IsilonArchiveView.PathList(IsilonArchiveView.FilteredIndex)
            Dim server = DivaServerTransfer.TransExper.CurrentFullServerUploadTarget()

            DivaLocalScan.PathToDivaInfo(local).AbsoluteScanServer()
            If DivaLocalScan.PathToDivaInfo(local).ServerPath = server Then

                IsilonArchiveView.FilteredIndex = -1
                RefreshSelectedInfo()

            End If

        End If

        IsilonArchiveView.BusyFlag = False
        IsilonArchiveView.Form.ReflectBusy()

    End Sub

    Private mDivaArchiveLocation = Nothing
    Public ReadOnly Property DivaArchiveLocation() As DivaLibrary.DivaArchiveLocation
        Get
            If mDivaArchiveLocation Is Nothing Then mDivaArchiveLocation = New DivaLibrary.DivaArchiveLocation
            Return mDivaArchiveLocation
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

        IsilonArchiveView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        FlowLabUserPresistence.LoadList(IsilonArchiveView.FlowUserPresistentList)
        IsilonArchiveView.Form.ReflectNCIUsers()

    End Sub

    Private mDivaRootInfoTableAdapter As DivaArchiveModel.DivaArchiveModelDataSetTableAdapters.DivaRootInfoTableAdapter
    Public Property DivaRootInfoTableAdapter() As DivaArchiveModel.DivaArchiveModelDataSetTableAdapters.DivaRootInfoTableAdapter
        Get
            Return mDivaRootInfoTableAdapter
        End Get
        Set(ByVal value As DivaArchiveModel.DivaArchiveModelDataSetTableAdapters.DivaRootInfoTableAdapter)
            mDivaRootInfoTableAdapter = value
        End Set
    End Property

    Private mDBExperPaths As DBAccessModel.DBExperPaths
    Public Property DBExperPaths() As DBAccessModel.DBExperPaths
        Get
            Return mDBExperPaths
        End Get
        Set(ByVal value As DBAccessModel.DBExperPaths)
            mDBExperPaths = value
        End Set
    End Property

    Private mFcsRunRoots = Nothing
    Public ReadOnly Property FcsRunRoots() As List(Of String)
        Get
            If mFcsRunRoots Is Nothing Then
                DBExperPaths = New DBAccessModel.DBExperPaths
                mFcsRunRoots = DBExperPaths.PathList
            End If
            Return mFcsRunRoots
        End Get
    End Property


    Private Sub IsilonArchiveViewLoadEventHandler()

        'DivaRootInfoTableAdapter = New DivaArchiveModel.DivaArchiveModelDataSetTableAdapters.DivaRootInfoTableAdapter

        'For Each item In FcsRunRoots
        '    DivaRootInfoTableAdapter.Insert(item, True, False, "FlowServer")
        'Next

        IsilonArchiveView.FlowUserPresistentList = FlowLabUserPresistence.FlowUserPresistentList
        IsilonArchiveView.Form.ReflectNCIUsers()

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

        IsilonArchiveView.Form.ReflectNCIUsers()

        AddHandler ArchiveDoneEvent, AddressOf ArchiveDoneEventHandler
        AddHandler DivaLibrary.DivaExper.InfoEvent, AddressOf IsilonArchiveView.Form.ReflectInfo
        AddHandler DivaLibrary.DivaScan.ArchiveBeginEvent, AddressOf IsilonArchiveView.Form.ReflectArchiveBegin

        DivaArchiveModel = New IsilonModel.DivaArchiveModel(CurrentUser)

        ' assign share path, last share path , most freespace share path

        ' dgp rev 7/22/2020 
        '      Dim free = ServerConfigLibrary.ServerDiskInfo.SharePathFree(DivaArchiveLocation.LargestDivaArchiveRoot)
        '      Dim cap = ServerConfigLibrary.ServerDiskInfo.SharePathCapacity(DivaArchiveLocation.LargestDivaArchiveRoot)
        '
        '      IsilonArchiveView.GetTotalSpace = String.Format("Total Space: {0:0.00} GB", cap)
        '      IsilonArchiveView.GetFreeSpace = String.Format("Free Space: {0:0.00} GB", free)
        '
        '      IsilonArchiveView.Form.ReflectRatio()

        ScanThread()

        If SoftwarePackages.SoftwareInfo.CheckHelp() Then
            MsgBox(SoftwarePackages.SoftwareInfo.NewHelp, MsgBoxStyle.Information)
        End If

    End Sub

    Private mSelectProtocol = Nothing
    Public ReadOnly Property SelectProtocol() As IsilonArchiveView.SelectProtocolView
        Get
            If mSelectProtocol Is Nothing Then mSelectProtocol = New IsilonArchiveView.SelectProtocolView
            Return mSelectProtocol
        End Get
    End Property

    ' dgp rev 9/14/2012 

    Private Sub StartArchive()

        IsilonArchiveView.BusyFlag = True
        IsilonArchiveView.Form.ReflectBusy()

        DivaServerTransfer = New Global.DivaArchiveModel.DivaLocalToServerTransfer(New DivaLibrary.DivaExper(IsilonArchiveView.PathList(IsilonArchiveView.FilteredIndex)))

        DivaServerTransfer.TransExper.CurrentServerUploadRoot = DivaArchiveLocation.CurrentDivaArchiveRoot

        DivaServerTransfer.ArchiveLog.Add("Archiving to ")
        DivaServerTransfer.ArchiveLog.Add(DivaLibrary.DivaScan.LastUploadDivaRunRoot)

        If Not DivaLibrary.DivaScan.LastUploadDivaRunRoot = "" Then
            If DivaServerTransfer.TransExper.ProtocolFlag Then
                SelectProtocol.OpenSelectForm()
                'dgp                DivaLibrary.DivaScan.CurExper.Protocol = SelectProtocol.FormFCSProtocol
            End If

            AddHandler DivaLibrary.DivaExper.CopyEvent, AddressOf ExperimentCopyEventHandler
            AddHandler DivaLibrary.DivaExper.CopyErrorEvent, AddressOf ExperimentCopyErrorEventHandler
            IsilonArchiveView.TransferMax = DivaServerTransfer.TransExper.AllFileCount

            ArchiveLauncher()
        Else
            MsgBox("Server not Ready", MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub StartArchiveAll()

        IsilonArchiveView.BusyFlag = True
        IsilonArchiveView.Form.ReflectBusy()

        ArchiveLauncherAll()

    End Sub

    ' dgp rev 10/7/2010 
    Private Sub ArchiveLauncher()

        Dim objThread As New Thread(New ThreadStart(AddressOf ArchiveThread))
        objThread.Name = "ScanShares"
        objThread.Start()

    End Sub

    Private Sub ArchiveLauncherAll()

        Dim objThread As New Thread(New ThreadStart(AddressOf ArchiveThreadAll))
        objThread.Name = "ScanShares"
        objThread.Start()

    End Sub

    Private Sub IsilonArchiveViewGotoServerEventHandler()

        IsilonArchiveView.ServerPath = DivaLibrary.DivaScan.AllValidExperList(DivaLibrary.DivaScan.CurFilterList(IsilonArchiveView.FilteredIndex))

    End Sub




    ' dgp rev 3/23/2011 Scan of freespace done
    Private Sub ScanDone(ByVal SomeString As String)

        '        IsilonArchiveView.FreeRatio = FCS_Classes.NIHNet.FreeRatio * 100.0
        '        IsilonArchiveView.GetTotalSpace = String.Format("Total Space: {0:0.00} GB", FCS_Classes.NIHNet.GetTotalSpace / (1024.0 * 1024.0 * 1024.0))
        '        IsilonArchiveView.GetFreeSpace = String.Format("Free Space: {0:0.00} GB", FCS_Classes.NIHNet.GetFreeSpace / (1024.0 * 1024.0 * 1024.0))

        '        IsilonArchiveView.Form.ReflectRatio()

    End Sub

    Private Sub IsilonArchiveViewRestoreEventHandler()

        ' dgp rev 7/31/2020
        RestoreOptionsII()

    End Sub

    Private Sub IsilonArchiveViewScanEventHandler()

        ScanThread()

    End Sub

    ' dgp rev 9/3/2010 Move local copy of experiment to burn area
    Private Function MoveToBurn() As Boolean

        MoveToBurn = False
        If CompareExper(DivaLibrary.DivaScan.CurExper.LocalPath, DivaLibrary.DivaScan.CurExper.CurrentFullServerUploadTarget) Then

            ' dgp rev 10/15/2010 establish burn area

            Dim path As String = System.IO.Path.GetDirectoryName(DivaLibrary.DivaScan.CurExper.LocalPath)
            path = System.IO.Path.GetDirectoryName(path)
            DivaLibrary.DivaScan.SetRoot(path)

            Return HelperClasses.Utility.DeleteTree(DivaLibrary.DivaScan.CurExper.LocalPath)

        End If

    End Function


    ' dgp rev 9/3/2010 Start the Scan
    Private Function CompareExper(ByVal local As String, ByVal remote As String) As Boolean

        CompareExper = False
        If (Not System.IO.Directory.Exists(DivaLibrary.DivaScan.CurExper.LocalPath)) Then Return False
        If (Not System.IO.Directory.Exists(DivaLibrary.DivaScan.CurExper.CurrentFullServerUploadTarget)) Then Return False

        Dim RemoteRun As FCS_Classes.FCSRun = New FCS_Classes.FCSRun(DivaLibrary.DivaScan.CurExper.CurrentFullServerUploadTarget)
        Dim RemoteList As Hashtable = RemoteRun.ChkSum_List
        If RemoteList Is Nothing Then Return False
        If RemoteList.Count = 0 Then Return False

        Dim LocalRun As FCS_Classes.FCSRun = New FCS_Classes.FCSRun(DivaLibrary.DivaScan.CurExper.LocalPath)
        Dim LocalList As Hashtable = LocalRun.ChkSum_List
        If LocalList Is Nothing Then Return False
        If LocalList.Count = 0 Then Return False

        If LocalList.Count <> RemoteList.Count Then Return False
        Dim item As DictionaryEntry
        For Each item In LocalList

            If (Not RemoteList.ContainsKey(item.Key)) Then Return False
            If (Not item.Value = RemoteList(item.Key)) Then Return False

        Next

        Return True

    End Function

    Private mDivaServerTransfer As DivaArchiveModel.DivaLocalToServerTransfer
    Public Property DivaServerTransfer() As DivaArchiveModel.DivaLocalToServerTransfer
        Get
            Return mDivaServerTransfer
        End Get
        Set(ByVal value As DivaArchiveModel.DivaLocalToServerTransfer)
            mDivaServerTransfer = value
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

    ' dgp fghhg Archive
    Public Sub NewArchive()

        If IsilonArchiveView.ArchiveAllFlag Then
            ' dgp xyzzy
            DivaLocalArchiveToServers = New DivaArchiveModel.DivaLocalArchiveToServers(IsilonArchiveView.PathList)
            AddHandler DivaLocalArchiveToServers.DivaFoundEvent, AddressOf DivaLocalArchiveToServersDivaFoundEventHandler
            AddHandler DivaLocalArchiveToServers.DivaScanDoneEvent, AddressOf DivaLocalArchiveToServersDivaScanDoneEventHandler

            AddHandler DivaLocalArchiveToServers.InitTransferEvent, AddressOf DivaLocalArchiveToServersInitTransferEventHandler
            AddHandler DivaLocalArchiveToServers.InitLoopEvent, AddressOf DivaLocalArchiveToServersInitLoopEventHandler
            AddHandler DivaLocalArchiveToServers.UpdateTransferEvent, AddressOf DivaLocalArchiveToServersUpdateTransferEventHandler
            AddHandler DivaLocalArchiveToServers.UpdateLoopEvent, AddressOf DivaLocalArchiveToServersUpdateLoopEventHandler
            AddHandler DivaLocalArchiveToServers.UploadDoneEvent, AddressOf DivaLocalArchiveToServersUploadDoneEventHandler

            DivaLocalArchiveToServers.LaunchDivaArchive()
        Else
            ' dgp xyzzy
            DivaLocalArchiveToServers = New DivaArchiveModel.DivaLocalArchiveToServers(IsilonArchiveView.CurrentArchive)
            AddHandler DivaLocalArchiveToServers.DivaFoundEvent, AddressOf DivaLocalArchiveToServersDivaFoundEventHandler
            AddHandler DivaLocalArchiveToServers.DivaScanDoneEvent, AddressOf DivaLocalArchiveToServersDivaScanDoneEventHandler

            AddHandler DivaLocalArchiveToServers.InitTransferEvent, AddressOf DivaLocalArchiveToServersInitTransferEventHandler
            AddHandler DivaLocalArchiveToServers.InitLoopEvent, AddressOf DivaLocalArchiveToServersInitLoopEventHandler
            AddHandler DivaLocalArchiveToServers.UpdateTransferEvent, AddressOf DivaLocalArchiveToServersUpdateTransferEventHandler
            AddHandler DivaLocalArchiveToServers.UpdateLoopEvent, AddressOf DivaLocalArchiveToServersUpdateLoopEventHandler
            AddHandler DivaLocalArchiveToServers.UploadDoneEvent, AddressOf DivaLocalArchiveToServersUploadDoneEventHandler

            DivaLocalArchiveToServers.LaunchDivaArchive()
        End If


    End Sub

    Private Sub DivaLocalArchiveToServersUploadDoneEventHandler(count As Integer, total As Integer)

        IsilonArchiveView.Status = String.Format("Archived {0} out of {1} files", count, total)
        IsilonArchiveView.Form.ReflectStatus()

        IsilonArchiveViewRescanLocalEventHandler()

    End Sub

    Private Sub DivaLocalArchiveToServersUpdateLoopEventHandler()

        IsilonArchiveView.Form.ReflectLoopUpdate()

    End Sub

    Private Sub DivaLocalArchiveToServersUpdateTransferEventHandler()

        IsilonArchiveView.Form.ReflectTransferUpdate()

    End Sub

    Private Sub DivaLocalArchiveToServersInitLoopEventHandler(cnt As Integer)

        IsilonArchiveView.LoopCount = cnt
        IsilonArchiveView.Form.ReflectLoopInit()

    End Sub

    Private Sub DivaLocalArchiveToServersInitTransferEventHandler(cnt As Integer)

        IsilonArchiveView.TransferCount = cnt
        IsilonArchiveView.Form.ReflectTransferInit()

    End Sub

    Private Sub DivaLocalArchiveToServersDivaScanDoneEventHandler(cnt As Integer)



    End Sub

    Private Sub DivaLocalArchiveToServersDivaFoundEventHandler(path As String)



    End Sub

    Public Sub OldArchive()

        If Not System.IO.Directory.Exists(IsilonArchiveLocation.IsilonRootPath) Then
            MsgBox("Archive Server not ready", MsgBoxStyle.Information)
            Exit Sub
        End If

        '        If DivaLibrary.DivaScan.LastUploadDivaRunRoot = "" Then
        '            MsgBox("Archive Server not ready", MsgBoxStyle.Information)
        '            Exit Sub
        '        End If

        AddHandler DivaLibrary.DivaExper.CopyEvent, AddressOf ExperimentCopyEventHandler
        AddHandler DivaLibrary.DivaExper.CopyErrorEvent, AddressOf ExperimentCopyErrorEventHandler

        IsilonArchiveView.ArchiveLog = DivaLibrary.DivaScan.DivaScanLog
        IsilonArchiveView.Form.ReflectArchiveLog()

        If IsilonArchiveView.ArchiveAllFlag Then
            StartArchiveAll()
        Else
            StartArchive()
        End If


    End Sub

    Private Sub IsilonArchiveViewArchiveEventHandler()

        NewArchive()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub ResetCleanup()

        Dim Source = "G:\TestExperiments"
        Dim Target = "G:\Diva\Experiments"
        Dim Config = "C:\Documents and Settings\plugged\Application Data\Flow Control\DivaScan.xml"
        If System.IO.File.Exists(Config) Then
            System.IO.File.Delete(Config)
        End If
        If System.IO.Directory.Exists(Target) Then
            System.IO.Directory.Delete(Target, recursive:=True)
        End If
        If System.IO.Directory.Exists(Source) Then
            HelperClasses.Utility.DirectoryCopy(Source, Target, True)
        End If
        If System.IO.Directory.Exists(DivaLibrary.DivaExperTracker.LocalLogPath) Then
            System.IO.Directory.Delete(DivaLibrary.DivaExperTracker.LocalLogPath, recursive:=True)
        End If
        If System.IO.Directory.Exists(DivaLibrary.DivaScan.LocalUploadPath) Then
            System.IO.Directory.Delete(DivaLibrary.DivaScan.LocalUploadPath, recursive:=True)
        End If

    End Sub

    Private Sub IsilonArchiveViewCleanupEventHandler()

        ResetCleanup()

    End Sub

    ' dgp rev 10/18/2011 new experiment
    Private Sub ExperimentChange()

        IsilonArchiveView.OverWrite = DivaLibrary.DivaScan.CurExper.OverWrite
        '        ReflectArchiveButton()


        If DivaLibrary.DivaScan.AllValidExperList(DivaLibrary.DivaScan.CurFilterList(IsilonArchiveView.FilteredIndex)) Is Nothing Then
            IsilonArchiveView.Status = "Nothing"
            IsilonArchiveView.ArchiveFlag = False
        Else
            IsilonArchiveView.UserAssignedFlag = DivaLibrary.DivaScan.AllValidExperList(DivaLibrary.DivaScan.CurFilterList(IsilonArchiveView.FilteredIndex)).UserAssignedFlag
            IsilonArchiveView.ArchiveFlag = True
            If IsilonArchiveView.UserAssignedFlag Then
                IsilonArchiveView.Status = DivaLibrary.DivaScan.AllValidExperList(DivaLibrary.DivaScan.CurFilterList(IsilonArchiveView.FilteredIndex)).UniqueName
            Else
                IsilonArchiveView.Status = "Must Assign a Valid User"
            End If
        End If

    End Sub

    Private Sub IsilonArchiveViewExperimentChangeEventHandler()



        ExperimentChange()

        DivaLibrary.DivaLogger.Log_Info(String.Format("Experiment Index: {0}", IsilonArchiveView.FilteredIndex))
        IsilonArchiveView.Form.ReflectCurExperiment()

    End Sub

    Private Sub IsilonArchiveViewCloseEventHandler()

        LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", DivaLibrary.DivaScan.DivaRoot)

    End Sub

    Private Sub GlowThread()

        Thread.Sleep(5000)
        IsilonArchiveView.Form.ReflectGlow()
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

        IsilonArchiveView.Status = File
        IsilonArchiveView.TransferCount += 1
        IsilonArchiveView.Form.ReflectCopied()

    End Sub

    Private Sub ExperimentCopyErrorEventHandler(File As String)

        IsilonArchiveView.Status = File
        IsilonArchiveView.TransferCount += 1
        IsilonArchiveView.Form.ReflectError()

    End Sub

    Private mDivaLocatePresenter As DivaLocatePresenter.DivaLocatePresenter
    Public ReadOnly Property DivaLocatePresenter() As DivaLocatePresenter.DivaLocatePresenter
        Get
            If mDivaLocatePresenter Is Nothing Then mDivaLocatePresenter = New DivaLocatePresenter.DivaLocatePresenter
            Return mDivaLocatePresenter
        End Get
    End Property

    Private Sub IsilonArchiveViewOperatorEventHandler()

        DivaLocatePresenter.OpenForm()

    End Sub

    Private mSettingsView = Nothing
    Public ReadOnly Property SettingsView() As IsilonArchiveView.SettingsView
        Get
            If mSettingsView Is Nothing Then mSettingsView = New IsilonArchiveView.SettingsView
            Return mSettingsView
        End Get
    End Property

    Private mServerShareManageView = Nothing
    Public ReadOnly Property ServerShareManageView() As IsilonArchiveView.ServerShareManageView
        Get
            If mServerShareManageView Is Nothing Then mServerShareManageView = New IsilonArchiveView.ServerShareManageView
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

        SettingsView.CurrentDivaSourceRoot = IsilonArchiveView.CurrentDivaSourceRoot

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

    Private Sub IsilonArchiveViewSettingsEventHandler()

        OpenSettingsForm()

    End Sub

    Private Sub InitSettings()

        SettingsView.LogFiles = New ArrayList
        If System.IO.Directory.GetFiles(System.IO.Directory.GetParent(DivaLibrary.DivaLogger.FilePath).ToString, "Diva Archive*.log").Count = 0 Then
            SettingsView.LogFiles.Add("No Log Files Found")
        Else
            For Each item In System.IO.Directory.GetFiles(System.IO.Directory.GetParent(DivaLibrary.DivaLogger.FilePath).ToString, "Diva Archive*.log")
                SettingsView.LogFiles.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next
        End If
        SettingsView.Form.ReflectLogs()

        SettingsView.CurrentPath = DivaLibrary.DivaLogger.FilePath
        SettingsView.CurName = DivaLibrary.DivaExperTracker.CytName
        SettingsView.SaveEnabled = False

        If DivaLibrary.DivaScan.CurExper IsNot Nothing Then
            SettingsView.SerialNumber = String.Format("{0}", DivaLibrary.DivaScan.CurExper.SerialNumber())
        End If
        SettingsView.CytName = String.Format("{0}", DivaLibrary.DivaExperTracker.CytName)

        SettingsView.Form.ReflectInfo()
        SettingsView.Form.ReflectRoot()

    End Sub

    Private Sub SettingsViewLoadEventHandler()

        InitSettings()

        'DivaListUpdate()



    End Sub

    Private Sub SettingsViewSaveEventHandler()

        DivaLibrary.DivaExperTracker.CytName = SettingsView.CytName
        SettingsView.Form.ReflectSave()

    End Sub

    Private Sub DivaListUpdate()

        SettingsView.DivaArchiveLocationList = DivaArchiveLocation.DivaArchiveLocationList
        SettingsView.DivaArchiveLocationFree = DivaArchiveLocation.DivaArchiveLocationFree
        SettingsView.CurrentDivaArchiveRoot = DivaArchiveLocation.CurrentDivaArchiveRoot
        SettingsView.ShareMinimum = DivaArchiveLocation.UploadList.ReadOnlyInfo.ShareMinimum

        SettingsView.Form.ReflectMinimum()
        SettingsView.Form.ReflectLocalRoot()
        SettingsView.Form.ReflectArchiveList()
        SettingsView.Form.ReflectArchiveFree()

    End Sub

    Private Sub SettingsViewSaveOrderEventHandler()

        DivaArchiveLocation.UploadList.ReadOnlyInfo.MutableUploadPriorityList = SettingsView.DivaArchiveLocationList
        DivaArchiveLocation.UploadList.ReadOnlyInfo.ShareMinimum = SettingsView.ShareMinimum
        DivaArchiveLocation.Save()

        mDivaArchiveLocation = New DivaLibrary.DivaArchiveLocation
        DivaListUpdate()

    End Sub

    Private Sub Flags()

        DivaLibrary.DivaScan.CurExper.ProtocolFlag = IsilonArchiveView.ProtocolFlag
        DivaLibrary.DivaScan.OverwriteFlag = IsilonArchiveView.ProtocolFlag
        DivaLibrary.DivaScan.CurExper.OverWrite = IsilonArchiveView.ProtocolFlag

    End Sub

    ' dgp fghhg Archive

    Private Sub IsilonArchiveViewRescanLocalEventHandler()

        IsilonArchiveView.BusyFlag = True

        DivaLibrary.DivaScan.DivaRoot = IsilonArchiveView.CurrentDivaSourceRoot
        '        LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", IsilonArchiveView.CurrentDivaSourceRoot)
        IsilonArchiveView.Form.ReflectLocalRoot()

        IsilonArchiveView.Form.ReflectBusy()

        IsilonArchiveView.Form.ReflectClearCols()
        ClearViewLists()
        ScanThread()

    End Sub

    Private Sub IsilonArchiveViewFormCloseEventHandler(sender As Object, e As EventArgs)

        DivaLibrary.DivaLogger.Clean_Up()

    End Sub

    Private Sub DivaLocalScanFcsXmlFoundEventHandler(idx As Integer)

        IsilonArchiveView.Status = String.Format("FcsXml {0}", DivaLocalScan.FcsXmlList(idx))
        IsilonArchiveView.Form.ReflectStatus()

    End Sub

    Private Sub DivaLocalScanValidDivaFoundEventHandler(idx As Integer)

        IsilonArchiveView.Status = DivaLocalScan.FullDivaList(idx)
        IsilonArchiveView.Form.ReflectNewExper()

    End Sub

    Private Sub DivaLocalScanArchivedDivaFoundEventHandler(idx As Integer)

        IsilonArchiveView.Status = String.Format("Archived {0}", DivaLocalScan.ArchivedList(idx))
        IsilonArchiveView.Form.ReflectList()

    End Sub

    Private Sub DivaLocalScanDoneEventHandler()

        IsilonArchiveView.Status = String.Format("Done")
        IsilonArchiveView.Form.ReflectStatus()
        IsilonArchiveView.BusyFlag = False
        IsilonArchiveView.Form.ReflectBusy()

        AddHandler IsilonArchiveView.ReListEvent, AddressOf IsilonArchiveViewReListEventHandler

    End Sub

    Private Sub DivaLocalScanUnArchivedDivaFoundEventHandler(idx As Integer)

        IsilonArchiveView.Status = String.Format("Unarchived {0}", DivaLocalScan.UnArchivedList(idx))
        IsilonArchiveView.Form.ReflectList()

    End Sub

    Private Sub AppendDisplayList(path As String)

        IsilonArchiveView.PathList.Add(path)
        IsilonArchiveView.UserList.Add(DivaLocalScan.PathToDivaInfo(path).User)
        IsilonArchiveView.NciUserList.Add(DivaLocalScan.PathToDivaInfo(path).NciUser)
        IsilonArchiveView.RunList.Add(DivaLocalScan.PathToDivaInfo(path).Run)
        IsilonArchiveView.DateList.Add(DivaLocalScan.PathToDivaInfo(path).DivaDate)
        IsilonArchiveView.ServerFlag.Add(DivaLocalScan.PathToDivaInfo(path).ServerExistsFlag)
        IsilonArchiveView.ReadyFlag.Add(DivaLocalScan.PathToDivaInfo(path).ReadyFlag)

    End Sub

    Private Sub DivaLocalScanDisplayedDivaEventHandler(path As String)

        AppendDisplayList(path)

        IsilonArchiveView.Form.ReflectExperItems()

    End Sub

    Private Sub ClearViewLists()

        IsilonArchiveView.UserList = New ArrayList
        IsilonArchiveView.RunList = New ArrayList
        IsilonArchiveView.DateList = New ArrayList
        IsilonArchiveView.PathList = New ArrayList
        IsilonArchiveView.NciUserList = New ArrayList
        IsilonArchiveView.ServerFlag = New ArrayList
        IsilonArchiveView.ReadyFlag = New ArrayList
        IsilonArchiveView.FilteredIndex = -1

    End Sub

    Private Sub Relist()

        ClearViewLists()
        Dim tmp = New ArrayList
        For Each item In DivaLocalScan.UnArchivedList
            tmp.Add(item)
        Next

        If IsilonArchiveView.IncludeArchivedFlag Then
            For Each item In DivaLocalScan.ArchivedList
                tmp.Add(item)
            Next
        End If

        For Each item In tmp
            AppendDisplayList(item)
        Next
        IsilonArchiveView.Form.ReflectExperItems()
        IsilonArchiveView.Form.ReflectSyncCols()


    End Sub

    Private Sub IsilonArchiveViewReListEventHandler()

        Relist()

    End Sub

    Private Sub DivaLocalScanArchivedServerPathEventHandler(idx As Integer)

        IsilonArchiveView.Status = String.Format("Server {0}", DivaLocalScan.ServerPathList(idx))
        IsilonArchiveView.Form.ReflectList()

    End Sub

    Private Sub DeleteServerCopy()

        If IsilonArchiveView.DeleteString.Substring(0, 6).ToLower = "server" Then
            Dim path = IsilonArchiveView.DeleteString.Substring(7)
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

    Private Sub IsilonArchiveViewDeleteServerCopyEventHandler()

        DeleteServerCopy()

        IsilonArchiveView.Form.ReflectClearCols()
        ClearViewLists()
        ScanThread()

    End Sub

    Private Sub RefreshSelectedInfo()

        DivaLocalScan.ReScanPaths()

        IsilonArchiveView.PathList = DivaLocalScan.PathList
        IsilonArchiveView.UserList = DivaLocalScan.UserList
        IsilonArchiveView.NciUserList = DivaLocalScan.NciUserList
        IsilonArchiveView.RunList = DivaLocalScan.RunList
        IsilonArchiveView.DateList = DivaLocalScan.DateList
        IsilonArchiveView.ServerFlag = DivaLocalScan.ServerFlagList
        IsilonArchiveView.ReadyFlag = DivaLocalScan.ReadyFlagList

        IsilonArchiveView.Form.ReflectExperItems()
        IsilonArchiveView.Form.ReflectSyncCols()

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

    Private Sub AssignUser()

        CurrentPath = IsilonArchiveView.PathList(IsilonArchiveView.FilteredIndex)

        Dim tmp = New DivaLibrary.DivaExper(CurrentPath)
        If tmp.AddUser("user", IsilonArchiveView.AssignUser) Then
            DivaLocalScan.DivaInfoCacheHash(CurrentPath).NciUser = IsilonArchiveView.AssignUser
            RefreshSelectedInfo()
        End If


    End Sub

    Private Sub IsilonArchiveViewAssignUserEventHandler()

        AssignUser()

    End Sub

    Private mDivaDVDPresenter = Nothing
    Public ReadOnly Property DivaDVDPresenter() As DivaDVDPresenter.DivaDVDPresenter
        Get
            If mDivaDVDPresenter Is Nothing Then mDivaDVDPresenter = New DivaDVDPresenter.DivaDVDPresenter
            Return mDivaDVDPresenter
        End Get
    End Property

    Private Sub IsilonArchiveViewDivaDVDEventHandler()

        DivaDVDPresenter.OpenForm()

    End Sub

    Private Sub SettingsViewChangeLocalRootEventHandler()

        LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", SettingsView.CurrentDivaSourceRoot)
        IsilonArchiveView.CurrentDivaSourceRoot = SettingsView.CurrentDivaSourceRoot
        DivaLibrary.DivaScan.DivaRoot = SettingsView.CurrentDivaSourceRoot
        SettingsView.Form.ReflectLocalRoot()
        IsilonArchiveView.Form.ReflectLocalRoot()

    End Sub

    Private Sub IsilonArchiveViewSelectionChangeEventHandler()

        If Not IsilonArchiveView.FilteredIndex = -1 Then
            IsilonArchiveView.Status = IsilonArchiveView.PathList(IsilonArchiveView.FilteredIndex)
            IsilonArchiveView.Form.ReflectStatus()
            IsilonArchiveView.CurrentArchive = IsilonArchiveView.PathList(IsilonArchiveView.FilteredIndex)
        End If

    End Sub

    Private Sub IsilonArchiveViewManagementEventHandler()

        TriggerManagementEvent()

    End Sub

End Class
