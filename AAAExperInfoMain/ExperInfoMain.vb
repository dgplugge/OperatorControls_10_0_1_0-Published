Module ExperInfoMain

    Private mExperInfoPresenter As ExperInfoPresenter.ExperInfoPresenter
    Public ReadOnly Property ExperInfoPresenter() As ExperInfoPresenter.ExperInfoPresenter
        Get
            If mExperInfoPresenter Is Nothing Then mExperInfoPresenter = New ExperInfoPresenter.ExperInfoPresenter
            Return mExperInfoPresenter
        End Get
    End Property

    Public Sub Main()

        ExperInfoPresenter.OpenPresenter()

    End Sub

End Module
