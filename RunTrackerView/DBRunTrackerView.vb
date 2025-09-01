Public Class DBRunTrackerView

    Private mForm As frmDBRunTracker
    Public Property Form() As frmDBRunTracker
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDBRunTracker)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDBRunTracker(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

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

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Event UserSelectEvent()
    Public Sub TriggerUserSelectEvent()

        RaiseEvent UserSelectEvent()

    End Sub

    Public Event FcsRunManagementEvent()
    Public Sub TriggerFcsRunManagementEvent()

        RaiseEvent FcsRunManagementEvent()

    End Sub

    Public Event FcsRunScanEvent()
    Public Sub TriggerFcsRunScanEvent()

        RaiseEvent FcsRunScanEvent()

    End Sub

    Public Event ScanFcsUserEvent()
    Public Sub TriggerScanFcsUserEvent()

        RaiseEvent ScanFcsUserEvent()

    End Sub

    Private mActiveRunNamesList As List(Of String)
    Public Property ActiveRunNamesList() As List(Of String)
        Get
            Return mActiveRunNamesList
        End Get
        Set(ByVal value As List(Of String))
            mActiveRunNamesList = value
        End Set
    End Property

    Private mLastRunName As String
    Public Property LastRunName() As String
        Get
            Return mLastRunName
        End Get
        Set(ByVal value As String)
            mLastRunName = value
        End Set
    End Property

    Private mLastRxxxxx As String
    Public Property LastRxxxxx() As String
        Get
            Return mLastRxxxxx
        End Get
        Set(ByVal value As String)
            mLastRxxxxx = value
        End Set
    End Property

    Private mNextRxxxxx As String
    Public Property NextRxxxxx() As String
        Get
            Return mNextRxxxxx
        End Get
        Set(ByVal value As String)
            mNextRxxxxx = value
        End Set
    End Property

    Private mHighestRun As String
    Public Property HighestRxxxxx() As String
        Get
            Return mHighestRun
        End Get
        Set(ByVal value As String)
            mHighestRun = value
        End Set
    End Property

    Private mHighestRunNum As Integer = 0
    Public Property HighestRunNum() As Integer
        Get
            Return mHighestRunNum
        End Get
        Set(ByVal value As Integer)
            mHighestRunNum = value
        End Set
    End Property


    Private mServerScanFlag As Boolean = False
    Public Property ServerScanFlag() As Boolean
        Get
            Return mServerScanFlag
        End Get
        Set(ByVal value As Boolean)
            mServerScanFlag = value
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

    Private mUserRunSpecList As List(Of String)
    Public Property UserRunSpecList As List(Of String)
        Get
            Return mUserRunSpecList
        End Get
        Set(value As List(Of String))
            mUserRunSpecList = value
        End Set
    End Property

    Private mSelectedIndex As Integer
    Public Property SelectedIndex() As Integer
        Get
            Return mSelectedIndex
        End Get
        Set(ByVal value As Integer)
            mSelectedIndex = value
        End Set
    End Property

    Private mMachineList As List(Of String)
    Public Property CytometerList() As List(Of String)
        Get
            Return mMachineList
        End Get
        Set(ByVal value As List(Of String))
            mMachineList = value
        End Set
    End Property

    Private mCurrentMachineIndex As Integer
    Public Property CurrentMachineIndex() As Integer
        Get
            Return mCurrentMachineIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentMachineIndex = value
        End Set
    End Property

    Public Event MachineSelectEvent()
    Public Sub TriggerMachineSelectEvent()

        RaiseEvent MachineSelectEvent()

    End Sub

    Public Event RunSelectEvent()
    Public Sub TriggerRunSelectEvent()

        RaiseEvent RunSelectEvent()

    End Sub

    Public Event GoToEvent()
    Friend Sub TriggerGoToEvent()

        RaiseEvent GoToEvent()

    End Sub

    Public Event RecordAllEvent()
    Friend Sub TriggerRecordAllEvent()

        RaiseEvent RecordAllEvent()

    End Sub

    Public Event FullRunSelectedEvent()
    Friend Sub TriggerFullRunSelectedEvent()

        RaiseEvent FullRunSelectedEvent()

    End Sub

    Private mCytoDescription As String
    Public Property CytoDescription() As String
        Get
            Return mCytoDescription
        End Get
        Set(ByVal value As String)
            mCytoDescription = value
        End Set
    End Property

    Private mCytoLocation As String
    Public Property CytoLocation() As String
        Get
            Return mCytoLocation
        End Get
        Set(ByVal value As String)
            mCytoLocation = value
        End Set
    End Property

    Public Event ChangeReserveEvent()
    Friend Sub TriggerChangeReserveEvent()

        RaiseEvent ChangeReserveEvent()

    End Sub

    Private mCytoSerial As String
    Public Property CytoSerial() As String
        Get
            Return mCytoSerial
        End Get
        Set(ByVal value As String)
            mCytoSerial = value
        End Set
    End Property

    Private mNewReserve As String
    Public Property NewReserve() As String
        Get
            Return mNewReserve
        End Get
        Set(ByVal value As String)
            mNewReserve = value
        End Set
    End Property

    Private mRxxxxxList As List(Of String)
    Public Property RxxxxxList() As List(Of String)
        Get
            Return mRxxxxxList
        End Get
        Set(ByVal value As List(Of String))
            mRxxxxxList = value
        End Set
    End Property

    Private mCurrentRunIndex As Integer
    Public Property CurrentRunIndex() As Integer
        Get
            Return mCurrentRunIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentRunIndex = value
        End Set
    End Property

    Private mReserverOnFlag As Boolean = False
    Public Property ReserverOnFlag() As Boolean
        Get
            Return mReserverOnFlag
        End Get
        Set(ByVal value As Boolean)
            mReserverOnFlag = value
        End Set
    End Property

End Class
