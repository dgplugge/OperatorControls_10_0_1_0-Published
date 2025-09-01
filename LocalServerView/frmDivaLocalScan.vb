Public Class frmDivaLocalScan

    Private mDivaLocalScanView As DivaLocalScanView
    Public Property DivaLocalScanView() As DivaLocalScanView
        Get
            Return mDivaLocalScanView
        End Get
        Set(ByVal value As DivaLocalScanView)
            mDivaLocalScanView = value
        End Set
    End Property

    Public Sub New(view As DivaLocalScanView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DivaLocalScanView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmServers_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DivaLocalScanView.LoadingFlag = True
        cmdRecordPath.Enabled = False
        cmdAbort.Enabled = True
        cmdReadXml.Enabled = False
        cmdRecordInfo.Enabled = False
        cmdRecordChecksum.Enabled = False
        cmdCalcChecksum.Enabled = True
        txtNetworkPath.Enabled = False

        togDivaFlag.Checked = True
        '        togChksumFlag.Checked = ServersView.ChksumFlag

        Me.Text = DivaLocalScanView.Computer
        DivaLocalScanView.TriggerLoadEvent()

        DivaLocalScanView.LoadingFlag = False

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstDrives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDrives.SelectedIndexChanged

        DivaLocalScanView.CurrentDrive = lstDrives.SelectedItem.ToString.Substring(0, 1).ToUpper
        DivaLocalScanView.TriggerDriveEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = DivaLocalScanView.Status
        End If

    End Sub

    Public Sub ReflectRecordButton()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRecordButton))
        Else
            cmdRecordPath.Enabled = DivaLocalScanView.EnableRecordFlag
        End If

    End Sub

    Public Sub ReflectRecordChecksum()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRecordChecksum))
        Else
            cmdRecordChecksum.Enabled = DivaLocalScanView.RecordChecksumFlag
        End If

    End Sub


    Public Sub ReflectCheckboxes()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCheckboxes))
        Else
            togDivaFlag.Checked = DivaLocalScanView.DivaFlag
            togChksumFlag.Checked = DivaLocalScanView.ChksumFlag
        End If

    End Sub

    Public Sub ReflectDrives()

        lstDrives.Items.Clear()
        For Each item In DivaLocalScanView.DriveList
            lstDrives.Items.Add(item)
        Next
        If Not DivaLocalScanView.DriveList.Count = 0 Then lstDrives.SelectedIndex = DivaLocalScanView.DriveList.Count - 1

    End Sub

    Private Sub cmdScanDrive_Click(sender As Object, e As EventArgs) Handles cmdScanDrive.Click

        DivaLocalScanView.TriggerScanDriveEvent()

    End Sub

    Private Sub cmdRecord_Click(sender As Object, e As EventArgs) Handles cmdRecordPath.Click

        DivaLocalScanView.TriggerRecordPathOnlyEvent()

    End Sub

    Public Sub ReflectClearExperiments()

        lstExperiments.Items.Clear()

    End Sub

    Public Sub ReflectDivaPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaPathList))
        Else
            lstExperiments.Items.Clear()
            For Each item In DivaLocalScanView.DivaPathList
                lstExperiments.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectDivaPath()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaPath))
        Else
            lstExperiments.Items.Add(DivaLocalScanView.DivaPath)
        End If

    End Sub
    Private Sub cmdAbort_Click(sender As Object, e As EventArgs) Handles cmdAbort.Click

        DivaLocalScanView.TriggerAbortEvent()

    End Sub

    Public Sub ReflectEnableAbortFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectEnableAbortFlag))
        Else
            cmdAbort.Enabled = DivaLocalScanView.EnableAbortFlag
        End If

    End Sub
    Private Sub cmdReadXml_Click(sender As Object, e As EventArgs) Handles cmdReadXml.Click

        DivaLocalScanView.TriggerReadXmlEvent()

    End Sub

    Public Sub ReflectReadXmlFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectReadXmlFlag))
        Else
            cmdReadXml.Enabled = DivaLocalScanView.ReadXmlFlag
        End If

    End Sub

    Public Sub ReflectRecordFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRecordFlag))
        Else
            cmdRecordInfo.Enabled = DivaLocalScanView.RecordFlag
        End If

    End Sub

    Private Sub cmdRecordInfo_Click(sender As Object, e As EventArgs) Handles cmdRecordInfo.Click

        DivaLocalScanView.TriggerRecordInfoEvent()

    End Sub

    Private Sub cmdCalcChecksum_Click(sender As Object, e As EventArgs) Handles cmdCalcChecksum.Click

        DivaLocalScanView.TriggerCalcChecksumEvent()

    End Sub

    Private Sub cmdRecordChecksum_Click(sender As Object, e As EventArgs) Handles cmdRecordChecksum.Click

        DivaLocalScanView.TriggerRecordChecksumEvent()

    End Sub

    Public Sub ReflectCalcChecksumFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCalcChecksumFlag))
        Else
            cmdCalcChecksum.Enabled = DivaLocalScanView.CalcChecksumFlag
        End If

    End Sub

    Private Sub togDivaFlag_CheckedChanged(sender As Object, e As EventArgs) Handles togDivaFlag.CheckedChanged

        If DivaLocalScanView.DivaFlag = togDivaFlag.Checked Then Exit Sub
        DivaLocalScanView.DivaFlag = togDivaFlag.Checked
        togChksumFlag.Checked = Not togDivaFlag.Checked

        If Not DivaLocalScanView.LoadingFlag Then DivaLocalScanView.TriggerDriveEvent()

    End Sub


    Private Sub togChksumFlag_CheckedChanged(sender As Object, e As EventArgs) Handles togChksumFlag.CheckedChanged

        If DivaLocalScanView.ChksumFlag = togChksumFlag.Checked Then Exit Sub
        DivaLocalScanView.ChksumFlag = togChksumFlag.Checked
        togDivaFlag.Checked = Not togChksumFlag.Checked

        '        If Not ServersView.LoadingFlag Then ServersView.TriggerDriveEvent()

    End Sub

    Private Sub cmdBrowseUNC_Click(sender As Object, e As EventArgs) Handles cmdBrowseUNC.Click

        fbdUNCPathRoot.SelectedPath = DivaLocalScanView.UNCPathRoot
        If fbdUNCPathRoot.ShowDialog = DialogResult.OK Then
            DivaLocalScanView.UNCPathRoot = fbdUNCPathRoot.SelectedPath
            txtNetworkPath.Text = DivaLocalScanView.UNCPathRoot
        End If

    End Sub

    Public Sub ReflectUNCPathRoot()

        txtNetworkPath.Text = DivaLocalScanView.UNCPathRoot

    End Sub

    Private Sub cmdScanUNC_Click(sender As Object, e As EventArgs) Handles cmdScanUNC.Click

        DivaLocalScanView.TriggerScanUNCEvent

    End Sub

    Private Sub cmdeUNCRecord_Click(sender As Object, e As EventArgs) Handles cmdeUNCRecord.Click

        cmdAbort.Enabled = True
        DivaLocalScanView.TriggerRecordUNCEvent()

    End Sub

End Class