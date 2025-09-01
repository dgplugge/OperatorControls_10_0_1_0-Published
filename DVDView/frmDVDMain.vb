Public Class frmDVDMain

    Private mDVDMainView As DVDMainView
    Public Property DVDMainView() As DVDMainView
        Get
            Return mDVDMainView
        End Get
        Set(ByVal value As DVDMainView)
            mDVDMainView = value
        End Set
    End Property

    Public Sub New(view As DVDMainView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DVDMainView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Public Sub ReflectDivaRoot()

        txtDivaRoot.Text = DVDMainView.LocalDivaRoot
        cmdDivaRootScan.Enabled = Not DVDMainView.LocalDivaRoot = ""

    End Sub

    Public Sub ReflectDVDRoot()

        txtDVDRoot.Text = DVDMainView.LocalDVDRoot
        cmdDVDRootScan.Enabled = Not DVDMainView.LocalDVDRoot = ""

    End Sub

    Private Sub frmDVDMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.BackColor = DVDLocalVisuals.FormBG
        DVDLocalVisuals.DefaultButton = cmdDivaRootBrowse.BackColor
        numMax.Value = DVDMainView.DVDMax
        togPrune.Checked = DVDMainView.PruneDVDFlag
        '        cmdRefresh.Enabled = False
        DVDMainView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectDivaRootStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaRootStatus))
        Else

            If DVDMainView.LocalDivaRootReady Then
                cmdDivaRootScan.Enabled = True
                cmdDivaRootBrowse.BackColor = DVDLocalVisuals.DefaultButton
            Else
                cmdDivaRootScan.Enabled = False
                cmdDivaRootBrowse.BackColor = DVDLocalVisuals.Attention
            End If

        End If

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = DVDMainView.Status
        End If

    End Sub

    Public Sub ReflectDVDDriveStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDVDDriveStatus))
        Else

            If DVDMainView.LocalDVDDriveReady Then
                '    cmdDVDRootScan.Enabled = True
                '    cmdDVDRootBrowse.BackColor = DVDLocalVisuals.DefaultButton
                'Else
                '    cmdDVDRootScan.Enabled = False
                '    cmdDVDRootBrowse.BackColor = DVDLocalVisuals.Attention
            End If

        End If

    End Sub

    Public Sub ReflectDVDRootStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDVDRootStatus))
        Else

            If DVDMainView.LocalDVDRootReady Then
                cmdDVDRootScan.Enabled = True
                cmdDVDRootBrowse.BackColor = DVDLocalVisuals.DefaultButton
            Else
                cmdDVDRootScan.Enabled = False
                cmdDVDRootBrowse.BackColor = DVDLocalVisuals.Attention
            End If

        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdDivaRootBrowse_Click(sender As Object, e As EventArgs) Handles cmdDivaRootBrowse.Click

        DVDMainView.SetDivaRoot()
        DVDMainView.TriggerDivaRootChangeEvent()

    End Sub

    Public Sub ReflectNewPath()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectNewPath))
        Else
            lstDivaPaths.Items.Add(DVDMainView.CurrentPath)
        End If

    End Sub
    Public Sub ReflectDVDNewPath()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDVDNewPath))
        Else
            lstDVDRoot.Items.Add(DVDMainView.CurrentPath)
        End If

    End Sub

    Public Sub ReflectBottomList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectBottomList))
        Else
            lstDVDRoot.Items.Clear()
            For Each item In DVDMainView.BottomList
                lstDVDRoot.Items.Add(item)
            Next
            cmdDVDRootScan.BackColor = DVDLocalVisuals.DefaultButton
        End If

    End Sub

    Public Sub ReflectTopList2()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTopList2))
        Else
            lstDivaPaths.Items.Clear()
            For Each item In DVDMainView.TopList
                lstDivaPaths.Items.Add(item)
            Next
            cmdDivaRootScan.BackColor = DVDLocalVisuals.DefaultButton
        End If

    End Sub


    Public Sub ReflectTopList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTopList))
        Else
            lstDivaPaths.Items.Clear()
            For Each item In DVDMainView.TopList
                lstDivaPaths.Items.Add(item)
            Next
            cmdDivaRootScan.BackColor = DVDLocalVisuals.DefaultButton
        End If

    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs) Handles cmdDivaRootScan.Click

        cmdDivaRootScan.BackColor = DVDLocalVisuals.Running
        lstDivaPaths.Items.Clear()
        DVDMainView.TriggerScanDivaEvent()

    End Sub

    Private Sub cmdDVDRootScan_Click(sender As Object, e As EventArgs) Handles cmdDVDRootScan.Click

        cmdDVDRootScan.BackColor = DVDLocalVisuals.Running
        lstDVDRoot.Items.Clear()
        DVDMainView.TriggerScanDVDEvent()

    End Sub

    Private Sub cmdDVDRootBrowse_Click(sender As Object, e As EventArgs) Handles cmdDVDRootBrowse.Click

        DVDMainView.SetDVDRoot()
        DVDMainView.TriggerDVDRootChangeEvent()

    End Sub

    'Public Sub ReflectListButtons()

    '    cmdAll.Enabled = DVDMainView.DivaScannedFlag
    '    cmdUploaded.Enabled = DVDMainView.DivaScannedFlag

    'End Sub

    Private Sub lstDVDRoot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDVDRoot.SelectedIndexChanged

        DVDMainView.CurrentDBExper = lstDVDRoot.SelectedItem

    End Sub

    'Private Sub cmdDeleteDBRecord_Click(sender As Object, e As EventArgs) Handles cmdDeleteDBRecord.Click

    '    DVDMainView.TriggerDeleteRecordEvent()

    'End Sub

    Private Sub cmdRefresh_Click(sender As Object, e As EventArgs) Handles cmdRefresh.Click

        DVDMainView.TriggerRefreshDBEvent()

    End Sub

    Public Sub ReflectRefresh()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRefresh))
        Else
            cmdRefresh.Enabled = DVDMainView.RefreshFlag
        End If

    End Sub
    Private Sub cmdRecalculate_Click(sender As Object, e As EventArgs) Handles cmdRecalculate.Click

        DVDMainView.TriggerRecalculateNameEvent()

    End Sub

    Private Sub cmdRename_Click(sender As Object, e As EventArgs) Handles cmdRename.Click

        DVDMainView.TriggerRenameEvent()

    End Sub

    'Private Sub cmdAll_Click(sender As Object, e As EventArgs) Handles cmdAll.Click

    '    DVDMainView.TriggerShowAllEvent()


    'End Sub

    'Private Sub cmdActive_Click(sender As Object, e As EventArgs) Handles cmdUploaded.Click

    '    DVDMainView.TriggerShowUploadedEvent()


    'End Sub
    'Private Sub cmdReset_Click(sender As Object, e As EventArgs) Handles cmdReset.Click

    '    DVDMainView.TriggerResetEvent

    'End Sub

    'Private Sub cmdAssigned_Click(sender As Object, e As EventArgs) Handles cmdAssigned.Click

    '    DVDMainView.TriggerAssignedUsersEvent()

    'End Sub

    Private Sub numMax_ValueChanged(sender As Object, e As EventArgs) Handles numMax.ValueChanged

        DVDMainView.DVDMax = numMax.Value

    End Sub

    Private Sub cmdRunTracker_KeyUp(sender As Object, e As KeyEventArgs)

        DVDMainView.AltDown = False

    End Sub

    ' Event raised as soon as shift Is pressed
    Private Sub cmdRunTracker_Keydown(sender As Object, e As KeyEventArgs)

        DVDMainView.AltDown = e.Alt

    End Sub


    Private Sub cmdShowDatabases_Click(sender As Object, e As EventArgs) Handles cmdShowDatabases.Click

        DVDMainView.TriggerShowDatabasesEvent()

    End Sub

    Private Sub togPrune_CheckedChanged(sender As Object, e As EventArgs) Handles togPrune.CheckedChanged

        DVDMainView.PruneDVDFlag = togPrune.Checked

    End Sub

    Private Sub togPruneDiva_CheckedChanged(sender As Object, e As EventArgs) Handles togPruneDiva.CheckedChanged

        DVDMainView.PruneDivaFlag = togPruneDiva.Checked

    End Sub


    Private Sub cmdReadDVD_Click_1(sender As Object, e As EventArgs) Handles cmdOrganizeDVD.Click

        DVDMainView.TriggerOrganizeDVDEvent()

    End Sub

    Private Sub cmdBackupMedia_Click(sender As Object, e As EventArgs) Handles cmdBackupMedia.Click

        DVDMainView.TriggerBackupMediaEvent()

    End Sub

    Private Sub cmdScanLocal_Click(sender As Object, e As EventArgs) Handles cmdScanLocal.Click

        DVDMainView.TriggerScanLocalEvent()

    End Sub

    Private Sub cmdDeleteLocal_Click(sender As Object, e As EventArgs) Handles cmdDeleteLocal.Click

        DVDMainView.TriggerDeleteLocalEvent()

    End Sub

End Class
