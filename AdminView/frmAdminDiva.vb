Imports System.Windows.Forms

Public Class frmAdminDiva

    Private mAdminDivaView = Nothing
    Public ReadOnly Property AdminDivaView As AdminDivaView
        Get
            If mAdminDivaView Is Nothing Then mAdminDivaView = New AdminDivaView
            Return mAdminDivaView
        End Get
    End Property

    Public Sub New(view As AdminDivaView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mAdminDivaView = view

    End Sub


    Private Sub frmIsilonTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdInsert.Enabled = False
        cmdProcess.Enabled = False
        cmdIsilonTransfer.Enabled = False
        togAllRoots.Checked = AdminDivaView.ScanAllRootsFlag
        togDBRecord.Checked = AdminDivaView.DBInsertFlag

        togMissing.Checked = AdminDivaView.MissingFlag

        AdminDivaView.DisableFlag = False
        AdminDivaView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs) Handles cmdScanDiva.Click

        AdminDivaView.MissingFlag = False
        AdminDivaView.DisableFlag = True

        AdminDivaView.TriggerScanDivaEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = AdminDivaView.Status
        End If

    End Sub

    Public Sub ReflectExperList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperList))
        Else
            lstRootList.Items.Clear()
            For Each item In AdminDivaView.RootList
                lstRootList.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectMissingFound()

        txtStatus.Text = String.Format("{0} Runs missing", AdminDivaView.MissingCount)

    End Sub

    Public Sub ReflectProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgress))
        Else
            If AdminDivaView.RunningProgress > AdminDivaView.MaxProgress Then AdminDivaView.RunningProgress = AdminDivaView.MaxProgress
            pbTransfer.Value = AdminDivaView.RunningProgress
        End If

    End Sub

    Public Sub InitializeProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf InitializeProgress))
        Else
            pbTransfer.Maximum = AdminDivaView.MaxProgress
            pbTransfer.Value = 0
        End If

    End Sub

    Public Sub ReflectPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectPathFound))
        Else
            cmdInsert.Enabled = Not AdminDivaView.PathFound
        End If

    End Sub

    Public Sub ReflectIsilonPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectIsilonPathFound))
        Else
            cmdIsilonTransfer.Enabled = Not AdminDivaView.IsilonPathFound
        End If

    End Sub

    Private Sub cmdConnectDB_Click(sender As Object, e As EventArgs) Handles cmdDivaExperInfo.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = False
        AdminDivaView.TriggerRetrieveInfoEvent()

    End Sub

    Private Sub cmdFcsRunLocation_Click(sender As Object, e As EventArgs) Handles cmdDivaExperLocation.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = True
        AdminDivaView.TriggerRetrieveExperLocationEvent()

    End Sub

    Private Sub lstExperiments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRootList.SelectedIndexChanged

        AdminDivaView.CurrentPath = lstRootList.SelectedItem
        AdminDivaView.TriggerCheckPathEvent()

    End Sub

    Private Sub cmdInsert_Click(sender As Object, e As EventArgs) Handles cmdInsert.Click

        cmdProcess.Enabled = False
        AdminDivaView.TriggerInsertPathEvent()

    End Sub

    Private Sub cmdVerify_Click(sender As Object, e As EventArgs) Handles cmdVerify.Click

        cmdProcess.Enabled = True
        AdminDivaView.TriggerVerifyInfoEvent()

    End Sub

    Private Sub cmdProcess_Click(sender As Object, e As EventArgs) Handles cmdProcess.Click

        AdminDivaView.TriggerProcessPathEvent()

    End Sub

    Private Sub cmdProcessAll_Click(sender As Object, e As EventArgs) Handles cmdProcessAll.Click

        AdminDivaView.TriggerInsertAllPathsEvent()

    End Sub

    Private Sub cmdCheckIsilon_Click(sender As Object, e As EventArgs) Handles cmdQueue.Click

        AdminDivaView.TriggerCheckIsilonQueueEvent()

    End Sub

    Private Sub cmdArchiveIsilon_Click(sender As Object, e As EventArgs) Handles cmdIsilonTransfer.Click

        AdminDivaView.TriggerIsilonTransferEvent()

    End Sub

    Private Sub togMissing_CheckedChanged(sender As Object, e As EventArgs) Handles togMissing.CheckedChanged

        If Not AdminDivaView.DisableFlag Then
            AdminDivaView.MissingFlag = togMissing.Checked
            AdminDivaView.TriggerIsilonMissingFlagEvent()
        End If

    End Sub

    Public Sub ReflectMissingFlag()

        togMissing.Checked = AdminDivaView.MissingFlag

    End Sub

    Private Sub lstServerRoots_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerRoots.SelectedIndexChanged

        AdminDivaView.CurrentServerRoot = lstServerRoots.SelectedItem
        AdminDivaView.TriggerRootChangeFlagEvent()

    End Sub

    Public Sub ReflectRootList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRootList))
        Else
            lstServerRoots.Items.Clear()

            For Each item In AdminDivaView.ServerRootList
                lstServerRoots.Items.Add(item)
            Next
            lstServerRoots.SelectedIndex = 0

        End If

    End Sub

    Private Sub cmdUserRecord_Click(sender As Object, e As EventArgs) Handles cmdUserRecord.Click

        AdminDivaView.TriggerUserRecordEvent()

    End Sub

    Public Sub ReflectResults()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectResults))
        Else
            lstRootList.Items.Clear()
            For Each item In AdminDivaView.ResultsList
                lstRootList.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdDBCompare_Click(sender As Object, e As EventArgs) Handles cmdDBCompare.Click

        AdminDivaView.TriggerDBCompareEvent()

    End Sub

    Private Sub cmdAbortScan_Click(sender As Object, e As EventArgs) Handles cmdAbortScan.Click

        AdminDivaView.TriggerAbortEvent()

    End Sub
    Private Sub cmdInsertUserInfo_Click(sender As Object, e As EventArgs) Handles cmdInsertUserInfo.Click

        AdminDivaView.TriggerInsertUserInfoEvent()

    End Sub

    Public Sub ReflectTableList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTableList))
        Else
            lstTables.Items.Clear()

            For Each item In AdminDivaView.TableList
                lstTables.Items.Add(item)
            Next
            lstTables.SelectedIndex = 0

        End If

    End Sub

    Private Sub lstTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTables.SelectedIndexChanged

        AdminDivaView.CurrentTable = lstTables.SelectedItem

    End Sub

    Private Sub togAllRoots_CheckedChanged(sender As Object, e As EventArgs) Handles togAllRoots.CheckedChanged

        AdminDivaView.ScanAllRootsFlag = togAllRoots.Checked

    End Sub
    Private Sub togDBRecord_CheckedChanged(sender As Object, e As EventArgs) Handles togDBRecord.CheckedChanged

        AdminDivaView.DBInsertFlag = togDBRecord.Checked

    End Sub

    Private Sub cmdGlobalLocate_Click(sender As Object, e As EventArgs) Handles cmdGlobalLocate.Click

        AdminDivaView.TriggerGlobalLocateEvent()

    End Sub

End Class