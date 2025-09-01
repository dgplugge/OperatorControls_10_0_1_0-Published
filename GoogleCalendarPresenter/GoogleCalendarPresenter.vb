Public Class GoogleCalendarPresenter

    Private mGoogleCalendarView = Nothing
    Public ReadOnly Property GoogleCalendarView() As GoogleCalendarView.GoogleCalendarView
        Get
            If mGoogleCalendarView Is Nothing Then mGoogleCalendarView = New GoogleCalendarView.GoogleCalendarView
            Return mGoogleCalendarView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler GoogleCalendarView.LoadEvent, AddressOf GoogleCalendarViewLoadEventHandler
        GoogleCalendarView.OpenForm()

    End Sub

    Private Sub GoogleCalendarViewLoadEventHandler()


    End Sub

End Class
