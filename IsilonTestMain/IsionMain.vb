Module IsionMain

    Private mIsilonArchivePresenter = Nothing
    Public ReadOnly Property IsilonArchivePresenter() As IsilonArchivePresenter.IsilonArchivePresenter
        Get
            If mIsilonArchivePresenter Is Nothing Then mIsilonArchivePresenter = New IsilonArchivePresenter.IsilonArchivePresenter
            Return mIsilonArchivePresenter
        End Get
    End Property

    Private mIsilonTestPresenter = Nothing
    Public ReadOnly Property IsilonTestPresenter() As IsilonArchivePresenter.IsilonTestPresenter
        Get
            If mIsilonTestPresenter Is Nothing Then mIsilonTestPresenter = New IsilonArchivePresenter.IsilonTestPresenter
            Return mIsilonTestPresenter
        End Get
    End Property

    Public Sub Main()

        DivaLibrary.DivaLogger.Start_Logging(String.Format("Diva Archive {0}", HelperClasses.VerInfo.AssemblyVersion))

        IsilonTestPresenter.OpenTestForm()

    End Sub

End Module
