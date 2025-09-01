Module NciDivaXmlMain

    Private mNciDivaXmlPresenter = Nothing
    Public ReadOnly Property NciDivaXmlPresenter() As NciDivaXmlPresenter.NciDivaXmlPresenter
        Get
            If mNciDivaXmlPresenter Is Nothing Then mNciDivaXmlPresenter = New NciDivaXmlPresenter.NciDivaXmlPresenter
            Return mNciDivaXmlPresenter
        End Get
    End Property

    Private mDivaArchivePresenter = Nothing
    Public ReadOnly Property DivaArchivePresenter() As DivaArchivePresenter.DivaArchivePresenter
        Get
            If mDivaArchivePresenter Is Nothing Then mDivaArchivePresenter = New DivaArchivePresenter.DivaArchivePresenter
            Return mDivaArchivePresenter
        End Get
    End Property

    Public Sub Main()

        NciDivaXmlPresenter.OpenPresenter()
        'DivaArchivePresenter.OpenPresenter()

    End Sub


End Module
