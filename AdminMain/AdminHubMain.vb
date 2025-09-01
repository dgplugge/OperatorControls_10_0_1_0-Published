
Imports HelperClasses
Module AdminHubMain

    Private mAdminHubPresenter As AdminPresenter.AdminHubPresenter
    Public ReadOnly Property AdminHubPresenter() As AdminPresenter.AdminHubPresenter
        Get
            If mAdminHubPresenter Is Nothing Then mAdminHubPresenter = New AdminPresenter.AdminHubPresenter
            Return mAdminHubPresenter
        End Get
    End Property

    Private mDivaTests As TestLibrary.DivaTests
    Public Property DivaTests() As TestLibrary.DivaTests
        Get
            Return mDivaTests
        End Get
        Set(ByVal value As TestLibrary.DivaTests)
            mDivaTests = value
        End Set
    End Property


    Public Sub Main()


        'DivaTests = New TestLibrary.DivaTests
        'DivaTests.DivaTest1()

        '        TestCSharpLib.ExampleII.Main()
        '        Dim info = New TestCSharpLib.Part


        UnhandledExceptionManager.AddHandler()
        '        InstallInfo.Analytics()

        AdminHubPresenter.OpenForm()

    End Sub

End Module
