Public Class frmClearRun

    Private mClearRunView As ClearRunView
    Public Property ClearRunView() As ClearRunView
        Get
            Return mClearRunView
        End Get
        Set(ByVal value As ClearRunView)
            mClearRunView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As ClearRunView)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ClearRunView = view

    End Sub

    Public Sub ReflectServerUserRuns()

        lstServerRuns.Items.Clear()
        Dim run
        If ClearRunView.ServerUserRunList.Count = 0 Then
            lstServerRuns.Items.Add("No Runs")
        Else
            lstServerRuns.Items.Add("Select Run")
            For Each run In ClearRunView.ServerUserRunList
                lstServerRuns.Items.Add(run)
            Next
        End If
        lstServerRuns.SelectedIndex = 0

    End Sub



    Public Sub ReflectRecentRuns()

        lstServerRuns.Items.Clear()
        For Each item In ClearRunView.RecentRunsList
            lstServerRuns.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectNciUsers()

        'Dim curuser = ""
        'If ClearRunView.CurrentUser IsNot Nothing Then curuser = ClearRunView.CurrentUser.ToLower
        lstNciUsers.Items.Clear()
        Dim pos = 0
        If ClearRunView.NciUserList.Count = 0 Then
            lstNciUsers.Items.Add("No Users")
        Else
            Dim user
            lstNciUsers.Items.Add("Select User")
            For Each user In ClearRunView.NciUserList
                lstNciUsers.Items.Add(user)
                If user.ToString.ToLower = ClearRunView.CurrentUser.ToLower Then pos = lstNciUsers.Items.Count - 1
            Next
        End If
        lstNciUsers.SelectedIndex = pos

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectDistinctClearRunPathList()

        lstUserRunInfo.Items.Add("Run paths being deleted")
        For Each item In ClearRunView.DistinctClearRunPathList
            lstUserRunInfo.Items.Add(item)
        Next

    End Sub

    Private Sub frmClearRun_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        cmdClear.Enabled = False
        ClearRunView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClear_Click(sender As System.Object, e As System.EventArgs) Handles cmdClear.Click

        If MsgBox(String.Format("Clear data and Reserve run number", ClearRunView.CurrentRun), MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            ClearRunView.TriggerClearEvent()
        End If

    End Sub


    Public Sub ReflectProgress()

        For Each item In ClearRunView.ProgressList
            lstProgress.Items.Add(item)
        Next
        lstProgress.TopIndex = lstProgress.Items.Count
        ClearRunView.ProgressList = New List(Of String)

    End Sub

    Private Sub lstNciUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstNciUsers.SelectedIndexChanged

        If lstNciUsers.SelectedIndex = 0 Then Exit Sub
        If ClearRunView.CurrentUser = lstNciUsers.SelectedItem Then Exit Sub
        ClearRunView.CurrentUser = lstNciUsers.SelectedItem
        cmdClear.Enabled = False
        lstUserRunInfo.Items.Clear()
        ClearRunView.TriggerNewUserEvent()

    End Sub

    Private Sub lstServerRuns_SelectedIndexChanged_1(sender As System.Object, e As System.EventArgs) Handles lstServerRuns.SelectedIndexChanged

        cmdClear.Enabled = Not lstServerRuns.SelectedIndex = -1
        ClearRunView.CurrentRun = lstServerRuns.SelectedItem
        ClearRunView.TriggerSelectRunEvent()

    End Sub

    Public Sub ReflectUserRunList()

        lstServerRuns.Items.Clear()
        For Each item In ClearRunView.UserRunList
            lstServerRuns.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectInfoList()

        lstUserRunInfo.Items.Clear()
        For Each item In ClearRunView.InfoList
            lstUserRunInfo.Items.Add(item)
        Next

    End Sub



End Class