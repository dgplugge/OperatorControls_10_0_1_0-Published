Module OperatorMain

    Private mOperatorPresenter = Nothing
    Public ReadOnly Property OperatorPresenter() As OperatorPresenter.OperatorPresenter
        Get
            If mOperatorPresenter Is Nothing Then mOperatorPresenter = New OperatorPresenter.OperatorPresenter
            Return mOperatorPresenter
        End Get
    End Property

    Public Sub Main()

        OperatorPresenter.OpenPresenter()

    End Sub

End Module
