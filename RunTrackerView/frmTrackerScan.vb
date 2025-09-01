Imports System.Windows.Forms

Public Class frmTrackerScan

    Private mTrackerScanView = Nothing
    Public ReadOnly Property TrackerScanView As TrackerScanView
        Get
            If mTrackerScanView Is Nothing Then mTrackerScanView = New TrackerScanView
            Return mTrackerScanView
        End Get
    End Property

    Public Sub New(view As TrackerScanView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mTrackerScanView = view

    End Sub


    Private Sub frmIsilonTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        togDeepScan.Checked = TrackerScanView.DeepScanFlag
        cmdInsert.Enabled = False
        cmdProcess.Enabled = False
        cmdArchiveIsilon.Enabled = False
        togAllRoots.Checked = TrackerScanView.ScanAllRootsFlag
        togDBRecord.Checked = TrackerScanView.DBInsertFlag

        togMissing.Checked = TrackerScanView.MissingFlag

        TrackerScanView.DisableFlag = False
        TrackerScanView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs) Handles cmdScanFcs.Click

        TrackerScanView.MissingFlag = False
        TrackerScanView.DisableFlag = True

        TrackerScanView.TriggerScanFcsEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = TrackerScanView.Status
        End If

    End Sub

    Public Sub ReflectFcsRunList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFcsRunList))
        Else
            lstRootList.Items.Clear()
            For Each item In TrackerScanView.RootList
                lstRootList.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectMissingFound()

        txtStatus.Text = String.Format("{0} Runs missing", TrackerScanView.MissingCount)

    End Sub

    Public Sub ReflectProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgress))
        Else
            If TrackerScanView.RunningProgress > TrackerScanView.MaxProgress Then TrackerScanView.RunningProgress = TrackerScanView.MaxProgress
            pbTransfer.Value = TrackerScanView.RunningProgress
        End If

    End Sub

    Public Sub InitializeProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf InitializeProgress))
        Else
            pbTransfer.Maximum = TrackerScanView.MaxProgress
            pbTransfer.Value = 0
        End If

    End Sub

    Public Sub ReflectPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectPathFound))
        Else
            cmdInsert.Enabled = Not TrackerScanView.PathFound
        End If

    End Sub

    Public Sub ReflectIsilonPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectIsilonPathFound))
        Else
            cmdArchiveIsilon.Enabled = Not TrackerScanView.IsilonPathFound
        End If

    End Sub

    Private Sub cmdConnectDB_Click(sender As Object, e As EventArgs) Handles cmdDivaExperInfo.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = False
        TrackerScanView.TriggerRetrieveInfoEvent()

    End Sub

    Private Sub cmdFcsRunLocation_Click(sender As Object, e As EventArgs) Handles cmdDivaExperLocation.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = True
        TrackerScanView.TriggerRetrieveExperLocationEvent()

    End Sub

    Private Sub lstExperiments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRootList.SelectedIndexChanged

        TrackerScanView.CurrentPath = lstRootList.SelectedItem
        TrackerScanView.TriggerCheckPathEvent()

    End Sub

    Private Sub cmdInsert_Click(sender As Object, e As EventArgs) Handles cmdInsert.Click

        cmdProcess.Enabled = False
        TrackerScanView.TriggerInsertPathEvent()

    End Sub

    Private Sub cmdVerify_Click(sender As Object, e As EventArgs) Handles cmdVerify.Click

        cmdProcess.Enabled = True
        TrackerScanView.TriggerVerifyInfoEvent()

    End Sub

    Private Sub cmdProcess_Click(sender As Object, e As EventArgs) Handles cmdProcess.Click

        TrackerScanView.TriggerProcessPathEvent()

    End Sub

    Private Sub cmdProcessAll_Click(sender As Object, e As EventArgs) Handles cmdProcessAll.Click

        TrackerScanView.TriggerInsertAllPathsEvent()

    End Sub

    Private Sub cmdCheckIsilon_Click(sender As Object, e As EventArgs) Handles cmdCheckIsilon.Click

        TrackerScanView.TriggerCheckIsilonArchiveEvent()

    End Sub

    Private Sub cmdArchiveIsilon_Click(sender As Object, e As EventArgs) Handles cmdArchiveIsilon.Click

        TrackerScanView.TriggerIsilonArchiveEvent()

    End Sub

    Private Sub togMissing_CheckedChanged(sender As Object, e As EventArgs) Handles togMissing.CheckedChanged

        If Not TrackerScanView.DisableFlag Then
            TrackerScanView.MissingFlag = togMissing.Checked
            TrackerScanView.TriggerIsilonMissingFlagEvent()
        End If

    End Sub

    Public Sub ReflectMissingFlag()

        togMissing.Checked = TrackerScanView.MissingFlag

    End Sub

    Private Sub lstServerRoots_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerRoots.SelectedIndexChanged

        TrackerScanView.CurrentServerRoot = lstServerRoots.SelectedItem
        TrackerScanView.TriggerRootChangeFlagEvent()

    End Sub

    Public Sub ReflectRootList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRootList))
        Else
            lstServerRoots.Items.Clear()

            For Each item In TrackerScanView.ServerRootList
                lstServerRoots.Items.Add(item)
            Next
            lstServerRoots.SelectedIndex = 0

        End If

    End Sub

    Private Sub cmdUserRecord_Click(sender As Object, e As EventArgs) Handles cmdUserRecord.Click

        TrackerScanView.TriggerUserRecordEvent()

    End Sub

    Public Sub ReflectResults()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectResults))
        Else
            lstRootList.Items.Clear()
            For Each item In TrackerScanView.ResultsList
                lstRootList.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdScanRoot_Click(sender As Object, e As EventArgs) Handles cmdScanReserved.Click

        TrackerScanView.TriggerScanReservedEvent()

    End Sub

    Private Sub cmdAbortScan_Click(sender As Object, e As EventArgs) Handles cmdAbortScan.Click

        TrackerScanView.TriggerAbortScanEvent()

    End Sub
    Private Sub cmdInsertUserInfo_Click(sender As Object, e As EventArgs) Handles cmdInsertUserInfo.Click

        TrackerScanView.TriggerInsertUserInfoEvent()

    End Sub

    Public Sub ReflectTableList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTableList))
        Else
            lstTables.Items.Clear()

            For Each item In TrackerScanView.TableList
                lstTables.Items.Add(item)
            Next
            lstTables.SelectedIndex = 0

        End If

    End Sub

    Private Sub lstTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTables.SelectedIndexChanged

        TrackerScanView.CurrentTable = lstTables.SelectedItem

    End Sub

    Private Sub togAllRoots_CheckedChanged(sender As Object, e As EventArgs) Handles togAllRoots.CheckedChanged

        TrackerScanView.ScanAllRootsFlag = togAllRoots.Checked

    End Sub
    Private Sub togDBRecord_CheckedChanged(sender As Object, e As EventArgs) Handles togDBRecord.CheckedChanged

        TrackerScanView.DBInsertFlag = togDBRecord.Checked

    End Sub

    Private Sub cmdCompare_Click(sender As Object, e As EventArgs) Handles cmdCompare.Click

        cmdInsert.Enabled = True
        TrackerScanView.TriggerDBCompareEvent()

    End Sub

    Private Sub togDeepScan_CheckedChanged(sender As Object, e As EventArgs) Handles togDeepScan.CheckedChanged

        TrackerScanView.DeepScanFlag = togDeepScan.Checked

    End Sub
End Class