Public Class IssueReportingPresenter

    Private mIssueReportingView = Nothing
    Public ReadOnly Property IssueReportingView() As IssueReportingView.IssueReportingView
        Get
            If mIssueReportingView Is Nothing Then mIssueReportingView = New IssueReportingView.IssueReportingView
            Return mIssueReportingView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler IssueReportingView.LoadEvent, AddressOf IssueReportingViewLoadEventHandler
        AddHandler IssueReportingView.NewIssueEvent, AddressOf IssueReportingViewNewIssueEventHandler
        AddHandler IssueReportingView.SelectTitleEvent, AddressOf IssueReportingViewSelectTitleEventHandler
        AddHandler IssueReportingView.UpdateIssueEvent, AddressOf IssueReportingViewUpdateIssueEventHandler

        IssueReportingView.OpenForm()

    End Sub

    Private mIssueReportingInfo As IssueReportingModel.IssueReportingInfo
    Public Property IssueReportingInfo() As IssueReportingModel.IssueReportingInfo
        Get
            Return mIssueReportingInfo
        End Get
        Set(ByVal value As IssueReportingModel.IssueReportingInfo)
            mIssueReportingInfo = value
        End Set
    End Property

    Private Sub IssueReportingViewSelectTitleEventHandler()

        IssueReportingInfo = New IssueReportingModel.IssueReportingInfo(IssueReportingView.TitleIndex + 1)

        IssueReportingView.CurrentDescription = IssueReportingInfo.FullDescription


        IssueReportingView.Form.ReflectDescription()

    End Sub

    Private Sub IssueReportingViewUpdateIssueEventHandler()

        IssueReportingDatabase.IssueReportingTableAdapter.Insert(IssueReportingInfo.TicketNumber, IssueReportingInfo.OriginalInitiator,
                                                                 IssueReportingInfo.OriginalTitle, IssueReportingInfo.OriginalDescription,
                                                                 IssueReportingInfo.OriginalDateTime, "Updated", IssueReportingView.CurrentInitiator, IssueReportingView.NewDesc, Now)

    End Sub

    Private Sub IssueReportingViewNewIssueEventHandler()

        Dim ticket = IssueReportingDatabase.TicketCount + 1
        IssueReportingDatabase.IssueReportingTableAdapter.Insert(ticket, IssueReportingView.CurrentInitiator,
                                                                 IssueReportingView.NewTitle, IssueReportingView.NewDesc,
                                                                 Now, "Initiated", Nothing, Nothing, Nothing)

        IssueReportingDatabase.RefreshTitles()
        IssueReportingView.AllTitles = IssueReportingDatabase.AllTitles
        IssueReportingView.Form.ReflectTitles()

    End Sub

    Private mCurrentUserList = Nothing
    Public ReadOnly Property CurrentUserList() As List(Of String)
        Get
            If mCurrentUserList Is Nothing Then
                mCurrentUserList = New List(Of String)
                mCurrentUserList.add("Select User")
                mCurrentUserList.AddRange(IssueReportingModel.IssueReportingVariables.UserList)
            End If
            Return mCurrentUserList
        End Get
    End Property

    Private mIssueReportingDatabase = Nothing
    Public ReadOnly Property IssueReportingDatabase() As IssueReportingDatabase.IssueReportingDatabase
        Get
            If mIssueReportingDatabase Is Nothing Then mIssueReportingDatabase = New IssueReportingDatabase.IssueReportingDatabase
            Return mIssueReportingDatabase
        End Get
    End Property

    Private Sub IssueReportingViewLoadEventHandler()

        IssueReportingView.CurrentUserList = CurrentUserList
        IssueReportingView.Form.ReflectInitiators()

        IssueReportingView.AllTitles = IssueReportingDatabase.AllTitles
        IssueReportingView.Form.ReflectTitles()

    End Sub

End Class
