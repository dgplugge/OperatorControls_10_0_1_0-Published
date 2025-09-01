Imports System.Linq

Module TestDataSetMain

    Private mTestControlView = Nothing
    Public ReadOnly Property TestControlView() As TestControlView
        Get
            If mTestControlView Is Nothing Then mTestControlView = New TestControlView
            Return mTestControlView
        End Get
    End Property

    Public Sub Main()

        AddHandler TestControlView.LoadEvent, AddressOf TestControlViewLoadEventHandler
        TestControlView.OpenForm()

    End Sub

    Private mFcsRunRootInfoTableAdapter As DataSetFlowControlModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
    Public Property FcsRunRootInfoTableAdapter() As DataSetFlowControlModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
        Get
            Return mFcsRunRootInfoTableAdapter
        End Get
        Set(ByVal value As DataSetFlowControlModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter)
            mFcsRunRootInfoTableAdapter = value
        End Set
    End Property

    Private mActiveReservedRunsDataTable As DataSetFlowControlModel.ActiveReservedRunsAdapter.ActiveReservedRunsDataTable
    Public Property ActiveReservedRunsDataTable() As DataSetFlowControlModel.ActiveReservedRunsAdapter.ActiveReservedRunsDataTable
        Get
            Return mActiveReservedRunsDataTable
        End Get
        Set(ByVal value As DataSetFlowControlModel.ActiveReservedRunsAdapter.ActiveReservedRunsDataTable)
            mActiveReservedRunsDataTable = value
        End Set
    End Property

    Private mDataSetFlowControl As FcsRunTransferModel.DataSetFlowControl
    Public Property DataSetFlowControl() As FcsRunTransferModel.DataSetFlowControl
        Get
            Return mDataSetFlowControl
        End Get
        Set(ByVal value As FcsRunTransferModel.DataSetFlowControl)
            mDataSetFlowControl = value
        End Set
    End Property

    Private mFcsRunRootInfoDataTable As FcsRunTransferModel.DataSetFlowControl.FcsRunRootInfoDataTable
    Public Property FcsRunRootInfoDataTable() As FcsRunTransferModel.DataSetFlowControl.FcsRunRootInfoDataTable
        Get
            Return mFcsRunRootInfoDataTable
        End Get
        Set(ByVal value As FcsRunTransferModel.DataSetFlowControl.FcsRunRootInfoDataTable)
            mFcsRunRootInfoDataTable = value
        End Set
    End Property

    Private Function PathList(dt As FcsRunTransferModel.DataSetFlowControl.FcsRunRootInfoDataTable) As List(Of String)

        PathList = New List(Of String)
        PathList.AddRange(From x In dt.ToList Select x.FcsRunRootPath)

    End Function

    Private mActiveReservedRunsAdapter As DataSetFlowControlModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
    Public Property ActiveReservedRunsAdapter() As DataSetFlowControlModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
        Get
            Return mActiveReservedRunsAdapter
        End Get
        Set(ByVal value As DataSetFlowControlModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter)
            mActiveReservedRunsAdapter = value
        End Set
    End Property

    Private Sub TestControlViewLoadEventHandler()

        FcsRunRootInfoTableAdapter = New DataSetFlowControlModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
        '        DataSetFlowControl = New FcsRunTransferModel.DataSetFlowControl
        Dim lst = FcsRunRootInfoTableAdapter.FcsRunRootPathListX()

        '        ActiveReservedRunsDataTable = New DataSetFlowControlModel.ActiveReservedRunsAdapter.ActiveReservedRunsDataTable
        '       Dim row = New DataSetFlowControlModel.ActiveReservedRunsAdapter.ActiveReservedRunsDataTable


        '        ActiveReservedRunsAdapter = New DataSetFlowControlModel.ActiveReservedRunsAdapterTableAdapters.ActiveReservedRunsTableAdapter
        '        ActiveReservedRunsAdapter.InsertReservedRunQuery("name", "user", "path", Now, "serial", "pc")

    End Sub

End Module
