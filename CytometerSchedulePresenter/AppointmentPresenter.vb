Imports CytometerScheduleDatabase
Imports CytometerScheduleModel
Imports CytometerScheduleView

Public Class AppointmentPresenter

    Private mManageAppointmentView As CytometerScheduleView.ManageAppointmentView
    Public Property ManageAppointmentView() As CytometerScheduleView.ManageAppointmentView
        Get
            Return mManageAppointmentView
        End Get
        Set(ByVal value As CytometerScheduleView.ManageAppointmentView)
            mManageAppointmentView = value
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

    Private mDatabaseAction As TypeLibrary.CustomTypes.AppointmentState = TypeLibrary.CustomTypes.AppointmentState.ExperNothing
    Public Property DatabaseAction() As TypeLibrary.CustomTypes.AppointmentState
        Get
            Return mDatabaseAction
        End Get
        Set(ByVal value As TypeLibrary.CustomTypes.AppointmentState)
            mDatabaseAction = value
        End Set
    End Property

    Private mCurrentWeeklySchedule As CytometerScheduleModel.WeeklySchedule
    Public Property CurrentWeeklySchedule() As CytometerScheduleModel.WeeklySchedule
        Get
            Return mCurrentWeeklySchedule
        End Get
        Set(value As CytometerScheduleModel.WeeklySchedule)
            mCurrentWeeklySchedule = value
        End Set
    End Property

    Private mOldEntry As ScheduleViewInfo
    Public Property OldEntry() As ScheduleViewInfo
        Get
            Return mOldEntry
        End Get
        Set(ByVal value As ScheduleViewInfo)
            mOldEntry = value
        End Set
    End Property

    Public Sub OpenPresenterUpdate()

        ManageAppointmentView = New CytometerScheduleView.ManageAppointmentView
        ManageAppointmentView.FlowUserPresistentList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        ManageAppointmentView.UserInfoList = (From row In FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserInfoList Order By row.Firstname).ToList
        ManageAppointmentView.CytometerList = CytometerList
        ManageAppointmentView.DateList = CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7)
        ManageAppointmentView.TimeList = CurrentWeeklySchedule.TimeList

        ManageAppointmentView.SortFlag = SortFlag
        ManageAppointmentView.SterileFlag = OldEntry.AptSterile

        ' abccb weekly
        ManageAppointmentView.CurrentUser = OldEntry.AptUser
        ManageAppointmentView.AptDate = ManageAppointmentView.DateList(OldEntry.DayColIndex)
        ManageAppointmentView.SelectTime = CurrentWeeklySchedule.TimeList(OldEntry.TimeRowIndex)
        ManageAppointmentView.SelectMinutes = OldEntry.TimeBlocks * 30
        ManageAppointmentView.CurrentDescription = OldEntry.ScheduleDescription
        ManageAppointmentView.CurrentOperator = OldEntry.AptOperator

        Dim idx = CytometerList.IndexOf(OldEntry.AptCytometer)

        Dim cyt = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Where row.CytoName = OldEntry.AptCytometer Select row.CytoSerial).First.ToString

        ManageAppointmentView.OriginalCyto = cyt
        ManageAppointmentView.OriginalTime = DateAndTime(ManageAppointmentView.AptDate, ManageAppointmentView.SelectTime)

        AddHandler ManageAppointmentView.SaveEvent, AddressOf ManageAppointmentViewSaveEventHandler
        AddHandler ManageAppointmentView.DeleteEvent, AddressOf ManageAppointmentViewDeleteEventHandler
        AddHandler ManageAppointmentView.LoadEvent, AddressOf ManageAppointmentViewLoadEventHandler

        ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperUpdate

        ManageAppointmentView.OpenForm()

        DatabaseAction = ManageAppointmentView.DatabaseAction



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

    Private Sub ManageAppointmentViewLoadEventHandler()

        ManageAppointmentView.CurrentCytometer = CurrentCytometer
        ManageAppointmentView.Form.ReflectFirstname()
        ManageAppointmentView.Form.ReflectOperators()
        ManageAppointmentView.Form.ReflectUsers()
        ManageAppointmentView.Form.ReflectCytometers()
        ManageAppointmentView.Form.InitDates()
        ManageAppointmentView.Form.ReflectTimes()
        ManageAppointmentView.Form.ReflectLength()
        ManageAppointmentView.Form.ReflectDate()
        ManageAppointmentView.Form.ReflectDescription()
        ManageAppointmentView.Form.ReflectSterile()

    End Sub

    Private mAppointmentInfo As CytometerScheduleDatabase.AppointmentInfo
    Public Property AppointmentInfo() As CytometerScheduleDatabase.AppointmentInfo
        Get
            Return mAppointmentInfo
        End Get
        Set(ByVal value As CytometerScheduleDatabase.AppointmentInfo)
            mAppointmentInfo = value
        End Set
    End Property

    Private Function DateAndTime(dat As DateTime, tim As DateTime) As DateTime

        DateAndTime = dat.Date + tim.TimeOfDay

    End Function

    Private mAppointmentScheduler As CytometerScheduleDatabase.AppointmentSchedulerDB
    Public Property AppointmentScheduler() As CytometerScheduleDatabase.AppointmentSchedulerDB
        Get
            Return mAppointmentScheduler
        End Get
        Set(ByVal value As CytometerScheduleDatabase.AppointmentSchedulerDB)
            mAppointmentScheduler = value
        End Set
    End Property

    Private Sub UpdateViewToDatabase()

        AppointmentInfo = New CytometerScheduleDatabase.AppointmentInfo
        AppointmentInfo.AptCyto = CytometerScheduleModel.CytometerSchedule.CytoInfoList(ManageAppointmentView.CytometerIndex).CytoSerial
        AppointmentInfo.AptDate = ManageAppointmentView.AptDate.ToLongDateString
        AppointmentInfo.AptDescription = ManageAppointmentView.CurrentDescription
        If ManageAppointmentView.OfflineFlag Then
            AppointmentInfo.AptLength = (CurrentWeeklySchedule.TimeList.Count) * 30
            AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, CurrentWeeklySchedule.TimeList(0))
        Else
            AppointmentInfo.AptLength = ManageAppointmentView.SelectMinutes
            AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, ManageAppointmentView.SelectTime)
        End If
        AppointmentInfo.AptUser = ManageAppointmentView.CurrentUser
        AppointmentInfo.AptOperator = ManageAppointmentView.CurrentOperator

        AppointmentInfo.OriginalCyto = ManageAppointmentView.OriginalCyto
        AppointmentInfo.OriginalTime = ManageAppointmentView.OriginalTime
        AppointmentInfo.AptSterile = ManageAppointmentView.SterileFlag

        AppointmentScheduler = New CytometerScheduleDatabase.AppointmentSchedulerDB(AppointmentInfo)

        AppointmentScheduler.UpdateAppointment()

    End Sub

    Private Sub ManageAppointmentViewDeleteEventHandler()

        If ManageAppointmentView.CancelFlag Then
            UpdateWithCancelDatabase()
        Else
            DeleteFromDatabase()
        End If

    End Sub

    Private Sub DeleteFromDatabase()

        AppointmentInfo = New CytometerScheduleDatabase.AppointmentInfo
        AppointmentInfo.AptCyto = CytometerScheduleModel.CytometerSchedule.CytoInfoList(ManageAppointmentView.CytometerIndex).CytoSerial
        AppointmentInfo.AptDate = ManageAppointmentView.AptDate.ToLongDateString
        AppointmentInfo.AptDescription = ManageAppointmentView.CurrentDescription
        AppointmentInfo.AptLength = ManageAppointmentView.SelectMinutes
        AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, ManageAppointmentView.SelectTime)
        AppointmentInfo.AptUser = ManageAppointmentView.CurrentUser
        AppointmentInfo.AptOperator = ManageAppointmentView.CurrentOperator

        AppointmentScheduler = New CytometerScheduleDatabase.AppointmentSchedulerDB(AppointmentInfo)

        AppointmentScheduler.DeleteAppointment()

    End Sub

    Private Sub UpdateWithCancelDatabase()

        AppointmentInfo = New CytometerScheduleDatabase.AppointmentInfo
        AppointmentInfo.AptCyto = CytometerScheduleModel.CytometerSchedule.CytoInfoList(ManageAppointmentView.CytometerIndex).CytoSerial
        AppointmentInfo.AptDate = ManageAppointmentView.AptDate.ToLongDateString
        AppointmentInfo.AptDescription = ManageAppointmentView.CurrentDescription
        AppointmentInfo.AptLength = ManageAppointmentView.SelectMinutes
        AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, ManageAppointmentView.SelectTime)
        AppointmentInfo.AptUser = ManageAppointmentView.CurrentUser
        AppointmentInfo.AptOperator = ManageAppointmentView.CurrentOperator

        AppointmentScheduler = New CytometerScheduleDatabase.AppointmentSchedulerDB(AppointmentInfo)

        AppointmentScheduler.CancelUpdateAppointment()

    End Sub

    Private Sub SaveViewToDatabase()


        AppointmentInfo = New CytometerScheduleDatabase.AppointmentInfo
        AppointmentInfo.AptCyto = ManageAppointmentView.CurrentCytometer
        AppointmentInfo.AptCyto = CytometerScheduleModel.CytometerSchedule.CytoInfoList(ManageAppointmentView.CytometerIndex).CytoSerial
        AppointmentInfo.AptDate = ManageAppointmentView.AptDate.ToLongDateString
        AppointmentInfo.AptDescription = ManageAppointmentView.CurrentDescription

        If ManageAppointmentView.OfflineFlag Then
            AppointmentInfo.AptLength = (CurrentWeeklySchedule.TimeList.Count) * 30
            AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, CurrentWeeklySchedule.TimeList(0))
        Else
            AppointmentInfo.AptLength = ManageAppointmentView.SelectMinutes
            AppointmentInfo.AptTime = DateAndTime(ManageAppointmentView.AptDate, ManageAppointmentView.SelectTime)
        End If

        AppointmentInfo.AptUser = ManageAppointmentView.CurrentUser
        AppointmentInfo.AptOperator = ManageAppointmentView.CurrentOperator
        AppointmentInfo.AptSterile = ManageAppointmentView.SterileFlag

        AppointmentScheduler = New CytometerScheduleDatabase.AppointmentSchedulerDB(AppointmentInfo)

        AppointmentScheduler.RecordAppointment()

    End Sub

    Private Sub ManageAppointmentViewSaveEventHandler()

        If ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNew Then
            SaveViewToDatabase()
        ElseIf ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperUpdate Then
            UpdateViewToDatabase()
        End If

    End Sub

    Private mTimeIndex As Integer
    Public Property TimeIndex() As Integer
        Get
            Return mTimeIndex
        End Get
        Set(ByVal value As Integer)
            mTimeIndex = value
        End Set
    End Property

    Private mDayIndex As Integer
    Public Property DayIndex() As Integer
        Get
            Return mDayIndex
        End Get
        Set(ByVal value As Integer)
            mDayIndex = value
        End Set
    End Property

    Private mSelectMinutes As Integer
    Public Property SelectMinutes() As Integer
        Get
            Return mSelectMinutes
        End Get
        Set(ByVal value As Integer)
            mSelectMinutes = value
        End Set
    End Property

    Public Property SortFlag As Boolean
    Public Property SterileFlag As Boolean

    Public Sub OpenPresenterAdd()

        ManageAppointmentView = New CytometerScheduleView.ManageAppointmentView
        ManageAppointmentView.FlowUserPresistentList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        ManageAppointmentView.UserInfoList = (From row In FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserInfoList Order By row.Firstname).ToList
        ManageAppointmentView.CytometerList = CytometerList
        ManageAppointmentView.DateList = CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7)
        ManageAppointmentView.AptDate = ManageAppointmentView.DateList(DayIndex)
        ManageAppointmentView.TimeList = CurrentWeeklySchedule.TimeList
        ManageAppointmentView.SelectTime = CurrentWeeklySchedule.TimeList(TimeIndex)
        ManageAppointmentView.SelectMinutes = SelectMinutes

        SortFlag = CurrentCytometer.ToLower.Contains("s6") Or CurrentCytometer.ToLower.Contains("fusion")
        ManageAppointmentView.SterileFlag = SortFlag
        ManageAppointmentView.SortFlag = SortFlag

        AddHandler ManageAppointmentView.SaveEvent, AddressOf ManageAppointmentViewSaveEventHandler
        AddHandler ManageAppointmentView.DeleteEvent, AddressOf ManageAppointmentViewDeleteEventHandler
        AddHandler ManageAppointmentView.LoadEvent, AddressOf ManageAppointmentViewLoadEventHandler

        ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNew

        ' abccb week
        ManageAppointmentView.OpenForm()

        DatabaseAction = ManageAppointmentView.DatabaseAction

    End Sub


End Class
