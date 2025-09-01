Public Class DataGridTableView

    Private mForm As frmDataGridTable
    Public Property Form() As frmDataGridTable
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDataGridTable)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        'If Form.IsDisposed Then mForm = New frmDataGridTable(Me)
        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDataGridTable(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Private mMyDataTable As DataTable
    Public Property MyDataTable() As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(ByVal value As DataTable)
            mMyDataTable = value
        End Set
    End Property

    Private mCurrentTable As String
    Public Property CurrentTable() As String
        Get
            Return mCurrentTable
        End Get
        Set(ByVal value As String)
            mCurrentTable = value
        End Set
    End Property

    Public Event ChangeTableEvent()
    Friend Sub TriggerChangeTableEvent()

        RaiseEvent ChangeTableEvent()

    End Sub

    Public Event TransferRowsEvent()
    Public Sub TriggerTransferRowsEvent()

        RaiseEvent TransferRowsEvent()

    End Sub

    Public Event EditTableEvent()
    Public Sub TriggerEditTableEvent()

        RaiseEvent EditTableEvent()

    End Sub

    Private mTableList As List(Of String)
    Public Property TableList As List(Of String)
        Get
            Return mTableList
        End Get
        Set(value As List(Of String))
            mTableList = value
        End Set
    End Property

    Public Property Range As Integer
    Public Property ActiveRow As Integer
    Public Property QueuedPathList As List(Of String)

    Public Event QueueRowsEvent()
    Friend Sub TriggerQueueRowsEvent()

        RaiseEvent QueueRowsEvent()

    End Sub

    Public Event TransferQueuedEvent()

    Public Sub TriggerTransferQueuedEvent()

        RaiseEvent TransferQueuedEvent()

    End Sub

End Class
