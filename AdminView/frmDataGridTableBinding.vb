Public Class frmDataGridTableBinding

    Private mDataGridTableBindingView = Nothing
    Public ReadOnly Property DataGridTableBindingView As DataGridTableBindingView
        Get
            If mDataGridTableBindingView Is Nothing Then mDataGridTableBindingView = New DataGridTableBindingView
            Return mDataGridTableBindingView
        End Get
    End Property

    Public Sub New(view As DataGridTableBindingView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDataGridTableBindingView = view

    End Sub

    Private Sub frmIsilonTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'TODO: This line of code loads data into the 'FcsRunRootInfoDataSet.FcsRunRootInfo' table. You can move, or remove it, as needed.
        DataGridTableBindingView.TriggerLoadEvent()

    End Sub

    Private Sub FcsRunRootInfoBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles FcsRunRootInfoBindingNavigatorSaveItem.Click

        Me.Validate()
        Me.FcsRunRootInfoBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FcsRunRootInfoDataSet)

    End Sub

    Private Sub frmDataGridTableBinding_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'TODO: This line of code loads data into the 'FcsRunRootInfoDataSet.FcsRunRootInfo' table. You can move, or remove it, as needed.
        Me.FcsRunRootInfoTableAdapter.Fill(Me.FcsRunRootInfoDataSet.FcsRunRootInfo)
        Me.FcsRunRootInfoDataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

    End Sub

End Class