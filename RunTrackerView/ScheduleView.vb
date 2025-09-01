Public Class ScheduleView


    Private mForm As frmSchedule
    Public Property Form() As frmSchedule
        Get
            Return mForm
        End Get
        Set(ByVal value As frmSchedule)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmSchedule(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub
End Class
