Public Class ServerPresenter

    Private mServerLocalMenuView = Nothing
    Public ReadOnly Property ServerLocalMenuView() As LocalServerView.ServerLocalMenuView
        Get
            If mServerLocalMenuView Is Nothing Then mServerLocalMenuView = New LocalServerView.ServerLocalMenuView
            Return mServerLocalMenuView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Sub OpenServerMenuPresenter()

        AddHandler ServerLocalMenuView.LoadEvent, AddressOf ServerLocalMenuViewLoadEventHandler
        AddHandler ServerLocalMenuView.LocalDivaScanEvent, AddressOf ServerLocalMenuViewLocalDivaScanEventHandler
        AddHandler ServerLocalMenuView.LocalFcsScanEvent, AddressOf ServerLocalMenuViewLocalFcsScanEventHandler
        AddHandler ServerLocalMenuView.TransLocalFcsEvent, AddressOf ServerLocalMenuViewTransLocalFcsEventHandler
        ServerLocalMenuView.Computer = Computer

        ServerLocalMenuView.OpenForm()

    End Sub

    Private Sub ServerLocalMenuViewTransLocalFcsEventHandler()

        TransLocalFcsPresenter.OpenPresenter()

    End Sub

    Private Sub ServerLocalMenuViewLocalFcsScanEventHandler()

        ScanLocalFcsPresenter.OpenPresenter()

    End Sub

    Private mScanLocalDivaPresenter = Nothing
    Public ReadOnly Property ScanLocalDivaPresenter() As LocalServerPresenter.ScanLocalDivaPresenter
        Get
            If mScanLocalDivaPresenter Is Nothing Then mScanLocalDivaPresenter = New LocalServerPresenter.ScanLocalDivaPresenter
            Return mScanLocalDivaPresenter
        End Get
    End Property

    Private mTransLocalFcsPresenter = Nothing
    Public ReadOnly Property TransLocalFcsPresenter() As LocalServerPresenter.TransLocalFcsPresenter
        Get
            If mTransLocalFcsPresenter Is Nothing Then mTransLocalFcsPresenter = New LocalServerPresenter.TransLocalFcsPresenter
            Return mTransLocalFcsPresenter
        End Get
    End Property


    Private mScanLocalFcsPresenter = Nothing
    Public ReadOnly Property ScanLocalFcsPresenter() As LocalServerPresenter.ScanLocalFcsPresenter
        Get
            If mScanLocalFcsPresenter Is Nothing Then mScanLocalFcsPresenter = New LocalServerPresenter.ScanLocalFcsPresenter
            Return mScanLocalFcsPresenter
        End Get
    End Property


    Private Sub ServerLocalMenuViewLocalDivaScanEventHandler()

        ScanLocalDivaPresenter.OpenPresenter()

    End Sub

    Private Sub ServerLocalMenuViewLoadEventHandler()



    End Sub

End Class
