Imports UploadViews

Public Class ClearRunPresenter

    Private mClearRunView = Nothing
    Public Property ClearRunView() As UploadViews.ClearRunView
        Get
            If mClearRunView Is Nothing Then mClearRunView = New UploadViews.ClearRunView
            Return mClearRunView
        End Get
        Set(value As UploadViews.ClearRunView)
            mClearRunView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        ValidOperatorFlag = Operators.Contains(CurrentUsername)
        '        ValidOperatorFlag = False

        AddHandler ClearRunView.LoadEvent, AddressOf ClearRunViewLoadEventHandler
        AddHandler ClearRunView.ClearEvent, AddressOf ClearRunViewClearEventHandler
        AddHandler ClearRunView.NewUserEvent, AddressOf ClearRunViewNewUserEventHandler
        AddHandler ClearRunView.SelectRunEvent, AddressOf ClearRunViewSelectRunEventHandler


        ClearRunView.NciUserList = FlowUserPresistentList
        '        ClearRunView.CurrentUser = CurrentUser
        '        ClearRunView.CurrentUser = MasterUpload.AssignedUser
        ClearRunView.ProgressList = New List(Of String)
        ClearRunView.OpenForm()

        'UploadView.ReserveList = FcsRunUserTracker.SortReserveList
        'UploadView.Form.Reflect_Reserve()

    End Sub

    Private mUserRunInfoList As ClearRunModel.UserRunInfoList
    Public Property UserRunInfoList() As ClearRunModel.UserRunInfoList
        Get
            Return mUserRunInfoList
        End Get
        Set(ByVal value As ClearRunModel.UserRunInfoList)
            mUserRunInfoList = value
        End Set
    End Property
    Private Sub ClearRunViewSelectRunEventHandler()

        UserRunInfoList = New ClearRunModel.UserRunInfoList(ClearRunView.CurrentUser, ClearRunView.CurrentRun)
        ClearRunView.InfoList = New List(Of String)
        For Each item In UserRunInfoList.InfoList
            Dim arr = item.ServerPath.Split("\")
            ClearRunView.InfoList.Add(String.Format("{0} on server {1}", arr(arr.Count - 1), arr(2)))
            ClearRunView.CurrentFullRunName = arr(arr.Count - 1)
        Next
        ClearRunView.Form.ReflectInfoList()

    End Sub

    Private mFcsRunUserTracker As RunTrackerModel.FcsRunUserTracker
    Public Property FcsRunUserTracker() As RunTrackerModel.FcsRunUserTracker
        Get
            Return mFcsRunUserTracker
        End Get
        Set(ByVal value As RunTrackerModel.FcsRunUserTracker)
            mFcsRunUserTracker = value
        End Set
    End Property

    '    Public Property CurrentUser As String
    Public Property FlowUserPresistentList As List(Of String)

    Private mUserRuntoClearList As ClearRunModel.UserRuntoClearList
    Public Property UserRuntoClearList() As ClearRunModel.UserRuntoClearList
        Get
            Return mUserRuntoClearList
        End Get
        Set(ByVal value As ClearRunModel.UserRuntoClearList)
            mUserRuntoClearList = value
        End Set
    End Property

    Private Sub EstablishRunLists()

        UserRuntoClearList = New ClearRunModel.UserRuntoClearList(ClearRunView.CurrentUser)
        ClearRunView.UserRunList = UserRuntoClearList.UserRunList
        ClearRunView.Form.ReflectUserRunList()

        'ClearRunView.RecentRunsList = FcsRunUserTracker.SortRunList
        'ClearRunView.Form.ReflectRecentRuns()


        'Dim fulllist = FcsRunTracker.UserRunList.UserRunList
        'Dim runinfo = New FcsRunDataLocatorModel.RunInfoList(fulllist)

        'runinfo.SortByRun()
        'ClearRunView.ServerUserRunList = runinfo.FullRunName
        'ClearRunView.Form.ReflectServerUserRuns()

    End Sub

    Private Sub ClearRunViewLoadEventHandler()

        '        EstablishRunLists()
        ClearRunView.NciUserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList

        '        ClearRunView = New UploadViews.ClearRunView
        ClearRunView.Form.ReflectNciUsers()
        'ClearRunView.Form.ReflectServerUserRuns()

    End Sub

    Private mClearRun As ClearRunModel.ClearRun
    Public Property ClearRun() As ClearRunModel.ClearRun
        Get
            Return mClearRun
        End Get
        Set(ByVal value As ClearRunModel.ClearRun)
            mClearRun = value
        End Set
    End Property

    Private mDeleteUserRun As ClearRunModel.DeleteUserRun
    Public Property DeleteUserRun() As ClearRunModel.DeleteUserRun
        Get
            Return mDeleteUserRun
        End Get
        Set(ByVal value As ClearRunModel.DeleteUserRun)
            mDeleteUserRun = value
        End Set
    End Property

    Private mRunAsAuth As HelperClasses.RunAs_Impersonator
    Public Property RunAsAuth() As HelperClasses.RunAs_Impersonator
        Get
            Return mRunAsAuth
        End Get
        Set(ByVal value As HelperClasses.RunAs_Impersonator)
            mRunAsAuth = value
        End Set
    End Property

    Private mAuthorizeView As AuthorizeView
    Public Property AuthorizeView() As AuthorizeView
        Get
            Return mAuthorizeView
        End Get
        Set(ByVal value As AuthorizeView)
            mAuthorizeView = value
        End Set
    End Property

    Private mOperators = Nothing
    Public ReadOnly Property Operators() As List(Of String)
        Get
            If mOperators Is Nothing Then
                mOperators = (From row In LabLeaveDatabase.OperatorList.OperatorInfoList Select row.Username.Trim).ToList
            End If
            Return mOperators
        End Get
    End Property

    Private mCurrentUsername As String = Environment.UserName
    Public Property CurrentUsername() As String
        Get
            Return mCurrentUsername
        End Get
        Set(ByVal value As String)
            mCurrentUsername = value
        End Set
    End Property

    Private mValidatedUserFlag As Boolean = False
    Public Property ValidatedUserFlag() As Boolean
        Get
            Return mValidatedUserFlag
        End Get
        Set(ByVal value As Boolean)
            mValidatedUserFlag = value
        End Set
    End Property

    Private mValidOperatorFlag As Boolean = False
    Public Property ValidOperatorFlag() As Boolean
        Get
            Return mValidOperatorFlag
        End Get
        Set(ByVal value As Boolean)
            mValidOperatorFlag = value
        End Set
    End Property

    Private Sub ClearRunViewClearEventHandler()

        '        If Not Operators.Contains(CurrentUsername) Then
        If Not (ValidatedUserFlag Or ValidOperatorFlag) Then

            AuthorizeView = New AuthorizeView

            AddHandler AuthorizeView.LoadEvent, AddressOf AuthorizeViewLoadEventHandler
            AddHandler AuthorizeView.AuthorizeEvent, AddressOf AuthorizeViewAuthorizeEventHandler

            AuthorizeView.Operators = Operators
            AuthorizeView.OpenForm()

            ValidatedUserFlag = AuthorizeView.ValidatedUserFlag

        End If

        If ValidatedUserFlag Or ValidOperatorFlag Then

            DeleteUserRun = New ClearRunModel.DeleteUserRun(ClearRunView.CurrentUser, ClearRunView.CurrentRun)
            ClearRunView.ProgressList.Add(String.Format("{0} records to delete", DeleteUserRun.DeleteUserRunfromDatabase.InitialCount))
            ClearRunView.Form.ReflectProgress()
            ClearRunView.ProgressList.Add(String.Format("{0} paths to check", DeleteUserRun.InitialCount))
            ClearRunView.Form.ReflectProgress()

            If ValidOperatorFlag Then
                DeleteUserRun.LaunchDeleteProcess()
            Else
                DeleteUserRun.LaunchDeleteProcess(RunAsAuth)
            End If
            ClearRunView.ProgressList.Add(String.Format("{0} paths deleted", DeleteUserRun.PathDeleteCount))
            ClearRunView.Form.ReflectProgress()
            ClearRunView.ProgressList.Add(String.Format("{0} records deleted", DeleteUserRun.RecordDeleteCount))
            ClearRunView.Form.ReflectProgress()

            'ClearRun = New ClearRunModel.ClearRun(ClearRunView.CurrentFullRunName)
            'Dim user = ClearRun.Username
            'Dim Rxxxxx = ClearRun.RXXXXX

            'ClearRunView.DistinctClearRunPathList = ClearRun.DistinctClearRunPathList
            'ClearRunView.Form.ReflectDistinctClearRunPathList()

            'ClearRun.ClearAllDataForRun()

        End If


    End Sub

    Private Sub AuthorizeViewAuthorizeEventHandler()

        RunAsAuth = New HelperClasses.RunAs_Impersonator()
        Try
            RunAsAuth.ImpersonateStart("NIH", AuthorizeView.CurrentOperator, AuthorizeView.CurrentPassword)
            AuthorizeView.ValidatedUserFlag = RunAsAuth.Valid
            If AuthorizeView.ValidatedUserFlag Then
                AuthorizeView.Status = String.Format("{0} valid", AuthorizeView.CurrentOperator)
                AuthorizeView.Form.Close()
            Else
                AuthorizeView.Status = String.Format("{0} Invalid login", AuthorizeView.CurrentOperator)
            End If
        Catch ex As Exception
            AuthorizeView.ValidatedUserFlag = False
            AuthorizeView.Status = ex.Message
        End Try
        AuthorizeView.Form.ReflectStatus

    End Sub

    Private Sub AuthorizeViewLoadEventHandler()

        AuthorizeView.Form.ReflectOperators

    End Sub

    Private Sub ClearRunViewNewUserEventHandler()

        EstablishRunLists()

    End Sub

End Class
