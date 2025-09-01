Public Class frmSynchRuns

    Private mSynchRunsView As SynchRunsView
    Public Property SynchRunsView() As SynchRunsView
        Get
            Return mSynchRunsView
        End Get
        Set(ByVal value As SynchRunsView)
            mSynchRunsView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As SynchRunsView)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        SynchRunsView = view

    End Sub


    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmSynchRuns_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ReflectServerFcsRunList()
        '        ReflectServerRootList()
        ReflectRunInfo()
        SynchRunsView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = SynchRunsView.Status
        End If

    End Sub


    Public Sub ReflectRunInfo()

        txtUser.Text = SynchRunsView.User
        txtRxxxxx.Text = SynchRunsView.Run
        txtFullRunName.Text = SynchRunsView.FullRunName

    End Sub

    'Public Sub ReflectServerRootList()

    '    lstServerRoots.Items.Clear()
    '    For Each item In SynchRunsView.FcsServerRootList
    '        lstServerRoots.Items.Add(item)
    '    Next
    '    lstServerRoots.SelectedIndex = 0

    'End Sub

    Public Sub ReflectServerFcsRunList()

        lstServerFcsRunPath.Items.Clear()
        For Each item In SynchRunsView.FcsServerPathList
            lstServerFcsRunPath.Items.Add(item)
        Next
        lstServerFcsRunPath.SelectedIndex = 0

    End Sub

    Private Sub lstServerFcsRunPath_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerFcsRunPath.SelectedIndexChanged

        SynchRunsView.CurrentServerPath = lstServerFcsRunPath.SelectedItem
        SynchRunsView.TriggerSelectServerPathEvent()

    End Sub

    Public Sub ReflectFileList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFileList))
        Else
            lstFiles.Items.Clear()
            For Each item In SynchRunsView.FileList
                lstFiles.Items.Add(item)
            Next
        End If



    End Sub

    Private Sub lstServerRoots_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerRoots.SelectedIndexChanged

        SynchRunsView.CurrentUserRoot = lstServerRoots.SelectedItem
        SynchRunsView.TriggerSelectServerRootEvent

    End Sub

    Private Sub cmdSynch_Click(sender As Object, e As EventArgs) Handles cmdSynch.Click

        SynchRunsView.TriggerSynchEvent()

    End Sub

    Public Sub ReflectSynchCommand()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSynchCommand))
        Else
            cmdSynch.Enabled = SynchRunsView.SynchOn
        End If

    End Sub

End Class