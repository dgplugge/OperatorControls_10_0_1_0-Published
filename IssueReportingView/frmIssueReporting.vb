Public Class frmIssueReporting

    Private mIssueReportingView = Nothing
    Public ReadOnly Property IssueReportingView As IssueReportingView
        Get
            If mIssueReportingView Is Nothing Then mIssueReportingView = New IssueReportingView
            Return mIssueReportingView
        End Get
    End Property

    Public Sub New(view As IssueReportingView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mIssueReportingView = view

    End Sub

    Private Sub lstTitles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTitles.SelectedIndexChanged

        IssueReportingView.TitleIndex = lstTitles.SelectedIndex
        lstSelectTitles.SelectedIndex = lstTitles.SelectedIndex
        IssueReportingView.TriggerSelectTitleEvent()

    End Sub

    Private Sub lstInitiator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstInitiator.SelectedIndexChanged

        gbReport.Enabled = Not lstInitiator.SelectedIndex = 0

        IssueReportingView.CurrentInitiator = lstInitiator.SelectedItem
        ReflectNewStatus()
        ReflectUpdateStatus()

    End Sub

    Public Sub ReflectDescription()

        txtIssueDesc.Text = IssueReportingView.CurrentDescription
        txtIssueDesc.SelectionStart = txtIssueDesc.Text.Length
        txtIssueDesc.ScrollToCaret()

    End Sub

    Public Sub ReflectUpdateStatus()

        cmdUpdate.Enabled = Not lstSelectTitles.SelectedIndex = -1 And
            txtNewTitle.TextLength = 0 And
            Not txtNewDesc.TextLength = 0 And
            Not lstInitiator.SelectedIndex = 0

        If lstInitiator.SelectedIndex = 0 Then lstInitiator.Select()

    End Sub


    Public Sub ReflectNewStatus()

        cmdNew.Enabled = Not lstInitiator.SelectedIndex = 0 And
            Not txtNewTitle.TextLength = 0 And
            Not txtNewDesc.TextLength = 0 And
            (lstSelectTitles.SelectedIndex = 0 Or lstSelectTitles.SelectedIndex = -1)

    End Sub

    Private Sub frmIssueReporting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtIssueDesc.ReadOnly = True
        IssueReportingView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectInitiators()

        lstInitiator.Items.Clear()
        For Each item In IssueReportingView.CurrentUserList
            lstInitiator.Items.Add(item)
        Next
        lstInitiator.SelectedIndex = 0

    End Sub

    Private Sub txtNewTitle_TextChanged(sender As Object, e As EventArgs) Handles txtNewTitle.TextChanged

        IssueReportingView.NewTitle = txtNewTitle.Text
        If Not txtNewTitle.Text.Length = 0 Then
            If Not lstSelectTitles.Items.Count = 0 Then
                If Not lstSelectTitles.Items.Count = 0 Then lstSelectTitles.SelectedIndex = 0
            End If
        End If
        ReflectNewStatus()
        ReflectUpdateStatus()

    End Sub

    Public Sub ReflectTitles()

        lstTitles.Items.Clear()
        lstSelectTitles.Items.Clear()
        For Each item In IssueReportingView.AllTitles
            lstTitles.Items.Add(item)
            lstSelectTitles.Items.Add(item)
        Next
        lstTitles.SelectedIndex = lstTitles.Items.Count - 1

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        IssueReportingView.TriggerNewIssueEvent()
        lstInitiator.SelectedIndex = 0
        txtNewDesc.Text = ""
        txtNewTitle.Text = ""
        ReflectNewStatus()
        ReflectUpdateStatus()

    End Sub

    Private Sub txtNewDesc_TextChanged(sender As Object, e As EventArgs) Handles txtNewDesc.TextChanged

        IssueReportingView.NewDesc = txtNewDesc.Text
        ReflectNewStatus()
        ReflectUpdateStatus()

    End Sub

    Private Sub lstSelectTitles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSelectTitles.SelectedIndexChanged

        IssueReportingView.TitleIndex = lstSelectTitles.SelectedIndex
        lstTitles.SelectedIndex = lstSelectTitles.SelectedIndex
        IssueReportingView.TriggerSelectTitleEvent()

    End Sub

    Private Sub cmdUpdate_Click(sender As Object, e As EventArgs) Handles cmdUpdate.Click

        IssueReportingView.TriggerUpdateIssueEvent()
        IssueReportingView.TriggerSelectTitleEvent()

        txtNewDesc.Text = ""
        ReflectNewStatus()
        ReflectUpdateStatus()

    End Sub

End Class
