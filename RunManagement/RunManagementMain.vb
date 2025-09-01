Module RunManagementMain


    Private mRunManagementPresenter As RunManagementPresenter.RunManagementPresenter
    Public ReadOnly Property RunManagementPresenter() As RunManagementPresenter.RunManagementPresenter
        Get
            If mRunManagementPresenter Is Nothing Then mRunManagementPresenter = New RunManagementPresenter.RunManagementPresenter
            Return mRunManagementPresenter
        End Get
    End Property

    Public Sub Main()

        RunManagementPresenter.OpenPresenter()

    End Sub

End Module
