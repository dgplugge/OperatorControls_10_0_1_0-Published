Public Class frmFcsLocalScan

    Private mFcsLocalScanView As FcsLocalScanView
    Public Property FcsLocalScanView() As FcsLocalScanView
        Get
            Return mFcsLocalScanView
        End Get
        Set(ByVal value As FcsLocalScanView)
            mFcsLocalScanView = value
        End Set
    End Property

    Public Sub New(view As FcsLocalScanView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FcsLocalScanView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmServers_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstFcsRuns.DrawMode = DrawMode.OwnerDrawFixed

        FcsLocalScanView.LoadingFlag = True
        cmdRecordNewPath.Enabled = False
        cmdAbort.Enabled = True
        cmdFcsInfoScan.Enabled = False
        cmdRecordInfo.Enabled = False
        cmdRecordChecksum.Enabled = False
        cmdRecordUser.Enabled = False
        cmdCalcChecksum.Enabled = FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalServerState.ScanChecksum

        Me.Text = FcsLocalScanView.Computer
        FcsLocalScanView.TriggerLoadEvent()

        FcsLocalScanView.LoadingFlag = False

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstDrives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDrives.SelectedIndexChanged

        FcsLocalScanView.CurrentDrive = lstDrives.SelectedItem.ToString.Substring(0, 1).ToUpper
        FcsLocalScanView.TriggerDriveEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = FcsLocalScanView.Status
        End If

    End Sub

    Public Sub ReflectDrives()

        lstDrives.Items.Clear()
        For Each item In FcsLocalScanView.DriveList
            lstDrives.Items.Add(item)
        Next
        If Not FcsLocalScanView.DriveList.Count = 0 Then lstDrives.SelectedIndex = FcsLocalScanView.DriveList.Count - 1

    End Sub

    Private Sub cmdScanDrive_Click(sender As Object, e As EventArgs) Handles cmdScanDrive.Click

        FcsLocalScanView.TriggerScanDriveEvent()

    End Sub

    Private Sub cmdRecord_Click(sender As Object, e As EventArgs) Handles cmdRecordNewPath.Click

        FcsLocalScanView.TriggerRecordPathOnlyEvent()

    End Sub

    Public Sub ReflectClearExperiments()

        lstFcsRuns.Items.Clear()

    End Sub

    Public Sub ReflectDivaPathList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaPathList))
        Else
            lstFcsRuns.Items.Clear()
            For Each item In FcsLocalScanView.CurrentComboFcsPathList
                lstFcsRuns.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectDivaPath()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaPath))
        Else
            lstFcsRuns.Items.Add(FcsLocalScanView.FcsPath)
        End If

    End Sub
    Private Sub cmdAbort_Click(sender As Object, e As EventArgs) Handles cmdAbort.Click

        FcsLocalScanView.TriggerAbortEvent()

    End Sub

    Public Sub ReflectEnableAbortFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectEnableAbortFlag))
        Else
            '            cmdAbort.Enabled = FcsLocalScanView.EnableAbortFlag
        End If

    End Sub
    Private Sub cmdReadXml_Click(sender As Object, e As EventArgs) Handles cmdFcsInfoScan.Click

        FcsLocalScanView.TriggerFcsInfoEvent()

    End Sub

    Public Sub ReflectFcsInfoScanFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFcsInfoScanFlag))
        Else
            cmdFcsInfoScan.Enabled = FcsLocalScanView.FcsInfoScanFlag
        End If

    End Sub

    Public Sub ReflectRecordButton()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRecordButton))
        Else
            cmdRecordChecksum.Enabled = cmdCalcChecksum.Enabled And
                FcsLocalScanView.RecordChecksumFlag
            cmdRecordInfo.Enabled = cmdFcsInfoScan.Enabled And
                FcsLocalScanView.RecordFcsInfoFlag
            cmdRecordNewPath.Enabled = cmdScanDrive.Enabled And
                FcsLocalScanView.RecordPathFlag
            cmdRecordUser.Enabled = cmdUserScan.Enabled And
                FcsLocalScanView.RecordUserFlag
        End If

    End Sub


    Private Sub cmdRecordInfo_Click(sender As Object, e As EventArgs) Handles cmdRecordInfo.Click

        FcsLocalScanView.TriggerRecordInfoEvent()

    End Sub

    Private Sub cmdCalcChecksum_Click(sender As Object, e As EventArgs) Handles cmdCalcChecksum.Click

        FcsLocalScanView.TriggerCalcChecksumEvent()

    End Sub

    Private Sub cmdRecordChecksum_Click(sender As Object, e As EventArgs) Handles cmdRecordChecksum.Click

        FcsLocalScanView.TriggerRecordChecksumEvent()

    End Sub

    Public Sub ReflectCalcChecksumFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCalcChecksumFlag))
        Else
            cmdCalcChecksum.Enabled = FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag
        End If

    End Sub


    Private Sub frmFcsLocalScan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub togNew_CheckedChanged(sender As Object, e As EventArgs) Handles togNewPathFlag.CheckedChanged

        If FcsLocalScanView.RadioOff Then Exit Sub
        FcsLocalScanView.RadioOff = True

        If togNewPathFlag.Checked Then FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.PathFlag

        If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.PathFlag Then

            If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.PathFlag And
            Not togNewPathFlag.Checked Then
                FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.NoFlag
            End If

            togChksumFlag.Checked = False
            togFcsFlag.Checked = False
            togUserFlag.Checked = False
            FcsLocalScanView.TriggerChangeListEvent()
        End If

        FcsLocalScanView.RadioOff = False

    End Sub

    Private Sub togFcsFlag_CheckedChanged(sender As Object, e As EventArgs) Handles togFcsFlag.CheckedChanged

        If FcsLocalScanView.RadioOff Then Exit Sub
        FcsLocalScanView.RadioOff = True

        If togFcsFlag.Checked Then FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.FcsInfoFlag

        If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.FcsInfoFlag Then

            If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.FcsInfoFlag And
            Not togFcsFlag.Checked Then
                FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.NoFlag
            End If

            togChksumFlag.Checked = False
            togNewPathFlag.Checked = False
            togUserFlag.Checked = False
            FcsLocalScanView.TriggerChangeListEvent()
        End If
        '        If FcsLocalScanView.CurrentLocalServerState = TypeLibrary.LocalServerStates.LocalServerState.ScanFcsInfo Then FcsLocalScanView.CurrentLocalServerState = TypeLibrary.LocalServerStates.LocalServerState.NoAction
        FcsLocalScanView.RadioOff = False

    End Sub

    Private Sub togChksumFlag_CheckedChanged_1(sender As Object, e As EventArgs) Handles togChksumFlag.CheckedChanged

        If FcsLocalScanView.RadioOff Then Exit Sub
        FcsLocalScanView.RadioOff = True

        If togChksumFlag.Checked Then FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag

        If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag Then

            If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag And
            Not togChksumFlag.Checked Then
                FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.NoFlag
            End If

            togFcsFlag.Checked = False
            togNewPathFlag.Checked = False
            togUserFlag.Checked = False
            FcsLocalScanView.TriggerChangeListEvent()
        End If
        FcsLocalScanView.RadioOff = False

    End Sub

    Public Sub ReflectCalcButton()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCalcButton))
        Else
            ' xyzzy
            cmdCalcChecksum.Enabled = FcsLocalScanView.CurrentFlagState =
                TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag And
                Not FcsLocalScanView.CurrentComboFcsPathList.Count = 0
            cmdFcsInfoScan.Enabled = FcsLocalScanView.CurrentFlagState =
                TypeLibrary.LocalServerStates.LocalFlagState.FcsInfoFlag And
                Not FcsLocalScanView.CurrentComboFcsPathList.Count = 0
            cmdRecordNewPath.Enabled = FcsLocalScanView.CurrentFlagState =
                TypeLibrary.LocalServerStates.LocalFlagState.PathFlag And
                Not FcsLocalScanView.CurrentComboFcsPathList.Count = 0
            cmdUserScan.Enabled = FcsLocalScanView.CurrentFlagState =
                TypeLibrary.LocalServerStates.LocalFlagState.UserFlag And
                Not FcsLocalScanView.CurrentComboFcsPathList.Count = 0

        End If

    End Sub

    Private Sub togUser_CheckedChanged(sender As Object, e As EventArgs) Handles togUserFlag.CheckedChanged

        If FcsLocalScanView.RadioOff Then Exit Sub
        FcsLocalScanView.RadioOff = True

        If togUserFlag.Checked Then FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.UserFlag

        If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.UserFlag Then

            If FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.UserFlag And
            Not togUserFlag.Checked Then
                FcsLocalScanView.CurrentFlagState = TypeLibrary.LocalServerStates.LocalFlagState.NoFlag
            End If

            togFcsFlag.Checked = False
            togNewPathFlag.Checked = False
            togChksumFlag.Checked = False
            FcsLocalScanView.TriggerChangeListEvent()
        End If
        FcsLocalScanView.RadioOff = False

    End Sub

    Private Sub cmdUserScan_Click(sender As Object, e As EventArgs) Handles cmdUserScan.Click

        FcsLocalScanView.TriggerUserScanEvent()

    End Sub

    Public Sub ReflectUserScanButton()

        cmdUserScan.Enabled = FcsLocalScanView.CurrentFlagState =
                TypeLibrary.LocalServerStates.LocalFlagState.UserFlag


    End Sub

    Private Sub cmdRecordUser_Click(sender As Object, e As EventArgs) Handles cmdRecordUser.Click

        FcsLocalScanView.TriggerRecordUserEvent

    End Sub

    Private Sub cmdValidateDB_Click(sender As Object, e As EventArgs) Handles cmdValidateDB.Click

        FcsLocalScanView.TriggerValidateDBEvent()

    End Sub

    Private Sub lstFcsRuns_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstFcsRuns.DrawItem

        Dim path = lstFcsRuns.Items(e.Index).ToString()

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        Dim MyFont As Font = New Font(lstFcsRuns.Font.Name, 8.5,
                lstFcsRuns.Font.Style, lstFcsRuns.Font.Unit)

        ' Define the default color of the brush as black.
        '        Dim myBrush As Brush = Brushes.Black
        Dim myBrush = New SolidBrush(Color.Black)

        ' Determine the color of the brush to draw each item based on   
        ' the index of the item to draw.
        If FcsLocalScanView.CurrentAddMissingToDBFcsPathList.Contains(path) Then myBrush.Color = Color.Green
        If FcsLocalScanView.CurrentCullDBFcsPathList.Contains(path) Then myBrush.Color = Color.IndianRed

        Dim currentsize = e.Font.Size
        'currentsize = 9

        '            Dim MyFont = New Font(e.Font.Name, currentsize, e.Font.Style, e.Font.Unit)

        ' Draw the current item text based on the current 
        ' Font and the custom brush settings.
        e.Graphics.DrawString(path,
                MyFont, myBrush, e.Bounds)
        'e.Graphics.DrawString(path,
        '        e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()

    End Sub

    Private Sub cmdPurgeDB_Click(sender As Object, e As EventArgs) Handles cmdPurgeDB.Click

        FcsLocalScanView.TriggerRecordPurgeDBEvent()

    End Sub

End Class
