<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPlayGround
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.TrackerMaintenanceDataSet = New DBPlayGroundDataSets.TrackerMaintenanceDataSet()
        Me.FcsRunsWatcherTableBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FcsRunsWatcherTableTableAdapter = New DBPlayGroundDataSets.TrackerMaintenanceDataSetTableAdapters.FcsRunsWatcherTableTableAdapter()
        Me.FullFcsRunsTableTableAdapter = New DBPlayGroundDataSets.TrackerMaintenanceDataSetTableAdapters.FullFcsRunsTableTableAdapter()
        Me.dgvFullFcsRunTable = New System.Windows.Forms.DataGridView()
        Me.FullFcsRunsTableIdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FcsUserDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RunNameDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CreationDateDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FcsRunPathDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FullFcsRunsTableBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.FullFcsRunsTableBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvFcsRunWatcherTable = New System.Windows.Forms.DataGridView()
        Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FcsUserDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RunNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CreationDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FcsRunPathDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.FcsRunsWatcherTableBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TrackerMaintenanceDataSet1 = New DBPlayGroundDataSets.TrackerMaintenanceDataSet()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.txtPath = New System.Windows.Forms.TextBox()
        Me.cmdProcess = New System.Windows.Forms.Button()
        Me.cmdReset = New System.Windows.Forms.Button()
        Me.TrackerMaintenanceDataSet2 = New DBPlayGroundDataSets.TrackerMaintenanceDataSet()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        CType(Me.TrackerMaintenanceDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FcsRunsWatcherTableBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFullFcsRunTable, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FullFcsRunsTableBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FullFcsRunsTableBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFcsRunWatcherTable, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FcsRunsWatcherTableBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TrackerMaintenanceDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TrackerMaintenanceDataSet2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TrackerMaintenanceDataSet
        '
        Me.TrackerMaintenanceDataSet.DataSetName = "TrackerMaintenanceDataSet"
        Me.TrackerMaintenanceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FcsRunsWatcherTableBindingSource
        '
        Me.FcsRunsWatcherTableBindingSource.DataMember = "FcsRunsWatcherTable"
        Me.FcsRunsWatcherTableBindingSource.DataSource = Me.TrackerMaintenanceDataSet
        '
        'FcsRunsWatcherTableTableAdapter
        '
        Me.FcsRunsWatcherTableTableAdapter.ClearBeforeFill = True
        '
        'FullFcsRunsTableTableAdapter
        '
        Me.FullFcsRunsTableTableAdapter.ClearBeforeFill = True
        '
        'dgvFullFcsRunTable
        '
        Me.dgvFullFcsRunTable.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvFullFcsRunTable.AutoGenerateColumns = False
        Me.dgvFullFcsRunTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFullFcsRunTable.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FullFcsRunsTableIdDataGridViewTextBoxColumn, Me.FcsUserDataGridViewTextBoxColumn1, Me.RunNameDataGridViewTextBoxColumn1, Me.CreationDateDataGridViewTextBoxColumn1, Me.FcsRunPathDataGridViewTextBoxColumn1})
        Me.dgvFullFcsRunTable.DataSource = Me.FullFcsRunsTableBindingSource1
        Me.dgvFullFcsRunTable.Location = New System.Drawing.Point(41, 101)
        Me.dgvFullFcsRunTable.Name = "dgvFullFcsRunTable"
        Me.dgvFullFcsRunTable.Size = New System.Drawing.Size(980, 196)
        Me.dgvFullFcsRunTable.TabIndex = 0
        '
        'FullFcsRunsTableIdDataGridViewTextBoxColumn
        '
        Me.FullFcsRunsTableIdDataGridViewTextBoxColumn.DataPropertyName = "FullFcsRunsTableId"
        Me.FullFcsRunsTableIdDataGridViewTextBoxColumn.HeaderText = "FullFcsRunsTableId"
        Me.FullFcsRunsTableIdDataGridViewTextBoxColumn.Name = "FullFcsRunsTableIdDataGridViewTextBoxColumn"
        Me.FullFcsRunsTableIdDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FcsUserDataGridViewTextBoxColumn1
        '
        Me.FcsUserDataGridViewTextBoxColumn1.DataPropertyName = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn1.HeaderText = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn1.Name = "FcsUserDataGridViewTextBoxColumn1"
        '
        'RunNameDataGridViewTextBoxColumn1
        '
        Me.RunNameDataGridViewTextBoxColumn1.DataPropertyName = "RunName"
        Me.RunNameDataGridViewTextBoxColumn1.HeaderText = "RunName"
        Me.RunNameDataGridViewTextBoxColumn1.Name = "RunNameDataGridViewTextBoxColumn1"
        '
        'CreationDateDataGridViewTextBoxColumn1
        '
        Me.CreationDateDataGridViewTextBoxColumn1.DataPropertyName = "CreationDate"
        Me.CreationDateDataGridViewTextBoxColumn1.HeaderText = "CreationDate"
        Me.CreationDateDataGridViewTextBoxColumn1.Name = "CreationDateDataGridViewTextBoxColumn1"
        '
        'FcsRunPathDataGridViewTextBoxColumn1
        '
        Me.FcsRunPathDataGridViewTextBoxColumn1.DataPropertyName = "FcsRunPath"
        Me.FcsRunPathDataGridViewTextBoxColumn1.HeaderText = "FcsRunPath"
        Me.FcsRunPathDataGridViewTextBoxColumn1.Name = "FcsRunPathDataGridViewTextBoxColumn1"
        '
        'FullFcsRunsTableBindingSource1
        '
        Me.FullFcsRunsTableBindingSource1.DataMember = "FullFcsRunsTable"
        Me.FullFcsRunsTableBindingSource1.DataSource = Me.TrackerMaintenanceDataSet
        '
        'dgvFcsRunWatcherTable
        '
        Me.dgvFcsRunWatcherTable.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvFcsRunWatcherTable.AutoGenerateColumns = False
        Me.dgvFcsRunWatcherTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFcsRunWatcherTable.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn, Me.FcsUserDataGridViewTextBoxColumn, Me.RunNameDataGridViewTextBoxColumn, Me.CreationDateDataGridViewTextBoxColumn, Me.FcsRunPathDataGridViewTextBoxColumn})
        Me.dgvFcsRunWatcherTable.DataSource = Me.FcsRunsWatcherTableBindingSource
        Me.dgvFcsRunWatcherTable.Location = New System.Drawing.Point(41, 317)
        Me.dgvFcsRunWatcherTable.Name = "dgvFcsRunWatcherTable"
        Me.dgvFcsRunWatcherTable.Size = New System.Drawing.Size(980, 170)
        Me.dgvFcsRunWatcherTable.TabIndex = 2
        '
        'FcsRunsWatcherTableIdDataGridViewTextBoxColumn
        '
        Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn.DataPropertyName = "FcsRunsWatcherTableId"
        Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn.HeaderText = "FcsRunsWatcherTableId"
        Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn.Name = "FcsRunsWatcherTableIdDataGridViewTextBoxColumn"
        Me.FcsRunsWatcherTableIdDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FcsUserDataGridViewTextBoxColumn
        '
        Me.FcsUserDataGridViewTextBoxColumn.DataPropertyName = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn.HeaderText = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn.Name = "FcsUserDataGridViewTextBoxColumn"
        '
        'RunNameDataGridViewTextBoxColumn
        '
        Me.RunNameDataGridViewTextBoxColumn.DataPropertyName = "RunName"
        Me.RunNameDataGridViewTextBoxColumn.HeaderText = "RunName"
        Me.RunNameDataGridViewTextBoxColumn.Name = "RunNameDataGridViewTextBoxColumn"
        '
        'CreationDateDataGridViewTextBoxColumn
        '
        Me.CreationDateDataGridViewTextBoxColumn.DataPropertyName = "CreationDate"
        Me.CreationDateDataGridViewTextBoxColumn.HeaderText = "CreationDate"
        Me.CreationDateDataGridViewTextBoxColumn.Name = "CreationDateDataGridViewTextBoxColumn"
        '
        'FcsRunPathDataGridViewTextBoxColumn
        '
        Me.FcsRunPathDataGridViewTextBoxColumn.DataPropertyName = "FcsRunPath"
        Me.FcsRunPathDataGridViewTextBoxColumn.HeaderText = "FcsRunPath"
        Me.FcsRunPathDataGridViewTextBoxColumn.Name = "FcsRunPathDataGridViewTextBoxColumn"
        '
        'lstUsers
        '
        Me.lstUsers.DataSource = Me.FcsRunsWatcherTableBindingSource1
        Me.lstUsers.DisplayMember = "FcsUser"
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(41, 45)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(121, 21)
        Me.lstUsers.TabIndex = 3
        '
        'FcsRunsWatcherTableBindingSource1
        '
        Me.FcsRunsWatcherTableBindingSource1.DataMember = "FcsRunsWatcherTable"
        Me.FcsRunsWatcherTableBindingSource1.DataSource = Me.TrackerMaintenanceDataSet1
        '
        'TrackerMaintenanceDataSet1
        '
        Me.TrackerMaintenanceDataSet1.DataSetName = "TrackerMaintenanceDataSet"
        Me.TrackerMaintenanceDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(168, 45)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(121, 21)
        Me.lstRuns.TabIndex = 4
        '
        'txtPath
        '
        Me.txtPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPath.Enabled = False
        Me.txtPath.Location = New System.Drawing.Point(41, 72)
        Me.txtPath.Name = "txtPath"
        Me.txtPath.Size = New System.Drawing.Size(980, 20)
        Me.txtPath.TabIndex = 5
        '
        'cmdProcess
        '
        Me.cmdProcess.Location = New System.Drawing.Point(295, 45)
        Me.cmdProcess.Name = "cmdProcess"
        Me.cmdProcess.Size = New System.Drawing.Size(110, 23)
        Me.cmdProcess.TabIndex = 6
        Me.cmdProcess.Text = "Process Run"
        Me.cmdProcess.UseVisualStyleBackColor = True
        '
        'cmdReset
        '
        Me.cmdReset.Location = New System.Drawing.Point(411, 45)
        Me.cmdReset.Name = "cmdReset"
        Me.cmdReset.Size = New System.Drawing.Size(110, 23)
        Me.cmdReset.TabIndex = 8
        Me.cmdReset.Text = "Reset"
        Me.cmdReset.UseVisualStyleBackColor = True
        '
        'TrackerMaintenanceDataSet2
        '
        Me.TrackerMaintenanceDataSet2.DataSetName = "TrackerMaintenanceDataSet"
        Me.TrackerMaintenanceDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Location = New System.Drawing.Point(527, 45)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(110, 23)
        Me.cmdUpdate.TabIndex = 9
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'frmPlayGround
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1062, 507)
        Me.Controls.Add(Me.cmdUpdate)
        Me.Controls.Add(Me.cmdReset)
        Me.Controls.Add(Me.cmdProcess)
        Me.Controls.Add(Me.txtPath)
        Me.Controls.Add(Me.lstRuns)
        Me.Controls.Add(Me.lstUsers)
        Me.Controls.Add(Me.dgvFcsRunWatcherTable)
        Me.Controls.Add(Me.dgvFullFcsRunTable)
        Me.Name = "frmPlayGround"
        Me.Text = "Form1"
        CType(Me.TrackerMaintenanceDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FcsRunsWatcherTableBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFullFcsRunTable, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FullFcsRunsTableBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FullFcsRunsTableBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFcsRunWatcherTable, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FcsRunsWatcherTableBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TrackerMaintenanceDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TrackerMaintenanceDataSet2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TrackerMaintenanceDataSet As TrackerMaintenanceDataSet
    Friend WithEvents FcsRunsWatcherTableBindingSource As BindingSource
    Friend WithEvents FcsRunsWatcherTableTableAdapter As TrackerMaintenanceDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
    Friend WithEvents FullFcsRunsTableTableAdapter As TrackerMaintenanceDataSetTableAdapters.FullFcsRunsTableTableAdapter
    Friend WithEvents dgvFullFcsRunTable As DataGridView
    Friend WithEvents FullFcsRunsTableBindingSource As BindingSource
    Friend WithEvents dgvFcsRunWatcherTable As DataGridView
    Friend WithEvents FullFcsRunsTableIdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FcsUserDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents RunNameDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents CreationDateDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents FcsRunPathDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents FullFcsRunsTableBindingSource1 As BindingSource
    Friend WithEvents FcsRunsWatcherTableIdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FcsUserDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RunNameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CreationDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FcsRunPathDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents lstUsers As ComboBox
    Friend WithEvents TrackerMaintenanceDataSet1 As TrackerMaintenanceDataSet
    Friend WithEvents FcsRunsWatcherTableBindingSource1 As BindingSource
    Friend WithEvents lstRuns As ComboBox
    Friend WithEvents txtPath As TextBox
    Friend WithEvents cmdProcess As Button
    Friend WithEvents cmdReset As Button
    Friend WithEvents TrackerMaintenanceDataSet2 As TrackerMaintenanceDataSet
    Friend WithEvents cmdUpdate As Button
End Class
