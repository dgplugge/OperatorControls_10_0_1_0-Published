Public Class frmGoogleCalendar

    Private mGoogleCalendarView = Nothing
    Public ReadOnly Property GoogleCalendarView As GoogleCalendarView
        Get
            If mGoogleCalendarView Is Nothing Then mGoogleCalendarView = New GoogleCalendarView
            Return mGoogleCalendarView
        End Get
    End Property

    Public Sub New(view As GoogleCalendarView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mGoogleCalendarView = view

    End Sub


End Class
