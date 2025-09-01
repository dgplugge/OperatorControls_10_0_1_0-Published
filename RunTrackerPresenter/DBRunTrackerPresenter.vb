
Public Class DBRunTrackerPresenter

    Private mDBRunTrackerView As RunTrackerView.DBRunTrackerView
    Public ReadOnly Property DBRunTrackerView() As RunTrackerView.DBRunTrackerView
        Get
            If mDBRunTrackerView Is Nothing Then mDBRunTrackerView = New RunTrackerView.DBRunTrackerView
            Return mDBRunTrackerView
        End Get
    End Property

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Private mCytometerList = Nothing
    Public ReadOnly Property CytometerList() As RunTrackerModel.CytometerList
        Get
            If mCytometerList Is Nothing Then mCytometerList = New RunTrackerModel.CytometerList
            Return mCytometerList
        End Get
    End Property

    Private mTestActiveReservedRuns As ReservedRunsModel.TestActiveReservedRuns
    Public Property TestActiveReservedRuns() As ReservedRunsModel.TestActiveReservedRuns
        Get
            Return mTestActiveReservedRuns
        End Get
        Set(ByVal value As ReservedRunsModel.TestActiveReservedRuns)
            mTestActiveReservedRuns = value
        End Set
    End Property

    Public Sub OpenForm()

        AddHandler DBRunTrackerView.LoadEvent, AddressOf DBRunTrackerViewLoadEventHandler
        AddHandler DBRunTrackerView.UserSelectEvent, AddressOf DBRunTrackerViewUserSelectEventHandler
        AddHandler DBRunTrackerView.FcsRunManagementEvent, AddressOf DBRunTrackerViewFcsRunManagementEventHandler
        AddHandler DBRunTrackerView.ScanFcsUserEvent, AddressOf DBRunTrackerViewScanFcsUserEventHandler
        AddHandler DBRunTrackerView.GoToEvent, AddressOf DBRunTrackerViewGoToEventHandler
        AddHandler DBRunTrackerView.MachineSelectEvent, AddressOf DBRunTrackerViewMachineSelectEventHandler
        AddHandler DBRunTrackerView.RunSelectEvent, AddressOf DBRunTrackerViewRunSelectEventHandler
        AddHandler DBRunTrackerView.RecordAllEvent, AddressOf DBRunTrackerViewRecordAllEventHandler
        AddHandler DBRunTrackerView.FullRunSelectedEvent, AddressOf DBRunTrackerViewFullRunSelectedEventHandler
        AddHandler DBRunTrackerView.ChangeReserveEvent, AddressOf DBRunTrackerViewChangeReserveEventHandler

        AddHandler DBRunTrackerView.FcsRunScanEvent, AddressOf DBRunTrackerViewFcsRunScanEventHandler

        DBRunTrackerView.CurrentUser = ""

        DBRunTrackerView.FlowUserPresistentList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        DBRunTrackerView.Form.Reflect_NCIUsers()

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

        DBRunTrackerView.CytometerList = CytometerList.CytometerList
        DBRunTrackerView.Form.ReflectMachines()

        DBRunTrackerView.OpenForm()

    End Sub

    Public Shared Function ConvertRun(ByVal run As Integer) As String

        ConvertRun = (String.Format("R{0:D5}", CInt(run)))

    End Function


    Private Sub DBRunTrackerViewRunSelectEventHandler()

        DBRunTrackerView.LastRxxxxx = OrmCompositeFcsRunList.FullFcsUserRunsList(DBRunTrackerView.CurrentRunIndex).Rxxxxx
        DBRunTrackerView.LastRunName = System.IO.Path.GetFileNameWithoutExtension(OrmCompositeFcsRunList.FullFcsUserRunsList(DBRunTrackerView.CurrentRunIndex).FcsRunPath)
        DBRunTrackerView.ServerScanFlag = False
        DBRunTrackerView.HighestRunNum = OrmCompositeFcsRunList.FullFcsUserRunsList(DBRunTrackerView.CurrentRunIndex).FcsRunNumber

        DBRunTrackerView.Form.ReflectScanStatus()

    End Sub

    Public Shared Function ConvertRun(ByVal run As String) As Integer

        Try
            ConvertRun = CInt(run.ToUpper.Replace("R", ""))
        Catch ex As Exception
            Return 0
        End Try

    End Function

    Private Sub DBRunTrackerViewChangeReserveEventHandler()

        DBRunTrackerView.ReserverOnFlag = DBRunTrackerView.HighestRunNum < ConvertRun(DBRunTrackerView.NewReserve)
        DBRunTrackerView.Form.ReflectReserverOn()

    End Sub

    Private Sub DBRunTrackerViewMachineSelectEventHandler()

        If DBRunTrackerView.CurrentMachineIndex = 0 Then
            DBRunTrackerView.CytoLocation = ""
            DBRunTrackerView.CytoDescription = ""
            DBRunTrackerView.CytoSerial = ""
        Else
            Dim info = CytometerList.DBCytometer.CytometerNameList(DBRunTrackerView.CurrentMachineIndex - 1)
            DBRunTrackerView.CytoLocation = info.CytometerLocation
            DBRunTrackerView.CytoDescription = info.CytometerDescription
            DBRunTrackerView.CytoSerial = info.CytometerSerial
        End If
        DBRunTrackerView.Form.ReflectCytoInfo()
        DBRunTrackerView.Form.ReflectReserverOn()

    End Sub

    Private Sub DBRunTrackerViewFullRunSelectedEventHandler()



    End Sub

    Private mDBFullFcsRunsTable As DBAccessModel.DBFullFcsRunsTable
    Public Property DBFullFcsRunsTable() As DBAccessModel.DBFullFcsRunsTable
        Get
            Return mDBFullFcsRunsTable
        End Get
        Set(ByVal value As DBAccessModel.DBFullFcsRunsTable)
            mDBFullFcsRunsTable = value
        End Set
    End Property

    Private Sub DBRunTrackerViewRecordAllEventHandler()

        DBFullFcsRunsTable = New DBAccessModel.DBFullFcsRunsTable
        DBFullFcsRunsTable.InitialDBConnect()

        For Each item In RunTrackerUserScan.UserRunClassList
            Dim TargetDate As DateTime = Now.AddDays(-2)
            Try
                If item.CreationDate < TargetDate Then
                    If Not System.IO.Directory.GetFiles(item.FcsRunPath).Count = 0 Then
                        If DBFullFcsRunsTable.InsertUserPath(item) Then
                            DBRunTrackerView.Status = String.Format("Inserted {0}", item.Rxxxxx)
                            DBRunTrackerView.Form.ReflectStatus()
                        End If
                    End If
                End If
            Catch ex As Exception

            End Try
        Next

        DBFullFcsRunsTable.FinalDBDisconnect()

    End Sub

    Private Sub DBRunTrackerViewGoToEventHandler()

        Try
            Dim info = RunTrackerUserScan.UserRunSpecList(DBRunTrackerView.SelectedIndex)
            Dim results = Shell("explorer " & info, vbNormalFocus)
        Catch ex As Exception

        End Try

    End Sub

    Private mFcsRunRoots = Nothing
    Public ReadOnly Property FcsRunRoots() As List(Of String)
        Get
            If mFcsRunRoots Is Nothing Then
                DBFcsRunPaths = New DBAccessModel.DBFcsRunPaths
                mFcsRunRoots = DBFcsRunPaths.PathList
            End If
            Return mFcsRunRoots
        End Get
    End Property

    Private mRunTrackerUserScan As RunTrackerModel.RunTrackerUserScan
    Public Property RunTrackerUserScan() As RunTrackerModel.RunTrackerUserScan
        Get
            Return mRunTrackerUserScan
        End Get
        Set(ByVal value As RunTrackerModel.RunTrackerUserScan)
            mRunTrackerUserScan = value
        End Set
    End Property
    Private Sub DBRunTrackerViewScanFcsUserEventHandler()

        RunTrackerUserScan = New RunTrackerModel.RunTrackerUserScan(DBRunTrackerView.CurrentUser)
        RunTrackerUserScan.ServerRoots = FcsRunRoots
        RunTrackerUserScan.LastDateTime = LastRunScanned
        AddHandler RunTrackerUserScan.FcsUserScanFoundEvent, AddressOf RunTrackerUserScanFcsUserScanFoundEventHandler
        AddHandler RunTrackerUserScan.FcsUserScanDoneEvent, AddressOf RunTrackerUserScanFcsUserScanDoneEventHandler
        RunTrackerUserScan.LaunchUserScan()

    End Sub
    Private Sub RunTrackerUserScanFcsUserScanDoneEventHandler(cnt As Integer)

        DBRunTrackerView.Status = String.Format("{0} found ", cnt)
        DBRunTrackerView.Form.ReflectStatus()

        DBRunTrackerView.UserRunSpecList = RunTrackerUserScan.UserRunSpecList
        DBRunTrackerView.Form.ReflectUserRunSpecList()

    End Sub
    Private Sub RunTrackerUserScanFcsUserScanFoundEventHandler(path As String)

        DBRunTrackerView.Status = String.Format("{0}", System.IO.Path.GetFileNameWithoutExtension(path))
        DBRunTrackerView.Form.ReflectStatus()

    End Sub

    Private mDBFcsRunPaths As DBAccessModel.DBFcsRunPaths
    Public Property DBFcsRunPaths() As DBAccessModel.DBFcsRunPaths
        Get
            Return mDBFcsRunPaths
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunPaths)
            mDBFcsRunPaths = value
        End Set
    End Property

    Private Sub DBRunTrackerViewFcsRunScanEventHandler()

        FcsRunTrackerScanPresenter = New FcsRunTrackerScanPresenter
        FcsRunTrackerScanPresenter.CurrentUser = DBRunTrackerView.CurrentUser
        FcsRunTrackerScanPresenter.OpenManagementForm()

    End Sub

    Private mDBRunTrackerPresenter As DBRunTrackerPresenter
    Public Property DBRunTrackerPresenter() As DBRunTrackerPresenter
        Get
            Return mDBRunTrackerPresenter
        End Get
        Set(ByVal value As DBRunTrackerPresenter)
            mDBRunTrackerPresenter = value
        End Set
    End Property

    Private Sub DBRunTrackerViewFcsRunManagementEventHandler()

        FcsRunTrackerScanPresenter = New FcsRunTrackerScanPresenter
        FcsRunTrackerScanPresenter.CurrentUser = DBRunTrackerView.CurrentUser
        FcsRunTrackerScanPresenter.OpenManagementForm()

    End Sub

    Private mLastRunScanned As DateTime
    Public Property LastRunScanned() As DateTime
        Get
            Return mLastRunScanned
        End Get
        Set(ByVal value As DateTime)
            mLastRunScanned = value
        End Set
    End Property

    Private mOrmCompositeFcsRunList As ORMFcsRunsModel.OrmCompositeFcsRunList
    Public Property OrmCompositeFcsRunList() As ORMFcsRunsModel.OrmCompositeFcsRunList
        Get
            Return mOrmCompositeFcsRunList
        End Get
        Set(ByVal value As ORMFcsRunsModel.OrmCompositeFcsRunList)
            mOrmCompositeFcsRunList = value
        End Set
    End Property

    Private Sub DBRunTrackerViewUserSelectEventHandlerX()

        DBRunTrackerView.ServerScanFlag = True
        DBRunTrackerView.HighestRxxxxx = ""
        DBRunTrackerView.LastRunName = "No Runs"

        OrmCompositeFcsRunList = New ORMFcsRunsModel.OrmCompositeFcsRunList(DBRunTrackerView.CurrentUser)

        If OrmCompositeFcsRunList.OrmFullFcsRunsTable.UserExistsFlag Then
            DBRunTrackerView.LastRxxxxx = OrmCompositeFcsRunList.OrmFullFcsRunsTable.LastRxxxxx
            DBRunTrackerView.LastRunName = OrmCompositeFcsRunList.OrmFullFcsRunsTable.LastRunName
            DBRunTrackerView.HighestRxxxxx = OrmCompositeFcsRunList.OrmFullFcsRunsTable.LastRxxxxx
            DBRunTrackerView.HighestRunNum = OrmCompositeFcsRunList.OrmFullFcsRunsTable.LastRunNum
            DBRunTrackerView.ServerScanFlag = False
            LastRunScanned = New DBTableClasses.FullFcsRunsTable(OrmCompositeFcsRunList.OrmFullFcsRunsTable.FullLastRunPath).RunDate
        Else
            DBRunTrackerView.LastRxxxxx = ""
            LastRunScanned = Now()
            DBRunTrackerView.LastRunName = "No Runs"
            DBRunTrackerView.ServerScanFlag = False
        End If

        '        DBRunTrackerView.Form.ReflectLastRun()
        DBRunTrackerView.Form.ReflectScanStatus()

        'OrmFcsRunsWatcherTableQuery = New ORMFcsRunsModel.OrmFcsRunsWatcherTableQuery(DBRunTrackerView.CurrentUser)
        If OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.UserExistsFlag Then
            DBRunTrackerView.LastRxxxxx = OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRxxxxx
            DBRunTrackerView.LastRunName = OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRunName
            DBRunTrackerView.ServerScanFlag = False
            If OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRunNum > DBRunTrackerView.HighestRunNum Then
                DBRunTrackerView.HighestRxxxxx = OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRxxxxx
                DBRunTrackerView.LastRunName = OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRunName
                DBRunTrackerView.HighestRunNum = OrmCompositeFcsRunList.OrmFcsRunsWatcherTableQuery.LastRunNum
            End If
        Else
            DBRunTrackerView.LastRxxxxx = ""
            DBRunTrackerView.LastRunName = "No Runs"
            DBRunTrackerView.ServerScanFlag = False
        End If
        '            DBRunTrackerView.Form.ReflectLastRunWatch()

        'OrmFcsWatcherLogQuery = New ORMFcsRunsModel.OrmFcsWatcherLogQuery(DBRunTrackerView.CurrentUser)
        If OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.UserExistsFlag Then
            DBRunTrackerView.LastRxxxxx = OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRxxxxx
            DBRunTrackerView.LastRunName = OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRunName
            DBRunTrackerView.ServerScanFlag = False
            If OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRunNum > DBRunTrackerView.HighestRunNum Then
                DBRunTrackerView.HighestRxxxxx = OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRxxxxx
                DBRunTrackerView.LastRunName = OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRunName
                DBRunTrackerView.HighestRunNum = OrmCompositeFcsRunList.OrmFcsWatcherLogQuery.LastRunNum
            End If
        Else
            DBRunTrackerView.LastRxxxxx = ""
            DBRunTrackerView.LastRunName = "No Runs"
            DBRunTrackerView.ServerScanFlag = False
        End If
        '        DBRunTrackerView.Form.ReflectLastRunWatchII()

        DBRunTrackerView.Form.ReflectHighestRun()

        Dim info = OrmCompositeFcsRunList.RxxxxxList

    End Sub

    Private mAllUserReservedRunsList As List(Of DBTableClasses.FullFcsRunsTable)
    Public Property AllUserReservedRunsList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            Return mAllUserReservedRunsList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullFcsRunsTable))
            mAllUserReservedRunsList = value
        End Set
    End Property

    Private Sub DBRunTrackerViewUserSelectEventHandler()

        TestActiveReservedRuns = New ReservedRunsModel.TestActiveReservedRuns(DBRunTrackerView.CurrentUser)
        AllUserReservedRunsList = TestActiveReservedRuns.AllReservedRuns

        OrmCompositeFcsRunList = New ORMFcsRunsModel.OrmCompositeFcsRunList(DBRunTrackerView.CurrentUser)
        DBRunTrackerView.RxxxxxList = OrmCompositeFcsRunList.RxxxxxList

        DBRunTrackerView.NextRxxxxx = ConvertRun(OrmCompositeFcsRunList.FullFcsUserRunsList(0).FcsRunNumber + 1)
        DBRunTrackerView.Form.ReflectNextRun()

        DBRunTrackerView.Form.ReflectRxxxxxList()

    End Sub


    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        DBRunTrackerView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        FlowLabUserPresistence.LoadList(DBRunTrackerView.FlowUserPresistentList)
        DBRunTrackerView.Form.Reflect_NCIUsers()

    End Sub

    Private Sub DBRunTrackerViewLoadEventHandler()

        DBRunTrackerView.TriggerLoadEvent()

    End Sub

    Private mFcsRunTrackerScanPresenter = Nothing
    Public Property FcsRunTrackerScanPresenter() As FcsRunTrackerScanPresenter
        Get
            If mFcsRunTrackerScanPresenter Is Nothing Then mFcsRunTrackerScanPresenter = New FcsRunTrackerScanPresenter
            Return mFcsRunTrackerScanPresenter
        End Get
        Set(value As FcsRunTrackerScanPresenter)
            mFcsRunTrackerScanPresenter = value
        End Set
    End Property

End Class
