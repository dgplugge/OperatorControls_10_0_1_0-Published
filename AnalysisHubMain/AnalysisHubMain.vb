Imports HelperClasses
Imports SoftwarePackages

Module AnalysisHubMain

    Private mAnalysisHubPresenter = Nothing
    Public ReadOnly Property AnalysisHubPresenter() As AnalysisHubPresenter.AnalysisHubPresenter
        Get
            If mAnalysisHubPresenter Is Nothing Then mAnalysisHubPresenter = New AnalysisHubPresenter.AnalysisHubPresenter
            Return mAnalysisHubPresenter
        End Get
    End Property

    Private mSoftwareUsage As SoftwareDatabase.SoftwareUsage
    Public Property SoftwareUsage() As SoftwareDatabase.SoftwareUsage
        Get
            Return mSoftwareUsage
        End Get
        Set(ByVal value As SoftwareDatabase.SoftwareUsage)
            mSoftwareUsage = value
        End Set
    End Property

    Public Sub Main()

        UnhandledExceptionManager.AddHandler()

        InstallInfo.Analytics()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Analysis Hub", SoftwarePackages.VerInfo.AssemblyFullInfo)

        AnalysisHubPresenter.OpenForm()

    End Sub

End Module
