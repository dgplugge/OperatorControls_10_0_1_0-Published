Imports CytometerScheduleDatabase

Public Class ScheduleByWeeks

    Private mWeekCount As Integer
    Public ReadOnly Property WeekCount() As Integer
        Get
            Return mWeekCount
        End Get
    End Property

    Public Sub New(wks As Integer)

        mWeekCount = wks

    End Sub

    Private mCytometerScheduleTableAdapter = Nothing
    Public ReadOnly Property CytometerScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
        Get
            If mCytometerScheduleTableAdapter Is Nothing Then mCytometerScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
            Return mCytometerScheduleTableAdapter
        End Get
    End Property

    Private mLastDate = Nothing
    Public ReadOnly Property LastDate() As Date
        Get
            If mLastDate Is Nothing Then mLastDate = BeginningofWeek.AddDays(WeekCount * 7)
            Return mLastDate
        End Get
    End Property

    Private mBeginningOfWeek = Nothing
    Public ReadOnly Property BeginningofWeek() As Date
        Get
            If mBeginningOfWeek Is Nothing Then
                mBeginningOfWeek = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
            End If
            Return mBeginningOfWeek
        End Get
    End Property

    ' xyzzy
    Private Sub RetrieveSchedule()

        mCurrentScheduleList = (From row In CytometerScheduleTableAdapter.GetDataByDates(BeginningofWeek, LastDate)
                                Select New AppointmentInfo(row.CytometerSerial, row.ExperDate, row.ExperDescription, row.ExperNihUser,
                        row.ExperOperator, row.ExperTime, row.ExperTimeRange, row.SterileFlag)).ToList

    End Sub

    Private mCurrentScheduleList As List(Of AppointmentInfo)
    Public ReadOnly Property CurrentScheduleList() As List(Of AppointmentInfo)
        Get
            If mCurrentScheduleList Is Nothing Then RetrieveSchedule
            Return mCurrentScheduleList
        End Get
    End Property


End Class
