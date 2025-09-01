' Name:     
' Author:   Donald G Plugge
' Date:     6/26/07
' Purpose:  Class to handle 

Imports System.Management
Imports HelperClasses
Imports FCS_Classes
Imports System.Net
Imports Form_Class

Public Class frmUpload

    Dim Preload As Boolean = True


    Dim Cur_Exper = 0
    Dim Cur_Files = 0

    ' dgp rev 1/18/07
    Private Function Get_NCIUsers() As Collection

        Dim dyn_path As String
        dyn_path = "\\" + objUpload.DataServer + "\root\cimv2:Win32_GroupUser"

        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim mPath2 As New ManagementPath(dyn_path)
        Dim myScope As New ManagementScope(mPath2)

        '* connect to WMI namespace
        Try
            myScope.Connect()
        Catch ex As Exception
            frmServer.ShowDialog()
        End Try

        Dim Parts As New Collection

        If myScope.IsConnected = False Then
            Log_Info("Connection Failed")
            Parts.Add("No Users")
        Else
            'Dim QStr2 As String = "Select PartComponent from Win32_GroupUser"

            Dim QStr2 As String = "SELECT partcomponent  FROM Win32_GroupUser WHERE GroupComponent="
            QStr2 = QStr2 + "Win32_Group.Domain=""10-plugge-1"
            QStr2 = QStr2 + """,Name=""Flow Users"""

            '            dim QStr2 as String = "SELECT partcomponent FROM Win32_GroupUser WHERE GroupComponent=\"Win32_Group.Domain=\"10-plugge-1\",Name=\"Flow Users\""
            Dim mQuery As New ObjectQuery(QStr2)
            Dim mOpt As New ObjectGetOptions
            Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

            mClass.Scope = myScope

            Dim mObj As ManagementObject
            Dim PC() As String

            Parts.Add("Select User")
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                Parts.Add(PC(PC.Length - 1).Trim(""""))
            Next

            Dim oMan As New ManagementObject

        End If
        Return Parts

    End Function

    ' dgp rev 1/18/07 
    Private Sub ListBox1_DragEnter(ByVal sender As Object, _
                           ByVal e As System.Windows.Forms.DragEventArgs) _
                           Handles cmdData.DragEnter
        If (e.Data.GetDataPresent(DataFormats.FileDrop)) Then
            e.Effect = DragDropEffects.All
        Else
            e.Effect = DragDropEffects.None
        End If

    End Sub

    ' dgp rev 7/31/08 Show the local data
    Private Sub Reflect_Local()

        Dim item

        lstExper.Items.Clear()
        If (fso.FolderExists(Local_Exper)) Then
            If fso.GetFolder(Local_Exper).SubFolders.Count > 0 Then
                lstExper.Items.Add("Select Experiment")
                For Each item In fso.GetFolder(Local_Exper).SubFolders
                    lstExper.Items.Add(item.name)
                Next
            End If
        End If
        If (lstExper.Items.Count = 0) Then lstExper.Items.Add("No Experiments")
        lstExper.SelectedIndex = 0

        lstExper.Refresh()

        lstFiles.Items.Clear()
        If (fso.FolderExists(Local_Files)) Then
            If fso.GetFolder(Local_Files).SubFolders.Count > 0 Then
                lstFiles.Items.Add("Select Files")
                For Each item In fso.GetFolder(Local_Files).SubFolders
                    lstFiles.Items.Add(item.name)
                Next
            End If
        End If
        If (lstFiles.Items.Count = 0) Then lstFiles.Items.Add("Select Files")
        lstFiles.SelectedIndex = 0
        lstFiles.Refresh()

    End Sub

    ' dgp rev 7/29/08 Reflect the current experiment instance
    Private Sub Reflect_Exper()

        If objUploadRun Is Nothing Then
            lblResults.Text = "No Data"
        Else
            If (objUploadRun.CurStage = DataCache.WorkingState.Both) Then
                lblResults.Text = "Experiment Ready for Upload"
            Else
                If (objUploadRun.CurStage = FCSRun.Stage.Uploaded) Then
                    lblResults.Text = "Experiment Uploaded"
                Else
                    lblResults.Text = "No Data"
                End If
            End If
        End If

        lblVMS.Text = "N/A"

        If objUploadRun Is Nothing Then
            cmdTransfer.Enabled = False
            cmdReport.Enabled = False
            cmdExper.Enabled = False
            '            cmdStore.Enabled = False
            cmdClear.Enabled = False
        Else
            cmdClear.Enabled = objDataCache.CashRootExists
            cmdTransfer.Enabled = objUpload.IsReady And (Not objUploadRun.CurStage = FCSRun.Stage.Uploaded)
            cmdReport.Enabled = objUploadRun.Valid_Exper
            cmdExper.Enabled = objUploadRun.Valid_Exper
            '            cmdStore.Enabled = objUploadRun.IsUploaded
            ' cmdClear.Enabled = (objUploadRun.CurStage = FCSRun.Stage.Ready) Or (objUploadRun.CurStage = FCSRun.Stage.Uploaded)
        End If
        ' dgp rev 10/20/08 allow run to change at anytime before update
        lstReserve.Enabled = objUpload.UserSetFlag

    End Sub

    ' dgp rev 8/1/08 Reflect the run information
    Private Sub Reflect_Run()

        If (objUpload.ServerOn) Then
            lblResults.Text = "Server is up"
        Else
            lblResults.Text = "No Server"
        End If


        ' dgp rev 7/11/07 when is the upload ready
        ' dgp rev 12/13/07 does a run have to be locked in?  No, just set.
        If objUploadRun Is Nothing Then
            cmdTransfer.Enabled = False
            cmdReport.Enabled = False
            cmdClear.Enabled = False
        Else
            cmdClear.Enabled = objDataCache.CashRootExists
            cmdTransfer.Enabled = objUpload.IsReady And (Not objUploadRun.CurStage = FCSRun.Stage.Uploaded)
            cmdReport.Enabled = objUploadRun.Valid_Run
            '            cmdStore.Enabled = objUploadRun.IsUploaded
            'cmdClear.Enabled = (objUploadRun.CurStage = FCSRun.Stage.Ready) Or (objUploadRun.CurStage = FCSRun.Stage.CacheError)
            lblData.Text = objUploadRun.Unique_Prefix
        End If
        ' dgp rev 10/20/08 allow run to change at anytime before update
        lstReserve.Enabled = objUpload.UserSetFlag
        cmdExper.Enabled = False

    End Sub

    ' dgp rev 1/19/07 a valid FCS experiment or run, along with a selected user will enable the button 
    ' dgp rev 11/1/07 upload needs the following criteria
    ' - Server Authentication
    ' - Data Selection and Validation
    ' - PC Username selected
    ' - VMS Username mapping
    Private Sub Reflect_Status()

        If (Not objUpload Is Nothing) Then
            If objUpload.ServerOn Then
                lblServer.Text = objUpload.DataServer
            Else
                lblServer.Text = "No Server"
            End If
            If (objUpload.MapSetFlag) Then
                lblVMS.Text = objUpload.AssignedMap
            Else
                lblVMS.Text = "No VMS Sync"
            End If
            If (objUpload.UserSetFlag) Then
                lblPC.Text = objUpload.AssignedUser
            Else
                lblPC.Text = "No User"
            End If
            If (objUpload.RunSetFlag) Then
                lblRun.Text = objUpload.AssignedRun
            Else
                lblRun.Text = "No Run"
            End If

        End If

        If (objUploadRun Is Nothing) Then
            cmdProtocol.Enabled = False
            cmdTransfer.Enabled = False
            cmdReport.Enabled = False
            cmdExper.Enabled = False
            'cmdStore.Enabled = False
            cmdRename.Enabled = False
            cmdClear.Enabled = False
            lblStatus.Text = "No Data"
            lblStatus.BackColor = Color.White
            lblData.Text = "No Data"
        Else
            cmdClear.Enabled = objDataCache.CashRootExists
            cmdRename.Enabled = objUploadRun.Valid_Run And objUploadRun.Valid_User
            cmdProtocol.Enabled = objUploadRun.Valid_Run And objUploadRun.Valid_User
            lblStatus.Text = objUploadRun.CurStage.ToString
            lblStatus.BackColor = objUploadRun.StageColor
            Select Case objUploadRun.CurType
                Case FCSType.Experiment
                    Reflect_Exper()
                Case FCSType.Run
                    Reflect_Run()
                Case Else
                    cmdTransfer.Enabled = False
                    cmdReport.Enabled = False
                    cmdExper.Enabled = False
                    'cmdStore.Enabled = objUpload.IsReady
                    'cmdClear.Enabled = (objUploadRun.CurStage = FCSRun.Stage.Ready) Or (objUploadRun.CurStage = FCSRun.Stage.Uploaded)
            End Select
        End If
        ' dgp rev 10/20/08 allow run to change at anytime before update
        lstReserve.Enabled = objUpload.UserSetFlag

    End Sub

    ' dgp rev 5/28/09 Process the newly selected data
    Private Sub ProcessNewData()

        '        lstNCIUsers.SelectedIndex = 0

        Evaluate_Path(Prev_Path)

        '        ProtocolForm()

        RenameForm()

    End Sub

    ' dgp rev 1/17/07 Drop data
    ' dgp rev 1/18/07 
    Private Sub ListBox1_DragDrop(ByVal sender As Object, _
                                      ByVal e As System.Windows.Forms.DragEventArgs) _
                                      Handles cmdData.DragDrop
        '        Dim s() As String = e.Data.GetData("FileDrop", False)
        Dim fold_name() As String = e.Data.GetData(DataFormats.FileDrop, True)

        If (fold_name.Length = 1) Then

            Prev_Path = fold_name(0)

            ProcessNewData()

        End If

        Reflect_Status()

    End Sub

    Dim Auth As AuthResource

    Public objUploadRun As FCSRun

    ' dgp rev 1/18/07 
    Private Sub frmUpload_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        objDataCache = New DataCache

        cmdAdmin.Enabled = True

        Me.Text = Me.Text + " - " + My.Application.Info.Version.ToString()

        cmdProtocol.Enabled = False

        lstReserve.Enabled = False
        If (objUploadRun Is Nothing) Then
            objUploadRun = objCurRun
            If (objUploadRun IsNot Nothing) Then objDataCache.ClearCash()
        Else
            objDataCache.ClearCash()
            objUpload.FlagLock = False
        End If

        flgEmail.Checked = EmailFlag
        flgBackup.Checked = BackupFlag

        Reflect_List()
        Reflect_Status()

        Reflect_Local()
        Me.SpawnAuth()
        Me.Refresh()

    End Sub

    ' dgp rev 3/6/09 Reflect Reserve
    Private Sub Reflect_Reserve()

        If (objUpload.UserSetFlag) Then
            lstReserve.Enabled = True
            Dim arr As ArrayList
            arr = objUpload.ReserveList
            lstReserve.Items.Clear()
            If (arr.Count > 0) Then
                Dim item
                lstReserve.Items.Add("Select Reserve")
                For Each item In arr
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

    End Sub

    ' dgp rev 1/19/07 
    Private Sub lstNCIUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If (lstNCIUsers.SelectedIndex = 0) Then
            objDataCache.ClearCash()
            Exit Sub
        End If
        objDataCache.ProcessNewUser(lstNCIUsers.SelectedItem)
        FRTObj = New FCSRunTracking(objDataCache.CashUser)
        objUpload.AssignedUser = lstNCIUsers.SelectedItem
        objUpload.Run_User_Select(objDataCache.CashUser)
        objUpload.Read_Count()

        ' dgp rev 5/28/09 if data has been set, then assign user and prompt for renaming
        If (Not objUploadRun Is Nothing) Then
            objUploadRun.NCIUser = objDataCache.CashUser
        End If

        Reflect_Reserve()

        Reflect_Status()

    End Sub

    ' dgp rev 1/19/07 close the application
    Private Sub cmdExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExit.Click

        Me.Close()

    End Sub

    ' dgp rev 6/26/07 
    Private Sub Start_Log(ByVal txt As String)

        txtLog.Text = txt
        txtLog.Refresh()

    End Sub
    ' dgp rev 6/26/07 
    Private Sub Running_Log(ByVal txt As String)

        txtLog.Text = txtLog.Text + vbCrLf + txt
        txtLog.Refresh()

    End Sub

    ' dgp rev 6/26/07 
    Private Sub Log_Info(ByVal txt As String)

        txtLog.Text = txtLog.Text + vbCrLf + txt
        txtLog.Refresh()

    End Sub

    ' dgp rev 7/29/08 
    Private Sub Clear_Info()

        txtLog.Text = ""

    End Sub

    ' dgp rev 7/29/08 log the current experiment
    Private Sub Log_Exper()

        Log_Info("Valid Experiment")
        Log_Info(U_Name)
        Log_Info(objUploadRun.Experiment)
        Log_Info(objUploadRun.Run)

    End Sub

    Private mForceUser As Boolean = False

    ' dgp rev 6/21/07 Evaluate the Selected Path
    Private Sub Evaluate_Path(ByVal path As String)

        Waiting(True)
        ' dgp rev 7/29/08 clear old information when evaluating a new path
        Clear_Info()

        ' create an experiment, then assign the depot location
        objUploadRun = Nothing
        objUploadRun = New FCSRun(path)
        '        objUploadRun.Depot_Root = Depot_Root

        If (objUploadRun.Valid_Exper) Then
            ' dgp rev 8/6/08 cancel any run instance
            '            objUploadRun = Nothing
            ' dgp rev 8/6/08 assign list of valid users
            objUploadRun.UserList = UserList
            ' dgp rev 8/6/08 set the server root for experiment uploads
            objUpload.Upload_Root = Exper_Root
            ' dgp rev 8/6/08 Give upload info to experiment object
            objUploadRun.Upload_Info = objUpload
            ' dgp rev 8/6/08 Assign a user to the experiment, if present
            '            objUploadRun.NCIUser = PCUser
            ' dgp rev 8/6/08 Check the current stage of the experiment
            objUploadRun.CurType = FCSType.Experiment
            Log_Exper()
        Else
            ' dgp rev 8/6/08 Only one instance, experiment or run
            'objUploadRun = Nothing
            'objUploadRun = New FCS_Classes.FCSRun(path)
            '            Users = objUploadRun.Users

            If (objUploadRun.Valid_Run) Then
                '                mForceUser = objUploadRun.Users.Count > 0
                objUploadRun.UserList = UserList
                objUploadRun.RunCache.CashData()
                If (objDataCache.CashUserExists) Then objUploadRun.NCIUser = objDataCache.CashUser
                Log_Info(objUploadRun.Status)
                objUpload.Upload_Root = Run_Root
                objUploadRun.Upload_Info = objUpload
                ' Option 2 Add the event with the handler address
                AddHandler objUploadRun.evtRepeat, AddressOf Log_Info
                objUploadRun.CurType = FCSType.Run
                U_Name = objUploadRun.Unique_Prefix
                objUpload.AssignedData = U_Name
                Log_Info("Valid Run")
                Log_Info(CStr(objUploadRun.FCS_cnt) + " FCS files")
                Log_Info(U_Name)
            Else
                objUploadRun.CurType = FCSType.Invalid
                Log_Info("Invalid Path")
            End If
        End If

        Reflect_Status()
        Waiting(False)

        '        If (mForceUser) Then If (lstNCIUsers.Items.Contains(Users.Item(0))) Then lstNCIUsers.SelectedIndex = lstNCIUsers.Items.IndexOf(Users.Item(0))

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

        fbdData.SelectedPath = Prev_Path

        If (fbdData.ShowDialog = Windows.Forms.DialogResult.OK) Then

            Prev_Path = fbdData.SelectedPath

            ProcessNewData()

        End If

        Reflect_Status()


    End Sub
    ' dgp rev 7/10/07 Reflect all available users
    Private Sub Reflect_List()

        lstNCIUsers.Items.Clear()
        lstNCIUsers.Items.Add("Authenticate")
        cmdAuth.Enabled = (UserList.Count = 0)
        If (Not cmdAuth.Enabled) Then
            Dim item
            For Each item In UserList
                lstNCIUsers.Items.Add(item)
                If (objDataCache.CashUserExists) Then
                    If (item = objDataCache.CashUserExists) Then lstNCIUsers.SelectedIndex = lstNCIUsers.Items.Count - 1
                End If
            Next
            lstNCIUsers.Items.Item(0) = "Select User"
        End If
        lstNCIUsers.SelectedIndex = 0
        lstNCIUsers.Refresh()

    End Sub

    ' dgp rev 11/21/08 Status information in private member
    Private _AuthState As Boolean

    ' dgp rev 11/21/08 the delegated routine sets local status, then calls log routine
    Public Sub Change_Status(ByVal onoff As Boolean)

        _AuthState = onoff
        Reflect_Auth()

    End Sub

    Public Property AuthState() As Boolean
        Get
            Return _AuthState
        End Get
        Set(ByVal value As Boolean)
            _AuthState = value
            Reflect_Auth()
        End Set
    End Property

    ' dgp rev 11/21/08 The log routine passes no parameters, as the status is
    ' already set locally -- it must be invoked for proper threading
    Private Sub Reflect_Auth()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf Reflect_Auth))
        Else

            Me.cmdAuth.Enabled = _AuthState
            If (cmdAuth.Enabled) Then cmdAuth.BackColor = Color.Red
            cmdAuth.Refresh()
            Reflect_List()
        End If

    End Sub


    Private Sub AuthHand(ByVal info As Object)

        Me.Change_Status(Not info)

    End Sub

    Private Sub ValidationThread(ByVal info As Object)

        'Threading.Thread.Sleep(0)
        AddHandler AuthResource.Event_Authorize, AddressOf AuthHand
        Auth = New AuthResource("\\nt-eib-10-6b16\downloads")

    End Sub

    Private Sub SpawnAuth()

        Threading.ThreadPool.QueueUserWorkItem(AddressOf ValidationThread)
        'AuthThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ValidationThread))
        'AuthThread.Start()

    End Sub

    ' dgp rev 12/13/07 Authenticate one-time
    Private Sub Authenticate()

        ' open authentication dialog if no user list is available
        Dim objImp As New frmImpersonate
        objImp.ShowDialog()
        ' if successful, display list
        Reflect_Status()

    End Sub

    ' dgp rev 1/19/07 Authenticate via NCI account
    Private Sub cmdAuth_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAuth.Click

        Authenticate()
        Reflect_List()

    End Sub
    ' dgp rev 6/19/07 Report form
    Private Sub cmdReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReport.Click

        Dim objReport As New frmReport
        objReport.Report_Run = objUploadRun
        objReport.ShowDialog()

    End Sub

    ' dgp rev 6/22/07 prep the experiment info
    Private Sub cmdExper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExper.Click

        Select Case objUploadRun.CurType
            Case FCSType.Experiment
                frmExper.ShowDialog()
            Case FCSType.Run

        End Select

    End Sub


    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    'dgp rev 10/12/07 
    Private Sub flgEmail_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgEmail.CheckedChanged

        EmailFlag = flgEmail.Checked

    End Sub
    'dgp rev 10/12/07 
    Private Sub flgBackup_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles flgBackup.CheckedChanged

        BackupFlag = flgBackup.Checked

    End Sub

    ' dgp rev 11/2/07 Online Help for this Utility on the Wiki
    Private Sub cmdHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdHelp.Click

        System.Diagnostics.Process.Start(WebLink)

    End Sub

    ' dgp rev 8/1/08 look for Vantage Data on Mac Share
    Private Sub cmdVantage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdVantage.Click

        Dim objVantage As New frmVantage
        objVantage.ShowDialog()

        While (objVantage.Disposing)

        End While

        ProcessNewData()

    End Sub

    ' dgp rev 7/31/08 Select an experiment
    Private Sub lstExper_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstExper.SelectedIndexChanged

        If (lstExper.SelectedIndex = 0) Then Exit Sub
        lstFiles.SelectedIndex = 0

        Cur_Exper = lstExper.SelectedIndex

        Prev_Path = fso.BuildPath(Local_Exper, lstExper.SelectedItem)

        ProcessNewData()

    End Sub

    ' dgp rev 7/31/08 Select an experiment
    Private Sub lstFiles_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstFiles.SelectedIndexChanged

        If (lstFiles.SelectedIndex = 0) Then Exit Sub
        lstExper.SelectedIndex = 0

        Cur_Exper = lstFiles.SelectedIndex

        Prev_Path = fso.BuildPath(Local_Files, lstFiles.SelectedItem)

        ProcessNewData()

    End Sub
    ' dgp rev 8/1/08 
    Private Sub cmdRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRefresh.Click

        Reflect_Local()

    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSettings.Click

        Dim objSettings As New frmSettings
        objSettings.ShowDialog()

        Reflect_Local()

    End Sub

    ' dgp rev 8/1/08
    ' xyzzy
    Private Sub cmdStore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If (objUploadRun.Store_Away()) Then
            Reflect_Status()
            Reflect_Local()
        Else

        End If

    End Sub

    ' dgp rev 6/3/09 Rename form
    Private Sub RenameForm()

        If (objDataCache.CashDataExists) Then
            Dim objRename As New frmRename
            objRename.objRenameRun = objUploadRun
            objRename.ShowDialog()
        End If

    End Sub

    ' dgp rev 10/20/08 Rename the cached data based on file criteria
    Private Sub cmdRename_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRename.Click

        RenameForm()

    End Sub

    ' dgp rev 10/23/08 Clear out data and start over
    Private Sub cmdClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClear.Click

        If (objUploadRun IsNot Nothing) Then objDataCache.ClearCash()

        Reflect_Status()

    End Sub

    ' dgp rev 3/6/09 Transfer Data
    Private Sub cmdTransfer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTransfer.Click

        Dim objTransfer As New frmTransfer
        objTransfer.objTransferRun = objUploadRun
        objTransfer.ShowDialog()

        If (objUploadRun.Successful_Upload) Then
            objUploadRun = Nothing
            objUpload = New FCS_Classes.FCSUpload
            lstNCIUsers.SelectedIndex = 0
        End If

        Reflect_Reserve()
        Reflect_Status()

    End Sub

    Dim SelectRun As String
    ' dgp rev 3/10/09 Select Reserve
    Private Sub lstReserve_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstReserve.SelectedIndexChanged

        If (objUpload Is Nothing) Then Exit Sub
        If (lstReserve.SelectedIndex = 0) Then Exit Sub
        Dim info = lstReserve.SelectedItem.split("_")
        SelectRun = info(1)
        objUpload.AssignedRun = SelectRun

        '        objUploadRun.Calc_Stage()
        Me.Reflect_Status()

    End Sub
    ' dgp rev 6/10/09 Protocol Form
    Private Sub ProtocolForm()

        ' edit the protocol
        If (objDataCache.CashUser IsNot Nothing And objUploadRun IsNot Nothing) Then
            Dim insProtocol As New frmRunProtocol
            insProtocol.CurUser = objDataCache.CashUser
            insProtocol.CurRun = objUploadRun
            insProtocol.ShowDialog()
        End If

    End Sub

    ' dgp rev 6/9/09
    Private Sub cmdProtocol_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProtocol.Click

        ProtocolForm()

        RenameForm()

    End Sub

    ' dgp rev 10/1/09 Add the administrator's window
    Private Sub cmdAdmin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdmin.Click

        Dim obj As New frmAdmin
        obj.Show()

    End Sub
End Class
