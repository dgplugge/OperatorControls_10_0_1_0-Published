Module DivaArchiveMain

    Private mDivaArchivePresenter = Nothing
    Public ReadOnly Property DivaArchivePresenter() As DivaArchivePresenter.DivaArchivePresenter
        Get
            If mDivaArchivePresenter Is Nothing Then mDivaArchivePresenter = New DivaArchivePresenter.DivaArchivePresenter
            Return mDivaArchivePresenter
        End Get
    End Property

    Private mDivaDVDPresenter = Nothing
    Public ReadOnly Property DivaDVDPresenter() As DivaDVDPresenter.DivaDVDPresenter
        Get
            If mDivaDVDPresenter Is Nothing Then mDivaDVDPresenter = New DivaDVDPresenter.DivaDVDPresenter
            Return mDivaDVDPresenter
        End Get
    End Property

    Private mTestDivaArchivePresenter = Nothing
    Public ReadOnly Property TestDivaArchivePresenter() As TestDivaArchivePresenter.TestDivaArchivePresenter
        Get
            If mTestDivaArchivePresenter Is Nothing Then mTestDivaArchivePresenter = New TestDivaArchivePresenter.TestDivaArchivePresenter
            Return mTestDivaArchivePresenter
        End Get
    End Property

    Public Sub Main()

        AddHandler DivaArchivePresenter.ManagementEvent, AddressOf DivaArchivePresenterManagementEventHandler

        '        SoftwareConfigLibrary.SoftwareConfig.SoftwareSynchronization()

        HelperClasses.InstallInfo.Analytics()
        DivaLibrary.DivaLogger.Start_Logging(String.Format("Diva Archive {0}", HelperClasses.VerInfo.AssemblyVersion))

        DivaArchivePresenter.OpenForm()
        'DivaArchivePresenter.OpenSettingsForm()
        'DivaDVDPresenter.OpenForm()

    End Sub

    Private Sub DivaArchivePresenterManagementEventHandler()

        TestDivaArchivePresenter.DivaServerTransfer = DivaArchivePresenter.DivaServerTransfer
        TestDivaArchivePresenter.OpenForm()

    End Sub

End Module
