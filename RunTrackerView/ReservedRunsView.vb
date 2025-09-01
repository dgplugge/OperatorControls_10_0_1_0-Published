Public Class ReservedRunsView

    Private mForm As frmReservedRuns

    Public Property Form() As frmReservedRuns
        Get
            Return mForm
        End Get
        Set(ByVal value As frmReservedRuns)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmReservedRuns(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanReservedEvent()
    Public Sub TriggerScanReservedEvent()

        RaiseEvent ScanReservedEvent()

    End Sub

    Public Event ScanFcsRunsEvent()
    Public Sub TriggerScanFcsRunsEvent()

        RaiseEvent ScanFcsRunsEvent()

    End Sub

End Class
