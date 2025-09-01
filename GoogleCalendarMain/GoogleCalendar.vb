Module GoogleCalendar

    Private mGoogleCalendarPresenter As GoogleCalendarPresenter.GoogleCalendarPresenter
    Public ReadOnly Property GoogleCalendarPresenter() As GoogleCalendarPresenter.GoogleCalendarPresenter
        Get
            If mGoogleCalendarPresenter Is Nothing Then mGoogleCalendarPresenter = New GoogleCalendarPresenter.GoogleCalendarPresenter
            Return mGoogleCalendarPresenter
        End Get
    End Property

    Public Sub Main()

        GoogleCalendarPresenter.OpenPresenter()

    End Sub


End Module
