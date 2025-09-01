Public Class TrackerScanView

    Private mForm As frmTrackerScan
    Public Property Form() As frmTrackerScan
        Get
            Return mForm
        End Get
        Set(ByVal value As frmTrackerScan)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmTrackerScan(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanFcsEvent()
    Public Sub TriggerScanFcsEvent()

        RaiseEvent ScanFcsEvent()

    End Sub

    Private mResultsList As List(Of String)
    Public Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
        Set(ByVal value As List(Of String))
            mResultsList = value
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

    Private mRootList As List(Of String)
    Public Property RootList() As List(Of String)
        Get
            Return mRootList
        End Get
        Set(ByVal value As List(Of String))
            mRootList = value
        End Set
    End Property

    Private mFullList As List(Of String)
    Public Property FullList() As List(Of String)
        Get
            Return mFullList
        End Get
        Set(ByVal value As List(Of String))
            mFullList = value
        End Set
    End Property

    Private mTableList As List(Of String)
    Public Property TableList() As List(Of String)
        Get
            Return mTableList
        End Get
        Set(ByVal value As List(Of String))
            mTableList = value
        End Set
    End Property

    Private mServerRootList As List(Of String)
    Public Property ServerRootList() As List(Of String)
        Get
            Return mServerRootList
        End Get
        Set(ByVal value As List(Of String))
            mServerRootList = value
        End Set
    End Property

    Private mMissingList As List(Of String)
    Public Property MissingList() As List(Of String)
        Get
            Return mMissingList
        End Get
        Set(ByVal value As List(Of String))
            mMissingList = value
        End Set
    End Property

    Private mExperFlag As Boolean = True
    Public Property ExperFlag() As Boolean
        Get
            Return mExperFlag
        End Get
        Set(ByVal value As Boolean)
            mExperFlag = value
        End Set
    End Property

    Public Event RetrieveInfoEvent()

    Public Sub TriggerRetrieveInfoEvent()

        RaiseEvent RetrieveInfoEvent()

    End Sub

    Public Event RetrieveLocationEvent()
    Public Sub TriggerRetrieveExperLocationEvent()

        RaiseEvent RetrieveLocationEvent()

    End Sub

    Public Event InsertPathEvent()
    Public Sub TriggerInsertPathEvent()

        RaiseEvent InsertPathEvent()

    End Sub

    Public Event VerifyInfoEvent()
    Public Sub TriggerVerifyInfoEvent()

        RaiseEvent VerifyInfoEvent()

    End Sub

    Public Event CheckPathEvent()
    Public Sub TriggerCheckPathEvent()

        RaiseEvent CheckPathEvent()

    End Sub

    Public Event ProcessPathEvent()
    Public Sub TriggerProcessPathEvent()

        RaiseEvent ProcessPathEvent()

    End Sub

    Public Event InsertAllPathsEvent()
    Public Sub TriggerInsertAllPathsEvent()

        RaiseEvent InsertAllPathsEvent()

    End Sub

    Public Event IsilonCheckArchiveEvent()
    Public Sub TriggerCheckIsilonArchiveEvent()

        RaiseEvent IsilonCheckArchiveEvent()

    End Sub

    Public Event IsilonArchiveEvent()
    Public Sub TriggerIsilonArchiveEvent()

        RaiseEvent IsilonArchiveEvent()

    End Sub

    Public Event RootChangeFlagEvent()
    Public Sub TriggerRootChangeFlagEvent()

        RaiseEvent RootChangeFlagEvent()

    End Sub

    Public Event IsilonMissingFlagEvent()
    Public Sub TriggerIsilonMissingFlagEvent()

        RaiseEvent IsilonMissingFlagEvent()

    End Sub

    Private mDisableFlag As Boolean = True
    Public Property DisableFlag() As Boolean
        Get
            Return mDisableFlag
        End Get
        Set(ByVal value As Boolean)
            mDisableFlag = value
        End Set
    End Property

    Private mMissingFlag As Boolean = False
    Public Property MissingFlag() As Boolean
        Get
            Return mMissingFlag
        End Get
        Set(ByVal value As Boolean)
            mMissingFlag = value
        End Set
    End Property

    Private mCurrentServerRoot As String
    Public Property CurrentServerRoot() As String
        Get
            Return mCurrentServerRoot
        End Get
        Set(ByVal value As String)
            mCurrentServerRoot = value
        End Set
    End Property

    Private mScanAllRootsFlag As Boolean = False
    Public Property ScanAllRootsFlag() As Boolean
        Get
            Return mScanAllRootsFlag
        End Get
        Set(ByVal value As Boolean)
            mScanAllRootsFlag = value
        End Set
    End Property

    Private mDBInsertFlag As Boolean = False
    Public Property DBInsertFlag() As Boolean
        Get
            Return mDBInsertFlag
        End Get
        Set(ByVal value As Boolean)
            mDBInsertFlag = value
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

    Private mPathFound As Boolean
    Public Property PathFound() As Boolean
        Get
            Return mPathFound
        End Get
        Set(ByVal value As Boolean)
            mPathFound = value
        End Set
    End Property

    Private mIsilonPathFound As Boolean
    Public Property IsilonPathFound() As Boolean
        Get
            Return mIsilonPathFound
        End Get
        Set(ByVal value As Boolean)
            mIsilonPathFound = value
        End Set
    End Property

    Private mCurrentChecksum As String
    Public Property CurrentChecksum() As String
        Get
            Return mCurrentChecksum
        End Get
        Set(ByVal value As String)
            mCurrentChecksum = value
        End Set
    End Property

    Private mMissingCount As Integer
    Public Property MissingCount() As Integer
        Get
            Return mMissingCount
        End Get
        Set(ByVal value As Integer)
            mMissingCount = value
        End Set
    End Property

    Private mMaxProgress As Integer
    Public Property MaxProgress() As Integer
        Get
            Return mMaxProgress
        End Get
        Set(ByVal value As Integer)
            mMaxProgress = value
        End Set
    End Property

    Private mRunningProgress As Integer
    Public Property RunningProgress() As Integer
        Get
            Return mRunningProgress
        End Get
        Set(ByVal value As Integer)
            mRunningProgress = value
        End Set
    End Property

    Private mCurrentTable As String
    Public Property CurrentTable() As String
        Get
            Return mCurrentTable
        End Get
        Set(ByVal value As String)
            mCurrentTable = value
        End Set
    End Property

    Private mDeepScanFlag As Boolean = False
    Public Property DeepScanFlag() As Boolean
        Get
            Return mDeepScanFlag
        End Get
        Set(ByVal value As Boolean)
            mDeepScanFlag = value
        End Set
    End Property


    Public Event UserRecordEvent()
    Public Sub TriggerUserRecordEvent()

        RaiseEvent UserRecordEvent()

    End Sub

    Public Event ScanReservedEvent()
    Public Sub TriggerScanReservedEvent()

        RaiseEvent ScanReservedEvent()

    End Sub

    Public Event AbortScanEvent()
    Public Sub TriggerAbortScanEvent()

        RaiseEvent AbortScanEvent()

    End Sub

    Public Event DBCompareEvent()
    Public Sub TriggerDBCompareEvent()

        RaiseEvent DBCompareEvent()

    End Sub

    Public Event InsertUserInfoEvent()
    Public Sub TriggerInsertUserInfoEvent()

        RaiseEvent InsertUserInfoEvent()

    End Sub

End Class
