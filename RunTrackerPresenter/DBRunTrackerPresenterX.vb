Public Class DBRunTrackerPresenterX

    Private mRunTrackerScan = Nothing
    Public ReadOnly Property RunTrackerScan() As RunTrackerView.RunTrackerScanView
        Get
            If mRunTrackerScan Is Nothing Then mRunTrackerScan = New RunTrackerView.RunTrackerScanView
            Return mRunTrackerScan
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

    Public Sub OpenTestForm()

        AddHandler IsilonTableView.LoadEvent, AddressOf IsilonTableViewLoadEventHandler

        AddHandler RunTrackerScan.LoadEvent, AddressOf RunTrackerScanLoadEventHandler
        AddHandler RunTrackerScan.ScanEvent, AddressOf RunTrackerScanScanEventHandler
        AddHandler RunTrackerScan.CheckPathEvent, AddressOf RunTrackerScanCheckPathEventHandler
        AddHandler RunTrackerScan.ProcessPathEvent, AddressOf RunTrackerScanProcessPathEventHandler
        AddHandler RunTrackerScan.InsertAllPathsEvent, AddressOf RunTrackerScanInsertAllPathsEventHandler
        AddHandler RunTrackerScan.IsilonCheckArchiveEvent, AddressOf RunTrackerScanIsilonCheckArchiveEventHandler
        AddHandler RunTrackerScan.IsilonArchiveEvent, AddressOf RunTrackerScanIsilonArchiveEventHandler
        AddHandler RunTrackerScan.IsilonMissingFlagEvent, AddressOf RunTrackerScanIsilonMissingFlagEventHandler

        AddHandler RunTrackerScan.InsertPathEvent, AddressOf RunTrackerScanInsertPathEventHandler
        AddHandler RunTrackerScan.VerifyDivaInfoEvent, AddressOf RunTrackerScanVerifyRunInfoEventHandler

        AddHandler RunTrackerScan.RetrieveDivaExperInfoEvent, AddressOf RunTrackerScanRetrieveFcsRunInfoEventHandler
        AddHandler RunTrackerScan.RetrieveDivaExperLocationEvent, AddressOf RunTrackerScanRetrieveFcsRunLocationEventHandler

        '        OpenTableThread()
        RunTrackerScan.OpenForm()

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
    Private Sub RunTrackerScanIsilonMissingFlagEventHandler()

        If RunTrackerScan.MissingFlag Then
            If DBSearch Is Nothing Then DBSearch = New IsilonDatabaseModel.IsilonDBSearch(RunTrackerScan.FullList)
            RunTrackerScan.ExperimentList = DBSearch.MissingList
        Else
            RunTrackerScan.ExperimentList = RunTrackerScan.FullList
        End If
        RunTrackerScan.Form.ReflectExperList()

    End Sub

    Private Sub OpenTableThread()

        If RunTrackerScan.Form.IsDisposed Then mRunTrackerScan = New RunTrackerView.RunTrackerScanView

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

    Private Sub RunTrackerScanIsilonArchiveEventHandler()

        IsilonArchive = New IsilonModel.IsilonArchive(CurrentExper)

        RunTrackerScan.RunningProgress = 0
        RunTrackerScan.MaxProgress = CurrentExper.ExperDiskSpace
        RunTrackerScan.Form.InitializeProgress()

        AddHandler IsilonArchive.TransferEvent, AddressOf IsilonArchiveTransferEventHandler
        AddHandler IsilonArchive.TransferDoneEvent, AddressOf IsilonArchiveTransferDoneEventHandler
        IsilonArchive.LaunchTransfer()

    End Sub

    Private Sub IsilonArchiveTransferDoneEventHandler(cnt As Integer)

        RunTrackerScan.RunningProgress = CurrentExper.ExperDiskSpace
        RunTrackerScan.Form.ReflectProgress()

        RunTrackerScan.Status = String.Format("Archived {0} files", cnt)
        RunTrackerScan.Form.ReflectStatus()

    End Sub

    Private Sub IsilonArchiveTransferEventHandler(path As String, sz As Integer)

        RunTrackerScan.RunningProgress += sz
        RunTrackerScan.Form.ReflectProgress()

        RunTrackerScan.Status = path
        RunTrackerScan.Form.ReflectStatus()

    End Sub


    'Check if experiment is currently on Isilon storage, if not copy and insert into database
    Private Sub RunTrackerScanIsilonCheckArchiveEventHandler()

        CurrentExper = New IsilonModel.DivaExper(RunTrackerScan.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScan.IsilonPathFound = ConnectDB.CheckIsilonPath(RunTrackerScan.CurrentPath)
        RunTrackerScan.Form.ReflectIsilonPathFound()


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

    Private Sub RunTrackerScanProcessPathEventHandler()

        IsilonDBUpdate = New IsilonDatabaseModel.lsilonDBUpdate(ConnectDB.MissingKeyList)
        AddHandler IsilonDBUpdate.DBUpdateFoundEvent, AddressOf IsilonDBUpdateDBUpdateFoundEventHandler
        AddHandler IsilonDBUpdate.DBUpdateDoneEvent, AddressOf IsilonDBUpdateDBUpdateDoneEventHandler
        IsilonDBUpdate.LaunchScanThread()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateDoneEventHandler(cnt As Integer)

        RunTrackerScan.Status = String.Format("Done - {0} updated", cnt)
        RunTrackerScan.Form.ReflectStatus()

    End Sub

    Private Sub IsilonDBUpdateDBUpdateFoundEventHandler(path As String)

        RunTrackerScan.Status = path
        RunTrackerScan.Form.ReflectStatus()

    End Sub

    Private Sub RunTrackerScanVerifyRunInfoEventHandler()

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScan.MissingCount = ConnectDB.VerifyRunInfo
        RunTrackerScan.Form.ReflectMissingFound()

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
    Private Sub RunTrackerScanCheckPathEventHandler()

        CurrentExper = New IsilonModel.DivaExper(RunTrackerScan.CurrentPath)

        ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

        RunTrackerScan.PathFound = ConnectDB.CheckPath(RunTrackerScan.CurrentPath)
        RunTrackerScan.Form.ReflectPathFound()

        RunTrackerScan.IsilonPathFound = True
        RunTrackerScan.Form.ReflectIsilonPathFound()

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

    Private Sub RunTrackerScanInsertAllPathsEventHandler()

        For Each item In RunTrackerScan.ExperimentList

            CurrentExper = New IsilonModel.DivaExper(item)

            ConnectDB = New IsilonDatabaseModel.IsilonDBConnection

            RunTrackerScan.Status = String.Format("Checking {0}", CurrentExper.LocalPath)
            RunTrackerScan.Form.ReflectStatus()

            If Not ConnectDB.CheckPath(CurrentExper.LocalPath) Then

                RunTrackerScan.Status = String.Format("Inserting {0}", CurrentExper.LocalPath)
                RunTrackerScan.Form.ReflectStatus()
                InsertPath()
                ConnectDB.UpdateRunInfo(CurrentExper)

            End If

        Next
        RunTrackerScan.Status = String.Format("Done Inserting")
        RunTrackerScan.Form.ReflectStatus()

    End Sub

    Private Sub InsertPath()

        RunTrackerScan.Status = String.Format("Insert {0}", RunTrackerScan.CurrentPath)
        RunTrackerScan.Form.ReflectStatus()

        LocationRecord = New IsilonModel.IsilonLocationRecord
        LocationRecord.Path = CurrentExper.LocalPath
        LocationRecord.Checksum = CurrentExper.ExperChecksumString
        LocationRecord.UniqueName = CurrentExper.NewUniquePath

        If (ConnectDB.InsertLocationInfo(LocationRecord)) Then
            RunTrackerScan.PathFound = True
            RunTrackerScan.CurrentPath = CurrentExper.LocalPath
            RunTrackerScan.Form.ReflectPathFound()
        End If

    End Sub

    Private Sub RunTrackerScanInsertPathEventHandler()

        InsertPath()

    End Sub

    Private Sub RunTrackerScanRetrieveFcsRunLocationEventHandler()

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
    Private Sub RunTrackerScanRetrieveFcsRunInfoEventHandler()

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
    Private Sub RunTrackerScanScanEventHandler()

        ScanServer = New IsilonModel.IsilonDivaServerScan
        AddHandler ScanServer.ExperimentFound, AddressOf ScanServerExperimentFoundHandler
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
        RunTrackerScan.ExperimentList = ScanServer.FullPathList
        RunTrackerScan.FullList = RunTrackerScan.ExperimentList

        RunTrackerScan.Form.ReflectExperList()

        RunTrackerScan.MissingFlag = False
        RunTrackerScan.Form.ReflectMissingFlag()
        RunTrackerScan.DisableFlag = False

    End Sub

    Private Sub ScanServerExperimentFoundHandler(path As String)

        RunTrackerScan.Status = path
        RunTrackerScan.Form.ReflectStatus()

    End Sub

    Private Sub RunTrackerScanLoadEventHandler()

        PersistentList = New PersistentXmlList("TestList.xml")
        RunTrackerScan.ExperimentList = PersistentList.PathList
        RunTrackerScan.FullList = RunTrackerScan.ExperimentList

        RunTrackerScan.Form.ReflectExperList()

    End Sub

End Class
