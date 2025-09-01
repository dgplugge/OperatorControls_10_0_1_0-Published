Module IsilonTransferMain

    Private mIsilonTransferPresenter As IsilonTransferPresenter.IsilonTransferPresenter
    Public ReadOnly Property IsilonTransferPresenter() As IsilonTransferPresenter.IsilonTransferPresenter
        Get
            If mIsilonTransferPresenter Is Nothing Then mIsilonTransferPresenter = New IsilonTransferPresenter.IsilonTransferPresenter
            Return mIsilonTransferPresenter
        End Get
    End Property

    Public Sub Main()

        '        UnhandledExceptionManager.AddHandler()

        IsilonTransferPresenter.OpenFormRecording()

    End Sub

End Module
