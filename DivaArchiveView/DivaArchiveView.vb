Public Class DivaArchiveView

    Private mForm As frmDivaArchive
    Public Property Form() As frmDivaArchive
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDivaArchive)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDivaArchive(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mFreeRatio As Double
    Public Property FreeRatio() As Double
        Get
            Return mFreeRatio
        End Get
        Set(ByVal value As Double)
            mFreeRatio = value
        End Set
    End Property

    Private mSuccessful As Boolean = False
    Public Property Successful As Boolean
        Get
            Return mSuccessful
        End Get
        Set(value As Boolean)
            mSuccessful = value
        End Set
    End Property

    Private mGetTotalSpace As String
    Public Property GetTotalSpace() As String
        Get
            Return mGetTotalSpace
        End Get
        Set(ByVal value As String)
            mGetTotalSpace = value
        End Set
    End Property

    Private mGetFreeSpace As String
    Public Property GetFreeSpace() As String
        Get
            Return mGetFreeSpace
        End Get
        Set(ByVal value As String)
            mGetFreeSpace = value
        End Set
    End Property

    Private mUniqueName As String
    Public Property UniqueName() As String
        Get
            Return mUniqueName
        End Get
        Set(ByVal value As String)
            mUniqueName = value
        End Set
    End Property

    Private mValidExperiment As Boolean
    Public Property ValidExperiment() As Boolean
        Get
            Return mValidExperiment
        End Get
        Set(ByVal value As Boolean)
            mValidExperiment = value
        End Set
    End Property


    Private mTransferErrorCount As Integer = 0
    Public Property TransferErrorCount() As Integer
        Get
            Return mTransferErrorCount
        End Get
        Set(ByVal value As Integer)
            mTransferErrorCount = value
        End Set
    End Property

    Private mTransferMax As Integer
    Public Property TransferMax() As Integer
        Get
            Return mTransferMax
        End Get
        Set(ByVal value As Integer)
            mTransferMax = value
        End Set
    End Property

    Private mTransferCount As Integer = 0
    Public Property TransferCount() As Integer
        Get
            Return mTransferCount
        End Get
        Set(ByVal value As Integer)
            mTransferCount = value
        End Set
    End Property

    Private mFormApplicationName As String
    Public Property FormApplicationName() As String
        Get
            Return mFormApplicationName
        End Get
        Set(ByVal value As String)
            mFormApplicationName = value
        End Set
    End Property

    Private mAssemblyVersion As String
    Public Property AssemblyVersion() As String
        Get
            Return mAssemblyVersion
        End Get
        Set(ByVal value As String)
            mAssemblyVersion = value
        End Set
    End Property

    Private mArchiveAllFlag As Boolean
    Public Property ArchiveAllFlag() As Boolean
        Get
            Return mArchiveAllFlag
        End Get
        Set(ByVal value As Boolean)
            mArchiveAllFlag = value
        End Set
    End Property

    Private mFlowLabUsers As ArrayList
    Public Property FlowLabUsers() As ArrayList
        Get
            Return mFlowLabUsers
        End Get
        Set(ByVal value As ArrayList)
            mFlowLabUsers = value
        End Set
    End Property

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Public Event DivaDVDEvent()
    Public Sub TriggerDivaDVDEvent()

        RaiseEvent DivaDVDEvent()

    End Sub

    Private mBusyFlag As Boolean
    Public Property BusyFlag() As Boolean
        Get
            Return mBusyFlag
        End Get
        Set(ByVal value As Boolean)
            mBusyFlag = value
        End Set
    End Property

    Private mArchiveLog As ArrayList
    Public Property ArchiveLog() As ArrayList
        Get
            Return mArchiveLog
        End Get
        Set(ByVal value As ArrayList)
            mArchiveLog = value
        End Set
    End Property

    Private mCurFilterIndex As Integer = 0
    Public Property CurFilterIndex() As Integer
        Get
            Return mCurFilterIndex
        End Get
        Set(ByVal value As Integer)
            mCurFilterIndex = value
        End Set
    End Property

    Private mCurrentExperIndex As Integer = -1
    Public Property CurrentExperIndex() As Integer
        Get
            Return mCurrentExperIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentExperIndex = value
        End Set
    End Property

    Private mTopIndex As Integer = 0
    Public Property TopIndex() As Integer
        Get
            Return mTopIndex
        End Get
        Set(ByVal value As Integer)
            mTopIndex = value
        End Set
    End Property

    Public Event ScanEvent()
    Public Sub TriggerScanEvent()

        RaiseEvent ScanEvent()

    End Sub

    Public Event AssignUserEvent()
    Public Sub TriggerAssignUserEvent()

        RaiseEvent AssignUserEvent()

    End Sub

    Public Event SettingsEvent()
    Public Sub TriggerSettingsEvent()

        RaiseEvent SettingsEvent()

    End Sub

    Public Event CleanupEvent()
    Public Sub TriggerCleanupEvent()

        RaiseEvent CleanupEvent()

    End Sub

    Public Event ArchiveEvent()
    Public Sub TriggerArchiveEvent()

        RaiseEvent ArchiveEvent()

    End Sub

    Public Event ExperimentChangeEvent()
    Public Sub TriggerExperimentChangeEvent()

        RaiseEvent ExperimentChangeEvent()

    End Sub

    Public Event GotoServerEvent()
    Public Sub TriggerGotoServerEvent()

        RaiseEvent GotoServerEvent()

    End Sub

    Private mAssignUser As String
    Public Property AssignUser() As String
        Get
            Return mAssignUser
        End Get
        Set(ByVal value As String)
            mAssignUser = value
        End Set
    End Property


    Private mValidExperimentsList As ArrayList
    Public Property ValidExperiementsList() As ArrayList
        Get
            Return mValidExperimentsList
        End Get
        Set(ByVal value As ArrayList)
            mValidExperimentsList = value
        End Set
    End Property

    Private mUserAssigned As String
    Public Property UserAssigned() As String
        Get
            Return mUserAssigned
        End Get
        Set(ByVal value As String)
            mUserAssigned = value
        End Set
    End Property

    Private mEnableDays As Boolean
    Public Property EnableDays() As Boolean
        Get
            Return mEnableDays
        End Get
        Set(ByVal value As Boolean)
            mEnableDays = value
        End Set
    End Property

    Private mDaysBack As Integer = 2000
    Public Property DaysBack() As Integer
        Get
            Return mDaysBack
        End Get
        Set(ByVal value As Integer)
            mDaysBack = value
        End Set
    End Property

    Private mAllDaysFlag As Boolean = False
    Public Property AllDaysFlag() As Boolean
        Get
            Return mAllDaysFlag
        End Get
        Set(ByVal value As Boolean)
            mAllDaysFlag = value
        End Set
    End Property

    Private mUserAssignedFlag As Boolean = False
    Public Property UserAssignedFlag() As Boolean
        Get
            Return mUserAssignedFlag
        End Get
        Set(ByVal value As Boolean)
            mUserAssignedFlag = value
        End Set
    End Property


    Private mArchiveFlag As Boolean
    Public Property ArchiveFlag() As Boolean
        Get
            Return mArchiveFlag
        End Get
        Set(ByVal value As Boolean)
            mArchiveFlag = value
        End Set
    End Property


    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Private mDeleteString As String
    Public Property DeleteString() As String
        Get
            Return mDeleteString
        End Get
        Set(ByVal value As String)
            mDeleteString = value
        End Set
    End Property

    Private mOverwriteFlag As Boolean
    Public Property OverwriteFlag() As Boolean
        Get
            Return mOverwriteFlag
        End Get
        Set(ByVal value As Boolean)
            mOverwriteFlag = value
        End Set
    End Property

    Private mProtocolFlag As Boolean
    Public Property ProtocolFlag() As Boolean
        Get
            Return mProtocolFlag
        End Get
        Set(ByVal value As Boolean)
            mProtocolFlag = value
        End Set
    End Property

    Private mOverWrite As Boolean
    Public Property OverWrite() As Boolean
        Get
            Return mOverWrite
        End Get
        Set(ByVal value As Boolean)
            mOverWrite = value
        End Set
    End Property

    Public Event CloseEvent()
    Public Sub TriggerCloseEvent()

        RaiseEvent CloseEvent()

    End Sub

    Public Event RescanLocalEvent()
    Public Sub TriggerRescanLocalEvent()

        RaiseEvent RescanLocalEvent()

    End Sub

    Public Event OperatorEvent()
    Public Sub TriggerOperatorEvent()

        RaiseEvent OperatorEvent()

    End Sub

    Public Event ReListEvent()
    Public Sub TriggerReListEvent()

        RaiseEvent ReListEvent()

    End Sub

    Public Event FormCloseEvent()
    Public Sub TriggerFormCloseEvent()

        RaiseEvent FormCloseEvent()

    End Sub

    Public Event FormGotoServerEvent()
    Public Sub TriggerFormGotoServerEvent()

        RaiseEvent FormGotoServerEvent()

    End Sub

    Public Event ManagementEvent()
    Public Sub TriggerManagementEvent()

        RaiseEvent ManagementEvent()

    End Sub

    Public Event DeleteServerCopyEvent()
    Public Sub TriggerDeleteServerCopyEvent()

        RaiseEvent DeleteServerCopyEvent()

    End Sub

    Private mServerPath As String
    Public Property ServerPath() As String
        Get
            Return mServerPath
        End Get
        Set(ByVal value As String)
            mServerPath = value
        End Set
    End Property

    Private mLocalPath As String
    Public Property LocalPath() As String
        Get
            Return mLocalPath
        End Get
        Set(ByVal value As String)
            mLocalPath = value
        End Set
    End Property

    'Private mNciUserList As ArrayList = New ArrayList
    'Public Property NciUserList() As ArrayList
    '    Get
    '        Return mNciUserList
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mNciUserList = value
    '    End Set
    'End Property

    'Private mUserList As ArrayList = New ArrayList
    'Public Property UserList() As ArrayList
    '    Get
    '        Return mUserList
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mUserList = value
    '    End Set
    'End Property

    'Private mRunList As ArrayList = New ArrayList
    'Public Property RunList() As ArrayList
    '    Get
    '        Return mRunList
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mRunList = value
    '    End Set
    'End Property

    'Private mDateList As ArrayList = New ArrayList
    'Public Property DateList() As ArrayList
    '    Get
    '        Return mDateList
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mDateList = value
    '    End Set
    'End Property

    'Private mPathList As ArrayList = New ArrayList
    'Public Property PathList() As ArrayList
    '    Get
    '        Return mPathList
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mPathList = value
    '    End Set
    'End Property

    'Private mReadyFlag As ArrayList = New ArrayList
    'Public Property ReadyFlag() As ArrayList
    '    Get
    '        Return mReadyFlag
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mReadyFlag = value
    '    End Set
    'End Property

    'Private mServerFlag As ArrayList = New ArrayList
    'Public Property ServerFlag() As ArrayList
    '    Get
    '        Return mServerFlag
    '    End Get
    '    Set(ByVal value As ArrayList)
    '        mServerFlag = value
    '    End Set
    'End Property

    Private mDivaInfoList As List(Of DivaXmlModel.DivaInfo)
    Public Property DivaInfoList() As List(Of DivaXmlModel.DivaInfo)
        Get
            Return mDivaInfoList
        End Get
        Set(ByVal value As List(Of DivaXmlModel.DivaInfo))
            mDivaInfoList = value
        End Set
    End Property



    Private mLogPath As String
    Public Property LogPath() As String
        Get
            Return mLogPath
        End Get
        Set(ByVal value As String)
            mLogPath = value
        End Set
    End Property

    Private mIncludeArchivedFlag As Boolean = False
    Public Property IncludeArchivedFlag() As Boolean
        Get
            Return mIncludeArchivedFlag
        End Get
        Set(ByVal value As Boolean)
            mIncludeArchivedFlag = value
        End Set
    End Property

    Private mCurrentDivaSourceRoot As String
    Public Property CurrentDivaSourceRoot() As String
        Get
            Return mCurrentDivaSourceRoot
        End Get
        Set(ByVal value As String)
            mCurrentDivaSourceRoot = value
        End Set
    End Property

    Public Event SelectionChangeEvent()
    Public Sub TriggerSelectionChangeEvent()

        RaiseEvent SelectionChangeEvent()

    End Sub

    Public Event ModifyEvent()
    Friend Sub TriggerModifyEvent()

        RaiseEvent ModifyEvent()

    End Sub

    Private mFlowUserPresistentList As List(Of String)
    Public Property FlowUserPresistentList() As List(Of String)
        Get
            Return mFlowUserPresistentList
        End Get
        Set(ByVal value As List(Of String))
            mFlowUserPresistentList = value
        End Set
    End Property

    Private mOneOrMoreFlag As Boolean
    Public Property OneOrMoreFlag() As Boolean
        Get
            Return mOneOrMoreFlag
        End Get
        Set(ByVal value As Boolean)
            mOneOrMoreFlag = value
        End Set
    End Property

    Public Property LoopCount As Integer
    Public Property CurrentExperPath As Object
    Public Property NciXElement As XElement
    Public Property SaveFlag As Boolean
    Public Property ExperInfoDataTable As DataTable
End Class
