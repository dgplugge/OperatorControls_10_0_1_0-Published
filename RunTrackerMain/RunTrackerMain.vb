Module RunTrackerMain

    Private mDBRunTrackerPresenter = Nothing
    Public ReadOnly Property DBRunTrackerPresenter() As RunTrackerPresenter.DBRunTrackerPresenter
        Get
            If mDBRunTrackerPresenter Is Nothing Then mDBRunTrackerPresenter = New RunTrackerPresenter.DBRunTrackerPresenter
            Return mDBRunTrackerPresenter
        End Get
    End Property

    Private mRunTrackerPresenter = Nothing
    Public ReadOnly Property RunTrackerPresenter() As RunTrackerPresenter.RunTrackerPresenter
        Get
            If mRunTrackerPresenter Is Nothing Then mRunTrackerPresenter = New RunTrackerPresenter.RunTrackerPresenter
            Return mRunTrackerPresenter
        End Get
    End Property

    Public Sub Main()

        DBRunTrackerPresenter.OpenForm()
        'RunTrackerPresenter.OpenForm()

    End Sub

End Module
