Module FlowLabUserMain

    Private mFlowLabGroupPresenter = Nothing
    Public ReadOnly Property FlowLabGroupPresenter() As FlowLabGroupPresenter.FlowLabGroupPresenter
        Get
            If mFlowLabGroupPresenter Is Nothing Then mFlowLabGroupPresenter = New FlowLabGroupPresenter.FlowLabGroupPresenter
            Return mFlowLabGroupPresenter
        End Get
    End Property

    Private mFlowLabDepartedPresenter = Nothing
    Public ReadOnly Property FlowLabDepartedPresenter() As FlowLabGroupPresenter.FlowLabDepartedPresenter
        Get
            If mFlowLabDepartedPresenter Is Nothing Then mFlowLabDepartedPresenter = New FlowLabGroupPresenter.FlowLabDepartedPresenter
            Return mFlowLabDepartedPresenter
        End Get
    End Property

    Public Sub Main()

        '        FlowLabGroupPresenter.OpenPresenter()
        FlowLabDepartedPresenter.OpenPresenter()

    End Sub


End Module
