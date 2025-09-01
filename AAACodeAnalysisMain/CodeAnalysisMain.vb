Module CodeAnalysisMain

    Private mCodeAnalysisPresenter As CodeAnalysisPresenter.CodeAnalysisPresenter
    Public ReadOnly Property CodeAnalysisPresenter() As CodeAnalysisPresenter.CodeAnalysisPresenter
        Get
            If mCodeAnalysisPresenter Is Nothing Then mCodeAnalysisPresenter = New CodeAnalysisPresenter.CodeAnalysisPresenter
            Return mCodeAnalysisPresenter
        End Get
    End Property


    Public Sub Main()

        CodeAnalysisPresenter.OpenPresenter()

    End Sub

End Module
