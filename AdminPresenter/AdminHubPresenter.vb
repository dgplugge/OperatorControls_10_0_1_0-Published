Imports RunTrackerPresenter

Public Class AdminHubPresenter

    Private mAdminHubView = Nothing
    Public ReadOnly Property AdminHubView() As AdminView.AdminHubView
        Get
            If mAdminHubView Is Nothing Then mAdminHubView = New AdminView.AdminHubView
            Return mAdminHubView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private Shared mServerList = Nothing
    Public Shared ReadOnly Property ServerList() As List(Of String)
        Get
            If mServerList Is Nothing Then
                mServerList = New List(Of String)
                mServerList.Add("nci-01855598")
                mServerList.Add("nci-02115264")
                mServerList.Add("nci-02041777")
                mServerList.Add("ncidt-p180-v")
            End If
            Return mServerList
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler AdminHubView.LoadEvent, AddressOf AdminHubViewLoadEventHandler
        AddHandler AdminHubView.FcsConfigEvent, AddressOf AdminHubViewFcsConfigEventHandler
        AddHandler AdminHubView.DivaConfigEvent, AddressOf AdminHubViewDivaConfigEventHandler
        AddHandler AdminHubView.TrackerConfigEvent, AddressOf AdminHubViewTrackerConfigEventHandler
        AddHandler AdminHubView.DatabaseConfigEvent, AddressOf AdminHubViewDatabaseConfigEventHandler
        AddHandler AdminHubView.UserAdminEvent, AddressOf AdminHubViewUserAdminEventHandler
        AddHandler AdminHubView.ScheduleEvent, AddressOf AdminHubViewScheduleEventHandler
        AddHandler AdminHubView.ServersEvent, AddressOf AdminHubViewServersEventHandler
        AddHandler AdminHubView.ChecksumsEvent, AddressOf AdminHubViewChecksumsEventHandler

        AdminHubView.ServerFlag = ServerList.Contains(Computer.ToLower)

        AdminHubView.Version = String.Format("{0} - {1}", SoftwarePackages.VerInfo.AssemblyName, SoftwarePackages.VerInfo.AssemblyVersion)
        AdminHubView.OpenForm()

    End Sub

    Private mChecksumDivaPresenter = Nothing
    Public ReadOnly Property ChecksumDivaPresenter() As ChecksumDivaPresenter.ChecksumDivaPresenter
        Get
            If mChecksumDivaPresenter Is Nothing Then mChecksumDivaPresenter = New ChecksumDivaPresenter.ChecksumDivaPresenter
            Return mChecksumDivaPresenter
        End Get
    End Property

    Private Sub AdminHubViewChecksumsEventHandler()

        ChecksumDivaPresenter.OpenPresenter()

    End Sub

    Private mServersPresenter = Nothing
    Public ReadOnly Property ServersPresenter() As LocalServerPresenter.ServerPresenter
        Get
            If mServersPresenter Is Nothing Then mServersPresenter = New LocalServerPresenter.ServerPresenter
            Return mServersPresenter
        End Get
    End Property

    Private Sub AdminHubViewServersEventHandler()

        ' dgp rev Server Menu
        ServersPresenter.OpenServerMenuPresenter()

    End Sub

    Private mNotifyPresenter = Nothing
    Public ReadOnly Property NotifyPresenter() As CytometerSchedulePresenter.NotifyPresenter
        Get
            If mNotifyPresenter Is Nothing Then mNotifyPresenter = New CytometerSchedulePresenter.NotifyPresenter
            Return mNotifyPresenter
        End Get
    End Property

    Private Sub AdminHubViewScheduleEventHandler()

        NotifyPresenter.OpenPresenter()

    End Sub

    Private mFlowLabGroupPresenter = Nothing
    Public ReadOnly Property FlowLabGroupPresenter() As FlowLabGroupPresenter.FlowLabGroupPresenter
        Get
            If mFlowLabGroupPresenter Is Nothing Then mFlowLabGroupPresenter = New FlowLabGroupPresenter.FlowLabGroupPresenter
            Return mFlowLabGroupPresenter
        End Get
    End Property
    Private Sub AdminHubViewUserAdminEventHandler()

        FlowLabGroupPresenter.OpenPresenter()

    End Sub

    Private mDatabaseConfigView = Nothing
    Public ReadOnly Property DatabaseConfigView() As AdminView.DatabaseConfigView
        Get
            If mDatabaseConfigView Is Nothing Then mDatabaseConfigView = New AdminView.DatabaseConfigView
            Return mDatabaseConfigView
        End Get
    End Property

    Private mDatabaseConfigPresenter = Nothing
    Public ReadOnly Property DatabaseConfigPresenter() As DatabaseConfigPresenter
        Get
            If mDatabaseConfigPresenter Is Nothing Then mDatabaseConfigPresenter = New DatabaseConfigPresenter
            Return mDatabaseConfigPresenter
        End Get
    End Property

    Private mSoftwareUsage As SoftwareDatabase.SoftwareUsage
    Public Property SoftwareUsage() As SoftwareDatabase.SoftwareUsage
        Get
            Return mSoftwareUsage
        End Get
        Set(ByVal value As SoftwareDatabase.SoftwareUsage)
            mSoftwareUsage = value
        End Set
    End Property
    Private Sub AdminHubViewDatabaseConfigEventHandler()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Admin Database", SoftwarePackages.VerInfo.AssemblyFullInfo)

        ' xyzzy bypass this presenter and form
        'DatabaseConfigPresenter.OpenManagementForm()
        DatabaseConfigPresenter.OpenPresenter()

    End Sub

    Private mTrackerConfigPresenter = Nothing
    Public Property TrackerConfigPresenter() As TrackerConfigPresenter
        Get
            If mTrackerConfigPresenter Is Nothing Then mTrackerConfigPresenter = New TrackerConfigPresenter
            Return mTrackerConfigPresenter
        End Get
        Set(value As TrackerConfigPresenter)
            mTrackerConfigPresenter = value
        End Set
    End Property
    Private Sub AdminHubViewTrackerConfigEventHandler()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Admin Tracker", SoftwarePackages.VerInfo.AssemblyFullInfo)

        TrackerConfigPresenter.OpenForm()

    End Sub

    Private mDivaConfigPresenter As DivaConfigPresenter
    Public Property DivaConfigPresenter() As DivaConfigPresenter
        Get
            If mDivaConfigPresenter Is Nothing Then mDivaConfigPresenter = New DivaConfigPresenter
            Return mDivaConfigPresenter
        End Get
        Set(value As DivaConfigPresenter)
            mDivaConfigPresenter = value
        End Set
    End Property


    Private Sub AdminHubViewDivaConfigEventHandler()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Admin Diva", SoftwarePackages.VerInfo.AssemblyFullInfo)

        DivaConfigPresenter = New DivaConfigPresenter
        DivaConfigPresenter.CurrentUser = AdminHubView.CurrentUser
        DivaConfigPresenter.OpenManagementForm()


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

    Private Sub AdminHubViewFcsConfigEventHandler()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Admin FCS", SoftwarePackages.VerInfo.AssemblyFullInfo)

        FcsRunTrackerScanPresenter = New FcsRunTrackerScanPresenter
        FcsRunTrackerScanPresenter.CurrentUser = AdminHubView.CurrentUser
        FcsRunTrackerScanPresenter.OpenManagementForm()

    End Sub

    Private Sub AdminHubViewLoadEventHandler()

    End Sub

End Class
