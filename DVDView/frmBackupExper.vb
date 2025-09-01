Public Class frmBackupExper

    Private mBackupExperView As BackupExperView
    Public Property BackupExperView() As BackupExperView
        Get
            Return mBackupExperView
        End Get
        Set(ByVal value As BackupExperView)
            mBackupExperView = value
        End Set
    End Property

    Public Sub New(view As BackupExperView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        BackupExperView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmBackupExper_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdDeviceScan.Enabled = False
        cmdRecord.Enabled = False
        BackupExperView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectDrives()

        lstDVDDrive.Items.Clear()
        Dim pos = 0
        For Each item In BackupExperView.RemovableDriveList
            lstDVDDrive.Items.Add(item)
        Next

        If BackupExperView.RemovableDriveList.Count = 0 Then Exit Sub

        lstDVDDrive.SelectedIndex = pos

    End Sub

    Private Sub lstDVDDrive_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDVDDrive.SelectedIndexChanged

        BackupExperView.SelectDrive = lstDVDDrive.SelectedItem
        BackupExperView.SelectDriveIndex = lstDVDDrive.SelectedIndex
        BackupExperView.TriggerSelectDriveEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            lstStatus.Items.Add(BackupExperView.Status)
            lstStatus.TopIndex = lstStatus.Items.Count - 1
        End If

    End Sub

    Private Sub cmdLookup_Click(sender As Object, e As EventArgs) Handles cmdLookup.Click

        BackupExperView.TriggerLookupDriveEvent

    End Sub

    Public Sub ReflectCommands()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCommands))
        Else
            cmdDeviceScan.Enabled = BackupExperView.ScanReadyFlag
            cmdRecord.Enabled = BackupExperView.RecordReadyFlag
        End If

    End Sub

    Private Sub cmdDeviceScan_Click(sender As Object, e As EventArgs) Handles cmdDeviceScan.Click

        BackupExperView.RecordReadyFlag = False
        BackupExperView.TriggerScanDriveEvent()

    End Sub

    Private Sub cmdRecord_Click(sender As Object, e As EventArgs) Handles cmdRecord.Click

        BackupExperView.TriggerRecordNewDataEvent()

    End Sub

    Private Sub cmdAbort_Click(sender As Object, e As EventArgs) Handles cmdAbort.Click

        BackupExperView.TriggerAbortScanEvent()

    End Sub

    Public Sub ReflectFullScanPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFullScanPathList))
        Else
            lstDevice.Items.Clear()
            For Each item In BackupExperView.FullScanPathList
                lstDevice.Items.Add(item)
            Next
            txtDevice.Text = String.Format("{0} paths", BackupExperView.FullScanPathList.Count)
        End If

    End Sub

    Public Sub ReflectDBPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDBPathList))
        Else
            lstDatabase.Items.Clear()
            For Each item In BackupExperView.DBPathList
                lstDatabase.Items.Add(item)
            Next
            txtDatabase.Text = String.Format("{0} paths", BackupExperView.DBPathList.Count)
        End If

    End Sub

    Private Sub cmdCheck_Click(sender As Object, e As EventArgs) Handles cmdCheck.Click

        BackupExperView.TriggerRecheckDrivesEvent()

    End Sub

End Class