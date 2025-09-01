' Name:     
' Author:   Donald G Plugge
' Date:     6/26/07
' Purpose:  Class to handle     

Imports FcsTypeLibrary.FcsUploadTypes

Public Class frmUpload

    Private mUploadView As UploadView
    Public Property UploadView() As UploadView
        Get
            Return mUploadView
        End Get
        Set(ByVal value As UploadView)
            mUploadView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As UploadView)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        UploadView = view

    End Sub

    Dim Preload As Boolean = True

    '    Public FormFCSRun As FCSRun = Nothing

    Dim Cur_Exper = 0
    Dim Cur_Files = 0

    Private mSharesList As ArrayList

    '    Private myManagementScope As System.Management.ManagementScope
    '   Private myObjectSearcher As System.Management.ManagementObjectSearcher
    '   Private myCollection As System.Management.ManagementObjectCollection
    '   Private myObject As System.Management.ManagementObject




    ' dgp rev 1/18/07 
    Private Sub ListBox1_DragEnter(ByVal sender As Object,
                           ByVal e As System.Windows.Forms.DragEventArgs) _
                           Handles cmdData.DragEnter
        If (e.Data.GetDataPresent(DataFormats.FileDrop)) Then
            e.Effect = DragDropEffects.All
        Else
            e.Effect = DragDropEffects.None
        End If

    End Sub

    ' dgp rev 8/1/08 Reflect the run information
    Public Sub Reflect_Run()

        ' dgp rev 7/11/07 when is the upload ready
        ' dgp rev 12/13/07 does a run have to be locked in?  No, just set.
        If UploadView.FormFCSRun Is Nothing Then

            cmdReport.Enabled = False
            '            cmdClear.Enabled = False
            cmdVerify.Enabled = False

            lblData.Text = "No Data"
            lblData.BackColor = UploadView.WaitingColor
        Else
            '            cmdClear.Enabled = UploadView.CacheRootExists
            cmdVerify.Enabled = UploadView.IsReady

            cmdReport.Enabled = UploadView.Valid_Run
            '            cmdStore.Enabled = objUploadRun.IsUploaded
            'cmdClear.Enabled = (objUploadRun.CurStage = FCSRun.Stage.Ready) Or (objUploadRun.CurStage = FCSRun.Stage.CacheError)
            lblData.Text = UploadView.Unique_Prefix
            lblData.BackColor = UploadView.SuccessfulColor
        End If
        ' dgp rev 10/20/08 allow run to change at anytime before update
        lstReserve.Enabled = UploadView.UserSetFlag
        cmdExper.Enabled = False

    End Sub

    ' dgp rev 1/19/07 a valid FCS experiment or run, along with a selected user will enable the button 
    ' dgp rev 11/1/07 upload needs the following criteria
    ' - Server Authentication
    ' - Data Selection and Validation
    ' - PC Username selected
    ' - VMS Username mapping
    Public Sub ReflectProtocolButton()

        cmdProtocol.Enabled = (UploadView.CacheUser IsNot Nothing)

    End Sub

    Public Sub ReflectServer()

        If UploadView.UploadServerOn Then
            lblServer.Text = UploadView.FcsUploadServer
            '                lblServer.Text = FcsRunServerLibrary.ServerFcsUserRunInfo.FcsUploadServer
            lblServer.BackColor = UploadView.SuccessfulColor
        Else
            lblServer.Text = "No Server"
            lblServer.BackColor = UploadView.WaitingColor
        End If

    End Sub

    Public Sub ReflectAssignedUser()

        If (UploadView.UserSetFlag) Then
            lblPCUser.Text = UploadView.AssignedUser
            lblPCUser.BackColor = UploadView.SuccessfulColor
        Else
            lblPCUser.Text = "No User"
            lblPCUser.BackColor = UploadView.WaitingColor
        End If

    End Sub

    Public Sub ReflectAssignedRun()

        If (UploadView.RunSetFlag) Then
            lblRun.Text = UploadView.AssignedRun
            lblRun.BackColor = UploadView.SuccessfulColor
        Else
            lblRun.Text = "No Run"
            lblRun.BackColor = UploadView.WaitingColor
        End If

    End Sub

    Public Sub Reflect_Status()

        '        If (Not MasterUpload Is Nothing) Then

        '       End If

        cmdProtocol.Enabled = (UploadView.CacheUser IsNot Nothing)

        If (UploadView.FormFCSRun Is Nothing) Then
            cmdReport.Enabled = False
            cmdExper.Enabled = False
            'cmdStore.Enabled = False
            cmdRename.Enabled = False
            '            cmdClear.Enabled = False
            cmdVerify.Enabled = False
            lblStatus.Text = "No Data"
            lblStatus.BackColor = Color.White
            lblData.Text = "No Data"
        Else
            '            cmdClear.Enabled = UploadView.CacheRootExists
            cmdRename.Enabled = UploadView.Valid_Run And UploadView.Valid_User
            cmdProtocol.Enabled = UploadView.Valid_User
            cmdVerify.Enabled = UploadView.IsReady
            lblStatus.Text = UploadView.CurStage.ToString
            lblStatus.BackColor = UploadView.StageColor
            Select Case UploadView.CurType
                Case FCSType.Experiment
                Case FCSType.Run
                    Reflect_Run()
                Case Else
                    cmdReport.Enabled = False
                    cmdExper.Enabled = False
                    'cmdStore.Enabled = objUpload.IsReady
                    'cmdClear.Enabled = (objUploadRun.CurStage = FCSRun.Stage.Ready) Or (objUploadRun.CurStage = FCSRun.Stage.Uploaded)
            End Select
        End If
        ' dgp rev 10/20/08 allow run to change at anytime before update
        lstReserve.Enabled = UploadView.UserSetFlag

    End Sub

    ' dgp rev 1/17/07 Drop data
    ' dgp rev 1/18/07 
    Private Sub ListBox1_DragDrop(ByVal sender As Object,
                                      ByVal e As System.Windows.Forms.DragEventArgs) _
                                      Handles cmdData.DragDrop
        '        Dim s() As String = e.Data.GetData("FileDrop", False)
        Dim fold_name() As String = e.Data.GetData(DataFormats.FileDrop, True)

        If (fold_name.Length = 1) Then

            UploadView.NewDataPath = fold_name(0)
            UploadView.TriggerNewDataEvent()

        End If

        Reflect_Status()

    End Sub

    Private Sub frmUpload_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.B AndAlso e.Modifiers = Keys.Control Then

            UploadView.TriggerManagementEvent()

        End If

    End Sub

    Private Sub frmUpload_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress



    End Sub

    ' dgp rev 1/18/07 
    Private Sub frmUpload_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.KeyPreview = True
        cmdTransfer.Enabled = False
        waitSpin.Visible = False

        txtFcsRoot.Text = UploadView.FcsRoot
        UploadView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectOnload()

        Me.Text = UploadView.Title
        cmdAdmin.Enabled = UploadView.AdminFlag
        cmdProtocol.Enabled = UploadView.ProtocolFlag
        lstReserve.Enabled = UploadView.ReserveListFlag

        flgEmail.Checked = UploadView.EmailFlag

        'Reflect_List()
        Reflect_Status()

    End Sub

    ' dgp rev 3/6/09 Reflect Reserve
    Public Sub Reflect_Reserve()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf Reflect_Reserve))
        Else
            ' dgp rev 8/18/2020 remove the actions and use a trigger
            If (UploadView.ReserveList IsNot Nothing) Then
                lstReserve.Enabled = True
                'Dim arr As ArrayList
                '                arr = UploadView.ReserveList
                lstReserve.Items.Clear()
                If (Not UploadView.ReserveList.Count = 0) Then
                    Dim item
                    lstReserve.Items.Add("Select Reserve")
                    For Each item In UploadView.ReserveList
                        lstReserve.Items.Add(item.ToString)
                    Next
                Else
                    lstReserve.Items.Add("Nothing Reserved")
                End If
            Else
                lstReserve.Enabled = False
                lstReserve.Items.Add("No User")
            End If
            lstReserve.SelectedIndex = 0
            lstReserve.Refresh()
        End If

    End Sub

    ' dgp rev 1/19/07 
    Private Sub lstNCIUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If (lstNCIUsers.SelectedIndex = 0) Then

            UploadView.UserSetFlag = False
            UploadView.TriggerNoUserEvent()
            cmdProtocol.Enabled = False

        Else

            UploadView.UserSetFlag = True
            UploadView.CurrentUser = lstNCIUsers.SelectedItem
            cmdProtocol.Enabled = True
            UploadView.TriggerNewUserEvent()

        End If


    End Sub

    ' dgp rev 1/19/07 close the application
    Private Sub cmdRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemove.Click

        UploadView.TriggerRemoveUploadEvent()

    End Sub


    ' dgp rev 6/26/07 
    Private Sub Start_Log(ByVal txt As String)

        txtLog.Text = txt
        txtLog.SelectionStart = txtLog.Text.Length
        txtLog.ScrollToCaret()

        txtLog.Refresh()

    End Sub
    ' dgp rev 6/26/07 
    Private Sub Running_Log(ByVal txt As String)

        txtLog.Text = txtLog.Text + vbCrLf + txt
        txtLog.SelectionStart = txtLog.Text.Length
        txtLog.ScrollToCaret()

        txtLog.Refresh()

    End Sub

    ' dgp rev 6/26/07 
    Public Sub ReflectServerStatus()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectServerStatus))
        Else
            txtLog.Text = txtLog.Text + vbCrLf + UploadView.ServerStatus
            txtLog.SelectionStart = txtLog.Text.Length
            txtLog.ScrollToCaret()
            txtLog.Refresh()
        End If

    End Sub

    Private Sub Log_Info(ByVal txt As String)

        txtLog.Text = txtLog.Text + vbCrLf + txt
        txtLog.SelectionStart = txtLog.Text.Length
        txtLog.ScrollToCaret()

        txtLog.Refresh()

    End Sub

    Private mForceUser As Boolean = False

    Public Sub ReflectWaiting()

        If (UploadView.WaitingFlag) Then
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
            waitSpin.Visible = True
            waitSpin.Refresh()
        Else
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
            waitSpin.Visible = False
            waitSpin.Refresh()
        End If

    End Sub

    ' dgp rev 3/11/09 Waiting
    Private Sub Waiting(ByVal flag As Boolean)

        If (flag) Then
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
            waitSpin.Visible = True
            waitSpin.Refresh()
        Else
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
            waitSpin.Visible = False
            waitSpin.Refresh()
        End If

    End Sub

    'dgp rev 1/19/07 Select data
    Private Sub cmdData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdData.Click

        fbdData.RootFolder = Environment.SpecialFolder.MyComputer

        fbdData.SelectedPath = UploadView.Prev_Path

        If (fbdData.ShowDialog = Windows.Forms.DialogResult.OK) Then

            UploadView.NewDataPath = fbdData.SelectedPath
            UploadView.TriggerNewDataEvent()

        End If

        Reflect_Status()


    End Sub
    ' dgp rev 7/10/07 Reflect all available users
    Private Sub Reflect_List()

        Dim CurCache = ""
        Try
            ' dgp rev 8/17/2020
            If (UploadView.CacheUserExists) Then CurCache = UploadView.CacheUser
            'If (MasterUpload.CacheUserExists) Then CurCache = MasterUpload.CacheUser
        Catch ex As Exception

        End Try

        Dim pos = 0
        lstNCIUsers.Items.Clear()
        If UploadView.FlowUserPresistentList.Count = 0 Then
            lstNCIUsers.Items.Add("No Users")
            cmdAuth.Enabled = True
        Else
            Dim item
            lstNCIUsers.Items.Add("Select User")
            For Each item In UploadView.FlowUserPresistentList
                lstNCIUsers.Items.Add(item)
                If (item.ToString.ToLower = CurCache.ToLower) Then pos = lstNCIUsers.Items.Count - 1
            Next
        End If
        lstNCIUsers.SelectedIndex = pos
        lstNCIUsers.Refresh()

    End Sub

    Public Sub ReflectNCIUsers()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectNCIUsers))
        Else
            lstNCIUsers.Items.Clear()
            Dim pos = 0

            If UploadView.FlowUserPresistentList.Count = 0 Then
                lstNCIUsers.Items.Add("No Users -- Scanning")
            Else
                lstNCIUsers.Items.Add("Select User")
                For Each item In UploadView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                    If item.ToLower = UploadView.CurrentUser.ToLower Then pos = lstNCIUsers.Items.Count
                Next
            End If
            lstNCIUsers.SelectedIndex = pos

        End If


    End Sub

    ' dgp rev 11/21/08 The log routine passes no parameters, as the status is
    ' already set locally -- it must be invoked for proper threading
    Public Sub Reflect_Auth()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf Reflect_Auth))
        Else
            Me.cmdAuth.Enabled = UploadView.AdminFlag
            If (cmdAuth.Enabled) Then cmdAuth.BackColor = Color.Red
            cmdAuth.Refresh()
            Reflect_List()
        End If

    End Sub

    ' dgp rev 12/13/07 Authenticate one-time
    Private Sub Authenticate()

        '       ' open authentication dialog if no user list is available
        '       Dim objImp As New frmImpersonate
        '       objImp.ShowDialog()
        '       ' if successful, display list
        '       Reflect_Status()

    End Sub

    ' dgp rev 1/19/07 Authenticate via NCI account
    Private Sub cmdAuth_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAuth.Click

        Authenticate()
        Reflect_List()

    End Sub
    ' dgp rev 6/19/07 Report form
    Private Sub cmdReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReport.Click

        UploadView.TriggerReportEvent()

    End Sub

    '    ' dgp rev 6/22/07 prep the experiment info
    '    Private Sub cmdExper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExper.Click
    '
    '        Select Case UploadView.CurType
    '            Case FCSType.Experiment
    '                frmExper.ShowDialog()
    '            Case FCSType.Run
    '
    '        End Select
    '
    '    End Sub

    'dgp rev 10/12/07 
    Private Sub flgEmail_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgEmail.CheckedChanged

        UploadView.EmailFlag = flgEmail.Checked

    End Sub

    'dgp rev 10/12/07 
    Private Sub flgBackup_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgBackup.CheckedChanged

        UploadView.BackupFlag = flgBackup.Checked

    End Sub

    Public WebLink As String = "http://flowroot.nci.nih.gov/OpenWiki/ow.asp?FCSUpLoad"

    ' dgp rev 11/2/07 Online Help for this Utility on the Wiki
    Private Sub cmdHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdHelp.Click

        System.Diagnostics.Process.Start(WebLink)

    End Sub

    ' dgp rev 8/1/08 
    Private Sub cmdRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRefresh.Click


    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSettings.Click

        '        Dim objSettings As New frmSettings
        '        objSettings.ShowDialog()

    End Sub

    ' dgp rev 8/1/08
    ' 
    Private Sub cmdStore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        UploadView.TriggerStoreEvent()

    End Sub


    ' dgp rev 10/20/08 Rename the cached data based on file criteria
    Private Sub cmdRename_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRename.Click

        UploadView.TriggerRenameEvent()

    End Sub

    ' dgp rev 10/23/08 Clear out data and start over
    Private Sub cmdClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClear.Click

        UploadView.TriggerClearRunEvent()

    End Sub

    Public Sub ReflectTransferStatus()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferStatus))
        Else
            txtLog.Text = txtLog.Text + vbCrLf + UploadView.NewFile
            txtLog.SelectionStart = txtLog.Text.Length
            txtLog.ScrollToCaret()

            cmdTransfer.Enabled = UploadView.IsReady

        End If

    End Sub

    ' dgp rev 10/13/2010 Transfer Status for file transfer
    Private Sub TransferStatus(ByVal Xname As String)

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferStatus))
        Else
            UploadView.NewFile = Xname
            txtLog.Text = txtLog.Text + vbCrLf + UploadView.NewFile
            txtLog.SelectionStart = txtLog.Text.Length
            txtLog.ScrollToCaret()

        End If

    End Sub

    Public Sub ResetSelect()

        ' dgp rev 8/18/2020
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ResetSelect))
        Else
            If Not lstNCIUsers.Items.Count = 0 Then
                lstNCIUsers.SelectedIndex = 0
                lstReserve.Items.Clear()
            End If
        End If


    End Sub

    ' dgp rev 3/6/09 Transfer Data
    Private Sub cmdTransfer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTransfer.Click

        UploadView.TriggerOpenTransferFormEvent()

    End Sub

    ' dgp rev 3/10/09 Select Reserve
    Private Sub lstReserve_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstReserve.SelectedIndexChanged

        UploadView.ReservedIndex = lstReserve.SelectedIndex
        If lstReserve.SelectedIndex = 0 Then Exit Sub
        Dim info = lstReserve.SelectedItem.Split("_")
        UploadView.ReservedItem = lstReserve.SelectedItem
        UploadView.TriggerReserveSelectEvent()

    End Sub

    ' dgp rev 7/16/2010 Reflect Protocol Status
    Public Sub Reflect_Protocol()

        If UploadView.ProtocolName Is Nothing Then
            lblProtocol.Text = "No Protocol"
            lblProtocol.BackColor = UploadView.WaitingColor
        Else
            lblProtocol.Text = UploadView.ProtocolName
            lblProtocol.BackColor = UploadView.SuccessfulColor
        End If

        If UploadView.FormFCSRun Is Nothing Then
            lblMerged.Text = "Not Merged"
            lblMerged.BackColor = UploadView.WaitingColor
        Else
            If UploadView.MergedFlag Then
                lblMerged.Text = "Merged"
                lblMerged.BackColor = UploadView.SuccessfulColor
            Else
                lblMerged.Text = "Not Merged"
                lblMerged.BackColor = UploadView.WaitingColor
            End If
        End If
    End Sub

    ' dgp rev 6/9/09
    Private Sub cmdProtocol_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProtocol.Click

        UploadView.TriggerProtocolEvent()

    End Sub

    ' dgp rev 10/1/09 Add the administrator's window
    Private Sub cmdAdmin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdmin.Click

        '        Dim obj As New frmAdmin
        '        obj.Show()

    End Sub


    ' dgp rev 6/25/2010 Scan for new data
    Private Sub cmdWatcher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdWatcher.Click

        UploadView.TriggerWatcherEvent()

    End Sub

    ' dgp rev 8/5/2010 
    Private Sub cmdCST_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCST.Click

        '       Dim insCST As New frmCST
        '       insCST.ShowDialog()

    End Sub

    ' dgp rev 10/7/2010 
    Private Sub cmdChecksum_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdChecksum.Click

        UploadView.TriggerChecksumEvent()

    End Sub

    ' dgp rev 6/25/2013
    Private Sub cmdVerify_Click(sender As System.Object, e As System.EventArgs) Handles cmdVerify.Click

        '        Dim insVerify As New frmVerify
        '       insVerify.ShowDialog()

    End Sub

    Private testidx = 0

    Private Sub cmdExit_DoubleClick(sender As Object, e As System.EventArgs)

        testidx += 1

        If testidx = 1 Then
            Dim idx = lstNCIUsers.Items.IndexOf("plugged")
            lstNCIUsers.SelectedIndex = idx
        ElseIf testidx = 2 Then
            Dim testpath = "M:\FCSRun\H47100178_12-DEC-2014_16!30_parkj13_R00232"
            If System.IO.Directory.Exists(testpath) Then
                UploadView.Prev_Path = "M:\FCSRun\H47100178_12-DEC-2014_16!30_parkj13_R00232"
                UploadView.NewDataPath = lstRuns.SelectedItem
                UploadView.TriggerNewDataEvent()
            End If
        End If

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = UploadView.CurrentPath
            txtStatus.Refresh()
        End If

    End Sub

    Public Sub ReflectProgressDone()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgressDone))
        Else
            ProgScan.Maximum = UploadView.CurrentTotal
            ProgScan.Value = UploadView.CurrentTotal
            ProgScan.Refresh()
        End If

    End Sub

    Public Sub ReflectLocalRuns()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLocalRuns))
        Else
            lstRuns.Items.Clear()
            For Each item In UploadView.FullPathList
                lstRuns.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgress))
        Else
            If UploadView.CurrentIndex = 0 Then ProgScan.Maximum = UploadView.CurrentTotal
            If UploadView.CurrentIndex <= ProgScan.Maximum Then ProgScan.Value = UploadView.CurrentIndex
            ProgScan.Refresh()
        End If

    End Sub

    Private Sub cmdScanFcs_Click(sender As System.Object, e As System.EventArgs) Handles cmdScanFcs.Click

        UploadView.TriggerFcsScanEvent()

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        Waiting(True)

        UploadView.NewDataPath = lstRuns.SelectedItem
        UploadView.TriggerNewDataEvent()

    End Sub

    Private Sub cmdFcsScanBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdFcsScanBrowse.Click

        fbdFcsScanRoot.SelectedPath = UploadView.FcsRoot
        If fbdFcsScanRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
            UploadView.FcsRoot = fbdFcsScanRoot.SelectedPath
            txtFcsRoot.Text = UploadView.FcsRoot
            UploadView.TriggerRootChangeEvent()
        End If

    End Sub

    Private Sub txtFcsRoot_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtFcsRoot.TextChanged

        UploadView.FcsRoot = txtFcsRoot.Text

    End Sub

    Public Sub ReflectClear()

        '        cmdClear.Enabled = UploadView.ClearFlag

    End Sub

    Public Sub ReflectTodaysRuns()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTodaysRuns))
        Else
            If UploadView.TodaysRuns.Count = 0 Then
                Log_Info(String.Format("No runs today for {0}", UploadView.CurrentUser))
            Else
                Log_Info(String.Format("{0} has {1} run(s) today", UploadView.CurrentUser, UploadView.TodaysRuns.Count))
                For Each item In UploadView.TodaysRuns
                    Log_Info(String.Format("{0}", item))
                Next
            End If
        End If

    End Sub

    Private Sub frmUpload_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseDown



    End Sub

    Public Sub ReflectMergeFlag()

        If UploadView.MergedFlag Then
            lblMerged.Text = UploadView.ProtocolName
            lblMerged.BackColor = UploadView.SuccessfulColor
        Else
            lblMerged.Text = "No Merge"
            lblMerged.BackColor = UploadView.WaitingColor
        End If

    End Sub

    Private Sub cmdRescanRuns_Click(sender As Object, e As EventArgs) Handles cmdRescanRuns.Click

        UploadView.TriggerRescanRunsEvent()

    End Sub

    Private Sub cmdSync_Click(sender As Object, e As EventArgs) Handles cmdSync.Click

        UploadView.TriggerSynchRunsEvent()

    End Sub

    Public Sub ReflectIsUploaded()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectIsUploaded))
        Else
            cmdSync.Enabled = UploadView.IsUploaded
        End If

    End Sub
End Class
