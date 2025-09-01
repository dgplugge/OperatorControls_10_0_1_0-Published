Public Class RunTrackerView

    Private mForm As frmRunTracker

    Public Property Form() As frmRunTracker
        Get
            Return mForm
        End Get
        Set(ByVal value As frmRunTracker)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmRunTracker(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mCurrentMachineIndex As Integer
    Public Property CurrentMachineIndex() As Integer
        Get
            Return mCurrentMachineIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentMachineIndex = value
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

    Private mTitle As String
    Public Property Title() As String
        Get
            Return mTitle
        End Get
        Set(ByVal value As String)
            mTitle = value
        End Set
    End Property

    Public Event ScanUsersEvent()
    Public Sub TriggerScanUsersEvent()

        RaiseEvent ScanUsersEvent()

    End Sub

    Public Event UserSelectEvent()
    Public Sub TriggerUserSelectEvent()

        RaiseEvent UserSelectEvent()

    End Sub

    Public Event ChangeReserveEvent()
    Public Sub TriggerChangeReserveEvent()

        RaiseEvent ChangeReserveEvent()

    End Sub

    Public Event SoftwareLaunchEvent()
    Public Sub TriggerSoftwareLaunchEvent()

        RaiseEvent SoftwareLaunchEvent()

    End Sub

    Public Event ReserveRunEvent()
    Public Sub TriggerReserveRunEvent()

        RaiseEvent ReserveRunEvent()

    End Sub

    Public Event MachineSelectEvent()
    Public Sub TriggerMachineSelectEvent()

        RaiseEvent MachineSelectEvent()

    End Sub

    Public Event RemoveReserveEvent()
    Public Sub TriggerRemoveReserveEvent()

        RaiseEvent RemoveReserveEvent()

    End Sub

    Public Event ManagementEvent()
    Public Sub TriggerManagementEvent()

        RaiseEvent ManagementEvent()

    End Sub

    Private mLastLoggedRun As String
    Public Property LastLoggedRun() As String
        Get
            Return mLastLoggedRun
        End Get
        Set(ByVal value As String)
            mLastLoggedRun = value
        End Set
    End Property

    Private mMachineIndex As Integer
    Public Property MachineIndex() As Integer
        Get
            Return mMachineIndex
        End Get
        Set(ByVal value As Integer)
            mMachineIndex = value
        End Set
    End Property

    Private mActualRunExists As Boolean
    Public Property ActualRunExits() As Boolean
        Get
            Return mActualRunExists
        End Get
        Set(ByVal value As Boolean)
            mActualRunExists = value
        End Set
    End Property

    Private mRunAlreadyReserved As Boolean
    Public Property RunAlreadyReserved() As Boolean
        Get
            Return mRunAlreadyReserved
        End Get
        Set(ByVal value As Boolean)
            mRunAlreadyReserved = value
        End Set
    End Property

    Private mSelectedReserve As String
    Public Property SelectedReserve() As String
        Get
            Return mSelectedReserve
        End Get
        Set(ByVal value As String)
            mSelectedReserve = value
        End Set
    End Property


    Private mActiveRunNamesList As ArrayList
    Public Property ActiveRunNamesList() As ArrayList
        Get
            Return mActiveRunNamesList
        End Get
        Set(ByVal value As ArrayList)
            mActiveRunNamesList = value
        End Set
    End Property

    Private mNextRunName As String
    Public Property NextRxxxxx() As String
        Get
            Return mNextRunName
        End Get
        Set(ByVal value As String)
            mNextRunName = value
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

    Private mLastRunNumber As Integer
    Public Property LastRunNumber() As Integer
        Get
            Return mLastRunNumber
        End Get
        Set(ByVal value As Integer)
            mLastRunNumber = value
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

    Private mReserverList As ArrayList
    Public Property ReserverList() As ArrayList
        Get
            Return mReserverList
        End Get
        Set(ByVal value As ArrayList)
            mReserverList = value
        End Set
    End Property

    Private mReservedDateList As ArrayList
    Public Property ReservedDateList() As ArrayList
        Get
            Return mReservedDateList
        End Get
        Set(ByVal value As ArrayList)
            mReservedDateList = value
        End Set
    End Property

    Private mReservedMachineList As ArrayList
    Public Property ReservedMachineList() As ArrayList
        Get
            Return mReservedMachineList
        End Get
        Set(ByVal value As ArrayList)
            mReservedMachineList = value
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

    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Private mReserveUnloggedList As ArrayList
    Public Property ReserveUnloggedList() As ArrayList
        Get
            Return mReserveUnloggedList
        End Get
        Set(ByVal value As ArrayList)
            mReserveUnloggedList = value
        End Set
    End Property

    ' dgp rev 2/17/09
    Dim StatArr As New ArrayList
    Public Sub AppendStatus(ByVal txt As String)

        Dim Lines = 9

        If (StatArr.Count > Lines) Then
            Dim cnt
            For cnt = 0 To StatArr.Count - 2
                StatArr.Item(cnt) = StatArr.Item(cnt + 1)
            Next
            StatArr.Item(StatArr.Count - 1) = txt
        Else
            StatArr.Add(txt)
        End If

        Dim item
        Status = ""
        Dim first = True
        For Each item In StatArr
            If (first) Then
                Status = item
                first = False
            Else
                Status = Status + vbCrLf + item
            End If
        Next

    End Sub

    Private mAppName As String = "SoftwareSelector"
    Public ReadOnly Property AppName() As String
        Get
            Return mAppName
        End Get
    End Property

    Private mAssemblyFullInfo As String
    Public Property AssemblyFullInfo() As String
        Get
            Return mAssemblyFullInfo
        End Get
        Set(ByVal value As String)
            mAssemblyFullInfo = value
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


    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Private mMachineList As ArrayList
    Public Property MachineList() As ArrayList
        Get
            Return mMachineList
        End Get
        Set(ByVal value As ArrayList)
            mMachineList = value
        End Set
    End Property

End Class
