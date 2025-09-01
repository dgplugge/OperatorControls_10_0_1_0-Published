Public Class frmLocalDiva

    Private mLocalDivaView As LocalDivaView
    Public Property LocalDivaView() As LocalDivaView
        Get
            Return mLocalDivaView
        End Get
        Set(ByVal value As LocalDivaView)
            mLocalDivaView = value
        End Set
    End Property

    Public Sub New(view As LocalDivaView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        LocalDivaView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Public Sub ReflectDVDRoot()

        txtDVDRoot.Text = LocalDivaView.DVDRootPath

    End Sub

    Private Sub frmLocalDiva_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LocalDivaView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdDeviceScan_Click(sender As Object, e As EventArgs) Handles cmdScanRoot.Click

        LocalDivaView.ScanAllFlag = False
        LocalDivaView.TriggerScanDivaEvent()

    End Sub

    Public Sub ReflectStatusList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatusList))
        Else
            lstStatus.Items.Add(LocalDivaView.StatusList)
            lstStatus.TopIndex = lstStatus.Items.Count - 1
        End If

    End Sub


    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = LocalDivaView.Status
        End If

    End Sub

    Public Sub ReflectFullScanPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFullScanPathList))
        Else
            lstDevice.Items.Clear()
            For Each item In LocalDivaView.FullScanPathList
                lstDevice.Items.Add(item)
            Next
            txtDevice.Text = String.Format("{0} paths", LocalDivaView.FullScanPathList.Count)

        End If

    End Sub

    Public Sub ReflectCommands()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCommands))
        Else
            cmdScanRoot.Enabled = LocalDivaView.ScanReadyFlag
            cmdScanRoots.Enabled = LocalDivaView.ScanReadyFlag
            cmdScanAll.Enabled = LocalDivaView.ScanReadyFlag
            cmdRecord.Enabled = LocalDivaView.RecordReadyFlag
        End If

    End Sub

    Public Sub ReflectDBPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDBPathList))
        Else
            lstDatabase.Items.Clear()
            For Each item In LocalDivaView.DBPathList
                lstDatabase.Items.Add(item)
            Next
            txtDatabase.Text = String.Format("{0} paths", LocalDivaView.DBPathList.Count)
        End If

    End Sub

    Private Sub cmdLookup_Click(sender As Object, e As EventArgs) Handles cmdLookup.Click

        LocalDivaView.TriggerLookupDriveEvent()

    End Sub

    Private Sub cmdRecord_Click(sender As Object, e As EventArgs) Handles cmdRecord.Click

        LocalDivaView.TriggerRecordNewDataEvent()

    End Sub

    Private Sub cmdAbort_Click(sender As Object, e As EventArgs) Handles cmdAbort.Click

        LocalDivaView.TriggerAbortScanEvent()

    End Sub
    Private Sub cmdBrowse_Click(sender As Object, e As EventArgs) Handles cmdBrowse.Click

        If fbdDVDRoot.ShowDialog = DialogResult.OK Then
            LocalDivaView.DVDRootPath = fbdDVDRoot.SelectedPath
            ReflectDVDRoot()
            LocalDivaView.TriggerChangeDVDRootEvent()
        End If

    End Sub

    Private Sub cmdScanAll_Click(sender As Object, e As EventArgs) Handles cmdScanAll.Click

        LocalDivaView.ScanAllFlag = True
        LocalDivaView.TriggerScanDivaEvent()

    End Sub

    Private Sub cmdPurge_Click(sender As Object, e As EventArgs) Handles cmdPurge.Click

        LocalDivaView.TriggerPurgeEvent

    End Sub
    Private Sub cmdScanRoots_Click(sender As Object, e As EventArgs) Handles cmdScanRoots.Click

        LocalDivaView.TriggerScanRootsEvent

    End Sub

End Class
