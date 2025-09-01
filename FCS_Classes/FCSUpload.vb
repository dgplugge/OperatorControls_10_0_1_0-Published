' Name:     FCS Server Download Routines
' Author:   Donald G Plugge
' Date:     1/26/07
' Purpose:  Class to handle operator downloads to the server
Imports HelperClasses
Imports FCS_Classes
Imports System.Management
'Imports System.IO
Imports System.Threading
Imports FcsTypeLibrary

Public Class FCSUpload

    ' use delegates for Repeat
    Delegate Sub UploadFileEvent(ByVal Xname As String)
    Public Event UploadEventHandler As UploadFileEvent

    ' use delegates for Repeat
    Delegate Sub TransferProgressEventHandler(idx As Integer, total As Integer)
    Public Event TransferProgressEvent As TransferProgressEventHandler
    ' use delegates for Repeat
    Delegate Sub BackupProgressEventHandler(idx As Integer, total As Integer)
    Public Event BackupProgressEvent As BackupProgressEventHandler

    ' use delegates for Repeat
    Delegate Sub UploadDoneEventHandler(count As Integer, total As Integer)
    Public Event UploadDoneEvent As UploadDoneEventHandler

    Public Shared objImp As New RunAs_Impersonator
    Public objFCS_File As FCS_Classes.FCS_File

    Private Shared mPreferredUploadPath = Nothing
    Public Shared ReadOnly Property PreferredUploadPath As String
        Get
            If mPreferredUploadPath Is Nothing Then mPreferredUploadPath = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
            Return mPreferredUploadPath
        End Get
    End Property

    Private Shared Sub SelectUploadPath()

        mCurrentUploadPath = ""
        If System.IO.Directory.Exists(PreferredUploadPath) Then
            mCurrentUploadPath = PreferredUploadPath
        Else
            For Each item As String In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
                If System.IO.Directory.Exists(item) Then mCurrentUploadPath = item
            Next
        End If

    End Sub

    Private Shared mCurrentUploadPath = Nothing
    Public Shared ReadOnly Property CurrentUploadPath As String
        Get
            If mCurrentUploadPath Is Nothing Then SelectUploadPath()
            Return mCurrentUploadPath
        End Get
    End Property

    Private Shared Sub ScanUploadInfo()

        mFcsUploadServer = ""
        mFcsUploadShare = ""
        Dim tmparr = CurrentUploadPath.Split("\")
        If tmparr.Length > 2 Then
            mFcsUploadServer = tmparr(2)
            mFcsUploadShare = tmparr(3)
        End If

    End Sub


    Private Shared mFcsUploadServer = Nothing
    Public Shared ReadOnly Property FcsUploadServer As String
        Get
            If mFcsUploadServer Is Nothing Then ScanUploadInfo()
            Return mFcsUploadServer
        End Get
    End Property

    Private Shared mFcsUploadShare = Nothing
    Public Shared ReadOnly Property FcsUploadShare As String
        Get
            If mFcsUploadShare Is Nothing Then ScanUploadInfo()
            Return mFcsUploadShare
        End Get
    End Property

    Public VMSFlag As Boolean = False

    Public Shared ServerAccount As String
    Public Shared ServerPassword As String
    Public wmiOptions As New ConnectionOptions

    Private mUploadServerOn = Nothing
    Public ReadOnly Property UploadServerOn() As Boolean
        Get
            If mUploadServerOn Is Nothing Then mUploadServerOn = (Not FcsRunConfigModel.FcsRunConfig.ServerFcsRunList.Count = 0)
            Return mUploadServerOn
        End Get
    End Property

    Public Shared Dyn As New Dynamic("FCSServer")
    Public PCtoVMS As Dynamic

    Public FlagServer As Boolean = False
    Public FlagLock As Boolean = False

    Public Last_Drive As String = ""
    Public Flow_Root As String = ""

    Public Shared FTP_Path As String = "\\NCI-01855598.nih.gov\FTP_root\runs"
    Public Shared AriaRunRoot As String = "\\NCI-01855598.nih.gov\Upload\FCSRun"
    Public Shared RemoteSettingsPath As String = "\\NCI-01855598.nih.gov\Upload\Settings"
    Public Shared RemoteMachinePath As String = "\\NCI-01855598.nih.gov\Upload\Reserve\Machines"
    Public Shared RemoteUserPath As String = "\\NCI-01855598.nih.gov\Upload\Reserve\Users"
    Public Last_Run_Str As String
    Public Last_Run_Num As Int16

    Private mMatchList = Nothing
    Public ReadOnly Property MatchList As ArrayList
        Get
            If mMatchList Is Nothing Then ScanMatches()
            Return mMatchList
        End Get
    End Property


    Private mReserveList As ArrayList

    Private mUploadTargetPath = Nothing
    Public ReadOnly Property UploadTargetPath As String
        Get
            If mUploadTargetPath Is Nothing Then BuildTarget()
            Return mUploadTargetPath
        End Get
    End Property

    ' dgp rev 3/11/09 Valid Store Root
    Private mValidStore As Boolean
    Public ReadOnly Property ValidStore() As Boolean
        Get
            Return mValidStore
        End Get
    End Property

    ' dgp rev 3/11/09 Valid Store Root
    Private mStoreRoot As String
    Public Property StoreRoot() As String
        Get
            Return mStoreRoot
        End Get
        Set(ByVal value As String)
            If (System.IO.Directory.Exists(value)) Then
                mStoreRoot = value
                mValidStore = True
            End If
        End Set
    End Property

    Private mStoredFlag As Boolean = False
    Public ReadOnly Property StoredFlag() As Boolean
        Get
            Return mStoredFlag
        End Get
    End Property

    ' dgp rev 3/11/09 Valid Run Store
    Public ReadOnly Property StoreRunPath() As String
        Get
            If (ValidStore) Then Return System.IO.Path.Combine(StoreRoot, "FCSRun")
            Return ""
        End Get
    End Property

    ' dgp rev 3/11/09 Valid Run Store
    Public ReadOnly Property StoreExperPath() As String
        Get
            If (ValidStore) Then Return System.IO.Path.Combine(StoreRoot, "FCSExper")
            Return ""
        End Get
    End Property

    Private mOrigPath As String
    Public ReadOnly Property OrigPath() As String
        Get
            Return mOrigPath
        End Get
    End Property

    ' dgp rev 8/1/08
    Public Function Store_Files() As Boolean

        Store_Files = False
        If (System.IO.Directory.Exists(OrigPath)) Then
            If (System.IO.Directory.Exists(StoreRoot)) Then
                Dim path = System.IO.Path.Combine(StoreRoot, Format(Now(), "yyyyMMdd"))
                path = System.IO.Path.Combine(path, Me.AssignedUser)
                If Utility.Create_Tree(path) Then
                    path = System.IO.Path.Combine(path, Full_Name)
                    Try
                        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                        System.IO.File.Copy(OrigPath, path)
                        Store_Files = True
                    Catch ex As Exception

                    End Try
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
                End If
            End If
        End If

    End Function

    ' dgp rev 8/1/08
    Public Function Store_Exper() As Boolean

        Store_Exper = False
        If (System.IO.Directory.Exists(OrigPath)) Then
            If (System.IO.Directory.Exists(StoreExperPath)) Then
                Dim path = System.IO.Path.Combine(StoreExperPath, Format(Now(), "yyyyMMdd"))
                path = System.IO.Path.Combine(path, Me.AssignedUser)
                If Utility.Create_Tree(path) Then
                    path = System.IO.Path.Combine(path, Full_Name)
                    Try
                        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                        System.IO.File.Move(OrigPath, path)
                        Store_Exper = True
                    Catch ex As Exception

                    End Try
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
                End If
            End If
        End If

    End Function

    ' dgp rev 3/6/09 Reserve List
    Public ReadOnly Property ReserveList() As ArrayList
        Get
            If mReserveList Is Nothing Then UserReserved()
            UserReserved()
            Return mReserveList
        End Get
    End Property

    Public ReadOnly Property UserRoot As String
        Get
            Return System.IO.Path.Combine(UploadRoot, AssignedUser)
        End Get
    End Property

    ' dgp rev 3/6/09 Scan for any run matches
    Private mTodaysRuns As ArrayList
    Public ReadOnly Property TodaysRuns() As ArrayList
        Get
            TodaysRuns = New ArrayList
            Dim item
            If (System.IO.Directory.Exists(UserRoot)) Then
                For Each item In System.IO.Directory.GetDirectories(UserRoot)
                    If System.IO.Directory.GetCreationTime(item).Date = Today.Date Then TodaysRuns.Add(System.IO.Path.GetFileNameWithoutExtension(item))
                Next
            End If
        End Get
    End Property

    ' dgp rev 3/6/09 Scan for any run matches
    Private Sub UserReserved()

        mReserveList = New ArrayList
        Dim info
        Dim item
        Dim fcspath
        For Each fcspath In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            Try
                Dim test = System.IO.Path.Combine(fcspath, AssignedUser)
                If (System.IO.Directory.Exists(test)) Then
                    For Each item In System.IO.Directory.GetDirectories(test)
                        info = System.IO.Path.GetFileName(item).ToUpper.Split("_")
                        Dim res = System.IO.Path.GetFileName(item)
                        If (info(0) = "RESERVED") Then If Not mReserveList.Contains(res) Then mReserveList.Add(res)
                    Next
                End If
            Catch ex As Exception

            End Try
        Next
        mReserveList.Sort()

    End Sub

    ' dgp rev 3/6/09 Scan for any run matches
    Private Sub ScanMatches()

        Dim curarr = Full_Name.Split("_")
        Dim CurRun = curarr(curarr.Length - 1).ToUpper
        mMatchList = New ArrayList
        Dim info
        Dim item
        Dim root

        For Each root In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            Try
                Dim test = System.IO.Path.Combine(root, AssignedUser)
                If (System.IO.Directory.Exists(test)) Then
                    For Each item In System.IO.Directory.GetDirectories(test)
                        info = System.IO.Path.GetFileName(item).ToUpper.Split("_")
                        If (info(0) = "RESERVED" And info(1) = CurRun) Then mMatchList.Add(item)
                        If (info(info.length - 1) = CurRun) Then mMatchList.Add(item)
                    Next
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub

    ' dgp rev 3/6/09 Remove any empty matches for given run
    Private Sub RemoveMatches()

        Dim name
        If (MatchList.Count > 0) Then
            For Each name In MatchList
                Try
                    If (System.IO.Directory.Exists(name)) Then
                        If (System.IO.Directory.GetFiles(name).Length = 0) Then Utility.DeleteTree(name)
                    End If
                Catch ex As Exception

                End Try
            Next
        End If

    End Sub

    ' dgp rev 10/20/08 Return the full run name
    Private mFull_Name As String
    Public ReadOnly Property Full_Name() As String
        Get
            If (mMapSetFlag) Then
                ' dgp rev 10/13/08 make sure assigned run is formated correctly - Rxxxxx
                Return AssignedData + "_" + AssignedMap + "_" + AssignedRun
            Else
                ' dgp rev 10/13/08 make sure assigned run is formated correctly - Rxxxxx
                Return AssignedData + "_" + AssignedUser + "_" + AssignedRun
            End If
        End Get
    End Property

    Public ReadOnly Property EmptyTargetReady As Boolean
        Get
            If System.IO.Directory.Exists(UploadTargetPath) Then
                Return (System.IO.Directory.GetFiles(UploadTargetPath).Length = 0)
            End If
            Return False
        End Get
    End Property

    Private Shared mUploadRootExists = Nothing
    Public Shared ReadOnly Property UploadRootExists As Boolean
        Get
            Return System.IO.Directory.Exists(UploadRoot)
        End Get
    End Property

    Private Shared mUploadRoot = Nothing
    Public Shared ReadOnly Property UploadRoot As String
        Get
            If mUploadRoot Is Nothing Then mUploadRoot = CurrentUploadPath
            Return mUploadRoot
        End Get
    End Property

    ' dgp rev 3/5/09 Build the target path for current data
    Private Function BuildTarget() As Boolean

        BuildTarget = False
        mUploadTargetPath = UploadRoot
        mUploadTargetPath = System.IO.Path.Combine(mUploadTargetPath, AssignedUser)

        mUploadTargetPath = System.IO.Path.Combine(mUploadTargetPath, Full_Name)
        BuildTarget = Utility.Create_Tree(UploadTargetPath)

    End Function

    ' dgp rev 3/6/09 Clean Up Run
    Public Sub CleanUpRun()

        RemoveMatches()

    End Sub

    ' dgp rev 3/10/09 
    Private mTransferCount As Integer
    Public ReadOnly Property TransferCount() As Integer
        Get
            Return mTransferCount
        End Get
    End Property

    ' dgp rev 3/10/09 
    Private mSuccessfulCount As Integer
    Public ReadOnly Property SuccessfulCount() As Integer
        Get
            Return mSuccessfulCount
        End Get
    End Property

    ' dgp rev 3/10/09 
    Private mSourceExists As Boolean = False
    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            If System.IO.Directory.Exists(value) Then
                mSourcePath = value
                mSourceExists = True
            End If
        End Set
    End Property
    ' dgp rev 7/11/07 upload data to server
    ' may need to use authentication
    ' dgp rev 7/27/07 Upload an FCS Run to Server
    ' dgp rev 3/4/09 Upload looks for the RESERVED run to replace
    ' dgp rev 3/5/09 Look for empty reserved folder and replace with data folder
    ' dgp rev 3/5/09 separate the building of the source and target from the transfer
    Public Sub UpLoad()

        ' dgp rev 3/10/09 make sure the source exists
        If (Not mSourceExists) Then Exit Sub
        mSuccessfulCount = 0

        objImp.ImpersonateStart()
        If (EmptyTargetReady()) Then
            Dim SrcFil
            Dim DestFil As String
            mTransferCount = System.IO.Directory.GetFiles(SourcePath).Length
            RaiseEvent UploadEventHandler("Transfer...")
            Dim tot = System.IO.Directory.GetFiles(SourcePath).Length
            Dim idx = 0
            For Each SrcFil In System.IO.Directory.GetFiles(SourcePath)
                RaiseEvent UploadEventHandler(System.IO.Path.GetFileName(SrcFil))
                idx += 1
                RaiseEvent TransferProgressEvent(idx, tot)
                DestFil = System.IO.Path.Combine(UploadTargetPath, System.IO.Path.GetFileName(SrcFil))
                System.IO.File.Copy(SrcFil, DestFil, True)
                If System.IO.File.Exists(DestFil) Then mSuccessfulCount = mSuccessfulCount + 1
            Next
        End If
        FCSUpload.objImp.ImpersonateStop()

        CleanUpRun()

    End Sub


    ' dgp rev 10/16/08 Must have data and run before upload is ready
    ' Upload Criteria
    ' - not already uploaded
    ' - successfully cached
    ' - user selected (mapped to VMS)
    ' - run assigned 
    Private mAssignedRun As String
    Public Property AssignedRun() As String
        Get
            Return mAssignedRun
        End Get
        Set(ByVal value As String)
            mAssignedRun = value
            mMatchList = Nothing
            mRunSetFlag = True
        End Set
    End Property

    ' dgp rev 10/16/08 
    Private mAssignedUser = Nothing
    Public Property AssignedUser() As String
        Get
            Return mAssignedUser
        End Get
        Set(ByVal value As String)
            mAssignedUser = value
        End Set
    End Property

    ' dgp rev 10/16/08 
    Private mAssignedMap As String
    Public Property AssignedMap() As String
        Get
            Return mAssignedMap
        End Get
        Set(ByVal value As String)
            mAssignedMap = value
            mMapSetFlag = True
        End Set
    End Property

    ' dgp rev 10/16/08 
    Private mAssignedData As String
    Public Property AssignedData() As String
        Get
            Return mAssignedData
        End Get
        Set(ByVal value As String)
            mAssignedData = value
            mDataSetFlag = True
        End Set
    End Property

    ' dgp rev 10/16/08 
    Private mRunSetFlag As Boolean = False
    Private mMapSetFlag As Boolean = False
    Private mDataSetFlag As Boolean = False

    ' dgp rev 10/16/08 
    Public Function CreateMap(ByVal user As String) As Boolean

        objImp.ImpersonateStart()
        PCtoVMS.PutSetting(Me.AssignedUser, user)
        CreateMap = PCtoVMS.Exists(Me.AssignedUser)
        objImp.ImpersonateStop()

    End Function

    ' dgp rev 10/16/08 
    Public ReadOnly Property IsReady() As Boolean
        Get
            ' dgp rev 5/27/09 remove the mapping requirement
            Return AssignedUser IsNot Nothing And mRunSetFlag And mDataSetFlag
        End Get
    End Property

    ' dgp rev 10/16/08 
    Public ReadOnly Property RunSetFlag() As Boolean
        Get
            Return mRunSetFlag
        End Get
    End Property

    ' dgp rev 10/16/08 
    Public ReadOnly Property UserSetFlag() As Boolean
        Get
            Return AssignedUser IsNot Nothing
        End Get
    End Property

    ' dgp rev 10/16/08 
    Public ReadOnly Property MapSetFlag() As Boolean
        Get
            Return mMapSetFlag
        End Get
    End Property

    ' dgp rev 10/16/08 
    Public ReadOnly Property DataSetFlag() As Boolean
        Get
            Return mDataSetFlag
        End Get
    End Property

    ' dgp rev 8/1/08 User Run has been selected
    Public Sub Run_User_Select(ByVal PCUser As String)

        If PCtoVMS IsNot Nothing Then
            If (PCtoVMS.Exists(PCUser)) Then
                AssignedMap = PCtoVMS.GetSetting(PCUser)
                '            Read_Count()
                RaiseEvent UploadEventHandler(PCUser + " maps to " + AssignedMap)
            Else
                RaiseEvent UploadEventHandler(PCUser + " must map to VMS account")
            End If
        End If

    End Sub

    ' dgp rev 11/1/07 Read File
    ' dgp rev 11/1/07 Last Run is stored in VMS named text file
    ' cross referenced with PC name via XML file 
    Public Sub Read_Count()

        FCSUpload.objImp.ImpersonateStart()
        Last_Run_Num = 0
        Dim VMSNum = 0
        Dim Run_File As String = System.IO.Path.Combine(FTP_Path, AssignedMap + ".vms")
        If (System.IO.File.Exists(Run_File)) Then
            Dim sr As New IO.StreamReader(Run_File)
            Dim raw As String = sr.ReadToEnd
            sr.Close()
            Try
                Last_Run_Num = CInt(raw)
            Catch ex As Exception
            End Try
        End If
        Dim XMLNum = 0

        objImp.ImpersonateStop()

    End Sub

    ' dgp rev 10/06/09 
    ' dgp rev 10/06/09 
    Private mCacheRoot
    Public ReadOnly Property CacheRoot() As String
        Get
            If (mCacheRoot Is Nothing) Then mCacheRoot = System.IO.Path.Combine(FlowStructure.FlowRoot, "Cache")
            Return mCacheRoot
        End Get

    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheRootExists() As Boolean
        Get
            If (CacheRoot Is Nothing) Then Return False
            Return System.IO.Directory.Exists(CacheRoot)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheUserExists()
        Get
            If (Not CacheRootExists) Then Return False
            If Not System.IO.Directory.Exists(CacheRoot) Then Return False
            Return (System.IO.Directory.GetDirectories(CacheRoot).Length > 0)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheUserPath()
        Get
            If (Not CacheUserExists) Then Return Nothing
            Dim User = System.IO.Directory.GetDirectories(CacheRoot)(0)
            Return System.IO.Path.Combine(CacheRoot, User)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheDataExists() As Boolean
        Get
            If (Not CacheRootExists) Then Return False
            Dim DataPath
            If (System.IO.Directory.GetDirectories(CacheRoot).Length = 0) Then
                DataPath = CacheRoot
            Else
                DataPath = CacheUserPath
            End If
            Return (System.IO.Directory.GetFiles(DataPath).Length > 0)

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheDataPath()
        Get
            If (Not CacheRootExists) Then Return ""
            If (System.IO.Directory.GetDirectories(CacheRoot).Length = 0) Then
                Return CacheRoot
            Else
                Return CacheUserPath
            End If

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Function CheckState() As FcsUploadTypes.WorkingState

        If (Not CacheRootExists) Then Return FcsUploadTypes.WorkingState.Nothing
        If (CacheUserExists) Then
            If (CacheDataExists) Then Return FcsUploadTypes.WorkingState.Both
            Return FcsUploadTypes.WorkingState.User
        Else
            If (CacheDataExists) Then Return FcsUploadTypes.WorkingState.Data
            Return FcsUploadTypes.WorkingState.Nothing
        End If

    End Function

    ' dgp rev 11/3/08 Color of Current Stage
    Public ReadOnly Property StageColor() As System.Drawing.Color
        Get
            Select Case CheckState()
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Nothing
                    Return Drawing.Color.White
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Both
                    Return Drawing.Color.GreenYellow
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Data
                    Return Drawing.Color.LightGoldenrodYellow
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.User
                    Return Drawing.Color.LightGoldenrodYellow
            End Select
        End Get
    End Property

    Private Sub AppendLog(ByVal txt As String)

        RaiseEvent UploadEventHandler(txt)
        mLogInfo = mLogInfo + vbCrLf + txt

    End Sub

    Private Sub Log_Exper()

        AppendLog("Valid Experiment")
        AppendLog(mUniqueName)
        AppendLog(mLocalData.Experiment)
        AppendLog(mLocalData.Run)

    End Sub

    Private Shared mUniqueName As String
    ' server

    Public Exper_Root As String = "\Upload\FCSExper"
    Private Status As String

    ' dgp rev 6/21/07 Evaluate the Selected Path
    Public Sub Evaluate_Path(ByVal path As String)

        ' create an experiment, then assign the depot location
        mLocalData = Nothing
        mLocalData = New FCSRun(path)
        '        objUploadRun.Depot_Root = Depot_Root

        If (mLocalData.Valid_Exper) Then
            ' dgp rev 8/6/08 cancel any run instance
            '            objUploadRun = Nothing
            ' dgp rev 8/6/08 assign list of valid users
            ' dgp rev 8/6/08 set the server root for experiment uploads
            ' dgp rev 8/6/08 Assign a user to the experiment, if present
            '            objUploadRun.NCIUser = PCUser
            ' dgp rev 8/6/08 Check the current stage of the experiment
            mCurType = FcsUploadTypes.FCSType.Experiment
            Log_Exper()
        Else
            ' dgp rev 8/6/08 Only one instance, experiment or run
            'objUploadRun = Nothing
            'objUploadRun = New FCS_Classes.FCSRun(path)
            '            Users = objUploadRun.Users

            If (mLocalData.Valid_Run) Then
                '                mForceUser = objUploadRun.Users.Count > 0
                CacheData()
                mCacheRun = New FCSRun(CacheDataPath)
                mCacheRun.CreateRealList()
                If (CacheUserExists) Then NCIUser = CacheUser
                '                AppendLog(Status)
                ' Option 2 Add the event with the handler address
                AddHandler mCacheRun.evtRepeat, AddressOf AppendLog
                mCurType = FcsUploadTypes.FCSType.Run
                mUniqueName = mCacheRun.Unique_Prefix
                AssignedData = mUniqueName
                AppendLog("Valid Run")
                AppendLog(CStr(mCacheRun.FCS_cnt) + " FCS files")
                AppendLog(mUniqueName)
            Else
                mCurType = FcsUploadTypes.FCSType.Invalid
                AppendLog("Invalid Path")
            End If
        End If

        '        If (mForceUser) Then If (lstNCIUsers.Items.Contains(Users.Item(0))) Then lstNCIUsers.SelectedIndex = lstNCIUsers.Items.IndexOf(Users.Item(0))

    End Sub

    Private Shared mCacheRun As FCS_Classes.FCSRun
    Public Shared ReadOnly Property CacheRun As FCSRun
        Get
            Return mCacheRun
        End Get
    End Property


    Private Shared mLocalData As FCS_Classes.FCSRun
    Public Shared ReadOnly Property LocalData As FCSRun
        Get
            Return mLocalData
        End Get
    End Property

    Private Shared mCacheFlag As Boolean = True
    Public Shared ReadOnly Property CacheFlag As Boolean
        Get
            Return mCacheFlag
        End Get
    End Property

    Public Event CacheDataFileEvent(idx As Integer, total As Integer)
    Public Event CacheDataDoneEvent(total As Integer)
    ' dgp rev 10/06/09 
    Private Function CacheOriginalData() As Boolean

        CacheOriginalData = False
        If (Utility.Create_Tree(CacheRoot)) Then
            Dim item
            Dim tot = System.IO.Directory.GetFiles(mLocalData.Orig_Path).Length
            Try
                Dim cnt = 0
                For Each item In System.IO.Directory.GetFiles(mLocalData.Orig_Path)
                    cnt += 1
                    RaiseEvent CacheDataFileEvent(cnt, tot)
                    System.IO.File.Copy(item, System.IO.Path.Combine(CacheDataPath, System.IO.Path.GetFileName(item)))
                Next
                CacheOriginalData = True
            Catch ex As Exception
            End Try
            RaiseEvent CacheDataDoneEvent(tot)
        End If
        Return CacheOriginalData

    End Function

    ' dgp rev 10/06/09 
    Private Function MoveCache() As Boolean

        Dim item
        Try
            For Each item In System.IO.Directory.GetFiles(CacheRoot)
                System.IO.File.Move(item, System.IO.Path.Combine(CacheUserPath, System.IO.Path.GetFileName(item)))
            Next
            mCacheRun = Nothing
            mCacheRun = New FCSRun(CacheUserPath)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Private Function RenameUser(ByVal user) As Boolean

        If user = CacheUser Then Return True
        Try
            System.IO.Directory.Move(CacheUserPath, System.IO.Path.Combine(CacheRoot, user))
            mCacheRun = Nothing
            mCacheRun = New FCSRun(CacheUserPath)
        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function

    ' dgp rev 10/06/09 
    Public ReadOnly Property CacheUser()
        Get
            If (Not CacheUserExists) Then Return ""
            Return System.IO.Path.GetFileNameWithoutExtension(System.IO.Directory.GetDirectories(CacheRoot)(0))
        End Get
    End Property

    ' dgp rev 6/14/2013
    Public Function VerifyTransfer() As Boolean

        VerifyTransfer = False
        If (Not System.IO.Directory.Exists(UploadTargetPath)) Then Exit Function

        Return ChecksumRun.CompareRuns(New FCSRun(Me.CacheUserPath), New FCSRun(Me.UploadTargetPath))

    End Function

    ' dgp rev 6/14/2013
    Public Function VerifyBackup() As Boolean

        VerifyBackup = False
        If (Not System.IO.Directory.Exists(Backup_Path)) Then Exit Function

        Return ChecksumRun.CompareRuns(New FCSRun(Me.CacheUserPath), New FCSRun(Me.Backup_Path))

    End Function
    ' dgp rev 10/06/09 
    Private Function CreateUser(ByVal user) As Boolean

        If (CacheUserExists) Then
            If (user = CacheUser) Then Return True
            RenameUser(user)
        Else
            Return Utility.Create_Tree(System.IO.Path.Combine(CacheRoot, user))
        End If

    End Function

    ' dgp rev 10/06/09 
    Private Function AssignUser(ByVal user) As Boolean

        If (CreateUser(user)) Then
            MoveCache()
        End If

    End Function

    Private Shared mLogInfo As String
    Public Shared ReadOnly Property LogInfo
        Get
            Return mLogInfo
        End Get
    End Property

    Public Good_Backup As Int16
    Public Good_Upload As Int16
    Public Backup_Alias As String
    Public Total_Attempts As Int16

    Private mBackupPath = Nothing
    Public ReadOnly Property Backup_Path As String
        Get
            If mBackupPath Is Nothing Then
                mBackupPath = String.Format("\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\")
                mBackupPath = System.IO.Path.Combine(mBackupPath, AssignedUser)
                mBackupPath = System.IO.Path.Combine(mBackupPath, Full_Name)
            End If
            Return mBackupPath
        End Get
    End Property

    ' dgp rev 10/12/07 Backup FCS Data
    Public Sub BackupFCSData()

        Good_Backup = 0
        Backup_Alias = Backup_Path.Replace("\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99", "I:")

        Dim SrcFil
        Dim DestFil As String

        If (CacheDataExists()) Then
            Total_Attempts = System.IO.Directory.GetFiles(CacheUserPath).Length
            Utility.Create_Tree(Backup_Path)

            RaiseEvent UploadEventHandler("Backup...")

            Dim tot = System.IO.Directory.GetFiles(CacheUserPath).Length
            Dim idx = 0
            For Each SrcFil In System.IO.Directory.GetFiles(CacheUserPath)
                Try
                    idx += 1
                    RaiseEvent UploadEventHandler(System.IO.Path.GetFileName(SrcFil))
                    RaiseEvent BackupProgressEvent(idx, tot)
                    DestFil = System.IO.Path.Combine(Backup_Path, System.IO.Path.GetFileName(SrcFil))
                    System.IO.File.Copy(SrcFil, DestFil, True)
                    If System.IO.File.Exists(DestFil) Then Good_Backup = Good_Backup + 1
                Catch ex As Exception

                End Try
            Next
        End If

    End Sub

    Private mBackupErrorFlag As Boolean
    Private mBackupErrorCount As Int16

    Private Sub ResetBackupErrors()

        mBackupErrorFlag = False
        mBackupErrorCount = 0

    End Sub
    Private Sub IncrementBackupErrors()

        mBackupErrorFlag = True
        mBackupErrorCount += 1

    End Sub

    Public ReadOnly Property BackupErrorFlag As Boolean
        Get
            Return mBackupErrorFlag
        End Get
    End Property


    ' dgp rev 10/12/07 Backup FCS Data
    Public Sub BadBackup()

        Good_Backup = 0
        Backup_Alias = Backup_Path.Replace("\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99", "I:")

        Dim SrcFil
        Dim DestFil As String

        Dim cnt = 0

        ResetBackupErrors()
        If (CacheDataExists()) Then
            Total_Attempts = System.IO.Directory.GetFiles(CacheUserPath).Length
            Utility.Create_Tree(Backup_Path)

            RaiseEvent UploadEventHandler("Backup...")
            For Each SrcFil In System.IO.Directory.GetFiles(CacheUserPath)
                Try
                    RaiseEvent UploadEventHandler(System.IO.Path.GetFileName(SrcFil))
                    DestFil = System.IO.Path.Combine(Backup_Path, System.IO.Path.GetFileName(SrcFil))
                    If cnt = 5 Then Throw IOException()
                    System.IO.File.Copy(SrcFil, DestFil, True)
                    cnt += 1
                    If System.IO.File.Exists(DestFil) Then Good_Backup = Good_Backup + 1
                Catch ex As Exception
                    IncrementBackupErrors()
                    Exit For
                End Try
            Next
        End If

    End Sub

    ' dgp rev 3/11/09 Remove CurRun, perhaps a valid backup must be confirmed
    Public Function Remove_Original() As Boolean

        ' dgp rev 7/29/08 in order to create the CurCache we need a valid experiment
        ' and a valid root
        Remove_Original = False
        If (CacheValidate(NCIUser)) Then
            Try
                Utility.DeleteTree(OrigPath)
                Remove_Original = True
            Catch ex As Exception
            End Try
        End If

    End Function

    Public Enum StageError
        Invalid = -1
        Mismatch = -2
        CacheError = -3
        [Nothing] = 0
    End Enum

    ' dgp rev 10/2/09 
    Public Function CurStage() As FcsUploadTypes.Stage

        If (Not CacheRootExists) Then Return FcsUploadTypes.Stage.Nothing
        If (CacheUserExists) Then
            If (CacheDataExists) Then Return FcsUploadTypes.Stage.Ready
            Return FcsUploadTypes.Stage.UserOnly
        Else
            If (CacheDataExists) Then Return FcsUploadTypes.Stage.DataOnly
            Return FcsUploadTypes.Stage.Nothing
        End If

    End Function

    ' dgp rev 6/1/09 Folder contains only FCS files
    Private Function AllFCSSub(ByVal path) As Boolean

        AllFCSSub = False
        Dim item
        Dim objFCS As FCS_File
        If System.IO.Directory.Exists(path) Then
            For Each item In System.IO.Directory.GetFiles(path)
                objFCS = New FCS_File(item)
                If (Not objFCS.Valid) Then Exit Function
            Next
            AllFCSSub = True
        End If

    End Function

    Private mStatus As String
    ' dgp rev 6/26/07 Change the Experiment Location
    ' move the selected experiment into a local cache in the flowroot depot
    ' then add a checksum for validatio
    Private Function CacheValidate(ByVal user As String) As Boolean

        CacheValidate = False
        mStatus = "Directory Failure"

        If (CacheDataExists) Then
            If (AllFCSSub(CacheDataPath)) Then Return True
        End If

    End Function

    ' dgp rev 10/06/09 
    Public Function ClearCache()

        Try
            Utility.DeleteTree(CacheRoot)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Public Function ClearTransfer()

        Try
            Utility.DeleteTree(UploadTargetPath)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Public Function ClearBackup()

        Try
            Utility.DeleteTree(Backup_Path)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Private Function ReplaceUserData()

        Try
            Dim item
            For Each item In System.IO.Directory.GetFiles(System.IO.Path.Combine(CacheRoot, CacheUser))
                System.IO.File.Delete(item)
            Next
            For Each item In System.IO.Directory.GetFiles(OrigPath)
                System.IO.File.Copy(item, System.IO.Path.Combine(CacheUserPath, System.IO.Path.GetFileName(item)))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    ' dgp rev 10/06/09 
    Public Sub CacheData()

        Select Case CheckState()
            Case FcsUploadTypes.WorkingState.Nothing
                CacheOriginalData()
            Case FcsUploadTypes.WorkingState.User
                CacheOriginalData()
                AssignUser(CacheUser)
            Case FcsUploadTypes.WorkingState.Data
                ClearCache()
                CacheOriginalData()
            Case FcsUploadTypes.WorkingState.Both
                ReplaceUserData()
        End Select

    End Sub

    ' dgp rev 10/16/08
    Public ReadOnly Property Successful_Upload() As Boolean
        Get
            Return (TransferCount = SuccessfulCount)
        End Get
    End Property

    ' dpg rev 10/16/08 check the upload status and if successful, clear cache
    Public Function CheckNClear() As Boolean

        ClearCache()

        Return (Successful_Upload)

    End Function

    ' dgp rev 10/06/09 
    Public Sub ProcessNewUser(ByVal user)

        Select Case CheckState()
            Case FcsUploadTypes.WorkingState.Nothing
                CreateUser(user)
            Case FcsUploadTypes.WorkingState.User
                RenameUser(user)
            Case FcsUploadTypes.WorkingState.Data
                AssignUser(user)
            Case FcsUploadTypes.WorkingState.Both
                RenameUser(user)
        End Select

    End Sub

    Private mCurType As FcsUploadTypes.FCSType
    Public ReadOnly Property CurType As FcsUploadTypes.FCSType
        Get
            Return mCurType
        End Get
    End Property

    ' dgp rev 8/1/08
    Public Function Store_Away() As Boolean

        Select Case CurType
            Case FcsUploadTypes.FCSType.Experiment
                If (CurStage() = FcsUploadTypes.Stage.Uploaded) Then
                    Store_Away = Store_Exper()
                    mStoredFlag = Store_Away
                    If (Remove_Original()) Then

                    End If
                End If
            Case FcsUploadTypes.FCSType.Run
                If (CurStage() = FcsUploadTypes.Stage.Uploaded) Then
                    Store_Away = Store_Files()
                    mStoredFlag = Store_Away
                End If
        End Select

    End Function
    ' dgp rev 6/3/09
    ' dgp rev 10/6/09 
    Private mNCIUser As String
    Public Property NCIUser() As String
        Get
            Return mNCIUser
        End Get
        Set(ByVal value As String)
            If (value Is Nothing) Then
                ClearCache()
                Exit Property
            End If
            If (mNCIUser IsNot Nothing) Then
                If (mNCIUser.ToString = value) Then Exit Property
            End If
            mNCIUser = value
            ProcessNewUser(value)
        End Set
    End Property

    ' dgp rev 7/9/07 Initial Program 
    ' check server access and find the data depot
    Public Function Init() As Boolean

        Return UploadServerOn

    End Function

    Public EmailFlag As Boolean = True


    Public BackupFlag As Boolean = True

    ' dgp rev 11/1/07 Upload run or experiment info
    Public Sub StartUpload()

        FCS_Classes.FCSUpload.objImp.ImpersonateStart() 'creates new context using token for user
        '            Add code to run as UserName here 'everything between ImpersonateStart and ImpersonateStop will be run as the impersonated user
        Me.SourcePath = Me.CacheUserPath

        Me.UpLoad()

        Select Case Me.CurType
            Case FcsUploadTypes.FCSType.Run
                ' dgp rev 10/12/07 backup to branch drive, as well as Flow Server
                If (Me.BackupFlag) Then
                    Me.BackupFCSData()
                End If

        End Select
        FCS_Classes.FCSUpload.objImp.ImpersonateStop()
        FlowServer.CloseLog()
        RaiseEvent UploadDoneEvent(0, 0)

    End Sub

    Private mRedundancyCount = 0
    Public ReadOnly Property RedundancyCount As Integer
        Get
            Return mRedundancyCount
        End Get
    End Property

    Private Function IOException() As Exception
        Throw New System.IO.IOException
    End Function

    Public Sub New()

    End Sub

End Class
