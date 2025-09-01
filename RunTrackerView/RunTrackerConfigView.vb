Public Class RunTrackerConfigView

    Private mForm As frmRunTrackerConfig
    Public Property Form() As frmRunTrackerConfig
        Get
            Return mForm
        End Get
        Set(ByVal value As frmRunTrackerConfig)
            mForm = value
        End Set
    End Property

    Private mResultsList As List(Of String)
    Public Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
        Set(ByVal value As List(Of String))
            mResultsList = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmRunTrackerConfig(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event MachineSelectEvent()
    Public Sub TriggerMachineSelectEvent()

        RaiseEvent MachineSelectEvent()

    End Sub

    Public Event ReserveEvent()
    Public Sub TriggerReserveEvent()

        RaiseEvent ReserveEvent()

    End Sub

    Public Event ScheduleEvent()
    Public Sub TriggerScheduleEvent()

        RaiseEvent ScheduleEvent()

    End Sub

    Public Event RescanEvent()
    Public Sub TriggerRescanEvent()

        RaiseEvent RescanEvent()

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

    Private mRecentRunsList As List(Of String)
    Public Property RecentRunsList As List(Of String)
        Get
            Return mRecentRunsList
        End Get
        Set(value As List(Of String))
            mRecentRunsList = value
        End Set
    End Property

    Private mCytometerList As List(Of String)
    Public Property CytometerList() As List(Of String)
        Get
            Return mCytometerList
        End Get
        Set(ByVal value As List(Of String))
            mCytometerList = value
        End Set
    End Property

    Private mLastRunNum As Integer
    Public Property LastRunNum() As Integer
        Get
            Return mLastRunNum
        End Get
        Set(ByVal value As Integer)
            mLastRunNum = value
        End Set
    End Property

    Private mLastRun As String
    Public Property LastRun() As String
        Get
            Return mLastRun
        End Get
        Set(ByVal value As String)
            mLastRun = value
        End Set
    End Property

    Private mSortReserveList As List(Of String)
    Public Property SortReserveList() As List(Of String)
        Get
            Return mSortReserveList
        End Get
        Set(ByVal value As List(Of String))
            mSortReserveList = value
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

    Private mReserveReadyFlag As Boolean
    Public Property ReserveReadyFlag() As Boolean
        Get
            Return mReserveReadyFlag
        End Get
        Set(ByVal value As Boolean)
            mReserveReadyFlag = value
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

    Private mReserveNumList As List(Of Integer)
    Public Property ReserveNumList() As List(Of Integer)
        Get
            Return mReserveNumList
        End Get
        Set(ByVal value As List(Of Integer))
            mReserveNumList = value
        End Set
    End Property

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

    Private mCytoSerial As String
    Public Property CytoSerial() As String
        Get
            Return mCytoSerial
        End Get
        Set(ByVal value As String)
            mCytoSerial = value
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

    Public Property Status As String

    Private mFirstTimeInitFlag As Boolean = True
    Public Property FirstTimeInitFlag As Boolean
        Get
            Return mFirstTimeInitFlag
        End Get
        Set(value As Boolean)
            mFirstTimeInitFlag = value
        End Set
    End Property

    Private mUnusedReserveList As List(Of String)
    Public Property UnusedReserveList() As List(Of String)
        Get
            Return mUnusedReserveList
        End Get
        Set(ByVal value As List(Of String))
            mUnusedReserveList = value
        End Set
    End Property

    Public Event ResetUsersEvent()
    Friend Sub TriggerResetUsersEvent()

        RaiseEvent ResetUsersEvent()

    End Sub

    Public Event UserSelectEvent()
    Public Sub TriggerUserSelectEvent()

        RaiseEvent UserSelectEvent()

    End Sub

    Public Event ChangeReserveEvent()
    Friend Sub TriggerChangeReserveEvent()

        RaiseEvent ChangeReserveEvent()

    End Sub

End Class
