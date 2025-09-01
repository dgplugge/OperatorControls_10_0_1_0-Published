Public Class GoogleCalendarView

    Private mForm As frmGoogleCalendar
    Public ReadOnly Property Form() As frmGoogleCalendar
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmGoogleCalendar(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


End Class
