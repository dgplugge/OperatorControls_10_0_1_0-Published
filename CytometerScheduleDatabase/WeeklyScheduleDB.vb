Public Class WeeklyScheduleDB

    Private mCytometerScheduleTableAdapter = Nothing
    Public ReadOnly Property CytometerScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
        Get
            If mCytometerScheduleTableAdapter Is Nothing Then mCytometerScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
            Return mCytometerScheduleTableAdapter
        End Get
    End Property

    Private mFirstDate As Date
    Public ReadOnly Property FirstDate() As Date
        Get
            Return mFirstDate
        End Get
    End Property

    Private mSecondDate As Date
    Public ReadOnly Property SecondDate() As Date
        Get
            Return mSecondDate
        End Get
    End Property

    ' xyzzy week
    Public Sub New(first As Date, second As Date)

        mFirstDate = first
        mSecondDate = second

    End Sub

    Private Sub RetrieveWeek()

        mWeeklySchedule = CytometerScheduleTableAdapter.GetDataByDates(FirstDate, SecondDate).ToList

    End Sub

    Private mWeeklySchedule As List(Of AppointmentScheduleDataSet.CytometerScheduleRow)
    Public ReadOnly Property WeeklySchedule() As List(Of AppointmentScheduleDataSet.CytometerScheduleRow)
        Get
            If mWeeklySchedule Is Nothing Then RetrieveWeek()
            Return mWeeklySchedule
        End Get
    End Property


End Class
