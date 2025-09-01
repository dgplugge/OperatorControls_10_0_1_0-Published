Public Class CytometerSchedulePresenter

    Private mCytometerScheduleView = Nothing
    Public Property CytometerScheduleView() As CytometerScheduleView.CytometerScheduleView
        Get
            If mCytometerScheduleView Is Nothing Then mCytometerScheduleView = New CytometerScheduleView.CytometerScheduleView
            Return mCytometerScheduleView
        End Get
        Set(value As CytometerScheduleView.CytometerScheduleView)
            mCytometerScheduleView = value
        End Set
    End Property

    Public Sub GetVolume()

        Dim uDrive = "C"
        Dim disk As System.Management.ManagementObject = New System.Management.ManagementObject("win32_logicaldisk.deviceid=""" + uDrive + ":""")
        disk.Get()
        Dim SerialNumber As String = disk("VolumeSerialNumber").ToString()

    End Sub

    Public Sub OpenPresenter()

        GetVolume()

        CytometerScheduleView = New CytometerScheduleView.CytometerScheduleView
        CytometerSchedule = New CytometerScheduleModel.CytometerSchedule(BeginningOfThisWeek)

        CurrentWeeklySchedule = New CytometerScheduleModel.WeeklySchedule(CytometerSchedule.FullListOfStartDates(CytometerScheduleView.WeekIndex))

        CytometerScheduleView.TimeList = CurrentWeeklySchedule.TimeList

        CytometerScheduleView.LocalPath = CytometerScheduleModel.AppointmentSettings.LocalPath
        CytometerScheduleView.ServerPath = CytometerScheduleModel.AppointmentSettings.ServerPath
        CytometerScheduleView.CurrentExportPath = CytometerScheduleModel.AppointmentSettings.ServerPath
        If CytometerScheduleView.LocalFlag Then CytometerScheduleView.CurrentExportPath = CytometerScheduleModel.AppointmentSettings.LocalPath

        AddHandler CytometerScheduleView.LoadEvent, AddressOf CytometerScheduleViewLoadEventHandler
        AddHandler CytometerScheduleView.CellAddClickEvent, AddressOf CytometerScheduleViewCellAddClickEventHandler
        AddHandler CytometerScheduleView.CellUpdateClickEvent, AddressOf CytometerScheduleViewCellUpdateClickEventHandler
        AddHandler CytometerScheduleView.CytometerSelectEvent, AddressOf CytometerScheduleViewCytometerSelectEventHandler
        AddHandler CytometerScheduleView.WeekToggleEvent, AddressOf CytometerScheduleViewWeekToggleEventHandler
        AddHandler CytometerScheduleView.ExportEvent, AddressOf CytometerScheduleViewExportEventHandler
        AddHandler CytometerScheduleView.PathChangeEvent, AddressOf CytometerScheduleViewPathChangeEventHandler
        AddHandler CytometerScheduleView.PastDatesEvent, AddressOf CytometerScheduleViewPastDatesEventHandler
        AddHandler CytometerScheduleView.PastDatesFlagEvent, AddressOf CytometerScheduleViewPastDatesFlagEventHandler
        CytometerScheduleView.OpenForm()

    End Sub

    Private mBeginningOfThisWeek As Date = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
    Public ReadOnly Property BeginningOfThisWeek() As Date
        Get
            Return mBeginningOfThisWeek
        End Get
    End Property

    Private Sub CytometerScheduleViewPastDatesFlagEventHandler()

        If Not CytometerScheduleView.PastDateFlag Then
            ' reset to current date list
            CytometerSchedule = New CytometerScheduleModel.CytometerSchedule(BeginningOfThisWeek)
            CytometerScheduleView.FullListOfStartDates = (From row In CytometerSchedule.FullListOfStartDates Select row.ToLongDateString).ToList
            CytometerScheduleView.Form.ReflectDateList()
        End If

    End Sub

    Private Sub CytometerScheduleViewPastDatesEventHandler()

        CytometerSchedule = New CytometerScheduleModel.CytometerSchedule(CytometerScheduleView.PastDateStart)

        ' set to past dates in list
        CytometerScheduleView.FullListOfStartDates = (From row In CytometerSchedule.FullListOfStartDates Select row.ToLongDateString).ToList
        CytometerScheduleView.Form.ReflectDateList()

    End Sub

    Private Sub CytometerScheduleViewPathChangeEventHandler()

        If CytometerScheduleView.LocalFlag Then CytometerScheduleModel.AppointmentSettings.LocalPath = CytometerScheduleView.CurrentExportPath

    End Sub

    Private mEPPlusExcel As CytometerScheduleEPPlus.CytometerScheduleExcel
    Public Property EPPlusExcel() As CytometerScheduleEPPlus.CytometerScheduleExcel
        Get
            Return mEPPlusExcel
        End Get
        Set(ByVal value As CytometerScheduleEPPlus.CytometerScheduleExcel)
            mEPPlusExcel = value
        End Set
    End Property

    Private Sub CytometerScheduleViewExportEventHandler()

        EPPlusExcel = New CytometerScheduleEPPlus.CytometerScheduleExcel(CytometerScheduleView.BeginningOfWeek, CytometerScheduleView.BeginningOfWeek.AddDays(21))

        EPPlusExcel.AppointmentSchedulePath = CytometerScheduleView.CurrentExportPath
        EPPlusExcel.Save()
        Dim info = EPPlusExcel.Status
        Try
            Dim results = Shell("explorer " & CytometerScheduleView.CurrentExportPath, vbNormalFocus)
        Catch ex As Exception

        End Try

    End Sub

    ' abccb week
    Private Sub CytometerScheduleViewWeekToggleEventHandler()

        ScheduleRetrieval()

        CytometerScheduleView.Form.AssignDayOfMonth()

        CytometerScheduleView.Form.ClearEntireSchedule()

        DataToView()

        CytometerToView()

    End Sub

    Private Sub CytometerScheduleViewCellUpdateClickEventHandler()

        Dim rows = (From row In CytometerScheduleView.ScheduleViewList.ScheduleEntries
                    Where ((row.DayColIndex = CytometerScheduleView.DayIndex) And (row.TimeRowIndex <= CytometerScheduleView.TimeIndex) And (row.TimeRowIndex + row.TimeBlocks - 1 >= CytometerScheduleView.TimeIndex))).ToList

        If Not rows.Count = 0 Then
            CytometerScheduleView.OldEntry = rows(0)

            AppointmentPresenter.OldEntry = rows(0)

            AppointmentPresenter.SelectMinutes = CytometerScheduleView.SelectMinutes
            AppointmentPresenter.DayIndex = CytometerScheduleView.DayIndex
            AppointmentPresenter.TimeIndex = CytometerScheduleView.TimeIndex
            AppointmentPresenter.SortFlag = SortFlag
            AppointmentPresenter.SterileFlag = AppointmentPresenter.OldEntry.AptSterile
            ' xyzzy
            AppointmentPresenter.CurrentCytometer = CytometerScheduleView.CurrentCytometer

            AppointmentPresenter.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList

            AppointmentPresenter.CurrentWeeklySchedule = CurrentWeeklySchedule

            AppointmentPresenter.OpenPresenterUpdate()

            If Not AppointmentPresenter.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNothing Then

                ScheduleRetrieval()

                DataToView()

                CytometerToView()

            End If


        End If

    End Sub

    Private mCurrentCytometer As CytometerScheduleModel.CytometerInfo
    Public Property CurrentCytometer() As CytometerScheduleModel.CytometerInfo
        Get
            Return mCurrentCytometer
        End Get
        Set(ByVal value As CytometerScheduleModel.CytometerInfo)
            mCurrentCytometer = value
        End Set
    End Property


    ' abccb cytometer
    Private Sub LoadViewEntry(item As CytometerScheduleDatabase.AppointmentInfo)

        CytometerScheduleView.AptDateIndex = CytometerScheduleView.DateList.IndexOf(item.AptTime.ToShortDateString)
        CytometerScheduleView.AptDateTime = item.AptTime
        CytometerScheduleView.AptUser = item.AptUser

        CytometerScheduleView.CurrentViewInfo = New CytometerScheduleView.ScheduleViewInfo
        CytometerScheduleView.CurrentViewInfo.DayColIndex = CytometerScheduleView.AptDateIndex
        CytometerScheduleView.CurrentViewInfo.TimeRowIndex = CytometerScheduleView.TimeList.IndexOf(CytometerScheduleView.AptDateTime.ToLongTimeString)
        CytometerScheduleView.CurrentViewInfo.AptUser = CytometerScheduleView.AptUser
        CytometerScheduleView.CurrentViewInfo.AptCytometer = CytometerScheduleView.CurrentCytometer
        CytometerScheduleView.CurrentViewInfo.ScheduleDescription = item.AptDescription
        CytometerScheduleView.CurrentViewInfo.AptOperator = item.AptOperator
        CytometerScheduleView.CurrentViewInfo.AptSterile = item.AptSterile

        CytometerScheduleView.CurrentViewInfo.TimeBlocks = item.AptLength / 30

        CytometerScheduleView.ScheduleViewList.ScheduleEntries.Add(CytometerScheduleView.CurrentViewInfo)

    End Sub

    ' abccb cytometer
    Private Sub CytometerToView()

        If CytometerScheduleView.OldEntry IsNot Nothing Then CytometerScheduleView.Form.ClearUpdatedAppointment()

        CytometerScheduleView.Form.ClearAppointments()
        CytometerScheduleView.ScheduleViewList.ScheduleEntries = New List(Of CytometerScheduleView.ScheduleViewInfo)

        For Each item In FullWeeklySchedule

            If CytometerScheduleView.CytometerIndex = 0 Then
                LoadViewEntry(item)
            Else
                If item.AptCyto = CurrentCytometer.CytoSerial Then
                    LoadViewEntry(item)
                End If
            End If
        Next

        CytometerScheduleView.ScheduleViewList.AssignColors()

        CytometerScheduleView.Form.ReflectAppointments()

    End Sub

    ' abccb cytometer

    Public Property SortFlag As Boolean
    Public Property SterileFlag As Boolean


    Private Sub CytometerScheduleViewCytometerSelectEventHandler()

        CytometerScheduleView.ByPass = True
        If CytometerScheduleView.CytometerIndex = 0 Then
            CytometerScheduleView.CurrentCytoPC = ""
            CytometerScheduleView.CurrentCytoName = ""
            CytometerScheduleView.CurrentCytoRoom = ""
        Else
            CurrentCytometer = CytometerScheduleModel.CytometerSchedule.CytoInfoList(CytometerScheduleView.CytometerIndex - 1)
            CytometerScheduleView.CurrentCytoPC = CurrentCytometer.CytoPC
            CytometerScheduleView.CurrentCytoName = CurrentCytometer.CytoSerial
            CytometerScheduleView.CurrentCytoRoom = CurrentCytometer.CytoRoom
            If CurrentCytometer.CytoName.ToLower.Contains("s6") Or CurrentCytometer.CytoName.ToLower.Contains("fusion") Then
                CytometerScheduleView.SelectMinutes = 360
                CytometerScheduleView.WeekIndex = 2
                SortFlag = True
                SterileFlag = True
            Else
                CytometerScheduleView.SelectMinutes = 120
                CytometerScheduleView.WeekIndex = 1
                SortFlag = False
                SterileFlag = False
            End If
        End If
        CytometerScheduleView.Form.ChangeDate()
        CytometerScheduleViewWeekToggleEventHandler()

        CytometerScheduleView.Form.ReflectCurrentCyto()

        CytometerToView()

        CytometerScheduleView.ByPass = False

    End Sub

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Private mAppointmentInfo As CytometerScheduleDatabase.AppointmentInfo
    Public Property AppointmentInfo() As CytometerScheduleDatabase.AppointmentInfo
        Get
            Return mAppointmentInfo
        End Get
        Set(ByVal value As CytometerScheduleDatabase.AppointmentInfo)
            mAppointmentInfo = value
        End Set
    End Property

    Private mAppointmentPresenter As AppointmentPresenter
    Public ReadOnly Property AppointmentPresenter() As AppointmentPresenter
        Get
            If mAppointmentPresenter Is Nothing Then mAppointmentPresenter = New AppointmentPresenter
            Return mAppointmentPresenter
        End Get
    End Property

    Private Sub CytometerScheduleViewCellAddClickEventHandler()

        If CytometerScheduleView.CytometerIndex = 0 Then
            MsgBox("Select a Cytometer in pulldown", MsgBoxStyle.Information)
            Exit Sub
        End If

        If CytometerScheduleView.DayIndex = 0 Or CytometerScheduleView.DayIndex = 6 Then
            If MsgBox("You want a Weekend appointment?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub
        End If

        ' xyzzy

        AppointmentPresenter.SelectMinutes = CytometerScheduleView.SelectMinutes
        AppointmentPresenter.DayIndex = CytometerScheduleView.DayIndex
        AppointmentPresenter.TimeIndex = CytometerScheduleView.TimeIndex

        AppointmentPresenter.CurrentCytometer = CytometerScheduleView.CurrentCytometer

        '        AppointmentPresenter.OldEntry = CytometerScheduleView.OldEntry

        AppointmentPresenter.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList

        AppointmentPresenter.CurrentWeeklySchedule = CurrentWeeklySchedule

        AppointmentPresenter.OpenPresenterAdd()

        If Not AppointmentPresenter.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNothing Then

            ScheduleRetrieval()

            DataToView()

            CytometerToView()

        End If

    End Sub


    Private mCytometerSchedule As CytometerScheduleModel.CytometerSchedule
    Public Property CytometerSchedule() As CytometerScheduleModel.CytometerSchedule
        Get
            Return mCytometerSchedule
        End Get
        Set(ByVal value As CytometerScheduleModel.CytometerSchedule)
            mCytometerSchedule = value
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

    Private mFullWeeklySchedule As List(Of CytometerScheduleDatabase.AppointmentInfo)
    Public Property FullWeeklySchedule() As List(Of CytometerScheduleDatabase.AppointmentInfo)
        Get
            Return mFullWeeklySchedule
        End Get
        Set(value As List(Of CytometerScheduleDatabase.AppointmentInfo))
            mFullWeeklySchedule = value
        End Set
    End Property

    Public ReadOnly Property StartOfPastWeek() As Date
        Get
            Return CytometerScheduleView.PastDateStart.AddDays(-1 * CInt(CytometerScheduleView.PastDateStart.DayOfWeek))
        End Get
    End Property

    ' abccb load
    Private Sub OneTimeInit()

        CytometerScheduleView.InitializingFlag = True
        CytometerScheduleView.CytometerList = (From row In CytometerScheduleModel.CytometerSchedule.CytoInfoList Select row.CytoName).ToList
        CytometerScheduleView.DateList = (From row In CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7) Select row.ToShortDateString).ToList
        CytometerScheduleView.ScheduleViewList = New CytometerScheduleView.ScheduleViewList
        CytometerScheduleView.FullListOfStartDates = (From row In CytometerSchedule.FullListOfStartDates Select row.ToLongDateString).ToList

    End Sub

    ' abccb week, load
    Private Sub DataToView()

        CytometerScheduleView.ScheduleViewList.ScheduleEntries = New List(Of CytometerScheduleView.ScheduleViewInfo)

        For Each item In FullWeeklySchedule
            CytometerScheduleView.AptDateIndex = CytometerScheduleView.DateList.IndexOf(item.AptTime.ToShortDateString)
            CytometerScheduleView.AptDateTime = item.AptTime
            CytometerScheduleView.AptUser = item.AptUser

            CytometerScheduleView.CurrentViewInfo = New CytometerScheduleView.ScheduleViewInfo
            CytometerScheduleView.CurrentViewInfo.DayColIndex = CytometerScheduleView.AptDateIndex
            CytometerScheduleView.CurrentViewInfo.TimeRowIndex = CytometerScheduleView.TimeList.IndexOf(CytometerScheduleView.AptDateTime.ToLongTimeString)
            CytometerScheduleView.CurrentViewInfo.AptUser = CytometerScheduleView.AptUser
            CytometerScheduleView.CurrentViewInfo.ScheduleDescription = item.AptDescription
            CytometerScheduleView.CurrentViewInfo.CellColor = System.Drawing.Color.Yellow
            CytometerScheduleView.CurrentViewInfo.TimeBlocks = item.AptLength / 30

            CytometerScheduleView.ScheduleViewList.ScheduleEntries.Add(CytometerScheduleView.CurrentViewInfo)

        Next
        CytometerScheduleView.ScheduleViewList.DefineUserColors()
        CytometerScheduleView.ScheduleViewList.AssignColors()

    End Sub
    Private Sub ScheduleRetrieval()

        ' abccb week, load
        CurrentWeeklySchedule = New CytometerScheduleModel.WeeklySchedule(CytometerSchedule.FullListOfStartDates(CytometerScheduleView.WeekIndex))
        FullWeeklySchedule = CurrentWeeklySchedule.FullWeeklySchedule
        CytometerScheduleView.ScheduleViewList = New CytometerScheduleView.ScheduleViewList

        CytometerScheduleView.TimeList = CurrentWeeklySchedule.TimeList
        CytometerScheduleView.ListOfNumDates = CurrentWeeklySchedule.ListOfWeekNumDates()
        CytometerScheduleView.DateList = (From row In CurrentWeeklySchedule.ListOfWeekDates.GetRange(7, 7) Select row.ToShortDateString).ToList

    End Sub

    ' abccb load
    Private Sub CytometerScheduleViewLoadEventHandler()

        OneTimeInit()

        ScheduleRetrieval()

        CytometerScheduleView.ListOfNumDates = CurrentWeeklySchedule.ListOfWeekNumDates()
        CytometerScheduleView.Form.AssignDayOfMonth()

        DataToView()

        CytometerScheduleView.Form.ReflectCytometers()

        CytometerScheduleView.InitializingFlag = False

        CytometerScheduleView.Form.ReflectDateList()

    End Sub

End Class
