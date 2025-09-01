Public Class NotifyView

    Private mForm As frmNotify
    Public ReadOnly Property Form() As frmNotify
        Get
            Return mForm
        End Get
    End Property

    Public Property UserList As List(Of String)
    Public Property CurrentUser As Object
    Public Property ScheduleList As List(Of String)
    Public Property EmailCurrentFlag As Boolean
    Public Property WeekCount As Integer = 2
    Public Property Status As String

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmNotify(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SelectUserEvent()
    Friend Sub TriggerSelectUserEvent()

        RaiseEvent SelectUserEvent()

    End Sub

    Public Event SendEmailEvent()
    Friend Sub TriggerSendEmailEvent()

        RaiseEvent SendEmailEvent()

    End Sub

    Public Event ChangeWeekCountEvent()
    Friend Sub TriggerChangeWeekCountEvent()

        RaiseEvent ChangeWeekCountEvent()

    End Sub
End Class
