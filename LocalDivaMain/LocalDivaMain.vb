Module LocalDivaMain

    Private mLocalDivaPresenter As LocalDivaPresenter.LocalDivaPresenter
    Public Property LocalDivaPresenter() As LocalDivaPresenter.LocalDivaPresenter
        Get
            Return mLocalDivaPresenter
        End Get
        Set(ByVal value As LocalDivaPresenter.LocalDivaPresenter)
            mLocalDivaPresenter = value
        End Set
    End Property

    Private mLocalDeletePresenter As LocalDivaPresenter.LocalDeletePresenter
    Public Property LocalDeletePresenter() As LocalDivaPresenter.LocalDeletePresenter
        Get
            Return mLocalDeletePresenter
        End Get
        Set(ByVal value As LocalDivaPresenter.LocalDeletePresenter)
            mLocalDeletePresenter = value
        End Set
    End Property

    Public Sub Main()

        'LocalDivaPresenter = New LocalDivaPresenter.LocalDivaPresenter
        'LocalDivaPresenter.OpenPresenter()

        LocalDeletePresenter = New LocalDivaPresenter.LocalDeletePresenter
        LocalDeletePresenter.OpenPresenter()

    End Sub

End Module
