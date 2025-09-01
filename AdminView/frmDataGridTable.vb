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

    Private Sub frmIsilonTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FcsRunRootInfoDataSet.FcsRunRootInfo' table. You can move, or remove it, as needed.

        DataGridTableView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectRootList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRootList))
        Else
            lstServerRoots.Items.Clear()

            For Each item In DataGridTableView.ServerRootList
                lstServerRoots.Items.Add(item)
            Next
            lstServerRoots.SelectedIndex = 0

        End If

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

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTableList))
        Else
            Dim pos = 0
            lstServerRoots.Items.Clear()
            For Each item In DataGridTableView.TableList
                lstServerRoots.Items.Add(item)
                If item = DataGridTableView.CurrentTable Then pos = lstServerRoots.Items.Count - 1
            Next
            lstServerRoots.SelectedIndex = pos

        End If

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = DataGridTableView.Status
            txtStatus.Refresh()
        End If

    End Sub
    Private Sub lstTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerRoots.SelectedIndexChanged

        DataGridTableView.CurrentTable = lstServerRoots.SelectedItem
        DataGridTableView.TriggerChangeTableEvent
        cmdEdit.Enabled = DataGridTableView.CurrentTable.Equals("FcsRunRootInfo")

    End Sub

    Private Sub cmdUpdateTable_Click(sender As Object, e As EventArgs) Handles cmdUpdateTable.Click

        DataGridTableView.MyDataTable = dgvDBTable.DataSource
        DataGridTableView.TriggerUpdateDatabaseEvent

    End Sub

    Private Sub cmdEdit_Click(sender As Object, e As EventArgs) Handles cmdEdit.Click

        DataGridTableView.TriggerEditTableEvent()

    End Sub

    Private Sub cmdExportExcel_Click(sender As Object, e As EventArgs) Handles cmdExportExcel.Click

        DataGridTableView.TriggerExportExcelEvent

    End Sub

    Private Sub togFullTable_CheckedChanged(sender As Object, e As EventArgs) Handles togFullTable.CheckedChanged

        If togFullTable.Checked Then
            DataGridTableView.CurrentQueryState = TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.EntireDatabase
            DataGridTableView.TriggerChangeTableEvent()
        End If

    End Sub

    Private Sub togLast10_CheckedChanged(sender As Object, e As EventArgs) Handles togLast10.CheckedChanged

        If togLast10.Checked Then
            DataGridTableView.CurrentQueryState = TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.First10
            DataGridTableView.TriggerChangeTableEvent()
        End If


    End Sub

End Class