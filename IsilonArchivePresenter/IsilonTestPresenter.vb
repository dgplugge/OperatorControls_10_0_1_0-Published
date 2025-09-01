Public Class IsilonTestPresenter

    Private mIsilonTestView = Nothing
    Public ReadOnly Property IsilonTestView() As IsilonArchiveView.IsilonTestView
        Get
            If mIsilonTestView Is Nothing Then mIsilonTestView = New IsilonArchiveView.IsilonTestView
            Return mIsilonTestView
        End Get
    End Property

    Private mIsilonTableView = Nothing
    Public ReadOnly Property IsilonTableView() As IsilonArchiveView.IsilonTableView
        Get
            If mIsilonTableView Is Nothing Then mIsilonTableView = New IsilonArchiveView.IsilonTableView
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



    Public Sub OpenTestForm()

        AddHandler IsilonTableView.LoadEvent, AddressOf IsilonTableViewLoadEventHandler

        AddHandler IsilonTestView.LoadEvent, AddressOf IsilonTestViewLoadEventHandler
        AddHandler IsilonTestView.ScanEvent, AddressOf IsilonTestViewScanEventHandler
        AddHandler IsilonTestView.CheckPathEvent, AddressOf IsilonTestViewCheckPathEventHandler
        AddHandler IsilonTestView.ProcessPathEvent, AddressOf IsilonTestViewProcessPathEventHandler
        AddHandler IsilonTestView.InsertAllPathsEvent, AddressOf IsilonTestViewInsertAllPathsEventHandler
        AddHandler IsilonTestView.IsilonCheckArchiveEvent, AddressOf IsilonTestViewIsilonCheckArchiveEventHandler
        AddHandler IsilonTestView.IsilonArchiveEvent, AddressOf IsilonTestViewIsilonArchiveEventHandler
        AddHandler IsilonTestView.IsilonMissingFlagEvent, AddressOf IsilonTestViewIsilonMissingFlagEventHandler

        AddHandler IsilonTestView.InsertPathEvent, AddressOf IsilonTestViewInsertPathEventHandler
        AddHandler IsilonTestView.VerifyDivaInfoEvent, AddressOf IsilonTestViewVerifyRunInfoEventHandler

        AddHandler IsilonTestView.RetrieveDivaExperInfoEvent, AddressOf IsilonTestViewRetrieveFcsRunInfoEventHandler
        AddHandler IsilonTestView.RetrieveDivaExperLocationEvent, AddressOf IsilonTestViewRetrieveFcsRunLocationEventHandler

        '        OpenTableThread()
        IsilonTestView.OpenForm()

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
    Private Sub IsilonTestViewIsilonMissingFlagEventHandler()

        If IsilonTestView.MissingFlag Then
            If DBSearch Is Nothing Then DBSearch = New IsilonDatabaseModel.IsilonDBSearch(IsilonTestView.FullList)
            IsilonTestView.ExperimentList = DBSearch.MissingList
        Else
            IsilonTestView.ExperimentList = IsilonTestView.FullList
        End If
        IsilonTestView.Form.ReflectExperList()

    End Sub

    Private Sub OpenTableThread()

        If IsilonTestView.Form.IsDisposed Then mIsilonTestView = New IsilonArchiveView.IsilonTestView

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

    Private Sub IsilonTestViewIsilonArchiveEventHandler()

        IsilonArchive = New IsilonModel.IsilonArchive(CurrentExper)

        IsilonTestView.RunningProgress = 0
        IsilonTestView.MaxProgress = CurrentExper.ExperDiskSpace
        IsilonTestView.Form.InitializeProgress()

        AddHandler IsilonArchive.TransferEvent, AddressOf IsilonArchiveTransferEventHandler
        AddHandler IsilonArchive.TransferDoneEvent, AddressOf IsilonArchiveTransferDoneEventHandler
        IsilonArchive.LaunchTransfer()

    End Sub

    Private Sub IsilonArchiveTransferDoneEventHandler(cnt As Integer)

        IsilonTestView.RunningProgress = CurrentExper.ExperDiskSpace
        IsilonTestView.Form.ReflectProgress()

        IsilonTestView.Status = String.Format("Archived {0} files", cnt)
        IsilonTestView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonArchiveTransferEventHandler(path As String, sz As Integer)

        IsilonTestView.RunningProgress += sz
        IsilonTestView.Form.ReflectProgress()

        IsilonTestView.Status = path
        IsilonTestView.Form.ReflectStatus()

    End Sub


    'Check if experiment is currently on Isilon storage, if not copy and insert into database
    Private Sub IsilonTestViewIsilonCheckArchiveEventHandler()

        CurrentExper = New IsilonModel.DivaExper(IsilonTestView.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        IsilonTestView.IsilonPathFound = ConnectDB.CheckIsilonPath(IsilonTestView.CurrentPath)
        IsilonTestView.Form.ReflectIsilonPathFound()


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

    Private Sub IsilonTestViewProcessPathEventHandler()

        IsilonDBUpdate = New IsilonDatabaseModel.lsilonDBUpdate(ConnectDB.MissingKeyList)
        AddHandler IsilonDBUpdate.DBUpdateFoundEvent, AddressOf IsilonDBUpdateDBUpdateFoundEventHandler
        AddHandler IsilonDBUpdate.DBUpdateDoneEvent, AddressOf IsilonDBUpdateDBUpdateDoneEventHandler
        IsilonDBUpdate.LaunchScanThread()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateDoneEventHandler(cnt As Integer)

        IsilonTestView.Status = String.Format("Done - {0} updated", cnt)
        IsilonTestView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateFoundEventHandler(path As String)

        IsilonTestView.Status = path
        IsilonTestView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonTestViewVerifyRunInfoEventHandler()

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        IsilonTestView.MissingCount = ConnectDB.VerifyRunInfo
        IsilonTestView.Form.ReflectMissingFound()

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
    Private Sub IsilonTestViewCheckPathEventHandler()

        CurrentExper = New IsilonModel.DivaExper(IsilonTestView.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        IsilonTestView.PathFound = ConnectDB.CheckPath(IsilonTestView.CurrentPath)
        IsilonTestView.Form.ReflectPathFound()

        IsilonTestView.IsilonPathFound = True
        IsilonTestView.Form.ReflectIsilonPathFound()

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

    Private Sub IsilonTestViewInsertAllPathsEventHandler()

        For Each item In IsilonTestView.ExperimentList

            CurrentExper = New IsilonModel.DivaExper(item)

            ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

            IsilonTestView.Status = String.Format("Checking {0}", CurrentExper.LocalPath)
            IsilonTestView.Form.ReflectStatus()

            If Not ConnectDB.CheckPath(CurrentExper.LocalPath) Then

                IsilonTestView.Status = String.Format("Inserting {0}", CurrentExper.LocalPath)
                IsilonTestView.Form.ReflectStatus()
                InsertPath()
                ConnectDB.UpdateRunInfo(CurrentExper)

            End If

        Next
        IsilonTestView.Status = String.Format("Done Inserting")
        IsilonTestView.Form.ReflectStatus()

    End Sub

    Private Sub InsertPath()

        IsilonTestView.Status = String.Format("Insert {0}", IsilonTestView.CurrentPath)
        IsilonTestView.Form.ReflectStatus()

        LocationRecord = New IsilonModel.IsilonLocationRecord
        LocationRecord.Path = CurrentExper.LocalPath
        LocationRecord.Checksum = CurrentExper.ExperChecksumString
        LocationRecord.UniqueName = CurrentExper.NewUniquePath

        If (ConnectDB.InsertLocationInfo(LocationRecord)) Then
            IsilonTestView.PathFound = True
            IsilonTestView.CurrentPath = CurrentExper.LocalPath
            IsilonTestView.Form.ReflectPathFound()
        End If

    End Sub

    Private Sub IsilonTestViewInsertPathEventHandler()

        InsertPath()

    End Sub

    Private Sub IsilonTestViewRetrieveFcsRunLocationEventHandler()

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
    Private Sub IsilonTestViewRetrieveFcsRunInfoEventHandler()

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
    Private Sub IsilonTestViewScanEventHandler()

        ScanServer = New IsilonModel.IsilonDivaServerScan
        '        AddHandler ScanServer.ExperimentFound, AddressOf ScanServerExperimentFoundHandler
        AddHandler ScanServer.ExperimentScanDone, AddressOf ScanServerExperimentScanDoneHandler
        ScanServer.LaunchScanThread()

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

    Private Sub ScanServerExperimentScanDoneHandler(cnt As Integer)

        PersistentList.SetList(ScanServer.FullPathList)
        PersistentList.Save()
        IsilonTestView.ExperimentList = ScanServer.FullPathList
        IsilonTestView.FullList = IsilonTestView.ExperimentList

        IsilonTestView.Form.ReflectExperList()

        IsilonTestView.MissingFlag = False
        IsilonTestView.Form.ReflectMissingFlag()
        IsilonTestView.DisableFlag = False

    End Sub

    Private Sub ScanServerExperimentFoundHandler(path As String)

        IsilonTestView.Status = path
        IsilonTestView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonTestViewLoadEventHandler()

        PersistentList = New PersistentXmlList("TestList.xml")
        IsilonTestView.ExperimentList = PersistentList.PathList
        IsilonTestView.FullList = IsilonTestView.ExperimentList

        IsilonTestView.Form.ReflectExperList()

    End Sub

End Class
