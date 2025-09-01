Imports LabLeaveView

Public Class DayLeavePresenter

    Private mDayLeaveView = Nothing
    Public Property DayLeaveView() As LabLeaveView.DayLeaveView
        Get
            If mDayLeaveView Is Nothing Then mDayLeaveView = New DayLeaveView
            Return mDayLeaveView
        End Get
        Set(ByVal value As LabLeaveView.DayLeaveView)
            mDayLeaveView = value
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

    Public Property CurrentDate As Date
    Public Property CurrentColor As Color
    Public Property Operators As List(Of String)

    Public Sub OpenPresenter()

        DayLeaveView.ActiveFlag = ActiveFlag
        DayLeaveView.UserIndex = UserIndex

        DayLeaveView.CurrentDate = CurrentDate
        DayLeaveView.CurrentColor = CurrentColor

        DayLeaveView.Operators = Operators

        If CurrentLabLeaveInfo.AllDayFlag Then
        ElseIf CurrentLabLeaveInfo.MultiDayFlag Then
            DayLeaveView.DayCount = CurrentLabLeaveInfo.DayCount
        Else
            DayLeaveView.RowIn = CalendarModel.SharedCalendarDates.TimeSlotList.IndexOf(CurrentLabLeaveInfo.TimeIn.ToLongTimeString)
            DayLeaveView.RowOut = CalendarModel.SharedCalendarDates.TimeSlotList.IndexOf(CurrentLabLeaveInfo.TimeOut.ToLongTimeString)
        End If

        DayLeaveView.TimeSlotList = CalendarModel.SharedCalendarDates.TimeSlotList

        AddHandler DayLeaveView.LoadEvent, AddressOf DayLeaveViewLoadEventHandler
        AddHandler DayLeaveView.RecordEvent, AddressOf DayLeaveViewRecordEventHandler

        DayLeaveView.OpenForm()

    End Sub

    Private mRecordLeave As LabLeaveDatabase.RecordLeave
    Public Property RecordLeave() As LabLeaveDatabase.RecordLeave
        Get
            Return mRecordLeave
        End Get
        Set(ByVal value As LabLeaveDatabase.RecordLeave)
            mRecordLeave = value
        End Set
    End Property

    Private mLabLeaveInfo As LabLeaveDatabase.LabLeaveInfo
    Public Property LabLeaveInfo() As LabLeaveDatabase.LabLeaveInfo
        Get
            Return mLabLeaveInfo
        End Get
        Set(ByVal value As LabLeaveDatabase.LabLeaveInfo)
            mLabLeaveInfo = value
        End Set
    End Property

    Public Property ActiveFlag As Boolean
    Private mUserIndex As Integer
    Public Property UserIndex() As Integer
        Get
            Return mUserIndex
        End Get
        Set(ByVal value As Integer)
            mUserIndex = value
        End Set
    End Property

    Private Sub DayLeaveViewRecordEventHandler()

        If DayLeaveView.AllDayFlag Then
            LabLeaveInfo = New LabLeaveDatabase.LabLeaveInfo(DayLeaveView.CurrentOperator, DayLeaveView.CurrentDate,
                                                             DayLeaveView.CurrentDate, DayLeaveView.CurrentDate, True, False, DayLeaveView.CurrentDate, Nothing,
                                                             DayLeaveView.Description)

        ElseIf DayLeaveView.MultiDayFlag Then
            LabLeaveInfo = New LabLeaveDatabase.LabLeaveInfo(DayLeaveView.CurrentOperator, DayLeaveView.CurrentDate,
                                                             DayLeaveView.CurrentDate, DayLeaveView.CurrentDate, False, True, DayLeaveView.CurrentDate,
                                                             DayLeaveView.DayCount, DayLeaveView.Description)

        Else

            Dim timein = New DateTime(Today.Year, Today.Month, Today.Day,
                                      CDate(DayLeaveView.TimeSlotList(DayLeaveView.RowIn)).Hour,
                                      CDate(DayLeaveView.TimeSlotList(DayLeaveView.RowIn)).Minute, 0)
            Dim timeout = New DateTime(Today.Year, Today.Month, Today.Day,
                                      CDate(DayLeaveView.TimeSlotList(DayLeaveView.RowOut)).Hour,
                                      CDate(DayLeaveView.TimeSlotList(DayLeaveView.RowOut)).Minute, 0)
            LabLeaveInfo = New LabLeaveDatabase.LabLeaveInfo(DayLeaveView.CurrentOperator, DayLeaveView.CurrentDate,
                                                             timein, timeout, False, False, DayLeaveView.CurrentDate,
                                                             DayLeaveView.DayCount, DayLeaveView.Description)
        End If

        RecordLeave = New LabLeaveDatabase.RecordLeave(LabLeaveInfo)
        If RecordLeave.RecordLeaveInfo() Then
            DayLeaveView.StatusMessage = ""
        Else
            DayLeaveView.StatusMessage = RecordLeave.ErrorMessage
        End If
        DayLeaveView.Form.ReflectStatus()

    End Sub

    Private Sub DayLeaveViewLoadEventHandler()


        If CurrentLabLeaveInfo.AllDayFlag Then
        ElseIf CurrentLabLeaveInfo.MultiDayFlag Then
            DayLeaveView.DayCount = CurrentLabLeaveInfo.DayCount
        Else
            DayLeaveView.RowIn = CalendarModel.SharedCalendarDates.TimeSlotList.IndexOf(CurrentLabLeaveInfo.TimeIn.ToLongTimeString)
            DayLeaveView.RowOut = CalendarModel.SharedCalendarDates.TimeSlotList.IndexOf(CurrentLabLeaveInfo.TimeOut.ToLongTimeString)
        End If

        DayLeaveView.Form.Text = CurrentDate
        DayLeaveView.Form.ReflectOperators()

        DayLeaveView.Form.BuildTimeSlotList()
        DayLeaveView.Form.ReflectTimeInList()

    End Sub


End Class
