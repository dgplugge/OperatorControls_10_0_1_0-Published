Public Class SharedCalendarDates

    Private Shared mTimeSlotList = Nothing
    Public Shared ReadOnly Property TimeSlotList() As List(Of String)
        Get
            If mTimeSlotList Is Nothing Then
                mTimeSlotList = New List(Of String)
                Dim tim = New DateTime(Now.Year, Now.Month, Now.Day, 7, 0, 0)
                For idx = 0 To 30
                    mTimeSlotList.add(tim.ToLongTimeString)
                    tim = tim.AddMinutes(30)
                Next
            End If
            Return mTimeSlotList
        End Get
    End Property

    Private Shared mFullListOfStartDates = Nothing
    Public Shared ReadOnly Property FullListOfStartDates() As List(Of Date)
        Get
            If mFullListOfStartDates Is Nothing Then CalculateFullListOfStartDates()
            Return mFullListOfStartDates
        End Get
    End Property

    Private Shared mWeekCount As Integer = 12
    Public Shared Property WeekCount() As Integer
        Get
            Return mWeekCount
        End Get
        Set(value As Integer)
            mWeekCount = value
        End Set
    End Property

    Private Shared mBeginningOfWeek = Nothing
    Public Shared ReadOnly Property BeginningofWeek() As Date
        Get
            If mBeginningOfWeek Is Nothing Then
                mBeginningOfWeek = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
            End If
            Return mBeginningOfWeek
        End Get
    End Property

    Private Shared Sub CalculateFullListOfStartDates()

        mFullListOfStartDates = New List(Of Date)

        Dim CurrentWeekStart = BeginningofWeek
        mFullListOfStartDates.add(CurrentWeekStart)
        For idx = 1 To WeekCount - 1
            CurrentWeekStart = CurrentWeekStart.AddDays(7)
            mFullListOfStartDates.add(CurrentWeekStart)
        Next

    End Sub


End Class
