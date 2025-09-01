Public Class SynchRunsView

    Private mForm As frmSynchRuns
    Public Property Form() As frmSynchRuns
        Get
            Return mForm
        End Get
        Set(ByVal value As frmSynchRuns)
            mForm = value
        End Set
    End Property

    Public Property FcsServerPathList As Object
    Public Property User As String
    Public Property Run As String
    '    Public Property FcsServerRootList As List(Of String)
    Public Property FullRunName As String
    Public Property CurrentServerPath As Object
    Public Property FileList As List(Of String)
    Public Property CurrentUserRoot As Object
    Public Property Status As String
    Public Property SynchOn As Boolean

    Public Sub New()

        mForm = New frmSynchRuns(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SelectServerPathEvent()
    Friend Sub TriggerSelectServerPathEvent()

        RaiseEvent SelectServerPathEvent()

    End Sub

    Public Event SelectServerRootEvent()
    Friend Sub TriggerSelectServerRootEvent()

        RaiseEvent SelectServerRootEvent()

    End Sub

    Public Event SynchEvent()
    Friend Sub TriggerSynchEvent()

        RaiseEvent SynchEvent()

    End Sub
End Class
