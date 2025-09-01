Module FcsFileInfoMain

    Private mFcsFileInfoPresenter = Nothing
    Public ReadOnly Property FcsFileInfoPresenter() As FcsFileInfoPresenter.FcsFileInfoPresenter
        Get
            If mFcsFileInfoPresenter Is Nothing Then mFcsFileInfoPresenter = New FcsFileInfoPresenter.FcsFileInfoPresenter
            Return mFcsFileInfoPresenter
        End Get
    End Property

    Public Sub Main()

        FcsFileInfoPresenter.OpenPresenter()

    End Sub

End Module
