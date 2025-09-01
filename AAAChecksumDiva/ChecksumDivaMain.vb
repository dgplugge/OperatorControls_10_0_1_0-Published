Module ChecksumDivaMain

    Private mChecksumDivaPresenter = Nothing
    Public ReadOnly Property ChecksumDivaPresenter() As ChecksumDivaPresenter.ChecksumDivaPresenter
        Get
            If mChecksumDivaPresenter Is Nothing Then mChecksumDivaPresenter = New ChecksumDivaPresenter.ChecksumDivaPresenter
            Return mChecksumDivaPresenter
        End Get
    End Property

    Public Sub Main()

        ChecksumDivaPresenter.OpenPresenter()

    End Sub

End Module
