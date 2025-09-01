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

    Private mCurrentQueryState As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState = TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.Last10
    Public Property CurrentQueryState() As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState
        Get
            Return mCurrentQueryState
        End Get
        Set(ByVal value As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState)
            mCurrentQueryState = value
        End Set
    End Property

    Private mCurrentTable As String = "FullDivaTable"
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

    Public Event UpdateDatabaseEvent()
    Public Sub TriggerUpdateDatabaseEvent()

        RaiseEvent UpdateDatabaseEvent()

    End Sub

    Public Event EditTableEvent()
    Public Sub TriggerEditTableEvent()

        RaiseEvent EditTableEvent()

    End Sub

    Public Event ExportExcelEvent()
    Friend Sub TriggerExportExcelEvent()

        RaiseEvent ExportExcelEvent()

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

    Public Property ServerRootList As List(Of String)
End Class
