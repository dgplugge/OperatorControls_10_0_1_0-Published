Public Class LabLeaveCalendarPresenter

    Private mLabLeaveCalendarView = Nothing
    Public Property LabLeaveCalendarView() As LabLeaveView.LabLeaveCalendarView
        Get
            If mLabLeaveCalendarView Is Nothing Then mLabLeaveCalendarView = New LabLeaveView.LabLeaveCalendarView
            Return mLabLeaveCalendarView
        End Get
        Set(value As LabLeaveView.LabLeaveCalendarView)
            mLabLeaveCalendarView = value
        End Set
    End Property


    Private mTestTableView = Nothing
    Public Property TestTableView() As LabLeaveView.TestTableView
        Get
            If mTestTableView Is Nothing Then mTestTableView = New LabLeaveView.TestTableView
            Return mTestTableView
        End Get
        Set(value As LabLeaveView.TestTableView)
            mTestTableView = value
        End Set
    End Property

    Public Sub OpenTest()

        CalendarModel.SharedCalendarDates.WeekCount = 12
        'CalendarCellInfoList = New LabLeaveView.CalendarCellInfoList(CalendarModel.SharedCalendarDates.WeekCount)

        TestTableView.CalendarCellInfoList = New LabLeaveView.CalendarCellInfoList(CalendarModel.SharedCalendarDates.WeekCount)

        TestTableView.FullListOfStartDates = (From row In CalendarModel.SharedCalendarDates.FullListOfStartDates Select row.ToLongDateString).ToList

        CalendarDates = New CalendarModel.CalendarDates(CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))
        CalendarDates.WeeksToDisplay = CalendarModel.SharedCalendarDates.WeekCount
        TestTableView.WeeksToDisplay = CalendarDates.WeeksToDisplay

        TestTableView.Operators = Operators

        '        TestTableView.ListOfNumDates = CalendarDates.ListOfWeekNumDates()

        AddHandler TestTableView.LoadEvent, AddressOf TestTableViewLoadEventHandler
        AddHandler TestTableView.WeekToggleEvent, AddressOf TestTableViewWeekToggleEventHandler
        AddHandler TestTableView.NewLeaveSelectEvent, AddressOf TestTableViewNewSelectEventHandler
        AddHandler TestTableView.UpdateLeaveSelectEvent, AddressOf TestTableViewUpdateLeaveSelectEventHandler

        TestTableView.OpenForm()

    End Sub

    Private Sub TestTableViewNewSelectEventHandler()

        DayLeavePresenter = New DayLeavePresenter

        DayLeavePresenter.ActiveFlag = TestTableView.ActiveFlag
        DayLeavePresenter.UserIndex = TestTableView.UserIndex

        DayLeavePresenter.CurrentDate = TestTableView.CurrentDate
        DayLeavePresenter.CurrentColor = TestTableView.CurrentColor

        DayLeavePresenter.Operators = Operators

        DayLeavePresenter.OpenPresenter()

    End Sub

    Private mSelectDate As Date
    Public Property SelectDate() As Date
        Get
            Return mSelectDate
        End Get
        Set(ByVal value As Date)
            mSelectDate = value
        End Set
    End Property

    Private mCurrentLabLeaveInfo As LabLeaveDatabase.LabLeaveInfo
    Public Property CurrentLabLeaveInfo() As LabLeaveDatabase.LabLeaveInfo
        Get
            Return mCurrentLabLeaveInfo
        End Get
        Set(ByVal value As LabLeaveDatabase.LabLeaveInfo)
            mCurrentLabLeaveInfo = value
        End Set
    End Property

    ' aaa 
    Private Sub TestTableViewUpdateLeaveSelectEventHandler()

        DayLeavePresenter = New DayLeavePresenter

        SelectDate = FirstDate.AddDays(TestTableView.CalendarIndex)

        Dim CurrentOperator = Operators(TestTableView.UserIndex)

        CurrentLabLeaveInfo = (From row In LeaveInfoList.LabLeaveInfoList Where row.LeaveDate = TestTableView.CurrentDate And row.Username = CurrentOperator).First

        Dim timeinindex = CalendarModel.SharedCalendarDates.TimeSlotList.IndexOf(CurrentLabLeaveInfo.TimeIn.ToLongTimeString)

        DayLeavePresenter.ActiveFlag = TestTableView.ActiveFlag
        DayLeavePresenter.UserIndex = TestTableView.UserIndex

        DayLeavePresenter.CurrentDate = TestTableView.CurrentDate
        DayLeavePresenter.CurrentColor = TestTableView.CurrentColor

        DayLeavePresenter.CurrentLabLeaveInfo = CurrentLabLeaveInfo

        DayLeavePresenter.Operators = Operators

        DayLeavePresenter.OpenPresenter()

    End Sub

    Private mOperators = Nothing
    Public ReadOnly Property Operators() As List(Of String)
        Get
            If mOperators Is Nothing Then
                mOperators = (From row In LabLeaveDatabase.OperatorList.OperatorInfoList Select row.FirstName.Trim).ToList
            End If
            Return mOperators
        End Get
    End Property

    Private mDayLeavePresenter As DayLeavePresenter
    Public Property DayLeavePresenter() As DayLeavePresenter
        Get
            If mDayLeavePresenter Is Nothing Then mDayLeavePresenter = New DayLeavePresenter
            Return mDayLeavePresenter
        End Get
        Set(ByVal value As DayLeavePresenter)
            mDayLeavePresenter = value
        End Set
    End Property


    Private Sub TestTableViewWeekToggleEventHandler()

        TestScheduleRetrieval()

        '        TestTableView.Form.AssignDayOfMonth()

        TestTableView.Form.ClearEntireSchedule()

        DataToView()

        TestCytometerToView()

    End Sub

    Private Sub TestTableViewLoadEventHandler()

        TestTableView.Form.ReflectDateList()

    End Sub

    Public Sub OpenPresenter()

        'CytometerSchedule = New CytometerScheduleModel.CytometerSchedule
        'CytometerScheduleView = New CytometerScheduleView.CytometerScheduleView

        'CurrentWeeklySchedule = New CytometerScheduleModel.WeeklySchedule(CytometerScheduleModel.CytometerSchedule.FullListOfStartDates(CytometerScheduleView.WeekIndex))
        'CytometerScheduleView.TimeList = CurrentWeeklySchedule.TimeList

        'CytometerScheduleView.LocalPath = CytometerScheduleModel.AppointmentSettings.LocalPath
        'CytometerScheduleView.ServerPath = CytometerScheduleModel.AppointmentSettings.ServerPath
        'CytometerScheduleView.CurrentExportPath = CytometerScheduleModel.AppointmentSettings.ServerPath
        'If CytometerScheduleView.LocalFlag Then CytometerScheduleView.CurrentExportPath = CytometerScheduleModel.AppointmentSettings.LocalPath

        LabLeaveCalendarView = New LabLeaveView.LabLeaveCalendarView
        CalendarDates = New CalendarModel.CalendarDates(CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))
        LabLeaveCalendarView.TimeSlotList = CalendarModel.SharedCalendarDates.TimeSlotList

        AddHandler LabLeaveCalendarView.LoadEvent, AddressOf CytometerScheduleViewLoadEventHandler
        AddHandler LabLeaveCalendarView.CellAddClickEvent, AddressOf CytometerScheduleViewCellAddClickEventHandler
        AddHandler LabLeaveCalendarView.CellUpdateClickEvent, AddressOf CytometerScheduleViewCellUpdateClickEventHandler
        AddHandler LabLeaveCalendarView.CytometerSelectEvent, AddressOf CytometerScheduleViewCytometerSelectEventHandler
        AddHandler LabLeaveCalendarView.WeekToggleEvent, AddressOf CytometerScheduleViewWeekToggleEventHandler
        AddHandler LabLeaveCalendarView.ExportEvent, AddressOf CytometerScheduleViewExportEventHandler
        AddHandler LabLeaveCalendarView.PathChangeEvent, AddressOf CytometerScheduleViewPathChangeEventHandler
        LabLeaveCalendarView.OpenForm()

    End Sub

    Private Sub CytometerScheduleViewPathChangeEventHandler()

        'If LabLeaveCalendarView.LocalFlag Then CytometerScheduleModel.AppointmentSettings.LocalPath = LabLeaveCalendarView.CurrentExportPath

    End Sub

    Private mBeginningOfWeek = Nothing
    Public ReadOnly Property BeginningofWeek() As Date
        Get
            If mBeginningOfWeek Is Nothing Then
                mBeginningOfWeek = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
            End If
            Return mBeginningOfWeek
        End Get
    End Property

    Private Sub CytometerScheduleViewExportEventHandler()

        'EPPlusExcel = New CytometerScheduleEPPlus.CytometerScheduleExcel(BeginningofWeek, BeginningofWeek.AddDays(21))

        'EPPlusExcel.AppointmentSchedulePath = LabLeaveCalendarView.CurrentExportPath
        'EPPlusExcel.Save()
        'Dim info = EPPlusExcel.Status
        'Try
        '    Dim results = Shell("explorer " & LabLeaveCalendarView.CurrentExportPath, vbNormalFocus)
        'Catch ex As Exception

        'End Try

    End Sub

    ' abccb week
    Private Sub CytometerScheduleViewWeekToggleEventHandler()

        ScheduleRetrieval()

        LabLeaveCalendarView.Form.AssignDayOfMonth()

        LabLeaveCalendarView.Form.ClearEntireSchedule()

        DataToView()

        CytometerToView()

    End Sub

    Private Sub CytometerScheduleViewCellUpdateClickEventHandler()

        'Dim rows = (From row In LabLeaveCalendarView.ScheduleViewList.ScheduleEntries
        '            Where ((row.DayColIndex = LabLeaveCalendarView.DayIndex) And (row.TimeRowIndex <= LabLeaveCalendarView.TimeIndex) And (row.TimeRowIndex + row.TimeBlocks - 1 >= LabLeaveCalendarView.TimeIndex))).ToList

        'If Not rows.Count = 0 Then
        '    LabLeaveCalendarView.OldEntry = rows(0)

        '    AppointmentPresenter.OldEntry = rows(0)

        '    AppointmentPresenter.SelectMinutes = LabLeaveCalendarView.SelectMinutes
        '    AppointmentPresenter.DayIndex = LabLeaveCalendarView.DayIndex
        '    AppointmentPresenter.TimeIndex = LabLeaveCalendarView.TimeIndex
        '    AppointmentPresenter.SortFlag = SortFlag
        '    AppointmentPresenter.SterileFlag = AppointmentPresenter.OldEntry.AptSterile
        '    ' xyzzy
        '    AppointmentPresenter.CurrentCytometer = LabLeaveCalendarView.CurrentCytometer

        '    AppointmentPresenter.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList

        '    AppointmentPresenter.CurrentWeeklySchedule = CurrentWeeklySchedule

        '    AppointmentPresenter.OpenPresenterUpdate()

        '    If Not AppointmentPresenter.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNothing Then

        '        ScheduleRetrieval()

        '        DataToView()

        '        CytometerToView()

        '    End If


        'End If

    End Sub

    'Private mCurrentCytometer As CytometerScheduleModel.CytometerInfo
    'Public Property CurrentCytometer() As CytometerScheduleModel.CytometerInfo
    '    Get
    '        Return mCurrentCytometer
    '    End Get
    '    Set(ByVal value As CytometerScheduleModel.CytometerInfo)
    '        mCurrentCytometer = value
    '    End Set
    'End Property


    ' abccb cytometer
    'Private Sub LoadViewEntry(item As CytometerScheduleDatabase.AppointmentInfo)

    '    LabLeaveCalendarView.AptDateIndex = LabLeaveCalendarView.DateList.IndexOf(item.AptTime.ToShortDateString)
    '    LabLeaveCalendarView.AptDateTime = item.AptTime
    '    LabLeaveCalendarView.AptUser = item.AptUser

    '    LabLeaveCalendarView.CurrentViewInfo = New CytometerScheduleView.ScheduleViewInfo
    '    LabLeaveCalendarView.CurrentViewInfo.DayColIndex = LabLeaveCalendarView.AptDateIndex
    '    LabLeaveCalendarView.CurrentViewInfo.TimeRowIndex = LabLeaveCalendarView.TimeList.IndexOf(LabLeaveCalendarView.AptDateTime.ToLongTimeString)
    '    LabLeaveCalendarView.CurrentViewInfo.AptUser = LabLeaveCalendarView.AptUser
    '    LabLeaveCalendarView.CurrentViewInfo.AptCytometer = LabLeaveCalendarView.CurrentCytometer
    '    LabLeaveCalendarView.CurrentViewInfo.ScheduleDescription = item.AptDescription
    '    LabLeaveCalendarView.CurrentViewInfo.AptOperator = item.AptOperator
    '    LabLeaveCalendarView.CurrentViewInfo.AptSterile = item.AptSterile

    '    LabLeaveCalendarView.CurrentViewInfo.TimeBlocks = item.AptLength / 30

    '    LabLeaveCalendarView.ScheduleViewList.ScheduleEntries.Add(LabLeaveCalendarView.CurrentViewInfo)

    'End Sub

    Private Sub TestCytometerToView()

        'If LabLeaveCalendarView.OldEntry IsNot Nothing Then LabLeaveCalendarView.Form.ClearUpdatedAppointment()

        'LabLeaveCalendarView.Form.ClearAppointments()
        'LabLeaveCalendarView.ScheduleViewList.ScheduleEntries = New List(Of CytometerScheduleView.ScheduleViewInfo)

        'For Each item In FullWeeklySchedule

        '    If LabLeaveCalendarView.CytometerIndex = 0 Then
        '        LoadViewEntry(item)
        '    Else
        '        If item.AptCyto = CurrentCytometer.CytoSerial Then
        '            LoadViewEntry(item)
        '        End If
        '    End If
        'Next

        'LabLeaveCalendarView.ScheduleViewList.AssignColors()

        'LabLeaveCalendarView.Form.ReflectAppointments()

    End Sub

    ' abccb cytometer
    Private Sub CytometerToView()

        'If LabLeaveCalendarView.OldEntry IsNot Nothing Then LabLeaveCalendarView.Form.ClearUpdatedAppointment()

        LabLeaveCalendarView.Form.ClearAppointments()
        'LabLeaveCalendarView.ScheduleViewList.ScheduleEntries = New List(Of CytometerScheduleView.ScheduleViewInfo)

        'For Each item In FullWeeklySchedule

        '    If LabLeaveCalendarView.CytometerIndex = 0 Then
        '        LoadViewEntry(item)
        '    Else
        '        If item.AptCyto = CurrentCytometer.CytoSerial Then
        '            LoadViewEntry(item)
        '        End If
        '    End If
        'Next

        'LabLeaveCalendarView.ScheduleViewList.AssignColors()

        'LabLeaveCalendarView.Form.ReflectAppointments()

    End Sub

    ' abccb cytometer

    Public Property SortFlag As Boolean
    Public Property SterileFlag As Boolean


    Private Sub CytometerScheduleViewCytometerSelectEventHandler()

        'LabLeaveCalendarView.ByPass = True
        'If LabLeaveCalendarView.CytometerIndex = 0 Then
        '    LabLeaveCalendarView.CurrentCytoPC = ""
        '    LabLeaveCalendarView.CurrentCytoName = ""
        '    LabLeaveCalendarView.CurrentCytoRoom = ""
        'Else
        '    CurrentCytometer = CytometerScheduleModel.CytometerSchedule.CytoInfoList(LabLeaveCalendarView.CytometerIndex - 1)
        '    LabLeaveCalendarView.CurrentCytoPC = CurrentCytometer.CytoPC
        '    LabLeaveCalendarView.CurrentCytoName = CurrentCytometer.CytoSerial
        '    LabLeaveCalendarView.CurrentCytoRoom = CurrentCytometer.CytoRoom
        '    If CurrentCytometer.CytoName.ToLower.Contains("s6") Or CurrentCytometer.CytoName.ToLower.Contains("fusion") Then
        '        LabLeaveCalendarView.SelectMinutes = 360
        '        LabLeaveCalendarView.WeekIndex = 2
        '        SortFlag = True
        '        SterileFlag = True
        '    Else
        '        LabLeaveCalendarView.SelectMinutes = 120
        '        LabLeaveCalendarView.WeekIndex = 1
        '        SortFlag = False
        '        SterileFlag = False
        '    End If
        'End If
        'LabLeaveCalendarView.Form.ChangeDate()
        'CytometerScheduleViewWeekToggleEventHandler()

        'LabLeaveCalendarView.Form.ReflectCurrentCyto()

        'CytometerToView()

        'LabLeaveCalendarView.ByPass = False

    End Sub

    'Private mFlowLabUserPresistence = Nothing
    'Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
    '    Get
    '        If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
    '        Return mFlowLabUserPresistence
    '    End Get
    'End Property

    'Private mAppointmentInfo As CytometerScheduleDatabase.AppointmentInfo
    'Public Property AppointmentInfo() As CytometerScheduleDatabase.AppointmentInfo
    '    Get
    '        Return mAppointmentInfo
    '    End Get
    '    Set(ByVal value As CytometerScheduleDatabase.AppointmentInfo)
    '        mAppointmentInfo = value
    '    End Set
    'End Property

    'Private mAppointmentPresenter As AppointmentPresenter
    'Public ReadOnly Property AppointmentPresenter() As AppointmentPresenter
    '    Get
    '        If mAppointmentPresenter Is Nothing Then mAppointmentPresenter = New AppointmentPresenter
    '        Return mAppointmentPresenter
    '    End Get
    'End Property

    Private Sub CytometerScheduleViewCellAddClickEventHandler()

        'If LabLeaveCalendarView.CytometerIndex = 0 Then
        '    MsgBox("Select a Cytometer in pulldown", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        If LabLeaveCalendarView.DayIndex = 0 Or LabLeaveCalendarView.DayIndex = 6 Then
            If MsgBox("You want a Weekend appointment?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub
        End If

        ' xyzzy

        'AppointmentPresenter.SelectMinutes = LabLeaveCalendarView.SelectMinutes
        'AppointmentPresenter.DayIndex = LabLeaveCalendarView.DayIndex
        'AppointmentPresenter.TimeIndex = LabLeaveCalendarView.TimeIndex

        'AppointmentPresenter.CurrentCytometer = LabLeaveCalendarView.CurrentCytometer

        ''        AppointmentPresenter.OldEntry = CytometerScheduleView.OldEntry

        'AppointmentPresenter.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList

        'AppointmentPresenter.CurrentWeeklySchedule = CurrentWeeklySchedule

        'AppointmentPresenter.OpenPresenterAdd()

        'If Not AppointmentPresenter.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNothing Then

        '    ScheduleRetrieval()

        '    DataToView()

        '    CytometerToView()

        'End If

    End Sub


    'Private mCytometerSchedule As CytometerScheduleModel.CytometerSchedule
    'Public Property CytometerSchedule() As CytometerScheduleModel.CytometerSchedule
    '    Get
    '        Return mCytometerSchedule
    '    End Get
    '    Set(ByVal value As CytometerScheduleModel.CytometerSchedule)
    '        mCytometerSchedule = value
    '    End Set
    'End Property

    'Private mCurrentWeeklySchedule As CytometerScheduleModel.WeeklySchedule
    'Public Property CurrentWeeklySchedule() As CytometerScheduleModel.WeeklySchedule
    '    Get
    '        Return mCurrentWeeklySchedule
    '    End Get
    '    Set(value As CytometerScheduleModel.WeeklySchedule)
    '        mCurrentWeeklySchedule = value
    '    End Set
    'End Property

    'Private mFullWeeklySchedule As List(Of CytometerScheduleDatabase.AppointmentInfo)
    'Public Property FullWeeklySchedule() As List(Of CytometerScheduleDatabase.AppointmentInfo)
    '    Get
    '        Return mFullWeeklySchedule
    '    End Get
    '    Set(value As List(Of CytometerScheduleDatabase.AppointmentInfo))
    '        mFullWeeklySchedule = value
    '    End Set
    'End Property

    ' abccb load
    Private Sub OneTimeInit()

        LabLeaveCalendarView.InitializingFlag = True
        LabLeaveCalendarView.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList
        LabLeaveCalendarView.DateList = (From row In CalendarDates.ListOfWeekDates.GetRange(7, 7) Select row.ToShortDateString).ToList
        'LabLeaveCalendarView.ScheduleViewList = New CytometerScheduleView.ScheduleViewList
        LabLeaveCalendarView.FullListOfStartDates = (From row In CalendarModel.SharedCalendarDates.FullListOfStartDates Select row.ToLongDateString).ToList

    End Sub

    ' abccb week, load
    Private Sub DataToView()

        'LabLeaveCalendarView.ScheduleViewList.ScheduleEntries = New List(Of CytometerScheduleView.ScheduleViewInfo)

        'For Each item In FullWeeklySchedule
        '    LabLeaveCalendarView.AptDateIndex = LabLeaveCalendarView.DateList.IndexOf(item.AptTime.ToShortDateString)
        '    LabLeaveCalendarView.AptDateTime = item.AptTime
        '    LabLeaveCalendarView.AptUser = item.AptUser

        '    LabLeaveCalendarView.CurrentViewInfo = New CytometerScheduleView.ScheduleViewInfo
        '    LabLeaveCalendarView.CurrentViewInfo.DayColIndex = LabLeaveCalendarView.AptDateIndex
        '    LabLeaveCalendarView.CurrentViewInfo.TimeRowIndex = LabLeaveCalendarView.TimeList.IndexOf(LabLeaveCalendarView.AptDateTime.ToLongTimeString)
        '    LabLeaveCalendarView.CurrentViewInfo.AptUser = LabLeaveCalendarView.AptUser
        '    LabLeaveCalendarView.CurrentViewInfo.ScheduleDescription = item.AptDescription
        '    LabLeaveCalendarView.CurrentViewInfo.CellColor = System.Drawing.Color.Yellow
        '    LabLeaveCalendarView.CurrentViewInfo.TimeBlocks = item.AptLength / 30

        '    LabLeaveCalendarView.ScheduleViewList.ScheduleEntries.Add(LabLeaveCalendarView.CurrentViewInfo)

        'Next
        'LabLeaveCalendarView.ScheduleViewList.DefineUserColors()
        'LabLeaveCalendarView.ScheduleViewList.AssignColors()

    End Sub

    Private mCalendarDates = Nothing
    Public Property CalendarDates() As CalendarModel.CalendarDates
        Get
            '            If mCalendarDates Is Nothing Then mCalendarDates = New CalendarModel.CalendarDates
            Return mCalendarDates
        End Get
        Set(value As CalendarModel.CalendarDates)
            mCalendarDates = value
        End Set
    End Property

    Public Class ScheduleLocationInfo

        Private mLeaveInfo As LabLeaveDatabase.LabLeaveInfo
        Public Property LeaveInfo() As LabLeaveDatabase.LabLeaveInfo
            Get
                Return mLeaveInfo
            End Get
            Set(ByVal value As LabLeaveDatabase.LabLeaveInfo)
                mLeaveInfo = value
            End Set
        End Property

        Private mCalendarIndex As Integer
        Public Property CalendarIndex() As Integer
            Get
                Return mCalendarIndex
            End Get
            Set(ByVal value As Integer)
                mCalendarIndex = value
            End Set
        End Property

        Private mUserIndex As Integer
        Public Property UserIndex() As Integer
            Get
                Return mUserIndex
            End Get
            Set(ByVal value As Integer)
                mUserIndex = value
            End Set
        End Property

    End Class

    Private mCalendarItemList As List(Of ScheduleLocationInfo)
    Public Property CalendarItemList() As List(Of ScheduleLocationInfo)
        Get
            Return mCalendarItemList
        End Get
        Set(ByVal value As List(Of ScheduleLocationInfo))
            mCalendarItemList = value
        End Set
    End Property

    Private mFirstDate As Date
    Public Property FirstDate() As Date
        Get
            Return mFirstDate
        End Get
        Set(ByVal value As Date)
            mFirstDate = value
        End Set
    End Property

    Private Sub TestScheduleRetrieval()

        ' abccb week, load

        LeaveInfoList = New LabLeaveDatabase.LeaveInfoList
        CalendarItemList = New List(Of ScheduleLocationInfo)

        FirstDate = CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex)

        For Each item In LeaveInfoList.LabLeaveInfoList
            Dim daysAgo = DateDiff(DateInterval.Day, FirstDate, item.LeaveDate)
            Dim user = item.Username
            Dim userindex = Operators.IndexOf(item.Username)
            Dim ScheduleLocationInfo = New ScheduleLocationInfo
            ScheduleLocationInfo.CalendarIndex = daysAgo

            ScheduleLocationInfo.UserIndex = userindex
            ScheduleLocationInfo.LeaveInfo = item

            CalendarItemList.Add(ScheduleLocationInfo)

            Dim info = TestTableView.CalendarCellInfoList.CellInfoList.Item(TestTableView.RowColMapList(daysAgo).RowIndex).Item(TestTableView.RowColMapList(daysAgo).ColIndex).DayPanel
            If Not userindex = -1 Then info.Controls(1).Controls(userindex).BackColor = TestTableView.UserColorList(userindex)

        Next

        'CurrentWeeklySchedule = New CytometerScheduleModel.WeeklySchedule(CytometerScheduleModel.CytometerSchedule.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))
        'FullWeeklySchedule = CurrentWeeklySchedule.FullWeeklySchedule
        'LabLeaveCalendarView.ScheduleViewList = New CytometerScheduleView.ScheduleViewList
        CalendarDates = New CalendarModel.CalendarDates(CalendarModel.SharedCalendarDates.FullListOfStartDates(TestTableView.WeekIndex))
        CalendarDates.WeeksToDisplay = CalendarModel.SharedCalendarDates.WeekCount

        '        LabLeaveCalendarView.TimeSlotList = CalendarDates.TimeSlotList

        TestTableView.CalendarCellInfoList.ChangeStartDate(CalendarModel.SharedCalendarDates.FullListOfStartDates(TestTableView.WeekIndex))

        'LabLeaveCalendarView.ListOfNumDates = New List(Of Integer)
        'For Each item In CalendarDates.ListOfWeekDates
        '    LabLeaveCalendarView.ListOfNumDates.Add(item.Day)
        'Next
        '        LabLeaveCalendarView.ListOfNumDates = CalendarDates.ListOfWeekNumDates()
        'LabLeaveCalendarView.DateList = (From row In CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7) Select row.ToShortDateString).ToList

    End Sub

    Private Sub ScheduleRetrieval()

        ' abccb week, load

        LeaveInfoList = New LabLeaveDatabase.LeaveInfoList

        FirstDate = CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex)

        'CurrentWeeklySchedule = New CytometerScheduleModel.WeeklySchedule(CytometerScheduleModel.CytometerSchedule.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))
        'FullWeeklySchedule = CurrentWeeklySchedule.FullWeeklySchedule
        'LabLeaveCalendarView.ScheduleViewList = New CytometerScheduleView.ScheduleViewList
        CalendarDates = New CalendarModel.CalendarDates(CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))
        CalendarDates.WeeksToDisplay = CalendarModel.SharedCalendarDates.WeekCount

        LabLeaveCalendarView.TimeSlotList = CalendarModel.SharedCalendarDates.TimeSlotList

        TestTableView.CalendarCellInfoList.ChangeStartDate(CalendarModel.SharedCalendarDates.FullListOfStartDates(LabLeaveCalendarView.WeekIndex))

        'LabLeaveCalendarView.ListOfNumDates = New List(Of Integer)
        'For Each item In CalendarDates.ListOfWeekDates
        '    LabLeaveCalendarView.ListOfNumDates.Add(item.Day)
        'Next
        '        LabLeaveCalendarView.ListOfNumDates = CalendarDates.ListOfWeekNumDates()
        'LabLeaveCalendarView.DateList = (From row In CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7) Select row.ToShortDateString).ToList

    End Sub

    Private mLeaveInfoList As LabLeaveDatabase.LeaveInfoList
    Public Property LeaveInfoList() As LabLeaveDatabase.LeaveInfoList
        Get
            Return mLeaveInfoList
        End Get
        Set(ByVal value As LabLeaveDatabase.LeaveInfoList)
            mLeaveInfoList = value
        End Set
    End Property

    ' abccb load
    Private Sub CytometerScheduleViewLoadEventHandler()

        OneTimeInit()



        'LabLeaveCalendarView.TimeSlotList = CalendarDates.TimeSlotList
        'LabLeaveCalendarView.ListOfNumDates = CalendarDates.ListOfWeekNumDates()

        ScheduleRetrieval()

        'LabLeaveCalendarView.ListOfNumDates = CurrentWeeklySchedule.ListOfWeekNumDates()
        LabLeaveCalendarView.Form.AssignDayOfMonth()

        DataToView()

        LabLeaveCalendarView.Form.ReflectCytometers()

        LabLeaveCalendarView.InitializingFlag = False

        LabLeaveCalendarView.Form.ReflectDateList()

    End Sub
End Class
