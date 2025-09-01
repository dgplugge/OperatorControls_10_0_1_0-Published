Public Class OrmUploadUser

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property
    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mFcsRunsWatcherTableAdapter = Nothing
    Public ReadOnly Property FcsRunsWatcherTableAdapter() As UploadDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
        Get
            If mFcsRunsWatcherTableAdapter Is Nothing Then mFcsRunsWatcherTableAdapter = New UploadDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
            Return mFcsRunsWatcherTableAdapter
        End Get
    End Property

    Private mRecentUserRuns = Nothing
    Public ReadOnly Property RecentUserRuns() As List(Of String)
        Get
            If mRecentUserRuns Is Nothing Then RetrieveRecentRuns
            Return mRecentUserRuns
        End Get
    End Property

    Private Sub RetrieveRecentRuns()

        Dim recentdate = Now.AddDays(-1).Date
        Dim rows = FcsRunsWatcherTableAdapter.GetDataByUserDate(CurrentUser, recentdate)
        mRecentUserRuns = (From row In rows Select row.FcsRunPath).ToList

    End Sub
End Class
