Public Class FcsRunServerPresenter

    Private mFcsRunServerView = Nothing
    Public ReadOnly Property FcsRunServerView() As FcsRunServerView.FcsRunServerView
        Get
            If mFcsRunServerView Is Nothing Then mFcsRunServerView = New FcsRunServerView.FcsRunServerView
            Return mFcsRunServerView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler FcsRunServerView.LoadEvent, AddressOf FcsRunServerViewLoadEventHandler
        FcsRunServerView.OpenForm()

    End Sub

    Private Sub FcsRunServerViewLoadEventHandler()



    End Sub

End Class
