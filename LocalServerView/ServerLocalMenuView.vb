Public Class ServerLocalMenuView

    Private mForm As frmServerLocalMenu
    Public Property Form() As frmServerLocalMenu
        Get
            Return mForm
        End Get
        Set(ByVal value As frmServerLocalMenu)
            mForm = value
        End Set
    End Property

    Public Property Computer As String

    Public Sub New()

        mForm = New frmServerLocalMenu(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LocalDivaScanEvent()
    Public Sub TriggerLocalDivaScanEvent()

        RaiseEvent LocalDivaScanEvent()

    End Sub

    Public Event LocalFcsScanEvent()
    Public Sub TriggerLocalFcsScanEvent()

        RaiseEvent LocalFcsScanEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event TransLocalFcsEvent()
    Friend Sub TriggerTransLocalFcsEvent()

        RaiseEvent TransLocalFcsEvent()

    End Sub

End Class
