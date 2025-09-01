<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataGridTableBinding
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDataGridTableBinding))
        Me.FcsRunRootInfoDataSet = New AdminView.FcsRunRootInfoDataSet()
        Me.FcsRunRootInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FcsRunRootInfoTableAdapter = New AdminView.FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter()
        Me.TableAdapterManager = New AdminView.FcsRunRootInfoDataSetTableAdapters.TableAdapterManager()
        Me.FcsRunRootInfoBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.FcsRunRootInfoBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.FcsRunRootInfoDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FormToDatabaseBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.FcsRunRootInfoDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FcsRunRootInfoBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FcsRunRootInfoBindingNavigator.SuspendLayout()
        CType(Me.FcsRunRootInfoDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FormToDatabaseBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FcsRunRootInfoDataSet
        '
        Me.FcsRunRootInfoDataSet.DataSetName = "FcsRunRootInfoDataSet"
        Me.FcsRunRootInfoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FcsRunRootInfoBindingSource
        '
        Me.FcsRunRootInfoBindingSource.DataMember = "FcsRunRootInfo"
        Me.FcsRunRootInfoBindingSource.DataSource = Me.FcsRunRootInfoDataSet
        '
        'FcsRunRootInfoTableAdapter
        '
        Me.FcsRunRootInfoTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.FcsRunRootInfoTableAdapter = Me.FcsRunRootInfoTableAdapter
        Me.TableAdapterManager.UpdateOrder = AdminView.FcsRunRootInfoDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'FcsRunRootInfoBindingNavigator
        '
        Me.FcsRunRootInfoBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.FcsRunRootInfoBindingNavigator.BindingSource = Me.FcsRunRootInfoBindingSource
        Me.FcsRunRootInfoBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.FcsRunRootInfoBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.FcsRunRootInfoBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.FcsRunRootInfoBindingNavigatorSaveItem})
        Me.FcsRunRootInfoBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.FcsRunRootInfoBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.FcsRunRootInfoBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.FcsRunRootInfoBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.FcsRunRootInfoBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.FcsRunRootInfoBindingNavigator.Name = "FcsRunRootInfoBindingNavigator"
        Me.FcsRunRootInfoBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.FcsRunRootInfoBindingNavigator.Size = New System.Drawing.Size(860, 25)
        Me.FcsRunRootInfoBindingNavigator.TabIndex = 0
        Me.FcsRunRootInfoBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'FcsRunRootInfoBindingNavigatorSaveItem
        '
        Me.FcsRunRootInfoBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.FcsRunRootInfoBindingNavigatorSaveItem.Image = CType(resources.GetObject("FcsRunRootInfoBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.FcsRunRootInfoBindingNavigatorSaveItem.Name = "FcsRunRootInfoBindingNavigatorSaveItem"
        Me.FcsRunRootInfoBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.FcsRunRootInfoBindingNavigatorSaveItem.Text = "Save Data"
        '
        'FcsRunRootInfoDataGridView
        '
        Me.FcsRunRootInfoDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FcsRunRootInfoDataGridView.AutoGenerateColumns = False
        Me.FcsRunRootInfoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.FcsRunRootInfoDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewCheckBoxColumn1, Me.DataGridViewCheckBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.FcsRunRootInfoDataGridView.DataSource = Me.FcsRunRootInfoBindingSource
        Me.FcsRunRootInfoDataGridView.Location = New System.Drawing.Point(23, 57)
        Me.FcsRunRootInfoDataGridView.Name = "FcsRunRootInfoDataGridView"
        Me.FcsRunRootInfoDataGridView.Size = New System.Drawing.Size(809, 437)
        Me.FcsRunRootInfoDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "FcsRunRootInfoId"
        Me.DataGridViewTextBoxColumn1.HeaderText = "FcsRunRootInfoId"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "FcsRunRootPath"
        Me.DataGridViewTextBoxColumn2.HeaderText = "FcsRunRootPath"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewCheckBoxColumn1
        '
        Me.DataGridViewCheckBoxColumn1.DataPropertyName = "SearchFlag"
        Me.DataGridViewCheckBoxColumn1.HeaderText = "SearchFlag"
        Me.DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        '
        'DataGridViewCheckBoxColumn2
        '
        Me.DataGridViewCheckBoxColumn2.DataPropertyName = "UploadFlag"
        Me.DataGridViewCheckBoxColumn2.HeaderText = "UploadFlag"
        Me.DataGridViewCheckBoxColumn2.Name = "DataGridViewCheckBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "FormatString"
        Me.DataGridViewTextBoxColumn3.HeaderText = "FormatString"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'frmDataGridTableBinding
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(860, 517)
        Me.Controls.Add(Me.FcsRunRootInfoDataGridView)
        Me.Controls.Add(Me.FcsRunRootInfoBindingNavigator)
        Me.Name = "frmDataGridTableBinding"
        Me.Text = "Data Grid Table Binding"
        CType(Me.FcsRunRootInfoDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FcsRunRootInfoBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FcsRunRootInfoBindingNavigator.ResumeLayout(False)
        Me.FcsRunRootInfoBindingNavigator.PerformLayout()
        CType(Me.FcsRunRootInfoDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FormToDatabaseBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FcsRunRootInfoDataSet As FcsRunRootInfoDataSet
    Friend WithEvents FcsRunRootInfoBindingSource As BindingSource
    Friend WithEvents FcsRunRootInfoTableAdapter As FcsRunRootInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
    Friend WithEvents TableAdapterManager As FcsRunRootInfoDataSetTableAdapters.TableAdapterManager
    Friend WithEvents FcsRunRootInfoBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents FcsRunRootInfoBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents FcsRunRootInfoDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn2 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents FormToDatabaseBindingSource As BindingSource
End Class
