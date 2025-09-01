Public Class DivaDVDPresenter

    Private mDivaDVDView = Nothing
    Public ReadOnly Property DivaDVDView() As DivaDVDView.DivaDVDView
        Get
            If mDivaDVDView Is Nothing Then mDivaDVDView = New DivaDVDView.DivaDVDView
            Return mDivaDVDView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler DivaDVDView.LoadEvent, AddressOf DivaDVDViewLoadEventHandler
        DivaDVDView.OpenForm()

    End Sub

    Private Sub DivaDVDViewLoadEventHandler()



    End Sub

End Class
