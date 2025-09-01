Public Class CalendarDates

    'Private mTimeSlotList = Nothing
    'Public ReadOnly Property TimeSlotList() As List(Of String)
    '    Get
    '        If mTimeSlotList Is Nothing Then
    '            mTimeSlotList = New List(Of String)
    '            Dim tim = New DateTime(Now.Year, Now.Month, Now.Day, 7, 0, 0)
    '            For idx = 0 To 30
    '                mTimeSlotList.add(tim.ToLongTimeString)
    '                tim = tim.AddMinutes(30)
    '            Next
    '        End If
    '        Return mTimeSlotList
    '    End Get
    'End Property

    Private mListOfWeekDates = Nothing
    Public ReadOnly Property ListOfWeekDates() As List(Of Date)
        Get
            If mListOfWeekDates Is Nothing Then CalulateWeeks()
            Return mListOfWeekDates
        End Get
    End Property

    'Private mListOfWeekNumDates = Nothing
    'Public ReadOnly Property ListOfWeekNumDates() As List(Of Integer)
    '    Get
    '        If mListOfWeekNumDates Is Nothing Then CalulateWeeks()
    '        Return mListOfWeekNumDates
    '    End Get
    'End Property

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

    Public Sub New(first As Date)

        mFirstDate = first
        mSecondDate = mFirstDate.AddDays(6)

    End Sub

    Private mCurrentDate As Date = Date.Today
    Public Property CurrentDate() As Date
        Get
            Return mCurrentDate
        End Get
        Set(ByVal value As Date)
            mCurrentDate = value
        End Set
    End Property

    Private mNextDay As Date
    Public Property NextDay() As Date
        Get
            Return mNextDay
        End Get
        Set(ByVal value As Date)
            mNextDay = value
        End Set
    End Property

    Private mWeeksToDisplay As Integer = 3
    Public Property WeeksToDisplay() As Integer
        Get
            Return mWeeksToDisplay
        End Get
        Set(ByVal value As Integer)
            mWeeksToDisplay = value
        End Set
    End Property

    Public Sub CalulateWeeks()

        mListOfWeekDates = New List(Of Date)
        '        mListOfWeekNumDates = New List(Of Integer)

        ' abccb include a week before current week
        ListOfWeekDates.Add(FirstDate.AddDays(-7))
        '        ListOfWeekNumDates.Add(FirstDate.AddDays(-7).Date.Day)

        CurrentDate = FirstDate.AddDays(-7)
        For idx = 1 To (WeeksToDisplay * 7) - 1
            NextDay = CurrentDate.AddDays(1)
            ListOfWeekDates.Add(NextDay)
            '            ListOfWeekNumDates.Add(NextDay.Date.Day)
            CurrentDate = NextDay
        Next

    End Sub


End Class
