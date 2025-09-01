Imports CytometerScheduleDatabase
Imports Microsoft.VisualBasic.ApplicationServices

Public Class NotifyPresenter


    Private mNotifyView = Nothing
    Public Property NotifyView() As CytometerScheduleView.NotifyView
        Get
            If mNotifyView Is Nothing Then mNotifyView = New CytometerScheduleView.NotifyView
            Return mNotifyView
        End Get
        Set(value As CytometerScheduleView.NotifyView)
            mNotifyView = value
        End Set
    End Property

    Private mScheduleByWeeks As CytometerScheduleModel.ScheduleByWeeks
    Public Property ScheduleByWeeks() As CytometerScheduleModel.ScheduleByWeeks
        Get
            Return mScheduleByWeeks
        End Get
        Set(ByVal value As CytometerScheduleModel.ScheduleByWeeks)
            mScheduleByWeeks = value
        End Set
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

    Public Sub OpenPresenter()

        NotifyView = New CytometerScheduleView.NotifyView
        ScheduleByWeeks = New CytometerScheduleModel.ScheduleByWeeks(NotifyView.WeekCount)

        NotifyView.UserList = (From row In ScheduleByWeeks.CurrentScheduleList Select row.AptUser Order By AptUser).Distinct.ToList

        AddHandler NotifyView.LoadEvent, AddressOf NotifyViewLoadEventHandler
        AddHandler NotifyView.SelectUserEvent, AddressOf NotifyViewSelectUserEventHandler
        AddHandler NotifyView.SendEmailEvent, AddressOf NotifyViewSendEmailEventHandler
        AddHandler NotifyView.ChangeWeekCountEvent, AddressOf NotifyViewChangeWeekCountEventHandler

        NotifyView.OpenForm()

    End Sub

    Private Sub NotifyViewChangeWeekCountEventHandler()

        ScheduleByWeeks = New CytometerScheduleModel.ScheduleByWeeks(NotifyView.WeekCount)

        NotifyView.UserList = (From row In ScheduleByWeeks.CurrentScheduleList Select row.AptUser Order By AptUser).Distinct.ToList

        NotifyView.Form.ReflectUsers()

    End Sub

    Private mEmailAppointments As NetworkingClasses.EMailAppointments
    Public Property EmailAppointments() As NetworkingClasses.EMailAppointments
        Get
            Return mEmailAppointments
        End Get
        Set(ByVal value As NetworkingClasses.EMailAppointments)
            mEmailAppointments = value
        End Set
    End Property

    Private Sub EmailAll(usr As String)

        EmailAppointments = New NetworkingClasses.EMailAppointments(usr)
        EmailAppointments.SubjectText = String.Format("{0} Appointments", NotifyView.ScheduleList.Count / 2)

        ' dgp xyzzy 
        EmailAppointments.AppointmentList = NotifyView.ScheduleList
        EmailAppointments.CreateBody()
        EmailAppointments.SendEmail()

    End Sub


    Private Sub EmailCurrent(usr As String)

        NotifyView.Status = String.Format("Email to {0}", usr)
        NotifyView.Form.ReflectStatus()

        EmailAppointments = New NetworkingClasses.EMailAppointments(usr)
        EmailAppointments.SubjectText = String.Format("{0} Appointments", NotifyView.ScheduleList.Count / 2)

        ' dgp xyzzy 
        EmailAppointments.AppointmentList = NotifyView.ScheduleList
        EmailAppointments.CreateBody()
        EmailAppointments.SendEmail()

    End Sub

    Private Sub EmailAll()

        For Each usr In NotifyView.UserList
            SelectUser(usr)
            EmailCurrent(usr)
        Next

    End Sub
    Private Sub NotifyViewSendEmailEventHandler()

        If NotifyView.EmailCurrentFlag Then
            EmailCurrent(NotifyView.CurrentUser)
        Else
            EmailAll()
        End If

    End Sub

    Private mAppointmentScheduleTableAdapter = Nothing
    Public ReadOnly Property AppointmentScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerInfoTableAdapter
        Get
            If mAppointmentScheduleTableAdapter Is Nothing Then mAppointmentScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerInfoTableAdapter
            Return mAppointmentScheduleTableAdapter
        End Get
    End Property


    Private mCytoDictionary = Nothing
    Public ReadOnly Property CytoDictionary() As Dictionary(Of String, String)
        Get
            If mCytoDictionary Is Nothing Then mCytoDictionary = AppointmentScheduleTableAdapter.GetData.[Select](Function(t) New With
                                                                        {t.CytometerSerial, t.CytometerName}).ToDictionary(
                                                                        Function(t) t.CytometerSerial, Function(t) t.CytometerName)

            Return mCytoDictionary
        End Get
    End Property

    Private Sub SelectUser(usr As String)

        Dim info = (From row In ScheduleByWeeks.CurrentScheduleList Where row.AptUser = usr Order By row.AptDate).ToList

        NotifyView.ScheduleList = New List(Of String)
        For Each item In info
            NotifyView.ScheduleList.Add(String.Format("Cytometer {0,15} {1}",
                                                      CytoDictionary.Item(item.OriginalCyto), item.AptDescription))
            NotifyView.ScheduleList.Add(String.Format("{0}{1}{2} {3,10} {4} Minutes {5}", vbTab, vbTab,
                                                      item.AptDate.ToShortDateString, item.AptDate.DayOfWeek, item.AptTime.ToLongTimeString,
                                                      item.AptLength))
        Next

    End Sub

    Private Sub NotifyViewSelectUserEventHandler()

        SelectUser(NotifyView.CurrentUser)

        NotifyView.Form.ReflectAppointments()

    End Sub

    Private Sub NotifyViewLoadEventHandler()

        NotifyView.Form.ReflectUsers()

        NotifyView.Status = String.Format("{0} users in {1} appointments", NotifyView.UserList.Count, ScheduleByWeeks.CurrentScheduleList.Count)
        NotifyView.Form.ReflectStatus()

    End Sub

End Class
