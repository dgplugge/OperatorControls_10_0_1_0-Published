Module ProtocolEditorMain

    Private mProtocolEditorPresenter = Nothing
    Public ReadOnly Property ProtocolEditorPresenter() As ProtocolEditorPresenter.ProtocolEditorPresenter
        Get
            If mProtocolEditorPresenter Is Nothing Then mProtocolEditorPresenter = New ProtocolEditorPresenter.ProtocolEditorPresenter
            Return mProtocolEditorPresenter
        End Get
    End Property

    Public Sub Main()

        ProtocolEditorPresenter.OpenPresenter()

    End Sub

End Module
