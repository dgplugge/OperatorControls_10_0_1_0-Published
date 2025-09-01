Public Class IsilonTestView

    Private mForm As frmIsilonTest
    Public Property Form() As frmIsilonTest
        Get
            Return mForm
        End Get
        Set(ByVal value As frmIsilonTest)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmIsilonTest(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanEvent()
    Public Sub TriggerScanEvent()

        RaiseEvent ScanEvent()

    End Sub

    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Private mExperimentList As List(Of String)
    Public Property ExperimentList() As List(Of String)
        Get
            Return mExperimentList
        End Get
        Set(ByVal value As List(Of String))
            mExperimentList = value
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

    Private mMissingList As List(Of String)
    Public Property MissingList() As List(Of String)
        Get
            Return mMissingList
        End Get
        Set(ByVal value As List(Of String))
            mMissingList = value
        End Set
    End Property

    Public Event RetrieveDivaExperInfoEvent()

    Public Sub TriggerRetrieveDivaExperInfoEvent()

        RaiseEvent RetrieveDivaExperInfoEvent()

    End Sub

    Public Event RetrieveDivaExperLocationEvent()
    Public Sub TriggerRetrieveDivaExperLocationEvent()

        RaiseEvent RetrieveDivaExperLocationEvent()

    End Sub

    Public Event InsertPathEvent()
    Public Sub TriggerInsertPathEvent()

        RaiseEvent InsertPathEvent()

    End Sub

    Public Event VerifyDivaInfoEvent()
    Public Sub TriggerVerifyDivaInfoEvent()

        RaiseEvent VerifyDivaInfoEvent()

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

End Class
