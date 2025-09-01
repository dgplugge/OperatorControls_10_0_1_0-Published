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

Public Class frmIsilonArchive

    Private mIsilonArchiveView = Nothing
    Public ReadOnly Property IsilonArchiveView As IsilonArchiveView
        Get
            If mIsilonArchiveView Is Nothing Then mIsilonArchiveView = New IsilonArchiveView
            Return mIsilonArchiveView
        End Get
    End Property

    Public Sub New(view As IsilonArchiveView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mIsilonArchiveView = view

    End Sub

    Private Sub frmDivaArchive_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.B AndAlso e.Modifiers = Keys.Control Then

            IsilonArchiveView.TriggerManagementEvent()

        End If

    End Sub



    Public Delegate Sub CopyEventHandler(ByVal File As String)
    Public Shared Event CopyEvent As CopyEventHandler

    Public Delegate Sub CopyErrorEventHandler(ByVal File As String)
    Public Shared Event CopyErrorEvent As CopyErrorEventHandler

    ' dgp rev 8/29/2010
    Private Sub cmdScan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        IsilonArchiveView.TriggerScanEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub frmArchiveControl_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.DoubleClick

        IsilonArchiveView.TriggerCleanupEvent()

    End Sub

    ' dgp rev 9/11/2012 Reflect Valid NCI Users
    Public Sub ReflectNCIUsers()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectNCIUsers))
        Else
            Dim item
            lstNCIUsers.Items.Clear()
            If (IsilonArchiveView.FlowUserPresistentList Is Nothing) Then
                lstNCIUsers.Items.Add("No NCI Users")
            Else
                lstNCIUsers.Items.Add("- Select NCI Users")
                For Each item In IsilonArchiveView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                Next
            End If
            lstNCIUsers.SelectedIndex = 0
            lstNCIUsers.Refresh()
        End If

    End Sub

    ' dgp rev 10/18/2011 new experiment
    Public Sub ReflectCurExperiment()

        lstUsers.SelectedIndex = IsilonArchiveView.FilteredIndex
        lstRuns.SelectedIndex = IsilonArchiveView.FilteredIndex
        lstDates.SelectedIndex = IsilonArchiveView.FilteredIndex
        lstNCIUser.SelectedIndex = IsilonArchiveView.FilteredIndex

        lstDates.Refresh()
        lstUsers.Refresh()
        lstRuns.Refresh()
        lstNCIUser.Refresh()

        lstExper.Refresh()

        flgOverWrite.Checked = IsilonArchiveView.OverWrite
        '        ReflectArchiveButton()

        If IsilonArchiveView.ValidExperiementsList Is Nothing Then
            lblStatus.Text = IsilonArchiveView.Status
            cmdArchive.Enabled = IsilonArchiveView.ArchiveFlag
        Else
            cmdArchive.Enabled = IsilonArchiveView.UserAssignedFlag
            If IsilonArchiveView.UserAssignedFlag Then
                lblStatus.Text = IsilonArchiveView.Status
            Else
                lblStatus.Text = IsilonArchiveView.Status
            End If
        End If

    End Sub

    ' dgp rev 10/19/2011 
    Public Sub ReflectDays()

        If IsilonArchiveView.ArchiveAllFlag Then
            txtDays.Enabled = Not IsilonArchiveView.ArchiveAllFlag
            togAll.Checked = IsilonArchiveView.ArchiveAllFlag
        Else
            txtDays.Enabled = IsilonArchiveView.ArchiveAllFlag
            txtDays.Text = IsilonArchiveView.DaysBack
            togAll.Checked = Not IsilonArchiveView.ArchiveAllFlag
        End If

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub frmArchiveControl_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private mAssignedUsers As ArrayList

    Public Sub ReflectLocalRoot()

        txtRoot.Text = IsilonArchiveView.CurrentDivaSourceRoot

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub frmDivaArchive_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        lstNCIUsers.Enabled = False
        togAllExper.Checked = IsilonArchiveView.ArchiveAllFlag

        lstStatus.Items.Add(IsilonArchiveView.Status)

        Me.KeyPreview = True

        cmdLocate.Visible = Environment.UserName.ToString.ToLower = "plugged"

        ReflectLocalRoot()

        txtDays.Text = IsilonArchiveView.DaysBack
        togAll.Checked = IsilonArchiveView.AllDaysFlag
        txtDays.Enabled = Not togAll.Checked

        cmdArchive.Enabled = False

        lstUsers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        lstDates.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed

        Me.Text = IsilonArchiveView.AssemblyVersion

        togIncludeArchived.Checked = IsilonArchiveView.IncludeArchivedFlag

        '        SpinScan.Visible = False

        IsilonArchiveView.TriggerLoadEvent()

    End Sub

    'dgp rev 8/29/2010 Reflect the new path
    Public Sub ReflectScanDone()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectScanDone))
        Else
            '           SpinScan.Visible = False
        End If

    End Sub

    ' dgp rev 8/31/2010 
    Public Sub ScanDone(ByVal Count As Short)

        IsilonArchiveView.Successful = Count > 0
        ReflectScanDone()
        '        If mSuccessful Then FilterList()

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        IsilonArchiveView.TriggerCloseEvent()
        Me.Close()

    End Sub

    ' dgp rev 3/23/2011 Reflect the current free space
    Public Sub ReflectRatio()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectRatio))
        Else
            pbFreeRatio.Value = IsilonArchiveView.FreeRatio
            lblTotalSpace.Text = IsilonArchiveView.GetTotalSpace
            lblFreeSpace.Text = IsilonArchiveView.GetFreeSpace
            pbFreeRatio.Refresh()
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

        IsilonArchiveView.TriggerArchiveEvent()

    End Sub


    ' dgp rev 9/1/2010
    Private Sub lstExper_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstExper.SelectedIndexChanged

        If IsilonArchiveView.BusyFlag Then Exit Sub

        If IsilonArchiveView.FilteredIndex = lstExper.SelectedIndex Then Return
        IsilonArchiveView.FilteredIndex = lstExper.SelectedIndex
        lstDates.SelectedIndex = IsilonArchiveView.FilteredIndex
        lstRuns.SelectedIndex = IsilonArchiveView.FilteredIndex
        lstNCIUser.SelectedIndex = IsilonArchiveView.FilteredIndex

        '        IsilonArchiveView.TriggerExperimentChangeEvent()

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
            '           SpinScan.Visible = IsilonArchiveView.BusyFlag
            '          SpinScan.Refresh()
        End If

    End Sub

    Private mBusyStatus As Boolean = False
    Private mCopiedFile As String

    ' dgp rev 10/15/2010 Reflect the copied files
    Public Sub ReflectError()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectError))
        Else
            If progUpload.Maximum < IsilonArchiveView.TransferCount Then Exit Sub
            progUpload.Value = IsilonArchiveView.TransferCount
            progUpload.Refresh()
            lblStatus.Text = String.Format("Error - {0}", IsilonArchiveView.Status)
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
                If progUpload.Maximum < IsilonArchiveView.TransferCount Then Exit Sub
                lblStatus.Text = IsilonArchiveView.Status
                lblStatus.Refresh()
                progUpload.Value = IsilonArchiveView.TransferCount
                progUpload.Refresh()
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

        IsilonArchiveView.ProtocolFlag = flgProtocol.Checked

    End Sub

    ' dgp rev 6/7/2011
    Private Sub flgOverWrite_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgOverWrite.CheckedChanged

        IsilonArchiveView.ProtocolFlag = flgOverWrite.Checked

    End Sub

    ' dgp rev 9/23/2011 Reflect the Archive
    ' dgp rev 9/14/2012 
    Public Sub ReflectArchiveButton()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveButton))
        Else
            If IsilonArchiveView.ValidExperiment Then
                lblStatus.Text = IsilonArchiveView.UniqueName
            Else
                lblStatus.Text = "Nothing"
            End If
        End If

    End Sub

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

        IsilonArchiveView.TriggerGotoServerEvent()
        Dim results = Shell("explorer " & IsilonArchiveView.ServerPath, vbNormalFocus)

    End Sub

    ' dgp rev 9/14/2011 Explore the Server for data
    Private Sub cmdExploreServer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExploreServer.Click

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

    Private mArchiveAllFlag As Boolean = False

    ' dgp rev 10/19/2011 
    Private Sub togAllExper_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles togIncludeArchived.CheckedChanged

        IsilonArchiveView.IncludeArchivedFlag = togIncludeArchived.Checked

        IsilonArchiveView.TriggerReListEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub cmdRestore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRestore.Click

        IsilonArchiveView.TriggerRestoreEvent()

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

        IsilonArchiveView.TriggerDivaDVDEvent()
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

        If IsilonArchiveView.BusyFlag Then Exit Sub

        IsilonArchiveView.AllDaysFlag = togAll.Checked
        txtDays.Enabled = Not togAll.Checked

        IsilonArchiveView.TriggerRescanLocalEvent()

    End Sub

    ' dgp rev 10/19/2011 
    Private Sub txtDays_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDays.TextChanged

        Dim num = 0
        Dim tmp As Integer

        If Double.TryParse(txtDays.Text, tmp) Then
            txtDays.BackColor = Me.BackColor
            IsilonArchiveView.DaysBack = tmp
        Else
            txtDays.BackColor = Color.Red
        End If


    End Sub

    Public Sub ReflectSyncCols()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectSyncCols))
        Else
            lstUsers.SelectedIndex = IsilonArchiveView.FilteredIndex
            lstDates.SelectedIndex = IsilonArchiveView.FilteredIndex
            lstRuns.SelectedIndex = IsilonArchiveView.FilteredIndex
            lstNCIUser.SelectedIndex = IsilonArchiveView.FilteredIndex
            lstUsers.TopIndex = IsilonArchiveView.TopIndex
            lstDates.TopIndex = IsilonArchiveView.TopIndex
            lstRuns.TopIndex = IsilonArchiveView.TopIndex
            lstNCIUser.TopIndex = IsilonArchiveView.TopIndex

            If IsilonArchiveView.FilteredIndex = -1 Then
                lstNCIUsers.Enabled = False
                cmdArchive.Enabled = False
            Else
                lstNCIUsers.Enabled = True
                cmdArchive.Enabled = IsilonArchiveView.ReadyFlag(IsilonArchiveView.FilteredIndex)
            End If
            lstNCIUsers.SelectedIndex = 0

            IsilonArchiveView.TriggerSelectionChangeEvent()
        End If

    End Sub

    ' dgp rev 10/18/2011 
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If IsilonArchiveView.FilteredIndex = lstUsers.SelectedIndex Then Return
        IsilonArchiveView.FilteredIndex = lstUsers.SelectedIndex
        IsilonArchiveView.TopIndex = lstUsers.TopIndex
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
        If IsilonArchiveView.FilteredIndex = lstNCIUser.SelectedIndex Then Return
        IsilonArchiveView.FilteredIndex = lstNCIUser.SelectedIndex
        IsilonArchiveView.TopIndex = lstNCIUser.TopIndex
        ReflectSyncCols()

    End Sub

    ' dgp rev 10/18/2011 
    Private Sub lstRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If IsilonArchiveView.FilteredIndex = lstRuns.SelectedIndex Then Return
        IsilonArchiveView.FilteredIndex = lstRuns.SelectedIndex
        IsilonArchiveView.TopIndex = lstRuns.TopIndex
        ReflectSyncCols()

    End Sub

    Private mReflectOnly As Boolean = True

    ' dgp rev 9/14/2012 
    Private Sub FilterList()

        '        ReflectClear()
        '        DivaScan.DaysBack = mDaysBackTmp
        '        DivaScan.ReScanExperimentList()

    End Sub

    ' dgp rev 9/14/2012 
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
    Private Sub cmdFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFilter.Click

        FilterList()

    End Sub

    Private Sub lstDates_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstDates.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        ' Define the default color of the brush as black.
        Dim myBrush As Brush

        If (IsilonArchiveView.ServerFlag(e.Index)) Then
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

        If IsilonArchiveView.FilteredIndex = lstDates.SelectedIndex Then Exit Sub
        IsilonArchiveView.FilteredIndex = lstDates.SelectedIndex
        IsilonArchiveView.TopIndex = lstDates.TopIndex
        ReflectSyncCols()

    End Sub

    'dgp rev 10/28/2011 Setup a new archive
    Public Sub ReflectArchiveBegin()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveBegin))
        Else
            IsilonArchiveView.TransferErrorCount = 0
            progUpload.Value = 0
            progUpload.Maximum = IsilonArchiveView.TransferMax
            progUpload.Refresh()
        End If

    End Sub
    ' dgp rev 10/28/2011 reflect a new archive session
    Public Sub ReflectArchiveBegin(ByVal Count As Short)

        IsilonArchiveView.TransferMax = Count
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

        IsilonArchiveView.TriggerSettingsEvent()

    End Sub

    ' dgp rev 9/14/2012 
    Private Sub lstNCIUsers_SelectedIndexChanged_1(sender As System.Object, e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If lstNCIUsers.SelectedIndex = 0 Then Exit Sub

        IsilonArchiveView.AssignUser = lstNCIUsers.SelectedItem
        IsilonArchiveView.TriggerAssignUserEvent()

    End Sub

    Private Sub cmdVerification_Click(sender As System.Object, e As System.EventArgs) Handles cmdVerification.Click

        '       Dim insVerification As New frmLocate
        '       insVerification.ShowDialog()
        '
    End Sub

    Private Sub cmdLocate_Click(sender As System.Object, e As System.EventArgs) Handles cmdLocate.Click

        IsilonArchiveView.TriggerOperatorEvent()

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
            progUpload.Maximum = IsilonArchiveView.TransferCount
            progUpload.Value = 0
            progUpload.Refresh()
        End If
    End Sub

    Public Sub ReflectLoopInit()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectLoopInit))
        Else
            progOverall.Maximum = IsilonArchiveView.LoopCount
            progOverall.Value = 0
            progOverall.Refresh()
        End If
    End Sub


    Private Sub cmdRescan_Click(sender As System.Object, e As System.EventArgs) Handles cmdRescan.Click

        IsilonArchiveView.TriggerRescanLocalEvent()

    End Sub

    Public Sub ReflectNewExper()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectNewExper))
        Else
            Try
                lstExper.Items.Add(IsilonArchiveView.Status)
                lstExper.SelectedIndex = lstStatus.Items.Count - 1
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub ReflectArchiveLog()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchiveLog))
        Else
            For Each item In IsilonArchiveView.ArchiveLog
                lstStatus.Items.Add(item)
            Next
            lstStatus.SelectedIndex = lstStatus.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectList))
        Else
            lstStatus.Items.Add(IsilonArchiveView.Status)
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

    Public Sub ReflectStatus()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            lblStatus.Text = IsilonArchiveView.Status
        End If

    End Sub

    Public Sub ReflectClearCols()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectClearCols))
        Else
            '            IsilonArchiveView.FilteredIndex = -1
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
                For idx = 0 To IsilonArchiveView.UserList.Count - 1
                    Try
                        lstDates.Items.Add(IsilonArchiveView.DateList(idx))
                        lstRuns.Items.Add(IsilonArchiveView.RunList(idx))
                        lstNCIUser.Items.Add(IsilonArchiveView.NciUserList(idx))
                        lstUsers.Items.Add(IsilonArchiveView.UserList(idx))
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub lstStatus_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstStatus.MouseDoubleClick

        IsilonArchiveView.DeleteString = lstStatus.Text
        IsilonArchiveView.TriggerDeleteServerCopyEvent()

    End Sub

    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click

        fbdSourceRoot.SelectedPath = IsilonArchiveView.CurrentDivaSourceRoot
        If fbdSourceRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
            IsilonArchiveView.CurrentDivaSourceRoot = fbdSourceRoot.SelectedPath
            IsilonArchiveView.TriggerRescanLocalEvent()
        End If

    End Sub

    Private Sub togAllExper_CheckedChanged_1(sender As System.Object, e As System.EventArgs) Handles togAllExper.CheckedChanged

        IsilonArchiveView.ArchiveAllFlag = togAllExper.Checked

        If IsilonArchiveView.FilteredIndex = -1 Then
            cmdArchive.Enabled = togAllExper.Checked
        Else
            cmdArchive.Enabled = IsilonArchiveView.ReadyFlag(IsilonArchiveView.FilteredIndex) Or togAllExper.Checked
        End If

    End Sub

    Private Sub cmdPurge_Click(sender As Object, e As EventArgs) Handles cmdPurge.Click

'        IsilonArchiveView.TriggerPurgeExperEvent

    End Sub
End Class
