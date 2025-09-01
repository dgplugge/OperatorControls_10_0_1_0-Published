Public Class frmDriveSetting


    Private mDriveSettingView As DriveSettingView
    Public Property DriveSettingView() As DriveSettingView
        Get
            Return mDriveSettingView
        End Get
        Set(ByVal value As DriveSettingView)
            mDriveSettingView = value
        End Set
    End Property

    Public Sub New(view As DriveSettingView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DriveSettingView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmDriveSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstIdent.DrawMode = DrawMode.OwnerDrawFixed
        lstIdent.Enabled = True
        cmdScan.Enabled = False

        txtRootPath.Text = DriveSettingView.CurrentMediaIdent
        txtMediaLabel.Text = DriveSettingView.MediaLabel
        DriveSettingView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs)

        DriveSettingView.TriggerSetRemovableEvent()

    End Sub

    Public Sub ReflectDrives()

        lstDVDDrive.Items.Clear()
        Dim pos = 0
        For Each item In DriveSettingView.RemovableDriveList
            lstDVDDrive.Items.Add(item)
        Next

        If DriveSettingView.RemovableDriveList.Count = 0 Then Exit Sub

        lstDVDDrive.SelectedIndex = pos

        txtCurrent.Text = DriveSettingView.CurrentRemovableDevice

    End Sub

    Private Sub cmdSetDVD_Click(sender As Object, e As EventArgs) Handles cmdSetDVD.Click

        DriveSettingView.TriggerSetDVDEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub
    Private Sub cmdNewConfig_Click(sender As Object, e As EventArgs) Handles cmdNewConfig.Click

        If fbdMediaConfig.ShowDialog = DialogResult.OK Then
            DriveSettingView.SelectedPath = fbdMediaConfig.SelectedPath
            DriveSettingView.TriggerNewConfigEvent()
        End If

    End Sub

    Private Sub txtMediaLabel_TextChanged(sender As Object, e As EventArgs) Handles txtMediaLabel.TextChanged

        DriveSettingView.MediaLabel = txtMediaLabel.Text

    End Sub

    Public Sub ReflectMediaIdentList()

        lstIdent.Items.Clear()
        Dim pos = 0
        lstIdent.Items.Add("Select Config File")


        For Each item In DriveSettingView.MediaIdentList
            lstIdent.Items.Add(item)
            If item = DriveSettingView.CurrentMediaIdent Then pos = lstIdent.Items.Count - 1
        Next

        lstIdent.SelectedIndex = pos

    End Sub

    Private Sub lstIdent_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstIdent.SelectedIndexChanged

        If DriveSettingView.CurrentIdentIndex = lstIdent.SelectedIndex Then Exit Sub

        DriveSettingView.CurrentIdentIndex = lstIdent.SelectedIndex

        If DriveSettingView.AvailableIndentsList.Contains(lstIdent.SelectedItem) Then

            Dim idx = DriveSettingView.MappingToPath(DriveSettingView.CurrentIdentIndex)

            lstPaths.SelectedIndex = idx

        End If

    End Sub

    Public Sub ReflectMediaInfo()

        txtRootPath.Text = DriveSettingView.CurrentRootPath
        txtMediaLabel.Text = DriveSettingView.CurrentMediaLabel
        If DriveSettingView.CurrentPathIndex = 0 Then txtMediaLabel.Select()

    End Sub

    Private Sub cmdSetMedia_Click(sender As Object, e As EventArgs) Handles cmdSetMedia.Click

        DriveSettingView.TriggerSetMediaEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = DriveSettingView.Status
        End If

    End Sub

    Public Sub ReflectPathList()

        lstPaths.Items.Clear()
        lstPaths.Items.Add("Select Path")
        For Each item In DriveSettingView.PathList
            lstPaths.Items.Add(item)
        Next
        lstPaths.SelectedIndex = 0

    End Sub

    Private Sub lstPaths_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstPaths.SelectedIndexChanged

        If DriveSettingView.CurrentPathIndex = lstPaths.SelectedIndex Then Exit Sub
        DriveSettingView.CurrentPathIndex = lstPaths.SelectedIndex
        DriveSettingView.SelectedPath = lstPaths.SelectedItem

        DriveSettingView.TriggerSelectConfigEvent()

        If DriveSettingView.AvailableIndentsList.Contains(DriveSettingView.CurrentMediaIdent) Then
            Dim idx = DriveSettingView.MediaIdentList.IndexOf(DriveSettingView.CurrentMediaIdent)
            lstIdent.SelectedIndex = idx + 1
        End If

    End Sub

    Private Sub lstIdent_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstIdent.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        ' Define the default color of the brush as black.
        Dim myBrush As Brush = Brushes.Black

        ' Determine the color of the brush to draw each item based on   
        ' the index of the item to draw.
        If DriveSettingView.AvailableIndentsList.Contains(e.Index) Then myBrush = Brushes.IndianRed

        Dim currentsize = e.Font.Size
        'currentsize = 9

        '            Dim MyFont = New Font(e.Font.Name, currentsize, e.Font.Style, e.Font.Unit)

        ' Draw the current item text based on the current 
        ' Font and the custom brush settings.
        e.Graphics.DrawString(lstIdent.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()

    End Sub
    Private Sub cmdScan_Click_1(sender As Object, e As EventArgs) Handles cmdScan.Click

        DriveSettingView.TriggerScanEvent()

    End Sub

    Public Sub ReflectScanFlag()

        cmdScan.Enabled = DriveSettingView.ScanFlag

    End Sub
    Private Sub cmdRecord_Click(sender As Object, e As EventArgs) Handles cmdRecord.Click

        DriveSettingView.TriggerRecordEvent()

    End Sub

    Private Sub cmdDeviceScan_Click(sender As Object, e As EventArgs) Handles cmdDeviceScan.Click

        DriveSettingView.SelectedPath = lstDVDDrive.SelectedItem
        DriveSettingView.SelectDriveIndex = lstDVDDrive.SelectedIndex
        DriveSettingView.TriggerScanFullDriveEvent()

    End Sub

    Private Sub cmdIdent_Click(sender As Object, e As EventArgs) Handles cmdIdent.Click

        '        DriveSettingView.SelectedPath =
        If lstPaths.SelectedIndex = 0 Then DriveSettingView.SelectedPath = lstDVDDrive.SelectedItem

        DriveSettingView.TriggerIdentEvent()

    End Sub

    Private Sub lstDVDDrive_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDVDDrive.SelectedIndexChanged

        DriveSettingView.SelectDrive = lstDVDDrive.SelectedItem
        DriveSettingView.SelectDriveIndex = lstDVDDrive.SelectedIndex
        DriveSettingView.TriggerSelectDriveEvent()

    End Sub

End Class