Public Class FcsRunServerView

    Private mForm As frmFcsRunServer
    Public Property Form() As frmFcsRunServer
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFcsRunServer)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmFcsRunServer(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

End Class
