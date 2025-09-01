Module DivaRestoreMain

    Private mDivaFullRestorePresenter = Nothing
    Public ReadOnly Property DivaFullRestorePresenter() As DivaRestorePresenter.DivaFullRestorePresenter
        Get
            If mDivaFullRestorePresenter Is Nothing Then mDivaFullRestorePresenter = New DivaRestorePresenter.DivaFullRestorePresenter
            Return mDivaFullRestorePresenter
        End Get
    End Property

    Private mDivaRestorePresenter = Nothing
    Public ReadOnly Property DivaRestorePresenter() As DivaRestorePresenter.DivaRestorePresenter
        Get
            If mDivaRestorePresenter Is Nothing Then mDivaRestorePresenter = New DivaRestorePresenter.DivaRestorePresenter
            Return mDivaRestorePresenter
        End Get
    End Property

    Public Sub Main()

        '        DivaFullRestorePresenter.OpenForm()
        DivaRestorePresenter.OpenForm()

    End Sub

End Module
