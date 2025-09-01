Public Class DivaTrackerScanPresenter

    Private mRunTrackerScanView = Nothing
    Public ReadOnly Property RunTrackerScanView() As RunTrackerView.TrackerScanView
        Get
            If mRunTrackerScanView Is Nothing Then mRunTrackerScanView = New RunTrackerView.TrackerScanView
            Return mRunTrackerScanView
        End Get
    End Property

    Private mIsilonTableView = Nothing
    Public ReadOnly Property IsilonTableView() As RunTrackerView.IsilonTableView
        Get
            If mIsilonTableView Is Nothing Then mIsilonTableView = New RunTrackerView.IsilonTableView
            Return mIsilonTableView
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

        AddHandler IsilonTableView.LoadEvent, AddressOf IsilonTableViewLoadEventHandler

        AddHandler RunTrackerScanView.LoadEvent, AddressOf RunTrackerScanViewLoadEventHandler
        AddHandler RunTrackerScanView.ScanFcsEvent, AddressOf RunTrackerScanViewScanEventHandler
        AddHandler RunTrackerScanView.CheckPathEvent, AddressOf RunTrackerScanViewCheckPathEventHandler
        AddHandler RunTrackerScanView.ProcessPathEvent, AddressOf RunTrackerScanViewProcessPathEventHandler
        AddHandler RunTrackerScanView.InsertUserInfoEvent, AddressOf RunTrackerScanViewInsertUserInfoEventHandler

        AddHandler RunTrackerScanView.InsertAllPathsEvent, AddressOf RunTrackerScanViewInsertAllPathsEventHandler
        AddHandler RunTrackerScanView.IsilonCheckArchiveEvent, AddressOf RunTrackerScanViewIsilonCheckArchiveEventHandler
        AddHandler RunTrackerScanView.UserRecordEvent, AddressOf RunTrackerScanViewUserRecordEventHandler
        AddHandler RunTrackerScanView.ScanReservedEvent, AddressOf RunTrackerScanViewScanReservedEventHandler
        AddHandler RunTrackerScanView.AbortScanEvent, AddressOf RunTrackerScanViewAbortScanEventHandler

        AddHandler RunTrackerScanView.IsilonArchiveEvent, AddressOf RunTrackerScanViewIsilonArchiveEventHandler
        AddHandler RunTrackerScanView.IsilonMissingFlagEvent, AddressOf RunTrackerScanViewIsilonMissingFlagEventHandler
        AddHandler RunTrackerScanView.RootChangeFlagEvent, AddressOf RunTrackerScanViewRootChangeFlagEventHandler

        AddHandler RunTrackerScanView.InsertPathEvent, AddressOf RunTrackerScanViewInsertPathEventHandler
        AddHandler RunTrackerScanView.VerifyInfoEvent, AddressOf RunTrackerScanViewVerifyRunInfoEventHandler

        AddHandler RunTrackerScanView.RetrieveInfoEvent, AddressOf RunTrackerScanViewRetrieveFcsRunInfoEventHandler
        AddHandler RunTrackerScanView.RetrieveLocationEvent, AddressOf RunTrackerScanViewRetrieveFcsRunLocationEventHandler

        '        OpenTableThread()
        RunTrackerScanView.OpenForm()

    End Sub

    Private mDivaUserTable As IsilonDatabaseModel.DBDivaUserTable
    Public Property DivaUserTable() As IsilonDatabaseModel.DBDivaUserTable
        Get
            Return mDivaUserTable
        End Get
        Set(ByVal value As IsilonDatabaseModel.DBDivaUserTable)
            mDivaUserTable = value
        End Set
    End Property
    Private Sub RunTrackerScanViewInsertUserInfoEventHandler()

        DivaUserTable = New IsilonDatabaseModel.DBDivaUserTable(ScanServer.DivaUserList)
        AddHandler DivaUserTable.InsertPathEvent, AddressOf DivaUserTableInsertPathEventHandler
        AddHandler DivaUserTable.InsertDoneEvent, AddressOf DivaUserTableInsertDoneEventHandler
        '        DivaUserTable.ProcessList()

    End Sub

    Private Sub DivaUserTableInsertDoneEventHandler(flg As Boolean)

        RunTrackerScanView.Status = "Done"
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub DivaUserTableInsertPathEventHandler(info As String)

        RunTrackerScanView.Status = info
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub RunTrackerScanViewAbortScanEventHandler()

        If ScanServer IsNot Nothing Then
            ScanServer.AbortFlag = True
        End If

    End Sub

    Private Sub RunTrackerScanViewRootChangeFlagEventHandler()

        Dim patharr = RunTrackerScanView.CurrentServerRoot.Split("\")
        PersistentList = New PersistentXmlList(String.Format("{0}.Xml", patharr(2)))
        RunTrackerScanView.RootList = PersistentList.PathList
        RunTrackerScanView.Form.ReflectFcsRunList()

    End Sub

    Private mFullFcsRunsScan As DBFcsRunsModel.FullFcsRunsScan
    Public Property FullFcsRunsScan() As DBFcsRunsModel.FullFcsRunsScan
        Get
            Return mFullFcsRunsScan
        End Get
        Set(ByVal value As DBFcsRunsModel.FullFcsRunsScan)
            mFullFcsRunsScan = value
        End Set
    End Property

    Private mReservedRunsScan As DBFcsRunsModel.ReservedRunsScan
    Public Property ReservedRunsScan() As DBFcsRunsModel.ReservedRunsScan
        Get
            Return mReservedRunsScan
        End Get
        Set(ByVal value As DBFcsRunsModel.ReservedRunsScan)
            mReservedRunsScan = value
        End Set
    End Property
    Private Sub RunTrackerScanViewScanReservedEventHandler()

        ReservedRunsScan = New DBFcsRunsModel.ReservedRunsScan
        If RunTrackerScanView.ScanAllRootsFlag Then
            ReservedRunsScan.ResetFullRootList()
            ReservedRunsScan.ScanReservedRuns()
        Else
            If ReservedRunsScan.SetSingleRoot(RunTrackerScanView.CurrentServerRoot) Then
                ReservedRunsScan.ScanReservedRuns()
            End If
        End If

    End Sub

    Private Sub RunTrackerScanViewUserRecordEventHandler()



    End Sub


    Private mDBSearch As IsilonDatabaseModel.IsilonDBSearch
    Public Property DBSearch() As IsilonDatabaseModel.IsilonDBSearch
        Get
            Return mDBSearch
        End Get
        Set(ByVal value As IsilonDatabaseModel.IsilonDBSearch)
            mDBSearch = value
        End Set
    End Property
    Private Sub RunTrackerScanViewIsilonMissingFlagEventHandler()

        If RunTrackerScanView.MissingFlag Then
            If DBSearch Is Nothing Then DBSearch = New IsilonDatabaseModel.IsilonDBSearch(RunTrackerScanView.FullList)
            RunTrackerScanView.RootList = DBSearch.MissingList
        Else
            RunTrackerScanView.RootList = RunTrackerScanView.FullList
        End If
        RunTrackerScanView.Form.ReflectFcsRunList()

    End Sub

    Private Sub OpenTableThread()

        If RunTrackerScanView.Form.IsDisposed Then mRunTrackerScanView = New RunTrackerView.TrackerScanView

        IsilonTableView.OpenForm()
        IsilonTableView.MyDataTable = ConnectDB.MyDataTable
        IsilonTableView.Form.ReflectDataTable()

    End Sub

    Public Sub LaunchTableThread()

        TableThread = New Threading.Thread(New Threading.ThreadStart(AddressOf OpenTableThread))
        TableThread.Name = "Table Form"
        TableThread.Start()

    End Sub


    Private Sub IsilonTableViewLoadEventHandler()



    End Sub

    Private mIsilonArchive As IsilonModel.IsilonArchive
    Public Property IsilonArchive() As IsilonModel.IsilonArchive
        Get
            Return mIsilonArchive
        End Get
        Set(ByVal value As IsilonModel.IsilonArchive)
            mIsilonArchive = value
        End Set
    End Property

    Private Sub RunTrackerScanViewIsilonArchiveEventHandler()

        IsilonArchive = New IsilonModel.IsilonArchive(CurrentExper)

        RunTrackerScanView.RunningProgress = 0
        RunTrackerScanView.MaxProgress = CurrentExper.ExperDiskSpace
        RunTrackerScanView.Form.InitializeProgress()

        AddHandler IsilonArchive.TransferEvent, AddressOf IsilonArchiveTransferEventHandler
        AddHandler IsilonArchive.TransferDoneEvent, AddressOf IsilonArchiveTransferDoneEventHandler
        IsilonArchive.LaunchTransfer()

    End Sub

    Private Sub IsilonArchiveTransferDoneEventHandler(cnt As Integer)

        RunTrackerScanView.RunningProgress = CurrentExper.ExperDiskSpace
        RunTrackerScanView.Form.ReflectProgress()

        RunTrackerScanView.Status = String.Format("Archived {0} files", cnt)
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonArchiveTransferEventHandler(path As String, sz As Integer)

        RunTrackerScanView.RunningProgress += sz
        RunTrackerScanView.Form.ReflectProgress()

        RunTrackerScanView.Status = path
        RunTrackerScanView.Form.ReflectStatus()

    End Sub


    'Check if experiment is currently on Isilon storage, if not copy and insert into database
    Private Sub RunTrackerScanViewIsilonCheckArchiveEventHandler()

        CurrentExper = New IsilonModel.DivaExper(RunTrackerScanView.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScanView.IsilonPathFound = ConnectDB.CheckIsilonPath(RunTrackerScanView.CurrentPath)
        RunTrackerScanView.Form.ReflectIsilonPathFound()


    End Sub

    Private mIsilonDBUpdate As IsilonDatabaseModel.lsilonDBUpdate
    Public Property IsilonDBUpdate() As IsilonDatabaseModel.lsilonDBUpdate
        Get
            Return mIsilonDBUpdate
        End Get
        Set(ByVal value As IsilonDatabaseModel.lsilonDBUpdate)
            mIsilonDBUpdate = value
        End Set
    End Property

    Private Sub RunTrackerScanViewProcessPathEventHandler()

        If DBExperPaths.PathsExist Then
            Dim info = DBExperPaths.PathList
        End If


        IsilonDBUpdate = New IsilonDatabaseModel.lsilonDBUpdate(ConnectDB.MissingKeyList)
        AddHandler IsilonDBUpdate.DBUpdateFoundEvent, AddressOf IsilonDBUpdateDBUpdateFoundEventHandler
        AddHandler IsilonDBUpdate.DBUpdateDoneEvent, AddressOf IsilonDBUpdateDBUpdateDoneEventHandler
        IsilonDBUpdate.LaunchScanThread()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateDoneEventHandler(cnt As Integer)

        RunTrackerScanView.Status = String.Format("Done - {0} updated", cnt)
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateFoundEventHandler(path As String)

        RunTrackerScanView.Status = path
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub RunTrackerScanViewVerifyRunInfoEventHandler()

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScanView.MissingCount = ConnectDB.VerifyRunInfo
        RunTrackerScanView.Form.ReflectMissingFound()

        OpenTableThread()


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

    Private mFcsFileInfo As FcsFileInfo.FcsFileInfo
    Public Property FcsFileInfo() As FcsFileInfo.FcsFileInfo
        Get
            Return mFcsFileInfo
        End Get
        Set(ByVal value As FcsFileInfo.FcsFileInfo)
            mFcsFileInfo = value
        End Set
    End Property

    Private mCurrentExper As IsilonModel.DivaExper
    Public Property CurrentExper() As IsilonModel.DivaExper
        Get
            Return mCurrentExper
        End Get
        Set(ByVal value As IsilonModel.DivaExper)
            mCurrentExper = value
        End Set
    End Property
    Private Sub RunTrackerScanViewCheckPathEventHandler()

        CurrentExper = New IsilonModel.DivaExper(RunTrackerScanView.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScanView.PathFound = ConnectDB.CheckPath(RunTrackerScanView.CurrentPath)
        RunTrackerScanView.Form.ReflectPathFound()

        RunTrackerScanView.IsilonPathFound = True
        RunTrackerScanView.Form.ReflectIsilonPathFound()

    End Sub

    Private mLocationRecord As IsilonModel.IsilonLocationRecord
    Public Property LocationRecord() As IsilonModel.IsilonLocationRecord
        Get
            Return mLocationRecord
        End Get
        Set(ByVal value As IsilonModel.IsilonLocationRecord)
            mLocationRecord = value
        End Set
    End Property

    Private Sub RunTrackerScanViewInsertAllPathsEventHandler()

        For Each item In RunTrackerScanView.RootList

            CurrentExper = New IsilonModel.DivaExper(item)

            ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

            RunTrackerScanView.Status = String.Format("Checking {0}", CurrentExper.LocalPath)
            RunTrackerScanView.Form.ReflectStatus()

            If Not ConnectDB.CheckPath(CurrentExper.LocalPath) Then

                RunTrackerScanView.Status = String.Format("Inserting {0}", CurrentExper.LocalPath)
                RunTrackerScanView.Form.ReflectStatus()
                InsertPath()
                ConnectDB.UpdateRunInfo(CurrentExper)

            End If

        Next
        RunTrackerScanView.Status = String.Format("Done Inserting")
        RunTrackerScanView.Form.ReflectStatus()

    End Sub

    Private Sub InsertPath()

        RunTrackerScanView.Status = String.Format("Insert {0}", RunTrackerScanView.CurrentPath)
        RunTrackerScanView.Form.ReflectStatus()

        LocationRecord = New IsilonModel.IsilonLocationRecord
        LocationRecord.Path = CurrentExper.LocalPath
        LocationRecord.Checksum = CurrentExper.ExperChecksumString
        LocationRecord.UniqueName = CurrentExper.NewUniquePath

        If (ConnectDB.InsertLocationInfo(LocationRecord)) Then
            RunTrackerScanView.PathFound = True
            RunTrackerScanView.CurrentPath = CurrentExper.LocalPath
            RunTrackerScanView.Form.ReflectPathFound()
        End If

    End Sub

    Private Sub RunTrackerScanViewInsertPathEventHandler()

        InsertPath()

    End Sub

    Private Sub RunTrackerScanViewRetrieveFcsRunLocationEventHandler()

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection
        ConnectDB.RetrieveFcsRunsLocation()

        OpenTableThread()

    End Sub

    Private mConnectDB As IsilonDatabaseModel.IsilonDBConnection
    Public Property ConnectDB() As IsilonDatabaseModel.IsilonDBConnection
        Get
            Return mConnectDB
        End Get
        Set(ByVal value As IsilonDatabaseModel.IsilonDBConnection)
            mConnectDB = value
        End Set
    End Property
    Private Sub RunTrackerScanViewRetrieveFcsRunInfoEventHandler()

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection
        ConnectDB.RetrieveFcsRunsInfo()

        OpenTableThread()

    End Sub

    Private mScanServer As IsilonModel.IsilonDivaServerScan
    Public Property ScanServer() As IsilonModel.IsilonDivaServerScan
        Get
            Return mScanServer
        End Get
        Set(ByVal value As IsilonModel.IsilonDivaServerScan)
            mScanServer = value
        End Set
    End Property
    Private Sub RunTrackerScanViewScanEventHandler()

        ScanServer = New IsilonModel.IsilonDivaServerScan(CurrentUser)
        If DBExperPaths.PathsExist Then
            ScanServer.PathList = DBExperPaths.PathList
        End If

        ScanServer.ExperimentServerRoot = RunTrackerScanView.CurrentServerRoot

        AddHandler ScanServer.ExperimentFound, AddressOf ScanServerExperimentFoundHandler
        AddHandler ScanServer.ExperimentScanDone, AddressOf ScanServerExperimentScanDoneHandler

        DivaUserTable = New IsilonDatabaseModel.DBDivaUserTable
        AddHandler DivaUserTable.InsertPathEvent, AddressOf DivaUserTableInsertPathEventHandler
        AddHandler DivaUserTable.InsertDoneEvent, AddressOf DivaUserTableInsertDoneEventHandler

        ScanServer.LaunchScanThread()

    End Sub

    Private Sub ScanServerExperimentFoundHandler(info As IsilonModel.DivaUserInfo)

        DivaUserTable.InsertOneIntoDatabase(info)

    End Sub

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

    Private mDBExperPaths = Nothing
    Public ReadOnly Property DBExperPaths() As DBAccessModel.DBExperPaths
        Get
            If mDBExperPaths Is Nothing Then mDBExperPaths = New DBAccessModel.DBExperPaths
            Return mDBExperPaths
        End Get
    End Property

    Private Sub ScanServerExperimentScanDoneHandler(cnt As Integer)

        PersistentList.SetList(ScanServer.FullPathList)
        PersistentList.Save()
        RunTrackerScanView.RootList = ScanServer.FullPathList
        RunTrackerScanView.FullList = RunTrackerScanView.RootList

        RunTrackerScanView.Form.ReflectFcsRunList()

        RunTrackerScanView.MissingFlag = False
        RunTrackerScanView.Form.ReflectMissingFlag()
        RunTrackerScanView.DisableFlag = False

    End Sub

    Private Sub ScanServerExperimentFoundHandlerX(path As String)

        RunTrackerScanView.Status = path
        RunTrackerScanView.Form.ReflectStatus()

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

    Private Sub RunTrackerScanViewLoadEventHandler()

        DBTables = New DBAccessModel.DBTables
        RunTrackerScanView.TableList = DBTables.DBTableList
        RunTrackerScanView.Form.ReflectTableList()

        PersistentList = New PersistentXmlList("TestList.xml")
        RunTrackerScanView.RootList = PersistentList.PathList
        RunTrackerScanView.FullList = RunTrackerScanView.RootList

        RunTrackerScanView.ServerRootList = DBExperPaths.PathList
        RunTrackerScanView.Form.ReflectRootList()

        RunTrackerScanView.Form.ReflectFcsRunList()

        RunTrackerScanView.Form.ReflectFcsRunList()

    End Sub

End Class
