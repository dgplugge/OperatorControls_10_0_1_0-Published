' Name:     Diva Archive
' Author:   Donald G Plugge
' Date:     8/29/2010
' Purpose:  Archive the Diva Experiment Data
' 
Imports System.Threading
Imports System.IO
Imports System.Deployment
Imports System.Drawing.Drawing2D
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmDivaArchive

    Private mDivaArchiveView = Nothing
    Public ReadOnly Property DivaArchiveView As DivaArchiveView
        Get
            If mDivaArchiveView Is Nothing Then mDivaArchiveView = New DivaArchiveView
            Return mDivaArchiveView
        End Get
    End Property

    Public Sub New(view As DivaArchiveView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDivaArchiveView = view

    End Sub

    Private Sub frmDivaArchive_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.B AndAlso e.Modifiers = Keys.Control Then

            DivaArchiveView.TriggerManagementEvent()

        End If

    End Sub



    Public Delegate Sub CopyEventHandler(ByVal File As String)
    Public Shared Event CopyEvent As CopyEventHandler

    Public Delegate Sub CopyErrorEventHandler(ByVal File As String)
    Public Shared Event CopyErrorEvent As CopyErrorEventHandler

    ' dgp rev 8/29/2010
    Private Sub cmdScan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        DivaArchiveView.TriggerScanEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub frmArchiveControl_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.DoubleClick

        DivaArchiveView.TriggerCleanupEvent()

    End Sub

    ' dgp rev 9/11/2012 Reflect Valid NCI Users
    Public Sub ReflectNCIUsers()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectNCIUsers))
        Else
            Dim item
            lstNCIUsers.Items.Clear()
            If (DivaArchiveView.FlowUserPresistentList Is Nothing) Then
                lstNCIUsers.Items.Add("No NCI Users")
            Else
                lstNCIUsers.Items.Add("- Select NCI Users")
                For Each item In DivaArchiveView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                Next
            End If
            lstNCIUsers.SelectedIndex = 0
            lstNCIUsers.Refresh()
        End If

    End Sub

    ' dgp rev 10/18/2011 new experiment
    Public Sub ReflectCurExperiment()

        lstUsers.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstRuns.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstDates.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstNCIUser.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstExper.SelectedIndex = DivaArchiveView.CurrentExperIndex + 1


        lstDates.Refresh()
        lstUsers.Refresh()
        lstRuns.Refresh()
        lstNCIUser.Refresh()

        lstExper.Refresh()

        flgOverWrite.Checked = DivaArchiveView.OverWrite
        '        ReflectArchiveButton()

        If DivaArchiveView.ValidExperiementsList Is Nothing Then
            lblStatus.Text = DivaArchiveView.Status
            cmdArchive.Enabled = DivaArchiveView.ArchiveFlag
        Else
            cmdArchive.Enabled = DivaArchiveView.UserAssignedFlag
            If DivaArchiveView.UserAssignedFlag Then
                lblStatus.Text = DivaArchiveView.Status
            Else
                lblStatus.Text = DivaArchiveView.Status
            End If
        End If

    End Sub

    ' dgp rev 10/19/2011 
    Public Sub ReflectDays()

        If DivaArchiveView.ArchiveAllFlag Then
            txtDays.Enabled = Not DivaArchiveView.ArchiveAllFlag
            togAll.Checked = DivaArchiveView.ArchiveAllFlag
        Else
            txtDays.Enabled = DivaArchiveView.ArchiveAllFlag
            txtDays.Text = DivaArchiveView.DaysBack
            togAll.Checked = Not DivaArchiveView.ArchiveAllFlag
        End If

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub frmArchiveControl_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private mAssignedUsers As ArrayList

    Public Sub ReflectLocalRoot()

        txtRoot.Text = DivaArchiveView.CurrentDivaSourceRoot

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub frmDivaArchive_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        lstNCIUsers.Enabled = False
        togAllExper.Checked = DivaArchiveView.ArchiveAllFlag

        lstStatus.Items.Add(DivaArchiveView.Status)

        Me.KeyPreview = True

        cmdLocate.Visible = Environment.UserName.ToString.ToLower = "plugged"

        ReflectLocalRoot()

        txtDays.Text = DivaArchiveView.DaysBack
        togAll.Checked = DivaArchiveView.AllDaysFlag
        txtDays.Enabled = Not togAll.Checked

        cmdArchive.Enabled = False

        lstUsers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        lstDates.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed

        Me.Text = DivaArchiveView.AssemblyVersion

        togIncludeArchived.Checked = DivaArchiveView.IncludeArchivedFlag

        '        SpinScan.Visible = False

        DivaArchiveView.TriggerLoadEvent()

    End Sub

    'dgp rev 8/29/2010 Reflect the new path
    Public Sub ReflectScanDone()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectScanDone))
        Else
            '            SpinScan.Visible = False
        End If

    End Sub

    ' dgp rev 8/31/2010 
    Public Sub ScanDone(ByVal Count As Short)

        DivaArchiveView.Successful = Count > 0
        ReflectScanDone()
        '        If mSuccessful Then FilterList()

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        DivaArchiveView.TriggerCloseEvent()
        Me.Close()

    End Sub

    ' dgp rev 3/23/2011 Reflect the current free space
    Public Sub ReflectRatio()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectRatio))
        Else
            'pbFreeRatio.Value = DivaArchiveView.FreeRatio
            'lblTotalSpace.Text = DivaArchiveView.GetTotalSpace
            'lblFreeSpace.Text = DivaArchiveView.GetFreeSpace
            'pbFreeRatio.Refresh()
        End If

    End Sub




    Public Sub ReflectGlow()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectGlow))
        Else
            Dim def = cmdVerification.BackColor
            cmdVerification.BackColor = Color.DarkRed
            cmdVerification.Refresh()
            Thread.Sleep(2000)
            cmdVerification.BackColor = def
        End If

    End Sub

    ' dgp rev 9/1/2010 Archive Experiment
    Private Sub cmdArchive_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdArchive.Click

        DivaArchiveView.TriggerArchiveEvent()

    End Sub


    ' dgp rev 9/1/2010
    Private Sub lstExper_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstExper.SelectedIndexChanged

        If DivaArchiveView.BusyFlag Then Exit Sub

        DivaArchiveView.CurrentExperPath = lstExper.SelectedItem

        If DivaArchiveView.CurrentExperIndex = lstExper.SelectedIndex - 1 Then Return
        DivaArchiveView.CurrentExperIndex = lstExper.SelectedIndex - 1
        lstDates.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstRuns.SelectedIndex = DivaArchiveView.CurrentExperIndex
        lstNCIUser.SelectedIndex = DivaArchiveView.CurrentExperIndex
        '        lstExper.SelectedIndex = DivaArchiveView.FilteredIndex + 1

        ' xyzzy
        DivaArchiveView.TriggerExperimentChangeEvent()

    End Sub

    '    Private mApp = Application.ProductName.ToString
    Private WebLink As String = "https://docs.google.com/document/d/1RMfng_xGLWcvKoS3VTgqY1VO5iSFsvDQJw8_bScbo8M/edit?hl=en_US#"

    ' dgp rev 10/14/2010 Help wiki
    Private Sub cmdHelp_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdHelp.Click

        System.Diagnostics.Process.Start(WebLink)

    End Sub

    ' dgp rev 10/14/2010 Is archive busy?
    Public Sub ReflectBusy()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectBusy))
        Else
            '            SpinScan.Visible = DivaArchiveView.BusyFlag
            '            SpinScan.Refresh()
        End If

    End Sub

    Private mBusyStatus As Boolean = False
    Private mCopiedFile As String

    ' dgp rev 10/15/2010 Reflect the copied files
    Public Sub ReflectError()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectError))
        Else
            'If pbFree.Maximum < DivaArchiveView.TransferCount Then Exit Sub
            'pbFree.Value = DivaArchiveView.TransferCount
            'pbFree.Refresh()
            lblStatus.Text = String.Format("Error - {0}", DivaArchiveView.Status)
            lblStatus.Refresh()
        End If

    End Sub

    ' dgp rev 10/15/2010 Reflect the copied files
    Public Sub ReflectError(ByVal file As String)

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectError))
        Else
            ReflectError()
        End If

    End Sub

    ' dgp rev 10/15/2010 Reflect the copied files
    Public Sub ReflectCopied()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCopied))
        Else
            Try
                'If pbFree.Maximum < DivaArchiveView.TransferCount Then Exit Sub
                lblStatus.Text = DivaArchiveView.Status
                lblStatus.Refresh()
                'pbFree.Value = DivaArchiveView.TransferCount
                'pbFree.Refresh()
            Catch ex As Exception

            End Try
        End If

    End Sub

    ' dgp rev 10/15/2010 Reflect the copied files
    Private Sub ReflectCopied(ByVal file As String)

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCopied))
        Else
            ReflectCopied()
        End If

    End Sub

    ' dgp rev 10/15/2010 Is protocol included in copy?
    Private Sub flgProtocol_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgProtocol.CheckedChanged

        DivaArchiveView.ProtocolFlag = flgProtocol.Checked

    End Sub

    ' dgp rev 6/7/2011
    Private Sub flgOverWrite_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgOverWrite.CheckedChanged

        DivaArchiveView.ProtocolFlag = flgOverWrite.Checked

    End Sub

    ' dgp rev 9/23/2011 Reflect the Archive
    ' dgp rev 9/14/2012 
    'Public Sub ReflectArchiveButton()

    '    If Me.InvokeRequired Then
    '        Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveButton))
    '    Else
    '        If DivaArchiveView.ValidExperiment Then
    '            lblStatus.Text = DivaArchiveView.UniqueName
    '        Else
    '            lblStatus.Text = "Nothing"
    '        End If
    '    End If

    'End Sub

    ' dgp rev 9/14/2012 
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private mInfoMessage As String

    ' dgp rev 10/19/2011 
    Public Sub ReflectInfo(ByVal Message As String)

        mInfoMessage = Message
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectInfo))
        End If

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub ReflectInfo()

        lblStatus.Text = mInfoMessage
        lblStatus.Refresh()

    End Sub

    ' dgp rev 9/14/2011 Explore Experiments
    Private Sub cmdExporeArchive_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExporeArchive.Click

        DivaArchiveView.TriggerGotoServerEvent()
        Dim results = Shell("explorer " & DivaArchiveView.ServerPath, vbNormalFocus)

    End Sub

    ' dgp rev 9/14/2011 Explore the Server for data
    Private Sub cmdExploreServer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '        Dim path = DivaScan.CurExper.CurrentFullServerUploadTarget
        '        While Not System.IO.Directory.Exists(path)
        '            Try
        '                path = System.IO.Directory.GetParent(path).ToString
        '            Catch ex As Exception
        '                Exit While
        '            End Try
        '        End While
        '        If System.IO.Directory.Exists(path) Then
        '            Dim results = Shell("explorer " & path, vbNormalFocus)
        '        Else
        '            MsgBox(String.Format("Path not found -- {0}", DivaScan.CurExper.CurrentFullServerUploadTarget), MsgBoxStyle.Information)
        '        End If


    End Sub

    Public Sub ReflectUnarchived()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUnarchived))
        Else
            Try
                ReflectClearCols()
                lstExper.Items.Add("Experiment Paths")
                For idx = 0 To DivaArchiveView.DivaInfoList.Count - 1
                    Try
                        lstDates.Items.Add(DivaArchiveView.DivaInfoList(idx).DivaDate)
                        lstRuns.Items.Add(DivaArchiveView.DivaInfoList(idx).Rxxxxx)
                        lstNCIUser.Items.Add(DivaArchiveView.DivaInfoList(idx).NciUser)
                        lstUsers.Items.Add(DivaArchiveView.DivaInfoList(idx).User)
                        lstExper.Items.Add(DivaArchiveView.DivaInfoList(idx).LocalPath)
                    Catch ex As Exception

                    End Try
                Next
                lstExper.SelectedIndex = 0
            Catch ex As Exception

            End Try
        End If


    End Sub

    Private mArchiveAllFlag As Boolean = False

    ' dgp rev 10/19/2011 
    Private Sub togAllExper_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles togIncludeArchived.CheckedChanged

        DivaArchiveView.IncludeArchivedFlag = togIncludeArchived.Checked

        DivaArchiveView.TriggerReListEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub cmdRestore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRestore.Click

        DivaArchiveView.TriggerRestoreEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub cmdScan_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdScan.Click

        '        Dim objScan As New frmScan
        '        objScan.ShowDialog()
        '
        '        FilterList()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub cmdDVD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDVD.Click

        DivaArchiveView.TriggerDivaDVDEvent()
        '        Dim objDVD As New frmDVD
        '        objDVD.ShowDialog()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub cmdRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemove.Click

        '        RemoveHandler DivaScan.UnArchivedFilteredExperEvent, AddressOf ReflectFilteredEvent
        '        Dim objRemove As New frmRemove
        '        objRemove.ShowDialog()
        '        AddHandler DivaScan.UnArchivedFilteredExperEvent, AddressOf ReflectFilteredEvent

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub togAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles togAll.CheckedChanged

        '        If DivaArchiveView.BusyFlag Then Exit Sub

        DivaArchiveView.AllDaysFlag = togAll.Checked

        DivaArchiveView.Form.ReflectArchiveButton()

        'txtDays.Enabled = Not togAll.Checked

        'DivaArchiveView.TriggerRescanLocalEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub txtDays_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDays.TextChanged

        Dim num = 0
        Dim tmp As Integer

        If Double.TryParse(txtDays.Text, tmp) Then
            txtDays.BackColor = Me.BackColor
            DivaArchiveView.DaysBack = tmp
        Else
            txtDays.BackColor = Color.Red
        End If


    End Sub

    Public Sub ReflectSyncCols()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectSyncCols))
        Else
            lstUsers.SelectedIndex = DivaArchiveView.CurrentExperIndex
            lstDates.SelectedIndex = DivaArchiveView.CurrentExperIndex
            lstRuns.SelectedIndex = DivaArchiveView.CurrentExperIndex
            lstNCIUser.SelectedIndex = DivaArchiveView.CurrentExperIndex
            lstExper.SelectedIndex = DivaArchiveView.CurrentExperIndex + 1

            lstUsers.TopIndex = DivaArchiveView.TopIndex
            lstDates.TopIndex = DivaArchiveView.TopIndex
            lstRuns.TopIndex = DivaArchiveView.TopIndex
            lstNCIUser.TopIndex = DivaArchiveView.TopIndex


            If DivaArchiveView.CurrentExperIndex = -1 Then
                lstNCIUsers.Enabled = False
                '                cmdArchive.Enabled = False
            Else
                lstNCIUsers.Enabled = True
                '                cmdArchive.Enabled = scan(DivaArchiveView.FilteredIndex)
            End If
            lstNCIUsers.SelectedIndex = 0

            DivaArchiveView.TriggerSelectionChangeEvent()
        End If

    End Sub

    ' dgp rev 10/18/2011 
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If DivaArchiveView.CurrentExperIndex = lstUsers.SelectedIndex Then Return
        DivaArchiveView.CurrentExperIndex = lstUsers.SelectedIndex
        DivaArchiveView.TopIndex = lstUsers.TopIndex
        ReflectSyncCols()

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub lstUsers_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstUsers.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        If ((e.State And DrawItemState.Selected) = DrawItemState.Selected) Then
            ' Define the default color of the brush as black.
            Dim mybc = SystemBrushes.FromSystemColor(e.ForeColor)
            Dim myBrush As Brush = mybc
            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.
            e.Graphics.DrawString(lstUsers.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        Else
            ' Define the default color of the brush as black.
            Dim myBrush As Brush = Brushes.Black

            ' Determine the color of the brush to draw each item based on   
            ' the index of the item to draw.
            '            If DivaScan.AllValidExperList(DivaScan.CurFilterList(e.Index)).AssignedNCIUser().ToString = "" Then myBrush = Brushes.Red

            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.
            e.Graphics.DrawString(lstUsers.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        End If

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()

    End Sub

    ' dgp rev 10/18/2011 
    Private Sub lstNCIUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstNCIUser.SelectedIndexChanged

        If lstNCIUser.SelectedIndex = -1 Then Return
        If DivaArchiveView.CurrentExperIndex = lstNCIUser.SelectedIndex Then Return
        DivaArchiveView.CurrentExperIndex = lstNCIUser.SelectedIndex
        DivaArchiveView.TopIndex = lstNCIUser.TopIndex
        ReflectSyncCols()

    End Sub

    ' dgp rev 10/18/2011 
    Private Sub lstRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If DivaArchiveView.CurrentExperIndex = lstRuns.SelectedIndex Then Return
        DivaArchiveView.CurrentExperIndex = lstRuns.SelectedIndex
        DivaArchiveView.TopIndex = lstRuns.TopIndex
        ReflectSyncCols()

    End Sub

    Private mReflectOnly As Boolean = True

    Private Sub ReflectClear()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectClear))
        Else
            cmdArchive.Enabled = False
            lstDates.Items.Clear()
            lstRuns.Items.Clear()
            lstUsers.Items.Clear()
            lstExper.Items.Clear()
            lstExper.SelectedText = ""
            lstExper.Refresh()
            lstNCIUser.Items.Clear()
        End If

    End Sub

    ' dgp rev 10/19/2011 Filter list
    Private Sub cmdModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModify.Click

        DivaArchiveView.TriggerModifyEvent()

    End Sub

    Private Sub lstDates_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstDates.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        ' Define the default color of the brush as black.
        Dim myBrush As Brush

        If (DivaArchiveView.DivaInfoList(e.Index).ReadyFlag) Then
            myBrush = Brushes.DarkRed
        Else
            myBrush = Brushes.Black
        End If
        ' Draw the current item text based on the current 
        ' Font and the custom brush settings.
        e.Graphics.DrawString(lstDates.Items(e.Index).ToString(),
            e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()


    End Sub

    ' dgp rev 9/14/2012 
    Private Sub lstDates_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstDates.SelectedIndexChanged

        If DivaArchiveView.CurrentExperIndex = lstDates.SelectedIndex Then Exit Sub
        DivaArchiveView.CurrentExperIndex = lstDates.SelectedIndex
        DivaArchiveView.TopIndex = lstDates.TopIndex
        ReflectSyncCols()

    End Sub

    'dgp rev 10/28/2011 Setup a new archive
    Public Sub ReflectArchiveBegin()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveBegin))
        Else
            DivaArchiveView.TransferErrorCount = 0
            'pbFree.Value = 0
            'pbFree.Maximum = DivaArchiveView.TransferMax
            'pbFree.Refresh()
        End If

    End Sub
    ' dgp rev 10/28/2011 reflect a new archive session
    Public Sub ReflectArchiveBegin(ByVal Count As Short)

        DivaArchiveView.TransferMax = Count
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveBegin))
        Else
            ReflectArchiveBegin()
        End If

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub DatePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatePicker.ValueChanged

        '        DivaScan.CurDate = DatePicker.Value

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub cmdSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSettings.Click

        DivaArchiveView.TriggerSettingsEvent()

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub lstNCIUsers_SelectedIndexChanged_1(sender As System.Object, e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If lstNCIUsers.SelectedIndex = 0 Then Exit Sub

        DivaArchiveView.AssignUser = lstNCIUsers.SelectedItem
        DivaArchiveView.TriggerAssignUserEvent()

    End Sub

    Private Sub cmdVerification_Click(sender As System.Object, e As System.EventArgs) Handles cmdVerification.Click

        '       Dim insVerification As New frmLocate
        '       insVerification.ShowDialog()
        '
    End Sub

    Private Sub cmdLocate_Click(sender As System.Object, e As System.EventArgs) Handles cmdLocate.Click

        DivaArchiveView.TriggerOperatorEvent()

    End Sub

    Private Sub cmdRescan_Click(sender As System.Object, e As System.EventArgs) Handles cmdRescan.Click

        DivaArchiveView.TriggerRescanLocalEvent()

    End Sub

    Public Sub ReflectNewExper()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectNewExper))
        Else
            Try
                lstExper.Items.Add(DivaArchiveView.Status)
                lstExper.SelectedIndex = lstStatus.Items.Count - 1
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub ReflectArchiveLog()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveLog))
        Else
            For Each item In DivaArchiveView.ArchiveLog
                lstStatus.Items.Add(item)
            Next
            lstStatus.SelectedIndex = lstStatus.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectList))
        Else
            lstStatus.Items.Add(DivaArchiveView.Status)
            lstStatus.SelectedIndex = lstStatus.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectExperListClear()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectExperListClear))
        Else
            lstExper.Items.Clear()
        End If

    End Sub

    Public Sub ReflectTransferUpdate()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferUpdate))
        Else
            If progUpload.Value < progUpload.Maximum Then progUpload.Value += 1
            progUpload.Refresh()
        End If
    End Sub


    Public Sub ReflectLoopUpdate()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectLoopUpdate))
        Else
            If progOverall.Value < progOverall.Maximum Then progOverall.Value += 1
            progOverall.Refresh()
        End If
    End Sub

    Public Sub ReflectTransferInit()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferInit))
        Else
            progUpload.Maximum = DivaArchiveView.TransferCount
            progUpload.Value = 0
            progUpload.Refresh()
        End If
    End Sub

    Public Sub ReflectLoopInit()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectLoopInit))
        Else
            progOverall.Maximum = DivaArchiveView.LoopCount
            progOverall.Value = 0
            progOverall.Refresh()
        End If
    End Sub


    Public Sub ReflectStatus()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            lblStatus.Text = DivaArchiveView.Status
        End If

    End Sub

    Public Sub ReflectClearCols()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectClearCols))
        Else
            '            DivaArchiveView.FilteredIndex = -1
            lstDates.Items.Clear()
            lstRuns.Items.Clear()
            lstNCIUser.Items.Clear()
            lstUsers.Items.Clear()
        End If

    End Sub

    Public Sub ReflectExperItems()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectExperItems))
        Else
            Try
                ReflectClearCols()
                For idx = 0 To DivaArchiveView.DivaInfoList.Count - 1
                    Try
                        lstDates.Items.Add(DivaArchiveView.DivaInfoList(idx).DivaDate)
                        lstRuns.Items.Add(DivaArchiveView.DivaInfoList(idx).Rxxxxx)
                        lstNCIUser.Items.Add(DivaArchiveView.DivaInfoList(idx).NciUser)
                        lstUsers.Items.Add(DivaArchiveView.DivaInfoList(idx).User)
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub lstStatus_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstStatus.MouseDoubleClick

        DivaArchiveView.DeleteString = lstStatus.Text
        DivaArchiveView.TriggerDeleteServerCopyEvent()

    End Sub

    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click

        fbdSourceRoot.SelectedPath = DivaArchiveView.CurrentDivaSourceRoot
        If fbdSourceRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
            DivaArchiveView.CurrentDivaSourceRoot = fbdSourceRoot.SelectedPath
            ReflectLocalRoot()
            DivaArchiveView.TriggerRescanLocalEvent()
        End If

    End Sub

    Public Sub ReflectArchiveButton()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveButton))
        Else
            If DivaArchiveView.ArchiveAllFlag Then
                cmdArchive.Enabled = DivaArchiveView.OneOrMoreFlag
            Else
                cmdArchive.Enabled = DivaArchiveView.UserAssignedFlag
            End If
        End If

    End Sub
    ' xyzzy
    Private Sub togAllExper_CheckedChanged_1(sender As System.Object, e As System.EventArgs) Handles togAllExper.CheckedChanged

        DivaArchiveView.ArchiveAllFlag = togAllExper.Checked

        ReflectArchiveButton()

    End Sub

    Public Sub ReflectNewUser()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectNewUser))
        Else
            Try
                lstNCIUser.Items(DivaArchiveView.CurrentExperIndex) = DivaArchiveView.AssignUser
                cmdArchive.Enabled = True
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub ReflectExperInfoDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperInfoDataTable))
        Else
            dgvExperInfo.DataSource = DivaArchiveView.ExperInfoDataTable
        End If

    End Sub

    Public Sub ReflectNciXElement()



    End Sub

    Public Sub ReflectSaveFlag()



    End Sub
End Class
