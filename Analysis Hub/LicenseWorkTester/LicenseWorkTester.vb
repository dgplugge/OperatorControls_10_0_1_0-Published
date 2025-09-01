Module LicenseWorkTester

    Private mLicenseWorkPresenter = Nothing
    Public ReadOnly Property LicenseWorkPresenter() As LicenseWorkPresenter.LicenseWorkPresenter
        Get
            If mLicenseWorkPresenter Is Nothing Then mLicenseWorkPresenter = New LicenseWorkPresenter.LicenseWorkPresenter
            Return mLicenseWorkPresenter
        End Get
    End Property

    Public Sub Main()

        LicenseWorkPresenter.OpenForm()

    End Sub

End Module
