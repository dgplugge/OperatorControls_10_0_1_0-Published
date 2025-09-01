Public Class DivaRestoreView

    Private mForm As frmDivaRestore
    Public Property Form() As frmDivaRestore
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDivaRestore)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDivaRestore(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Public Event MachineEvent()
    Public Sub TriggerMachineEvent()

        RaiseEvent MachineEvent()

    End Sub

    Public Event UserEvent()
    Public Sub TriggerUserEvent()

        RaiseEvent UserEvent()

    End Sub

    Public Event YYYYMMDDEvent()
    Public Sub TriggerYYYYMMDDEvent()

        RaiseEvent YYYYMMDDEvent()

    End Sub

    Public Event YearEvent()
    Public Sub TriggerYearEvent()

        RaiseEvent YearEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mYearsList As List(Of String)
    Public Property YearsList() As List(Of String)
        Get
            Return mYearsList
        End Get
        Set(ByVal value As List(Of String))
            mYearsList = value
        End Set
    End Property

    Private mCurrentYear As String
    Public Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
        Set(ByVal value As String)
            mCurrentYear = value
        End Set
    End Property

End Class
