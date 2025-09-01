Public Class LocalServerTransFcsRunView

    Private mForm As frmLocalServerTransFcsRun
    Public Property Form() As frmLocalServerTransFcsRun
        Get
            Return mForm
        End Get
        Set(ByVal value As frmLocalServerTransFcsRun)
            mForm = value
        End Set
    End Property

    Public Property Computer As String

    Public Sub New()

        mForm = New frmLocalServerTransFcsRun(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

End Class
