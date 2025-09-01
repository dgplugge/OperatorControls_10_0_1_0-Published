Imports System.Windows.Forms

Public Class frmDataGridTable

    Private mDataGridTableView = Nothing
    Public ReadOnly Property DataGridTableView As DataGridTableView
        Get
            If mDataGridTableView Is Nothing Then mDataGridTableView = New DataGridTableView
            Return mDataGridTableView
        End Get
    End Property

    Public Sub New(view As DataGridTableView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDataGridTableView = view

    End Sub

    Private mRangeActive As Boolean = False
    Private Sub frmIsilonTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FcsRunRootInfoDataSet.FcsRunRootInfo' table. You can move, or remove it, as needed.

        numRange.Maximum = 5000
        mRangeActive = False
        numRange.Value = DataGridTableView.Range

        DataGridTableView.TriggerLoadEvent()
        dgvDBTable.DataSource = DataGridTableView.MyDataTable
        mRangeActive = True

    End Sub

    Public Sub ReflectDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDataTable))
        Else
            dgvDBTable.DataSource = DataGridTableView.MyDataTable
            dgvDBTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectTableList()

        'If InvokeRequired Then
        '    BeginInvoke(New MethodInvoker(AddressOf ReflectTableList))
        'Else
        '    Dim pos = 0
        '    lstDBTables.Items.Clear()
        '    For Each item In DataGridTableView.TableList
        '        lstDBTables.Items.Add(item)
        '        If item = DataGridTableView.CurrentTable Then pos = lstDBTables.Items.Count - 1
        '    Next
        '    lstDBTables.SelectedIndex = pos

        'End If

    End Sub

    Public Sub ReflectStatus()

        'txtStatus.Text = DataGridTableView.Status
        'txtStatus.Refresh()

    End Sub
    Private Sub lstTables_SelectedIndexChanged(sender As Object, e As EventArgs)

        'DataGridTableView.CurrentTable = lstDBTables.SelectedItem
        'DataGridTableView.TriggerChangeTableEvent()
        'cmdEdit.Enabled = DataGridTableView.CurrentTable.Equals("FcsRunRootInfo")

    End Sub

    Private Sub cmdTransfer_Click(sender As Object, e As EventArgs) Handles cmdTransfer.Click

        DataGridTableView.QueuedPathList = New List(Of String)

        For idx = DataGridTableView.ActiveRow To DataGridTableView.ActiveRow + DataGridTableView.Range - 1
            DataGridTableView.QueuedPathList.Add(dgvDBTable.Rows(idx).Cells("DivaPath").Value)
        Next

        DataGridTableView.TriggerTransferRowsEvent()

    End Sub

    Private Sub numRange_ValueChanged(sender As Object, e As EventArgs) Handles numRange.ValueChanged

        If mRangeActive Then

            DataGridTableView.Range = numRange.Value
            RefreshSelectedRows()

        End If

    End Sub

    Private Sub RefreshSelectedRows()

        dgvDBTable.ClearSelection()
        Try
            For idx = DataGridTableView.ActiveRow To DataGridTableView.ActiveRow + DataGridTableView.Range - 1
                dgvDBTable.Rows.Item(idx).Selected = True
            Next
            dgvDBTable.FirstDisplayedScrollingRowIndex = DataGridTableView.ActiveRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub dgvDBTable_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDBTable.CellContentClick

        DataGridTableView.ActiveRow = e.RowIndex
        RefreshSelectedRows()

    End Sub

    Private Sub cmdQueue_Click(sender As Object, e As EventArgs) Handles cmdQueue.Click

        DataGridTableView.QueuedPathList = New List(Of String)

        For idx = DataGridTableView.ActiveRow To DataGridTableView.ActiveRow + DataGridTableView.Range - 1
            DataGridTableView.QueuedPathList.Add(dgvDBTable.Rows(idx).Cells("DivaPath").Value)
        Next

        DataGridTableView.TriggerQueueRowsEvent()

    End Sub

    Private Sub cmdTransferQueued_Click(sender As Object, e As EventArgs) Handles cmdTransferQueued.Click

        DataGridTableView.TriggerTransferQueuedEvent()

    End Sub
End Class