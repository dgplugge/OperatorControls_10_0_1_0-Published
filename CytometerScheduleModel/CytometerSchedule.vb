Public Class CytometerSchedule

    Private mCytometerScheduleDB = Nothing
    Public ReadOnly Property CytometerScheduleDB() As CytometerScheduleDatabase.CytometerScheduleDB
        Get
            If mCytometerScheduleDB Is Nothing Then mCytometerScheduleDB = New CytometerScheduleDatabase.CytometerScheduleDB
            Return mCytometerScheduleDB
        End Get
    End Property

    Private Shared mCytoInfoList As List(Of CytometerInfo)
    Public Shared ReadOnly Property CytoInfoList() As List(Of CytometerInfo)
        Get
            If mCytoInfoList Is Nothing Then
                Dim rows = CytometerScheduleDatabase.CytometerScheduleDB.CytometerList
                mCytoInfoList = (From row In rows Where Not row.CytometerLocation.Contains("Gone") Order By row.CytometerName Select New CytometerInfo(row.CytometerSerial, row.CytometerDescription, row.CytometerName, row.CytometerLocation)).ToList
            End If
            Return mCytoInfoList
        End Get
    End Property

    Private mFullListOfStartDates = Nothing
    Public ReadOnly Property FullListOfStartDates() As List(Of Date)
        Get
            If mFullListOfStartDates Is Nothing Then CalculateFullListOfStartDates()
            Return mFullListOfStartDates
        End Get
    End Property

    Private mWeekCount As Integer = 8
    Public ReadOnly Property WeekCount() As Integer
        Get
            Return mWeekCount
        End Get
    End Property

    Private mBeginningOfWeek = Nothing

    Public Sub New(dat As Date)

        mBeginningOfWeek = dat.AddDays(-1 * CInt(dat.DayOfWeek))

    End Sub

    Public ReadOnly Property BeginningofWeek() As Date
        Get
            Return mBeginningOfWeek
        End Get
    End Property

    Private Sub CalculateFullListOfStartDates()

        mFullListOfStartDates = New List(Of Date)

        Dim CurrentWeekStart = BeginningofWeek
        mFullListOfStartDates.add(CurrentWeekStart)
        For idx = 1 To WeekCount - 1
            CurrentWeekStart = CurrentWeekStart.AddDays(7)
            mFullListOfStartDates.add(CurrentWeekStart)
        Next

    End Sub


End Class
