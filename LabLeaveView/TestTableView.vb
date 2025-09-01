Public Class TestTableView

    Private mForm As frmTestTable
    Public ReadOnly Property Form() As frmTestTable
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmTestTable(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event WeekToggleEvent()
    Friend Sub TriggerWeekToggleEvent()

        RaiseEvent WeekToggleEvent()

    End Sub

    Public Event UpdateLeaveSelectEvent()
    Friend Sub TriggerUpdateLeaveSelectEvent()

        RaiseEvent UpdateLeaveSelectEvent()

    End Sub


    Public Event NewLeaveSelectEvent()
    Friend Sub TriggerNewLeaveSelectEvent()

        RaiseEvent NewLeaveSelectEvent()

    End Sub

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

    Private mCalendarCellInfoList As LabLeaveView.CalendarCellInfoList
    Public Property CalendarCellInfoList() As LabLeaveView.CalendarCellInfoList
        Get
            Return mCalendarCellInfoList
        End Get
        Set(ByVal value As LabLeaveView.CalendarCellInfoList)
            mCalendarCellInfoList = value
        End Set
    End Property


    Private mWeekIndex As Integer = 1
    Public Property WeekIndex() As Integer
        Get
            Return mWeekIndex
        End Get
        Set(ByVal value As Integer)
            mWeekIndex = value
        End Set
    End Property

    Private mWeek1Flag As Boolean = True
    Public Property Week1Flag() As Boolean
        Get
            Return mWeek1Flag
        End Get
        Set(ByVal value As Boolean)
            mWeek1Flag = value
        End Set
    End Property

    Public Class RowColMap

        Private mRowIndex As Integer
        Public Property RowIndex() As Integer
            Get
                Return mRowIndex
            End Get
            Set(ByVal value As Integer)
                mRowIndex = value
            End Set
        End Property

        Private mColIndex As Integer
        Public Property ColIndex() As Integer
            Get
                Return mColIndex
            End Get
            Set(ByVal value As Integer)
                mColIndex = value
            End Set
        End Property

    End Class

    Private mUserColorList = Nothing
    Public ReadOnly Property UserColorList() As List(Of Color)
        Get
            If mUserColorList Is Nothing Then
                mUserColorList = New List(Of Color)
                mUserColorList.Add(Color.Blue)
                mUserColorList.Add(Color.Red)
                mUserColorList.Add(Color.Orange)
                mUserColorList.Add(Color.Green)
                mUserColorList.Add(Color.Yellow)
                mUserColorList.Add(Color.Purple)
            End If
            Return mUserColorList
        End Get
    End Property

    Private mRowColMapList As List(Of RowColMap)
    Public Property RowColMapList() As List(Of RowColMap)
        Get
            Return mRowColMapList
        End Get
        Set(ByVal value As List(Of RowColMap))
            mRowColMapList = value
        End Set
    End Property

    'Private mNumericDayLabelList As List(Of Label)
    'Public Property NumericDayLabelList() As List(Of Label)
    '    Get
    '        Return mNumericDayLabelList
    '    End Get
    '    Set(ByVal value As List(Of Label))
    '        mNumericDayLabelList = value
    '    End Set
    'End Property

    Private mDescriptionLabelList As List(Of List(Of Label))
    Public Property DescriptionLabelList() As List(Of List(Of Label))
        Get
            Return mDescriptionLabelList
        End Get
        Set(ByVal value As List(Of List(Of Label)))
            mDescriptionLabelList = value
        End Set
    End Property

    'Private mListOfNumDates As List(Of Integer)
    'Public Property ListOfNumDates() As List(Of Integer)
    '    Get
    '        Return mListOfNumDates
    '    End Get
    '    Set(ByVal value As List(Of Integer))
    '        mListOfNumDates = value
    '    End Set
    'End Property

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

    'Private mDayPanelList As List(Of Panel)
    'Public Property DayPanelList() As List(Of Panel)
    '    Get
    '        Return mDayPanelList
    '    End Get
    '    Set(ByVal value As List(Of Panel))
    '        mDayPanelList = value
    '    End Set
    'End Property

    Private mTimeList As List(Of String)
    Public Property TimeList() As List(Of String)
        Get
            Return mTimeList
        End Get
        Set(ByVal value As List(Of String))
            mTimeList = value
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

    Public Property WeeksToDisplay As Integer
    Public Property CurrentRow As Integer
    Public Property CurrentCol As Integer
    Public Property CellIndex As Integer

    Private mCurrentDate As Date
    Public Property CurrentDate() As Date
        Get
            Return mCurrentDate
        End Get
        Set(ByVal value As Date)
            mCurrentDate = value
        End Set
    End Property
    Public Property CurrentColor As Color

    Private mUserIndex As Integer
    Public Property UserIndex() As Integer
        Get
            Return mUserIndex
        End Get
        Set(ByVal value As Integer)
            mUserIndex = value
        End Set
    End Property
    Public Property ActiveFlag As Boolean
    Public Property Operators As List(Of String)
    Public Property CalendarIndex As Integer

End Class
