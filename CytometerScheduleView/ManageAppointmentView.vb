Public Class ManageAppointmentView

    Private mForm As frmManageAppointment
    Public ReadOnly Property Form() As frmManageAppointment
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmManageAppointment(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mAptDate As Date
    Public Property AptDate() As Date
        Get
            Return mAptDate
        End Get
        Set(ByVal value As Date)
            mAptDate = value
        End Set
    End Property

    Public Property FlowUserPresistentList As List(Of String)
    Public Event SaveEvent()
    Public Sub TriggerSaveEvent()

        RaiseEvent SaveEvent()

    End Sub

    Private mCurrentCytometer As String
    Public Property CurrentCytometer() As String
        Get
            Return mCurrentCytometer
        End Get
        Set(ByVal value As String)
            mCurrentCytometer = value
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
    Public Property DateList As List(Of Date)
    Public Property SelectTime As Object
    Private mSelectMinutes As Integer
    Public Property SelectMinutes() As Integer
        Get
            Return mSelectMinutes
        End Get
        Set(ByVal value As Integer)
            mSelectMinutes = value
        End Set
    End Property

    Private mCurrentDescription As String = ""
    Public Property CurrentDescription() As String
        Get
            Return mCurrentDescription
        End Get
        Set(ByVal value As String)
            mCurrentDescription = value
        End Set
    End Property

    Public Property CurrentUser As String

    Private mCurrentOperator As String
    Public Property CurrentOperator() As String
        Get
            Return mCurrentOperator
        End Get
        Set(ByVal value As String)
            mCurrentOperator = value
        End Set
    End Property
    Public Property TimeList As List(Of String)
    Public Property SkipFlag As Boolean
    Public Property OriginalCyto As String
    Public Property OriginalTime As Date

    Public Event DeleteEvent()
    Friend Sub TriggerDeleteEvent()

        RaiseEvent DeleteEvent()

    End Sub

    Private mDatabaseAction As TypeLibrary.CustomTypes.AppointmentState = TypeLibrary.CustomTypes.AppointmentState.ExperNothing
    Public Property DatabaseAction() As TypeLibrary.CustomTypes.AppointmentState
        Get
            Return mDatabaseAction
        End Get
        Set(ByVal value As TypeLibrary.CustomTypes.AppointmentState)
            mDatabaseAction = value
        End Set
    End Property

    Public Property CytometerIndex As Integer
    Public Property UserInfoList As List(Of Global.FlowLabGroupDatabase.UserInfo)
    Public Property FirstFlag As Boolean = True
    Public Property CurrentFirstName As String
    Public Property FirstNameIndex As Integer
    Public Property CancelFlag As Boolean

    Private mSortFlag As Boolean
    Public Property SortFlag() As Boolean
        Get
            Return mSortFlag
        End Get
        Set(ByVal value As Boolean)
            mSortFlag = value
        End Set
    End Property

    Private mSterileFlag As Boolean
    Public Property SterileFlag() As Boolean
        Get
            Return mSterileFlag
        End Get
        Set(ByVal value As Boolean)
            mSterileFlag = value
        End Set
    End Property

    Private mOfflineFlag As Boolean = False
    Public Property OfflineFlag() As Boolean
        Get
            Return mOfflineFlag
        End Get
        Set(ByVal value As Boolean)
            mOfflineFlag = value
        End Set
    End Property

    Public Property ManageIndex As Integer
End Class
