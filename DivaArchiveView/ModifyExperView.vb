Public Class ModifyExperView

    Private mForm As frmModifyExper
    Public Property Form() As frmModifyExper
        Get
            Return mForm
        End Get
        Set(ByVal value As frmModifyExper)
            mForm = value
        End Set
    End Property

    Public Property ExperPath As String
    Public Property Rxxxxx As String
    Public Property RunNum As Integer

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmModifyExper(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


End Class
