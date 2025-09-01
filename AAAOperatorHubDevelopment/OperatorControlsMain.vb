Imports HelperClasses

Module OperatorControlsMain

    'Private mOperatorControlsPresenter As BetaOperatorControlPresenter.OperatorControlsPresenter
    'Public ReadOnly Property OperatorControlsPresenter() As BetaOperatorControlPresenter.OperatorControlsPresenter
    '    Get
    '        If mOperatorControlsPresenter Is Nothing Then mOperatorControlsPresenter = New BetaOperatorControlPresenter.OperatorControlsPresenter
    '        Return mOperatorControlsPresenter
    '    End Get
    'End Property

    Private mOperatorControlsPresenter As OperatorControlsPresenter.OperatorControlsPresenter
    Public ReadOnly Property OperatorControlsPresenter() As OperatorControlsPresenter.OperatorControlsPresenter
        Get
            If mOperatorControlsPresenter Is Nothing Then mOperatorControlsPresenter = New OperatorControlsPresenter.OperatorControlsPresenter
            Return mOperatorControlsPresenter
        End Get
    End Property


    Private mClickOnceInfo = Nothing
    Public ReadOnly Property ClickOnceInfo() As SoftwarePackages.ClickOnceInfo
        Get
            If mClickOnceInfo Is Nothing Then mClickOnceInfo = New SoftwarePackages.ClickOnceInfo
            Return mClickOnceInfo
        End Get
    End Property

    Public Sub Main()

        '        LocalConfigModel.WmiRoutines.GetLogical()

        UnhandledExceptionManager.AddHandler()

        ClickOnceInfo.RemoveTrackerIcons()
        ClickOnceInfo.RemoveArchiveIcons()

        OperatorControlsPresenter.OpenForm()

    End Sub

End Module
