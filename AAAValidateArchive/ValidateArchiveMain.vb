Module ValidateArchiveMain

    Private mArchiveValidatePresenter = Nothing
    Public ReadOnly Property ArchiveValidatePresenter() As ValidateArchivePresenter.ArchiveValidatePresenter
        Get
            If mArchiveValidatePresenter Is Nothing Then mArchiveValidatePresenter = New ValidateArchivePresenter.ArchiveValidatePresenter
            Return mArchiveValidatePresenter
        End Get
    End Property

    Public Sub Main()

        ArchiveValidatePresenter.OpenPresenter()

    End Sub


End Module
