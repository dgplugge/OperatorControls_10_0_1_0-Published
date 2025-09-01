<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMainExperInfo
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvDivaInfo = New System.Windows.Forms.DataGridView()
        Me.FullDivaTableIdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FcsUserDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RxxxxxDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CytometerDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DivaYearDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RunNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DivaYYYYMMDDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RunDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DivaPathDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FullDivaTableBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ExperInfoDataSet = New ExperInfoView.ExperInfoDataSet()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dgvExperInfo = New System.Windows.Forms.DataGridView()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.FillByTop12ToolStrip = New System.Windows.Forms.ToolStrip()
        Me.FillByTop12ToolStripButton = New System.Windows.Forms.ToolStripButton()
        Me.ExperInfoDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FullDivaTableTableAdapter = New ExperInfoView.ExperInfoDataSetTableAdapters.FullDivaTableTableAdapter()
        Me.txtDivaPath = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDivaInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FullDivaTableBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExperInfoDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvExperInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FillByTop12ToolStrip.SuspendLayout()
        CType(Me.ExperInfoDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.dgvDivaInfo)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 38)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1054, 240)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Diva Experiments"
        '
        'dgvDivaInfo
        '
        Me.dgvDivaInfo.AllowUserToAddRows = False
        Me.dgvDivaInfo.AllowUserToDeleteRows = False
        Me.dgvDivaInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDivaInfo.AutoGenerateColumns = False
        Me.dgvDivaInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDivaInfo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FullDivaTableIdDataGridViewTextBoxColumn, Me.FcsUserDataGridViewTextBoxColumn, Me.RxxxxxDataGridViewTextBoxColumn, Me.CytometerDataGridViewTextBoxColumn, Me.DivaYearDataGridViewTextBoxColumn, Me.RunNumberDataGridViewTextBoxColumn, Me.DivaYYYYMMDDDataGridViewTextBoxColumn, Me.RunDateDataGridViewTextBoxColumn, Me.DivaPathDataGridViewTextBoxColumn})
        Me.dgvDivaInfo.DataSource = Me.FullDivaTableBindingSource
        Me.dgvDivaInfo.Location = New System.Drawing.Point(6, 19)
        Me.dgvDivaInfo.Name = "dgvDivaInfo"
        Me.dgvDivaInfo.ReadOnly = True
        Me.dgvDivaInfo.Size = New System.Drawing.Size(1042, 215)
        Me.dgvDivaInfo.TabIndex = 0
        '
        'FullDivaTableIdDataGridViewTextBoxColumn
        '
        Me.FullDivaTableIdDataGridViewTextBoxColumn.DataPropertyName = "FullDivaTableId"
        Me.FullDivaTableIdDataGridViewTextBoxColumn.HeaderText = "FullDivaTableId"
        Me.FullDivaTableIdDataGridViewTextBoxColumn.Name = "FullDivaTableIdDataGridViewTextBoxColumn"
        Me.FullDivaTableIdDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FcsUserDataGridViewTextBoxColumn
        '
        Me.FcsUserDataGridViewTextBoxColumn.DataPropertyName = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn.HeaderText = "FcsUser"
        Me.FcsUserDataGridViewTextBoxColumn.Name = "FcsUserDataGridViewTextBoxColumn"
        Me.FcsUserDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RxxxxxDataGridViewTextBoxColumn
        '
        Me.RxxxxxDataGridViewTextBoxColumn.DataPropertyName = "Rxxxxx"
        Me.RxxxxxDataGridViewTextBoxColumn.HeaderText = "Rxxxxx"
        Me.RxxxxxDataGridViewTextBoxColumn.Name = "RxxxxxDataGridViewTextBoxColumn"
        Me.RxxxxxDataGridViewTextBoxColumn.ReadOnly = True
        '
        'CytometerDataGridViewTextBoxColumn
        '
        Me.CytometerDataGridViewTextBoxColumn.DataPropertyName = "Cytometer"
        Me.CytometerDataGridViewTextBoxColumn.HeaderText = "Cytometer"
        Me.CytometerDataGridViewTextBoxColumn.Name = "CytometerDataGridViewTextBoxColumn"
        Me.CytometerDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DivaYearDataGridViewTextBoxColumn
        '
        Me.DivaYearDataGridViewTextBoxColumn.DataPropertyName = "DivaYear"
        Me.DivaYearDataGridViewTextBoxColumn.HeaderText = "DivaYear"
        Me.DivaYearDataGridViewTextBoxColumn.Name = "DivaYearDataGridViewTextBoxColumn"
        Me.DivaYearDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RunNumberDataGridViewTextBoxColumn
        '
        Me.RunNumberDataGridViewTextBoxColumn.DataPropertyName = "RunNumber"
        Me.RunNumberDataGridViewTextBoxColumn.HeaderText = "RunNumber"
        Me.RunNumberDataGridViewTextBoxColumn.Name = "RunNumberDataGridViewTextBoxColumn"
        Me.RunNumberDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DivaYYYYMMDDDataGridViewTextBoxColumn
        '
        Me.DivaYYYYMMDDDataGridViewTextBoxColumn.DataPropertyName = "DivaYYYYMMDD"
        Me.DivaYYYYMMDDDataGridViewTextBoxColumn.HeaderText = "DivaYYYYMMDD"
        Me.DivaYYYYMMDDDataGridViewTextBoxColumn.Name = "DivaYYYYMMDDDataGridViewTextBoxColumn"
        Me.DivaYYYYMMDDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RunDateDataGridViewTextBoxColumn
        '
        Me.RunDateDataGridViewTextBoxColumn.DataPropertyName = "RunDate"
        Me.RunDateDataGridViewTextBoxColumn.HeaderText = "RunDate"
        Me.RunDateDataGridViewTextBoxColumn.Name = "RunDateDataGridViewTextBoxColumn"
        Me.RunDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DivaPathDataGridViewTextBoxColumn
        '
        Me.DivaPathDataGridViewTextBoxColumn.DataPropertyName = "DivaPath"
        Me.DivaPathDataGridViewTextBoxColumn.HeaderText = "DivaPath"
        Me.DivaPathDataGridViewTextBoxColumn.Name = "DivaPathDataGridViewTextBoxColumn"
        Me.DivaPathDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FullDivaTableBindingSource
        '
        Me.FullDivaTableBindingSource.DataMember = "FullDivaTable"
        Me.FullDivaTableBindingSource.DataSource = Me.ExperInfoDataSet
        '
        'ExperInfoDataSet
        '
        Me.ExperInfoDataSet.DataSetName = "ExperInfoDataSet"
        Me.ExperInfoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.dgvExperInfo)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 316)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(632, 170)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Exper Info"
        '
        'dgvExperInfo
        '
        Me.dgvExperInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvExperInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvExperInfo.Location = New System.Drawing.Point(6, 19)
        Me.dgvExperInfo.Name = "dgvExperInfo"
        Me.dgvExperInfo.Size = New System.Drawing.Size(620, 145)
        Me.dgvExperInfo.TabIndex = 1
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(972, 459)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'FillByTop12ToolStrip
        '
        Me.FillByTop12ToolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FillByTop12ToolStripButton})
        Me.FillByTop12ToolStrip.Location = New System.Drawing.Point(0, 0)
        Me.FillByTop12ToolStrip.Name = "FillByTop12ToolStrip"
        Me.FillByTop12ToolStrip.Size = New System.Drawing.Size(1076, 25)
        Me.FillByTop12ToolStrip.TabIndex = 2
        Me.FillByTop12ToolStrip.Text = "FillByTop12ToolStrip"
        '
        'FillByTop12ToolStripButton
        '
        Me.FillByTop12ToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillByTop12ToolStripButton.Name = "FillByTop12ToolStripButton"
        Me.FillByTop12ToolStripButton.Size = New System.Drawing.Size(70, 22)
        Me.FillByTop12ToolStripButton.Text = "FillByTop12"
        '
        'ExperInfoDataSetBindingSource
        '
        Me.ExperInfoDataSetBindingSource.DataSource = Me.ExperInfoDataSet
        Me.ExperInfoDataSetBindingSource.Position = 0
        '
        'FullDivaTableTableAdapter
        '
        Me.FullDivaTableTableAdapter.ClearBeforeFill = True
        '
        'txtDivaPath
        '
        Me.txtDivaPath.Location = New System.Drawing.Point(18, 284)
        Me.txtDivaPath.Name = "txtDivaPath"
        Me.txtDivaPath.Size = New System.Drawing.Size(1042, 20)
        Me.txtDivaPath.TabIndex = 3
        '
        'frmMainExperInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(1076, 494)
        Me.Controls.Add(Me.txtDivaPath)
        Me.Controls.Add(Me.FillByTop12ToolStrip)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmMainExperInfo"
        Me.Text = "Exper Info"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvDivaInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FullDivaTableBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExperInfoDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvExperInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FillByTop12ToolStrip.ResumeLayout(False)
        Me.FillByTop12ToolStrip.PerformLayout()
        CType(Me.ExperInfoDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents dgvDivaInfo As DataGridView
    Friend WithEvents dgvExperInfo As DataGridView
    Friend WithEvents cmdClose As Button
    Friend WithEvents ExperInfoDataSet As ExperInfoDataSet
    Friend WithEvents ExperInfoDataSetBindingSource As BindingSource
    Friend WithEvents FullDivaTableBindingSource As BindingSource
    Friend WithEvents FullDivaTableTableAdapter As ExperInfoDataSetTableAdapters.FullDivaTableTableAdapter
    Friend WithEvents FullDivaTableIdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FcsUserDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RxxxxxDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CytometerDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DivaYearDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RunNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DivaYYYYMMDDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RunDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DivaPathDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FillByTop12ToolStrip As ToolStrip
    Friend WithEvents FillByTop12ToolStripButton As ToolStripButton
    Friend WithEvents txtDivaPath As TextBox
End Class
