Module AppsMain

    Private mAppsPresenter As AppsPresenter.AppsPresenter
    Public ReadOnly Property AppsPresenter() As AppsPresenter.AppsPresenter
        Get
            If mAppsPresenter Is Nothing Then mAppsPresenter = New AppsPresenter.AppsPresenter
            Return mAppsPresenter
        End Get
    End Property

    Public Sub Main()

        AppsPresenter.OpenPresenter()

    End Sub


End Module
