Public Class frmLocalDelete

    Private mLocalDeleteView As LocalDeleteView
    Public Property LocalDeleteView() As LocalDeleteView
        Get
            Return mLocalDeleteView
        End Get
        Set(ByVal value As LocalDeleteView)
            mLocalDeleteView = value
        End Set
    End Property

    Public Sub New(view As LocalDeleteView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        LocalDeleteView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmLocalDelete_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LocalDeleteView.TriggerLoadEvent()

    End Sub

    Private Sub cmdLookup_Click(sender As Object, e As EventArgs) Handles cmdLookup.Click

        LocalDeleteView.TriggerLookupEvent()

    End Sub

    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDeleteSelect.Click

        LocalDeleteView.DeleteAllFlag = False
        LocalDeleteView.TriggerDeleteEvent()

    End Sub

    Public Sub ReflectLocalDivaChecksumPairsList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLocalDivaChecksumPairsList))
        Else
            lstLocalDB.Items.Clear()
            For Each item In LocalDeleteView.LocalDivaChecksumPairsList
                lstLocalDB.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectLocalDivaPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLocalDivaPathList))
        Else
            lstLocalDB.Items.Clear()
            For Each item In LocalDeleteView.LocalDivaPathList
                lstLocalDB.Items.Add(item)
            Next
            txtLocal.Text = String.Format("{0} local paths", LocalDeleteView.LocalDivaPathList.Count)
        End If


    End Sub
    Private Sub cmdMatch_Click(sender As Object, e As EventArgs) Handles cmdMatch.Click

        LocalDeleteView.TriggerMatchEvent()

    End Sub

    Public Sub ReflectBackupMatchList()

        lstBackupDB.Items.Clear()
        For Each item In LocalDeleteView.BackupMatchList
            lstBackupDB.Items.Add(item)
        Next
        txtBackup.Text = String.Format("{0} matches", LocalDeleteView.BackupMatchList.Count)

    End Sub

    Public Sub ReflectStatusList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatusList))
        Else
            lstStatus.Items.Add(LocalDeleteView.StatusList)
            lstStatus.TopIndex = lstStatus.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectCommands()

        cmdDeleteSelect.Enabled = LocalDeleteView.DeleteFlag
        cmdMatch.Enabled = LocalDeleteView.MatchFlag

    End Sub

    Private Sub lstLocalDB_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstLocalDB.SelectedIndexChanged

        LocalDeleteView.SingleDeletePath = lstLocalDB.SelectedItem

    End Sub

    Private Sub cmdDeleteAll_Click(sender As Object, e As EventArgs) Handles cmdDeleteAll.Click

        LocalDeleteView.DeleteAllFlag = True
        LocalDeleteView.TriggerDeleteEvent()

    End Sub

    Private Sub cmdPurge_Click(sender As Object, e As EventArgs) Handles cmdPurge.Click

        LocalDeleteView.TriggerPurgeEvent()

    End Sub

    Public Sub ReflectLocalMatchList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLocalMatchList))
        Else
            lstLocalDB.Items.Clear()
            For Each item In LocalDeleteView.LocalMatchList
                lstLocalDB.Items.Add(item)
            Next
        End If

    End Sub
    Private Sub togVerify_CheckedChanged(sender As Object, e As EventArgs) Handles togVerify.CheckedChanged

        LocalDeleteView.VerifyDeleteFlag = togVerify.Checked

    End Sub

End Class