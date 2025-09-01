Imports DivaRestoreModel

Public Class DivaConfigPresenter

    Private mAdminDivaView = Nothing
    Public ReadOnly Property AdminDivaView() As AdminView.AdminDivaView
        Get
            If mAdminDivaView Is Nothing Then mAdminDivaView = New AdminView.AdminDivaView
            Return mAdminDivaView
        End Get
    End Property

    Private mDataGridTableView = Nothing
    Public ReadOnly Property DataGridTableView() As AdminView.DataGridTableView
        Get
            If mDataGridTableView Is Nothing Then mDataGridTableView = New AdminView.DataGridTableView
            Return mDataGridTableView
        End Get
    End Property

    Private mTableThread As Threading.Thread
    Public Property TableThread() As Threading.Thread
        Get
            Return mTableThread
        End Get
        Set(ByVal value As Threading.Thread)
            mTableThread = value
        End Set
    End Property

    Public Sub OpenManagementForm()

        AddHandler DataGridTableView.LoadEvent, AddressOf IsilonTableViewLoadEventHandler

        AddHandler AdminDivaView.LoadEvent, AddressOf AdminDivaViewLoadEventHandler
        AddHandler AdminDivaView.ScanDivaEvent, AddressOf AdminDivaViewScanDivaEventHandler
        AddHandler AdminDivaView.CheckPathEvent, AddressOf AdminDivaViewCheckPathEventHandler
        AddHandler AdminDivaView.ProcessPathEvent, AddressOf AdminDivaViewProcessPathEventHandler
        AddHandler AdminDivaView.InsertUserInfoEvent, AddressOf AdminDivaViewInsertUserInfoEventHandler
        AddHandler AdminDivaView.DBCompareEvent, AddressOf AdminDivaViewDBCompareEventHandler

        AddHandler AdminDivaView.InsertAllPathsEvent, AddressOf AdminDivaViewInsertAllPathsEventHandler
        AddHandler AdminDivaView.UserRecordEvent, AddressOf AdminDivaViewUserRecordEventHandler
        AddHandler AdminDivaView.ScanReservedEvent, AddressOf AdminDivaViewScanReservedEventHandler
        AddHandler AdminDivaView.AbortEvent, AddressOf AdminDivaViewAbortEventHandler

        AddHandler AdminDivaView.IsilonCheckQueueEvent, AddressOf AdminDivaViewIsilonCheckQueueEventHandler
        AddHandler AdminDivaView.IsilonTransferEvent, AddressOf AdminDivaViewIsilonTransferEventHandler

        AddHandler AdminDivaView.IsilonMissingFlagEvent, AddressOf AdminDivaViewIsilonMissingFlagEventHandler
        AddHandler AdminDivaView.RootChangeFlagEvent, AddressOf AdminDivaViewRootChangeFlagEventHandler

        AddHandler AdminDivaView.InsertPathEvent, AddressOf AdminDivaViewInsertPathEventHandler
        AddHandler AdminDivaView.VerifyInfoEvent, AddressOf AdminDivaViewVerifyRunInfoEventHandler

        AddHandler AdminDivaView.RetrieveInfoEvent, AddressOf AdminDivaViewRetrieveFcsRunInfoEventHandler
        AddHandler AdminDivaView.RetrieveLocationEvent, AddressOf AdminDivaViewRetrieveFcsRunLocationEventHandler

        AddHandler AdminDivaView.GlobalLocateEvent, AddressOf AdminDivaViewGlobalLocateEventHandler

        '        OpenTableThread()
        AdminDivaView.OpenForm()

    End Sub

    Private Sub AdminDivaViewGlobalLocateEventHandler()

        GlobalLocatePresenter = New GlobalLocatePresenter.GlobalLocatePresenter
        GlobalLocatePresenter.OpenPresenter()

    End Sub

    Private mGlobalLocatePresenter As GlobalLocatePresenter.GlobalLocatePresenter
    Public Property GlobalLocatePresenter() As GlobalLocatePresenter.GlobalLocatePresenter
        Get
            Return mGlobalLocatePresenter
        End Get
        Set(ByVal value As GlobalLocatePresenter.GlobalLocatePresenter)
            mGlobalLocatePresenter = value
        End Set
    End Property

    Private mDBAllTables As DBMaintenanceModel.DBAllTables
    Public Property DBAllTables() As DBMaintenanceModel.DBAllTables
        Get
            If mDBAllTables Is Nothing Then mDBAllTables = New DBMaintenanceModel.DBAllTables
            Return mDBAllTables
        End Get
        Set(value As DBMaintenanceModel.DBAllTables)
            mDBAllTables = New DBMaintenanceModel.DBAllTables
        End Set
    End Property

    Private Sub DataGridTableViewChangeTableEventHandler()

        DataGridTableView.Status = String.Format("Loading {0}...", DataGridTableView.CurrentTable)
        DataGridTableView.Form.ReflectStatus()
        DBAllTables = New DBMaintenanceModel.DBAllTables
        DBAllTables.TableName = DataGridTableView.CurrentTable
        DBAllTables.RetrieveCurrentTable()
        DataGridTableView.MyDataTable = DBAllTables.MyDataTable
        DataGridTableView.Form.ReflectDataTable()
        DataGridTableView.Status = String.Format("Loaded {0} rows", DataGridTableView.MyDataTable.Rows.Count)
        DataGridTableView.Form.ReflectStatus()

    End Sub


    Private mDivaInsertList As List(Of String)
    Public Property DivaInsertList() As List(Of String)
        Get
            Return mDivaInsertList
        End Get
        Set(ByVal value As List(Of String))
            mDivaInsertList = value
        End Set
    End Property

    Private mFullDivaTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableAdapter() As DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableAdapter Is Nothing Then mFullDivaTableAdapter = New DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableAdapter
        End Get
    End Property

    Private Sub AdminDivaViewDBCompareEventHandler()

        Dim rows = FullDivaTableAdapter.GetData
        Dim FullFcsRunsTableRows = (From row In rows Select row.DivaPath).ToList
        Dim results = (From line In FullFcsRunsTableRows Select line).Where(Function(X) X.Contains(AdminDivaView.CurrentServerRoot)).ToList
        DivaInsertList = AdminDivaView.RootList.Except(results).ToList


        'OrmFullDivaTable = New OrmDivaModel.OrmFullDivaTable
        'Dim FullFcsRunsTableRows = OrmFullDivaTable.FullDivaTableList
        'Dim FullFcsRunsTablePathList = (From row In FullFcsRunsTableRows Select row.DivaPath).ToList
        'Dim results = (From line In FullFcsRunsTablePathList Select line).Where(Function(X) X.Contains(AdminDivaView.CurrentServerRoot)).ToList
        'DivaInsertList = AdminDivaView.RootList.Except(results).ToList

        AdminDivaView.RootList = DivaInsertList
        AdminDivaView.Form.ReflectExperList()

    End Sub

    'Private mDivaUserTable As DBTableClasses.DBDivaUserTable
    'Public Property DivaUserTable() As DBTableClasses.DBDivaUserTable
    '    Get
    '        Return mDivaUserTable
    '    End Get
    '    Set(ByVal value As DBTableClasses.DBDivaUserTable)
    '        mDivaUserTable = value
    '    End Set
    'End Property
    Private Sub AdminDivaViewInsertUserInfoEventHandler()

        'DivaUserTable = New DBTableClasses.DBDivaUserTable(ScanServer.DivaUserList)
        'AddHandler DivaUserTable.InsertPathEvent, AddressOf DivaUserTableInsertPathEventHandler
        'AddHandler DivaUserTable.InsertDoneEvent, AddressOf DivaUserTableInsertDoneEventHandler
        '        DivaUserTable.ProcessList()

    End Sub

    Private Sub DivaUserTableInsertDoneEventHandler(flg As Boolean)

        AdminDivaView.Status = "Done"
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub DivaUserTableInsertPathEventHandler(info As String)

        AdminDivaView.Status = info
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub AdminDivaViewAbortEventHandler()

        If OrmFullDivaTable IsNot Nothing Then
            If OrmFullDivaTable.RunningFlag Then
                OrmFullDivaTable.AbortFlag = True
            End If
        End If

        If FullDivaScan IsNot Nothing Then
            If FullDivaScan.RunningFlag Then
                FullDivaScan.AbortFlag = True
            End If
        End If


    End Sub

    Private mCurrentXmlList As String
    Public ReadOnly Property CurrentXmlList() As String
        Get
            Return String.Format("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\Databases\Exper\{0}.xml", AdminDivaView.CurrentServerRoot.GetHashCode)
        End Get
    End Property

    Private Sub AdminDivaViewRootChangeFlagEventHandler()

        PersistentList = New PersistentXmlList(CurrentXmlList)
        AdminDivaView.RootList = PersistentList.PathList
        AdminDivaView.Form.ReflectExperList()


        'Dim patharr = AdminDivaView.CurrentServerRoot.Split("\")
        'PersistentList = New PersistentXmlList(String.Format("{0}.Xml", patharr(2)))
        'AdminDivaView.RootList = PersistentList.PathList
        'AdminDivaView.Form.ReflectExperList()

    End Sub

    Private mFullDivaScan As OrmDivaModel.OrmFullDivaScan
    Public Property FullDivaScan() As OrmDivaModel.OrmFullDivaScan
        Get
            Return mFullDivaScan
        End Get
        Set(ByVal value As OrmDivaModel.OrmFullDivaScan)
            mFullDivaScan = value
        End Set
    End Property

    'Private mReservedRunsScan As DBFcsRunsModel.ReservedRunsScan
    'Public Property ReservedRunsScan() As DBFcsRunsModel.ReservedRunsScan
    '    Get
    '        Return mReservedRunsScan
    '    End Get
    '    Set(ByVal value As DBFcsRunsModel.ReservedRunsScan)
    '        mReservedRunsScan = value
    '    End Set
    'End Property

    Private Sub AdminDivaViewScanDivaEventHandler()

        FullDivaScan = New OrmDivaModel.OrmFullDivaScan
        FullDivaScan.DBInsertFlag = AdminDivaView.DBInsertFlag
        If AdminDivaView.ScanAllRootsFlag Then
            FullDivaScan.ResetFullRootList()
        Else
            If Not FullDivaScan.SetSingleRoot(AdminDivaView.CurrentServerRoot) Then Exit Sub
        End If
        AddHandler FullDivaScan.DivaFoundEvent, AddressOf FullDivaScanDivaFoundEventHandler
        AddHandler FullDivaScan.DivaScanDoneEvent, AddressOf FullDivaScanDivaScanDoneEventHandler

        FullDivaScan.LaunchScanDiva()

    End Sub

    Private Sub FullDivaScanDivaScanDoneEventHandler(cnt As Integer)

        AdminDivaView.ResultsList = FullDivaScan.ResultsList
        AdminDivaView.Form.ReflectResults()

        PersistentList = New PersistentXmlList(CurrentXmlList)
        PersistentList.SetList(FullDivaScan.ResultsList)
        PersistentList.Save()


    End Sub

    Private Sub AdminDivaViewScanReservedEventHandler()

        'ReservedRunsScan = New DBFcsRunsModel.ReservedRunsScan
        'ReservedRunsScan.DBInsertFlag = AdminDivaView.DBInsertFlag
        'If AdminDivaView.ScanAllRootsFlag Then
        '    ReservedRunsScan.ResetFullRootList()
        'Else
        '    If Not ReservedRunsScan.SetSingleRoot(AdminDivaView.CurrentServerRoot) Then Exit Sub
        'End If
        'AddHandler ReservedRunsScan.ReserveFoundEvent, AddressOf ReservedRunsScanReserveFoundEventHandler
        'AddHandler ReservedRunsScan.ReserveScanDoneEvent, AddressOf ReservedRunsScanReserveScanDoneEventHandler

        'ReservedRunsScan.LaunchScanReservedRuns()

    End Sub

    Private Sub ReservedRunsScanReserveScanDoneEventHandler(cnt As Integer)

        'AdminDivaView.ResultsList = ReservedRunsScan.ResultsList
        'AdminDivaView.Form.ReflectResults()

    End Sub

    Private Sub FullDivaScanDivaFoundEventHandler(path As String)

        AdminDivaView.Status = String.Format("Found {0}", path)
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub AdminDivaViewUserRecordEventHandler()



    End Sub


    'Private mDBSearch As IsilonDatabaseModel.IsilonDBSearch
    'Public Property DBSearch() As IsilonDatabaseModel.IsilonDBSearch
    '    Get
    '        Return mDBSearch
    '    End Get
    '    Set(ByVal value As IsilonDatabaseModel.IsilonDBSearch)
    '        mDBSearch = value
    '    End Set
    'End Property
    Private Sub AdminDivaViewIsilonMissingFlagEventHandler()

        'If AdminDivaView.MissingFlag Then
        '    If DBSearch Is Nothing Then DBSearch = New IsilonDatabaseModel.IsilonDBSearch(AdminDivaView.FullList)
        '    AdminDivaView.RootList = DBSearch.MissingList
        'Else
        '    AdminDivaView.RootList = AdminDivaView.FullList
        'End If
        'AdminDivaView.Form.ReflectExperList()

    End Sub

    Private Sub OpenTableThread()

        'If AdminDivaView.Form.IsDisposed Then mAdminDivaView = New RunTrackerView.TrackerScanView

        'DataGridTableView.OpenForm()
        'DataGridTableView.MyDataTable = ConnectDB.MyDataTable
        'DataGridTableView.Form.ReflectDataTable()

    End Sub

    Public Sub LaunchTableThread()

        TableThread = New Threading.Thread(New Threading.ThreadStart(AddressOf OpenTableThread))
        TableThread.Name = "Table Form"
        TableThread.Start()

    End Sub


    Private Sub IsilonTableViewLoadEventHandler()



    End Sub

    'Private mIsilonArchive As IsilonModel.IsilonArchive
    'Public Property IsilonArchive() As IsilonModel.IsilonArchive
    '    Get
    '        Return mIsilonArchive
    '    End Get
    '    Set(ByVal value As IsilonModel.IsilonArchive)
    '        mIsilonArchive = value
    '    End Set
    'End Property

    Private Sub AdminDivaViewIsilonTransferEventHandler()

        'IsilonArchive = New IsilonModel.IsilonArchive(CurrentExper)

        'AdminDivaView.RunningProgress = 0
        'AdminDivaView.MaxProgress = CurrentExper.ExperDiskSpace
        'AdminDivaView.Form.InitializeProgress()

        'AddHandler IsilonArchive.TransferEvent, AddressOf IsilonArchiveTransferEventHandler
        'AddHandler IsilonArchive.TransferDoneEvent, AddressOf IsilonArchiveTransferDoneEventHandler
        'IsilonArchive.LaunchTransfer()

    End Sub

    Private Sub IsilonArchiveTransferDoneEventHandler(cnt As Integer)

        'AdminDivaView.RunningProgress = CurrentExper.ExperDiskSpace
        'AdminDivaView.Form.ReflectProgress()

        'AdminDivaView.Status = String.Format("Archived {0} files", cnt)
        'AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonArchiveTransferEventHandler(path As String, sz As Integer)

        AdminDivaView.RunningProgress += sz
        AdminDivaView.Form.ReflectProgress()

        AdminDivaView.Status = path
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub DataGridTableViewLoadEventHandler()

        DataGridTableView.ServerRootList = FcsRunRoots
        DataGridTableView.Form.ReflectRootList()


        'DataGridTableView.CurrentTable = DatabaseConfigView.CurrentTable
        'DataGridTableView.TableList = DatabaseConfigView.TableList

        'DataGridTableView.Form.ReflectTableList()

    End Sub

    'Check if experiment is currently on Isilon storage, if not copy and insert into database
    ' dgp xyzzy
    Private Sub AdminDivaViewIsilonCheckQueueEventHandler()

        IsilonTransferPresenter.OpenFormQueue()

    End Sub

    Private Sub AdminDivaViewProcessPathEventHandler()

        'If DBExperPaths.PathsExist Then
        '    Dim info = DBExperPaths.PathList
        'End If


        'IsilonDBUpdate = New IsilonDatabaseModel.lsilonDBUpdate(ConnectDB.MissingKeyList)
        'AddHandler IsilonDBUpdate.DBUpdateFoundEvent, AddressOf IsilonDBUpdateDBUpdateFoundEventHandler
        'AddHandler IsilonDBUpdate.DBUpdateDoneEvent, AddressOf IsilonDBUpdateDBUpdateDoneEventHandler
        'IsilonDBUpdate.LaunchScanThread()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateDoneEventHandler(cnt As Integer)

        AdminDivaView.Status = String.Format("Done - {0} updated", cnt)
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateFoundEventHandler(path As String)

        AdminDivaView.Status = path
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private Sub AdminDivaViewVerifyRunInfoEventHandler()

        'ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        'AdminDivaView.MissingCount = ConnectDB.VerifyRunInfo
        'AdminDivaView.Form.ReflectMissingFound()

        'OpenTableThread()


    End Sub

    Private filehash As Hashtable
    Private Sub RecursiveSearch(path As String)

        Try
            If System.IO.Directory.Exists(path) Then
                If System.IO.Directory.GetDirectories(path).Count = 0 Then
                    If Not System.IO.Directory.GetFiles(path).Count = 0 Then
                        For Each item In System.IO.Directory.GetFiles(path)
                            Using fs As IO.FileStream = New IO.FileStream(item, IO.FileMode.Open)
                                Dim hFile = fs.SafeFileHandle.DangerousGetHandle()
                                Dim info5 = hFile.ToString
                                If Not filehash.ContainsKey(info5) Then
                                    filehash.Add(info5, item)
                                Else
                                    Dim info7 = item
                                    Dim info8 = info5
                                    Dim info9 = filehash(info5)
                                    Dim info10 = ""
                                End If
                            End Using

                        Next
                    End If
                Else
                    For Each item In System.IO.Directory.GetDirectories(path)
                        RecursiveSearch(item)
                    Next
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    'Private mFcsFileInfo As FcsFileInfo.FcsFileInfo
    'Public Property FcsFileInfo() As FcsFileInfo.FcsFileInfo
    '    Get
    '        Return mFcsFileInfo
    '    End Get
    '    Set(ByVal value As FcsFileInfo.FcsFileInfo)
    '        mFcsFileInfo = value
    '    End Set
    'End Property

    'Private mCurrentExper As IsilonModel.DivaExper
    'Public Property CurrentExper() As IsilonModel.DivaExper
    '    Get
    '        Return mCurrentExper
    '    End Get
    '    Set(ByVal value As IsilonModel.DivaExper)
    '        mCurrentExper = value
    '    End Set
    'End Property

    Private mIsilonTransferPresenter As IsilonTransferPresenter.IsilonTransferPresenter
    Public ReadOnly Property IsilonTransferPresenter() As IsilonTransferPresenter.IsilonTransferPresenter
        Get
            If mIsilonTransferPresenter Is Nothing Then mIsilonTransferPresenter = New IsilonTransferPresenter.IsilonTransferPresenter
            Return mIsilonTransferPresenter
        End Get
    End Property

    ' dgp xyzzy
    Private Sub AdminDivaViewCheckPathEventHandler()

        IsilonTransferPresenter.CurrentPath = AdminDivaView.CurrentPath
        IsilonTransferPresenter.OpenFormRecording()

    End Sub

    'Private mLocationRecord As IsilonModel.IsilonLocationRecord
    'Public Property LocationRecord() As IsilonModel.IsilonLocationRecord
    '    Get
    '        Return mLocationRecord
    '    End Get
    '    Set(ByVal value As IsilonModel.IsilonLocationRecord)
    '        mLocationRecord = value
    '    End Set
    'End Property

    Private mOrmFullDivaTable As OrmDivaModel.OrmFullDivaTable
    Public Property OrmFullDivaTable() As OrmDivaModel.OrmFullDivaTable
        Get
            Return mOrmFullDivaTable
        End Get
        Set(ByVal value As OrmDivaModel.OrmFullDivaTable)
            mOrmFullDivaTable = value
        End Set
    End Property

    Private mDBFullDivaTableList As List(Of DBTableClasses.FullDivaTable)
    Public Property DBFulldivaTableList() As List(Of DBTableClasses.FullDivaTable)
        Get
            Return mDBFullDivaTableList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullDivaTable))
            mDBFullDivaTableList = value
        End Set
    End Property

    Private Sub AdminDivaViewInsertAllPathsEventHandler()

        DBFulldivaTableList = New List(Of DBTableClasses.FullDivaTable)
        For Each item In AdminDivaView.RootList
            DBFulldivaTableList.Add(New DBTableClasses.FullDivaTable(item))
        Next

        OrmFullDivaTable = New OrmDivaModel.OrmFullDivaTable

        AddHandler OrmFullDivaTable.DivaFoundEvent, AddressOf FullDivaScanDivaFoundEventHandler
        AddHandler OrmFullDivaTable.DivaRecordDoneEvent, AddressOf FullDivaScanDivaRecordDoneEventHandler

        OrmFullDivaTable.LaunchRecordList(DBFulldivaTableList)

    End Sub

    Private Sub FullDivaScanDivaRecordDoneEventHandler(cnt As Integer)



    End Sub

    Private Sub InsertPath()

        'AdminDivaView.Status = String.Format("Insert {0}", AdminDivaView.CurrentPath)
        'AdminDivaView.Form.ReflectStatus()

        'LocationRecord = New IsilonModel.IsilonLocationRecord
        'LocationRecord.Path = CurrentExper.LocalPath
        'LocationRecord.Checksum = CurrentExper.ExperChecksumString
        'LocationRecord.UniqueName = CurrentExper.NewUniquePath

        'If (ConnectDB.InsertLocationInfo(LocationRecord)) Then
        '    AdminDivaView.PathFound = True
        '    AdminDivaView.CurrentPath = CurrentExper.LocalPath
        '    AdminDivaView.Form.ReflectPathFound()
        'End If

    End Sub

    Private Sub AdminDivaViewInsertPathEventHandler()

        InsertPath()

    End Sub

    Private Sub AdminDivaViewRetrieveFcsRunLocationEventHandler()

        'ConnectDB = New IsilonDatabaseModel.IsilonDBConnection
        'ConnectDB.RetrieveFcsRunsLocation()

        'OpenTableThread()

    End Sub

    'Private mConnectDB As IsilonDatabaseModel.IsilonDBConnection
    'Public Property ConnectDB() As IsilonDatabaseModel.IsilonDBConnection
    '    Get
    '        Return mConnectDB
    '    End Get
    '    Set(ByVal value As IsilonDatabaseModel.IsilonDBConnection)
    '        mConnectDB = value
    '    End Set
    'End Property
    Private Sub AdminDivaViewRetrieveFcsRunInfoEventHandler()

        'ConnectDB = New IsilonDatabaseModel.IsilonDBConnection
        'ConnectDB.RetrieveFcsRunsInfo()

        'OpenTableThread()

    End Sub

    'Private mScanServer As IsilonModel.IsilonDivaServerScan
    'Public Property ScanServer() As IsilonModel.IsilonDivaServerScan
    '    Get
    '        Return mScanServer
    '    End Get
    '    Set(ByVal value As IsilonModel.IsilonDivaServerScan)
    '        mScanServer = value
    '    End Set
    'End Property

    'Private Sub ScanServerExperimentFoundHandler(info As IsilonModel.DivaUserInfo)

    '    DivaUserTable.InsertOneIntoDatabase(info)

    'End Sub

    Private mPersistentList = Nothing
    Public Property PersistentList() As PersistentXmlList
        Get
            Return mPersistentList
        End Get
        Set(value As PersistentXmlList)
            mPersistentList = value
        End Set
    End Property

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    'Private mDBExperPaths = Nothing
    'Public ReadOnly Property DBExperPaths() As DBAccessModel.DBExperPaths
    '    Get
    '        If mDBExperPaths Is Nothing Then mDBExperPaths = New DBAccessModel.DBExperPaths
    '        Return mDBExperPaths
    '    End Get
    'End Property

    Private Sub ScanServerExperimentScanDoneHandler(cnt As Integer)

        'PersistentList.SetList(ScanServer.FullPathList)
        'PersistentList.Save()
        'AdminDivaView.RootList = ScanServer.FullPathList
        'AdminDivaView.FullList = AdminDivaView.RootList

        'AdminDivaView.Form.ReflectExperList()

        'AdminDivaView.MissingFlag = False
        'AdminDivaView.Form.ReflectMissingFlag()
        'AdminDivaView.DisableFlag = False

    End Sub

    Private Sub ScanServerExperimentFoundHandlerX(path As String)

        AdminDivaView.Status = path
        AdminDivaView.Form.ReflectStatus()

    End Sub

    Private mDBTables As DBAccessModel.DBTables
    Public Property DBTables() As DBAccessModel.DBTables
        Get
            Return mDBTables
        End Get
        Set(ByVal value As DBAccessModel.DBTables)
            mDBTables = value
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

    Private Sub AdminDivaViewLoadEventHandler()

        DBTables = New DBAccessModel.DBTables
        AdminDivaView.TableList = DBTables.DBTableList
        AdminDivaView.Form.ReflectTableList()

        'PersistentList = New PersistentXmlList("TestList.xml")
        'AdminDivaView.RootList = PersistentList.PathList
        'AdminDivaView.FullList = AdminDivaView.RootList

        AdminDivaView.ServerRootList = FcsRunRoots
        AdminDivaView.Form.ReflectRootList()

        'AdminDivaView.Form.ReflectExperList()

    End Sub

End Class
