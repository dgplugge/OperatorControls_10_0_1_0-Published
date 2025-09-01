Public Class TransLocalFcsPresenter

    Private mLocalServerTransFcsRunView = Nothing
    Public ReadOnly Property LocalServerTransFcsRunView() As LocalServerView.LocalServerTransFcsRunView
        Get
            If mLocalServerTransFcsRunView Is Nothing Then mLocalServerTransFcsRunView = New LocalServerView.LocalServerTransFcsRunView
            Return mLocalServerTransFcsRunView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler LocalServerTransFcsRunView.LoadEvent, AddressOf LocalServerTransFcsRunViewLoadEventHandler
        LocalServerTransFcsRunView.Computer = Computer

        LocalServerTransFcsRunView.OpenForm()

    End Sub

    Private Sub LocalServerTransFcsRunViewLoadEventHandler()

        LocalServerTransFcsRunView.TriggerLoadEvent()

    End Sub

End Class
