Module ClearFcsRunMain

    Private mClearRunPresenter As UploadPresenters.ClearRunPresenter
    Public ReadOnly Property ClearRunPresenter() As UploadPresenters.ClearRunPresenter
        Get
            If mClearRunPresenter Is Nothing Then mClearRunPresenter = New UploadPresenters.ClearRunPresenter
            Return mClearRunPresenter
        End Get
    End Property


    Public Sub Main()

        ClearRunPresenter.OpenPresenter()

    End Sub


End Module
