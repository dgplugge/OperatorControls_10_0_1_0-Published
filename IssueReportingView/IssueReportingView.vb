Public Class IssueReportingView

    Private mForm As frmIssueReporting
    Public Property Form() As frmIssueReporting
        Get
            Return mForm
        End Get
        Set(ByVal value As frmIssueReporting)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmIssueReporting(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event NewIssueEvent()
    Public Sub TriggerNewIssueEvent()

        RaiseEvent NewIssueEvent()

    End Sub

    Public Event SelectTitleEvent()
    Public Sub TriggerSelectTitleEvent()

        RaiseEvent SelectTitleEvent()

    End Sub

    Public Event UpdateIssueEvent()
    Public Sub TriggerUpdateIssueEvent()

        RaiseEvent UpdateIssueEvent()

    End Sub

    Private mCurrentUserList As List(Of String)
    Public Property CurrentUserList() As List(Of String)
        Get
            Return mCurrentUserList
        End Get
        Set(ByVal value As List(Of String))
            mCurrentUserList = value
        End Set
    End Property

    Private mSelectUser As String
    Public Property SelectUser() As String
        Get
            Return mSelectUser
        End Get
        Set(ByVal value As String)
            mSelectUser = value
        End Set
    End Property

    Public Property CurrentInitiator As Object
    Public Property NewTitle As String
    Public Property NewDesc As String
    Public Property AllTitles As List(Of String)
    Public Property TitleIndex As Integer
    Public Property CurrentDescription As String
End Class
