Imports FcsTypeLibrary

Public Class UploadView

    Private mForm As frmUpload
    Public Property Form() As frmUpload
        Get
            Return mForm
        End Get
        Set(ByVal value As frmUpload)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmUpload(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mReserveList As List(Of String)
    Public Property ReserveList() As List(Of String)
        Get
            Return mReserveList
        End Get
        Set(ByVal value As List(Of String))
            mReserveList = value
        End Set
    End Property

    Private mTodaysRuns As List(Of String)
    Public Property TodaysRuns() As List(Of String)
        Get
            Return mTodaysRuns
        End Get
        Set(ByVal value As List(Of String))
            mTodaysRuns = value
        End Set
    End Property

    Public Event FcsScanEvent()
    Public Sub TriggerFcsScanEvent()

        RaiseEvent FcsScanEvent()

    End Sub

    Public Event NewDataEvent()
    Public Sub TriggerNewDataEvent()

        RaiseEvent NewDataEvent()

    End Sub

    Public Event ReserveSelectEvent()
    Public Sub TriggerReserveSelectEvent()

        RaiseEvent ReserveSelectEvent()

    End Sub

    Public Event RootChangeEvent()
    Public Sub TriggerRootChangeEvent()

        RaiseEvent RootChangeEvent()

    End Sub

    Public Event RescanRunsEvent()
    Public Sub TriggerRescanRunsEvent()

        RaiseEvent RescanRunsEvent()

    End Sub

    '    Private mFlowLabMembershipList As ArrayList
    '    Public Property FlowLabMembershipList() As ArrayList
    '        Get
    '            Return mFlowLabMembershipList
    '        End Get
    '        Set(ByVal value As ArrayList)
    '            mFlowLabMembershipList = value
    '        End Set
    '    End Property

    Private mReservedIndex As Integer
    Public Property ReservedIndex() As Integer
        Get
            Return mReservedIndex
        End Get
        Set(ByVal value As Integer)
            mReservedIndex = value
        End Set
    End Property

    Private mReservedItem As String
    Public Property ReservedItem() As String
        Get
            Return mReservedItem
        End Get
        Set(ByVal value As String)
            mReservedItem = value
        End Set
    End Property

    Private mWaitingFlag As Boolean = False
    Public Property WaitingFlag() As Boolean
        Get
            Return mWaitingFlag
        End Get
        Set(ByVal value As Boolean)
            mWaitingFlag = value
        End Set
    End Property

    Private mNewDataPath As String
    Public Property NewDataPath() As String
        Get
            Return mNewDataPath
        End Get
        Set(ByVal value As String)
            mNewDataPath = value
        End Set
    End Property


    Private mFullPathList As ArrayList
    Public Property FullPathList() As ArrayList
        Get
            Return mFullPathList
        End Get
        Set(ByVal value As ArrayList)
            mFullPathList = value
        End Set
    End Property

    Private mFcsRoot As String
    Public Property FcsRoot() As String
        Get
            Return mFcsRoot
        End Get
        Set(ByVal value As String)
            mFcsRoot = value
        End Set
    End Property

    Private mCurrentPath As String
    Public Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

    Private mCurrentIndex As Integer
    Public Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private mCurrentTotal As Integer
    Public Property CurrentTotal() As Integer
        Get
            Return mCurrentTotal
        End Get
        Set(ByVal value As Integer)
            mCurrentTotal = value
        End Set
    End Property

    Private mAdminFlag As Boolean = False
    Public Property AdminFlag() As Boolean
        Get
            Return mAdminFlag
        End Get
        Set(ByVal value As Boolean)
            mAdminFlag = value
        End Set
    End Property

    Private mTitle As String
    Public Property Title() As String
        Get
            Return mTitle
        End Get
        Set(ByVal value As String)
            mTitle = value
        End Set
    End Property

    Private mProtocolFlag As Boolean = False
    Public Property ProtocolFlag() As Boolean
        Get
            Return mProtocolFlag
        End Get
        Set(ByVal value As Boolean)
            mProtocolFlag = value
        End Set
    End Property

    Private mReserveListFlag As Boolean
    Public Property ReserveListFlag() As Boolean
        Get
            Return mReserveListFlag
        End Get
        Set(ByVal value As Boolean)
            mReserveListFlag = value
        End Set
    End Property

    Private mEmailFlag As Boolean
    Public Property EmailFlag() As Boolean
        Get
            Return mEmailFlag
        End Get
        Set(ByVal value As Boolean)
            mEmailFlag = value
        End Set
    End Property

    Private mBackupFlag As String
    Public Property BackupFlag() As String
        Get
            Return mBackupFlag
        End Get
        Set(ByVal value As String)
            mBackupFlag = value
        End Set
    End Property

    Private mFlowUserPresistentList As List(Of String)
    Public Property FlowUserPresistentList() As List(Of String)
        Get
            Return mFlowUserPresistentList
        End Get
        Set(ByVal value As List(Of String))
            mFlowUserPresistentList = value
        End Set
    End Property


    Private mNewFile As String
    Public Property NewFile() As String
        Get
            Return mNewFile
        End Get
        Set(ByVal value As String)
            mNewFile = value
        End Set
    End Property

    Public Event ClearRunEvent()
    Public Sub TriggerClearRunEvent()

        RaiseEvent ClearRunEvent()

    End Sub

    Public Event NoUserEvent()
    Public Sub TriggerNoUserEvent()

        RaiseEvent NoUserEvent()

    End Sub

    Public Event NewUserEvent()
    Public Sub TriggerNewUserEvent()

        RaiseEvent NewUserEvent()

    End Sub

    Private mCurrentuser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentuser
        End Get
        Set(ByVal value As String)
            mCurrentuser = value
        End Set
    End Property

    Private mServerStatus As String
    Public Property ServerStatus() As String
        Get
            Return mServerStatus
        End Get
        Set(ByVal value As String)
            mServerStatus = value
        End Set
    End Property

    Private mClearFlag As Boolean = False
    Public Property ClearFlag() As Boolean
        Get
            Return mClearFlag
        End Get
        Set(ByVal value As Boolean)
            mClearFlag = value
        End Set
    End Property

    Private mFormFCSRun = Nothing
    Public Property FormFCSRun() As String
        Get
            Return mFormFCSRun
        End Get
        Set(ByVal value As String)
            mFormFCSRun = value
        End Set
    End Property

    Private mValid_Run As Boolean = False
    Public Property Valid_Run() As Boolean
        Get
            Return mValid_Run
        End Get
        Set(ByVal value As Boolean)
            mValid_Run = value
        End Set
    End Property

    Private mUnique_Prefix As String = ""
    Public Property Unique_Prefix() As String
        Get
            Return mUnique_Prefix
        End Get
        Set(ByVal value As String)
            mUnique_Prefix = value
        End Set
    End Property

    Private mValid_User As Boolean = False
    Public Property Valid_User() As Boolean
        Get
            Return mValid_User
        End Get
        Set(ByVal value As Boolean)
            mValid_User = value
        End Set
    End Property

    Public Event RenameEvent()
    Public Sub TriggerRenameEvent()

        RaiseEvent RenameEvent()

    End Sub

    Private mMergedFlag As Boolean
    Public Property MergedFlag() As Boolean
        Get
            Return mMergedFlag
        End Get
        Set(ByVal value As Boolean)
            mMergedFlag = value
        End Set
    End Property

    Public Event ChecksumEvent()
    Public Sub TriggerChecksumEvent()

        RaiseEvent ChecksumEvent()

    End Sub

    Public Event StoreEvent()
    Public Sub TriggerStoreEvent()

        RaiseEvent StoreEvent()

    End Sub

    Public Event ProtocolEvent()
    Public Sub TriggerProtocolEvent()

        RaiseEvent ProtocolEvent()

    End Sub

    Public Event WatchEvent()
    Public Sub TriggerWatcherEvent()

        RaiseEvent WatchEvent()

    End Sub

    Public Event OpenTransferFormEvent()
    Public Sub TriggerOpenTransferFormEvent()

        RaiseEvent OpenTransferFormEvent()

    End Sub

    Private mHandlersNeededFlag As Boolean = True
    Public Property HandlersNeededFlag() As Boolean
        Get
            Return mHandlersNeededFlag
        End Get
        Set(ByVal value As Boolean)
            mHandlersNeededFlag = value
        End Set
    End Property

    Public Event RemoveUploadEvent()
    Friend Sub TriggerRemoveUploadEvent()

        RaiseEvent RemoveUploadEvent()

    End Sub

    Private mPrev_Path As String
    Public Property Prev_Path() As String
        Get
            Return mPrev_Path
        End Get
        Set(ByVal value As String)
            mPrev_Path = value
        End Set
    End Property

    Private mProtocolName = Nothing
    Public Property ProtocolName() As String
        Get
            Return mProtocolName
        End Get
        Set(ByVal value As String)
            mProtocolName = value
        End Set
    End Property

    Public Event ManagementEvent()
    Public Sub TriggerManagementEvent()

        RaiseEvent ManagementEvent()

    End Sub

    Public Event ReportEvent()
    Public Sub TriggerReportEvent()

        RaiseEvent ReportEvent()

    End Sub

    Private mSuccessfulColor As System.Drawing.Color = Color.GreenYellow
    Public Property SuccessfulColor() As System.Drawing.Color
        Get
            Return mSuccessfulColor
        End Get
        Set(ByVal value As System.Drawing.Color)
            mSuccessfulColor = value
        End Set
    End Property

    Private mWaitingColor As System.Drawing.Color = Color.Gold
    Public Property WaitingColor() As System.Drawing.Color
        Get
            Return mWaitingColor
        End Get
        Set(ByVal value As System.Drawing.Color)
            mWaitingColor = value
        End Set
    End Property

    Private mCacheUserExists As Boolean
    Public Property CacheUserExists() As Boolean
        Get
            Return mCacheUserExists
        End Get
        Set(ByVal value As Boolean)
            mCacheUserExists = value
        End Set
    End Property

    Private mCacheUser As String
    Public Property CacheUser() As String
        Get
            Return mCacheUser
        End Get
        Set(ByVal value As String)
            mCacheUser = value
        End Set
    End Property

    Private mUserSetFlag As Boolean
    Public Property UserSetFlag() As Boolean
        Get
            Return mUserSetFlag
        End Get
        Set(ByVal value As Boolean)
            mUserSetFlag = value
        End Set
    End Property

    Private mAssignedUser As String
    Public Property AssignedUser() As String
        Get
            Return mAssignedUser
        End Get
        Set(ByVal value As String)
            mAssignedUser = value
        End Set
    End Property

    Private mRunSetFlag As Boolean = False
    Public Property RunSetFlag() As Boolean
        Get
            Return mRunSetFlag
        End Get
        Set(ByVal value As Boolean)
            mRunSetFlag = value
        End Set
    End Property

    Private mCacheRootExists As Boolean
    Public Property CacheRootExists() As Boolean
        Get
            Return mCacheRootExists
        End Get
        Set(ByVal value As Boolean)
            mCacheRootExists = value
        End Set
    End Property

    Private mIsReady As Boolean
    Public Property IsReady() As Boolean
        Get
            Return mIsReady
        End Get
        Set(ByVal value As Boolean)
            mIsReady = value
        End Set
    End Property

    Private mCurStage As FcsUploadTypes.Stage
    Public Property CurStage() As FcsUploadTypes.Stage
        Get
            Return mCurStage
        End Get
        Set(ByVal value As FcsUploadTypes.Stage)
            mCurStage = value
        End Set
    End Property

    Private mStageColor As System.Drawing.Color
    Public Property StageColor() As System.Drawing.Color
        Get
            Return mStageColor
        End Get
        Set(ByVal value As System.Drawing.Color)
            mStageColor = value
        End Set
    End Property

    Private mCurType As FcsUploadTypes.FCSType
    Public Property CurType() As FcsUploadTypes.FCSType
        Get
            Return mCurType
        End Get
        Set(ByVal value As FcsUploadTypes.FCSType)
            mCurType = value
        End Set
    End Property

    Private mAssignedRun As String
    Public Property AssignedRun() As String
        Get
            Return mAssignedRun
        End Get
        Set(ByVal value As String)
            mAssignedRun = value
        End Set
    End Property

    Private mUploadServerOn As Boolean
    Public Property UploadServerOn() As Boolean
        Get
            Return mUploadServerOn
        End Get
        Set(ByVal value As Boolean)
            mUploadServerOn = value
        End Set
    End Property

    Private mFcsUploadServer As String
    Public Property FcsUploadServer() As String
        Get
            Return mFcsUploadServer
        End Get
        Set(ByVal value As String)
            mFcsUploadServer = value
        End Set
    End Property

    Private mCurrentUploadPath As String
    Public Property CurrentUploadPath() As String
        Get
            Return mCurrentUploadPath
        End Get
        Set(ByVal value As String)
            mCurrentUploadPath = value
        End Set
    End Property

    Public Event SynchRunsEvent()
    Friend Sub TriggerSynchRunsEvent()

        RaiseEvent SynchRunsEvent()

    End Sub

    Public Property IsUploaded As Boolean = False

End Class
