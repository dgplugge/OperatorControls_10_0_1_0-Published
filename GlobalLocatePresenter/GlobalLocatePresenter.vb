Public Class GlobalLocatePresenter

    Private mGlobalLocateDivaView = Nothing
    Public ReadOnly Property GlobalLocateDivaView() As GlobalLocateView.GlobalLocateDivaView
        Get
            If mGlobalLocateDivaView Is Nothing Then mGlobalLocateDivaView = New GlobalLocateView.GlobalLocateDivaView
            Return mGlobalLocateDivaView
        End Get
    End Property

    Public Sub OpenPresenter()

        GlobalLocateDivaView.DatabaseList = System.Enum.GetNames(GetType(TypeLibrary.CustomTypes.DatabaseSearchState))
        GlobalLocateDivaView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList

        AddHandler GlobalLocateDivaView.LoadEvent, AddressOf GlobalLocateDivaViewLoadEventHandler
        AddHandler GlobalLocateDivaView.SearchEvent, AddressOf GlobalLocateDivaViewSearchEventHandler
        GlobalLocateDivaView.OpenForm()

    End Sub

    Private mGlobalLocateUser As GlobalLocateDatabase.GlobalLocateUser
    Public Property GlobalLocateUser() As GlobalLocateDatabase.GlobalLocateUser
        Get
            Return mGlobalLocateUser
        End Get
        Set(ByVal value As GlobalLocateDatabase.GlobalLocateUser)
            mGlobalLocateUser = value
        End Set
    End Property

    Private Sub GlobalLocateDivaViewSearchEventHandler()

        GlobalLocateUser = New GlobalLocateDatabase.GlobalLocateUser(GlobalLocateDivaView.CurrentUser)

        GlobalLocateUser.CurrentDatabase =
            CType(GlobalLocateDivaView.DatabaseListIndex, TypeLibrary.CustomTypes.DatabaseSearchState)

        AddHandler GlobalLocateUser.SearchDoneEvent, AddressOf GlobalLocateUserSearchDoneEventHandler
        GlobalLocateUser.LaunchSearch()

    End Sub

    Private Sub GlobalLocateUserSearchDoneEventHandler(cnt As Integer)

        If GlobalLocateUser.CurrentDatabase = TypeLibrary.CustomTypes.DatabaseSearchState.FCSRunLocation Then
            GlobalLocateDivaView.PathList = GlobalLocateUser.PathList
            GlobalLocateDivaView.Form.ReflectPaths()
        Else
            GlobalLocateDivaView.RunList = GlobalLocateUser.RunList
            GlobalLocateDivaView.Form.ReflectRuns()
        End If

    End Sub

    Private Sub AdminDivaViewGlobalLocateEventHandler()


    End Sub

    Private Sub GlobalLocateDivaViewLoadEventHandler()

        GlobalLocateDivaView.Form.ReflectUsers()

        GlobalLocateDivaView.Form.ReflectDatabases()

    End Sub


End Class
