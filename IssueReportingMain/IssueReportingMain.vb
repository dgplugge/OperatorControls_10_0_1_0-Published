Module IssueReportingMain

    Private mIssueReportingPresenter As IssueReportingPresenter.IssueReportingPresenter
    Public ReadOnly Property IssueReportingPresenter() As IssueReportingPresenter.IssueReportingPresenter
        Get
            If mIssueReportingPresenter Is Nothing Then mIssueReportingPresenter = New IssueReportingPresenter.IssueReportingPresenter
            Return mIssueReportingPresenter
        End Get
    End Property

    Public Sub Main()

        '        UnhandledExceptionManager.AddHandler()

        IssueReportingPresenter.OpenForm()

    End Sub


End Module
