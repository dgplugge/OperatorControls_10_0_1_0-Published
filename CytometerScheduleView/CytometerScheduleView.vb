Public Class CytometerScheduleView

    Private mForm As frmCytometerSchedule
    Public ReadOnly Property Form() As frmCytometerSchedule
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmCytometerSchedule(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mOldEntry As ScheduleViewInfo
    Public Property OldEntry() As ScheduleViewInfo
        Get
            Return mOldEntry
        End Get
        Set(ByVal value As ScheduleViewInfo)
            mOldEntry = value
        End Set
    End Property

    Public Property ListOfNumDates As List(Of Integer)
    Public Property CellIndex As Integer

    Private mCytometerList As List(Of String)
    Public Property CytometerList() As List(Of String)
        Get
            Return mCytometerList
        End Get
        Set(ByVal value As List(Of String))
            mCytometerList = value
        End Set
    End Property

    Private mAppointmentSlot As List(Of List(Of Boolean))
    Public Property AppointmentSlot() As List(Of List(Of Boolean))
        Get
            Return mAppointmentSlot
        End Get
        Set(ByVal value As List(Of List(Of Boolean)))
            mAppointmentSlot = value
        End Set
    End Property

    Private mCellColRowList As List(Of List(Of TableLayoutPanel))
    Public Property CellColRowList() As List(Of List(Of TableLayoutPanel))
        Get
            Return mCellColRowList
        End Get
        Set(ByVal value As List(Of List(Of TableLayoutPanel)))
            mCellColRowList = value
        End Set
    End Property


    Private mTimeLabelList As List(Of List(Of Label))
    Public Property TimeLabelList() As List(Of List(Of Label))
        Get
            Return mTimeLabelList
        End Get
        Set(ByVal value As List(Of List(Of Label)))
            mTimeLabelList = value
        End Set
    End Property

    Private mDayPanelList As List(Of Panel)
    Public Property DayPanelList() As List(Of Panel)
        Get
            Return mDayPanelList
        End Get
        Set(ByVal value As List(Of Panel))
            mDayPanelList = value
        End Set
    End Property

    Private mNumericDayLabelList As List(Of Label)
    Public Property NumericDayLabelList() As List(Of Label)
        Get
            Return mNumericDayLabelList
        End Get
        Set(ByVal value As List(Of Label))
            mNumericDayLabelList = value
        End Set
    End Property

    Private mDescriptionLabelList As List(Of List(Of Label))
    Public Property DescriptionLabelList() As List(Of List(Of Label))
        Get
            Return mDescriptionLabelList
        End Get
        Set(ByVal value As List(Of List(Of Label)))
            mDescriptionLabelList = value
        End Set
    End Property

    Private mCurrentTimeLabel As Label
    Public Property CurrentTimeLabel() As Label
        Get
            Return mCurrentTimeLabel
        End Get
        Set(ByVal value As Label)
            mCurrentTimeLabel = value
        End Set
    End Property

    Private mCurrentDescriptionLabel As Label
    Public Property CurrentDescriptionLabel() As Label
        Get
            Return mCurrentDescriptionLabel
        End Get
        Set(ByVal value As Label)
            mCurrentDescriptionLabel = value
        End Set
    End Property

    ' abccb cytometer
    Public Sub ClearAppointments()

        AppointmentSlot = New List(Of List(Of Boolean))
        For idx = 1 To 7
            Dim tmp = New List(Of Boolean)
            For Each item In TimeList
                tmp.Add(False)
            Next
            AppointmentSlot.Add(New List(Of Boolean))
            AppointmentSlot(AppointmentSlot.Count - 1).AddRange(tmp)
        Next

    End Sub

    Public Property CytometerIndex As Integer
    Public Property CurrentCytoPC As String

    Private mCurrentCytoName As String
    Public Property CurrentCytoName() As String
        Get
            Return mCurrentCytoName
        End Get
        Set(ByVal value As String)
            mCurrentCytoName = value
        End Set
    End Property

    Private mCurrentCytometer As String
    Public Property CurrentCytometer() As String
        Get
            Return mCurrentCytometer
        End Get
        Set(ByVal value As String)
            mCurrentCytometer = value
        End Set
    End Property

    Private mActiveAppointmentFlag As Boolean
    Public Property ActiveAppointmentFlag() As Boolean
        Get
            Return mActiveAppointmentFlag
        End Get
        Set(ByVal value As Boolean)
            mActiveAppointmentFlag = value
        End Set
    End Property
    Public Property TimeIndex As Integer
    Public Property DayIndex As Integer

    Private mTimeList As List(Of String)
    Public Property TimeList() As List(Of String)
        Get
            Return mTimeList
        End Get
        Set(ByVal value As List(Of String))
            mTimeList = value
        End Set
    End Property
    Public Property AptDateTime As DateTime
    Public Property AptUser As String

    Private mDateList As List(Of String)
    Public Property DateList() As List(Of String)
        Get
            Return mDateList
        End Get
        Set(ByVal value As List(Of String))
            mDateList = value
        End Set
    End Property
    Public Property AptDateIndex As Integer
    Public Event CellAddClickEvent()
    Friend Sub TriggerCellAddClickEvent()

        RaiseEvent CellAddClickEvent()

    End Sub

    Private mScheduleList As ScheduleViewList
    Public Property ScheduleViewList() As ScheduleViewList
        Get
            Return mScheduleList
        End Get
        Set(ByVal value As ScheduleViewList)
            mScheduleList = value
        End Set
    End Property

    Public Property CurrentViewInfo As ScheduleViewInfo
    Public Property CurrentCytoRoom As String
    Public Property Week1Flag As Boolean = True

    Private mWeekIndex As Integer = 1
    Public Property WeekIndex() As Integer
        Get
            Return mWeekIndex
        End Get
        Set(ByVal value As Integer)
            mWeekIndex = value
        End Set
    End Property

    Private mBeginningOfWeek As Date = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
    Public Property BeginningofWeek() As Date
        Get
            Return mBeginningOfWeek
        End Get
        Set(value As Date)
            mBeginningOfWeek = value
        End Set
    End Property

    Private mByPass As Boolean = False
    Public Property ByPass() As Boolean
        Get
            Return mByPass
        End Get
        Set(ByVal value As Boolean)
            mByPass = value
        End Set
    End Property

    Private mFullListOfStartDates As List(Of String)
    Public Property FullListOfStartDates() As List(Of String)
        Get
            Return mFullListOfStartDates
        End Get
        Set(ByVal value As List(Of String))
            mFullListOfStartDates = value
        End Set
    End Property

    Private mWeekCount As Integer = 8
    Public Property WeekCount() As Integer
        Get
            Return mWeekCount
        End Get
        Set(ByVal value As Integer)
            mWeekCount = value
        End Set
    End Property

    Public Property InitializingFlag As Boolean
    Public Property SelectMinutes As Integer
    Public Property CurrentExportPath As String

    Private mLocalFlag As Boolean = False
    Public Property LocalFlag() As Boolean
        Get
            Return mLocalFlag
        End Get
        Set(ByVal value As Boolean)
            mLocalFlag = value
        End Set
    End Property

    Public Property LocalPath As String
    Public Property ServerPath As String

    Private mPastDateFlag As Boolean = False
    Public Property PastDateFlag() As Boolean
        Get
            Return mPastDateFlag
        End Get
        Set(ByVal value As Boolean)
            mPastDateFlag = value
        End Set
    End Property

    Private mPastDateStart As Date = New DateTime(2022, 8, 8)
    Public Property PastDateStart() As Date
        Get
            Return mPastDateStart
        End Get
        Set(ByVal value As Date)
            mPastDateStart = value
        End Set
    End Property

    Public Event CytometerSelectEvent()
    Friend Sub TriggerCytometerSelectEvent()

        RaiseEvent CytometerSelectEvent()

    End Sub

    Public Event CellUpdateClickEvent()
    Friend Sub TriggerCellUpdateClickEvent()

        RaiseEvent CellUpdateClickEvent()

    End Sub

    Public Event WeekToggleEvent()
    Friend Sub TriggerWeekToggleEvent()

        RaiseEvent WeekToggleEvent()

    End Sub

    Public Event ExportEvent()
    Friend Sub TriggerExportEvent()

        RaiseEvent ExportEvent()

    End Sub

    Public Event PathChangeEvent()
    Friend Sub TriggerPathChangeEvent()

        RaiseEvent PathChangeEvent()

    End Sub

    Public Event PastDatesEvent()
    Friend Sub TriggerPastDatesEvent()

        RaiseEvent PastDatesEvent()

    End Sub

    Public Event PastDatesFlagEvent()
    Friend Sub TriggerPastDatesFlagEvent()

        RaiseEvent PastDatesFlagEvent()

    End Sub

End Class
