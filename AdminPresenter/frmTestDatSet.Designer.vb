<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTestDatSet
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
        Me.WatchersDataSet = New AdminPresenter.WatchersDataSet()
        Me.FullFcsRunsTableBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FullFcsRunsTableTableAdapter = New AdminPresenter.WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter()
        Me.lstFcsActiveUsers = New System.Windows.Forms.ComboBox()
        Me.FullFcsRunsTableBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.WatchersDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FullFcsRunsTableBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FullFcsRunsTableBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WatchersDataSet
        '
        Me.WatchersDataSet.DataSetName = "WatchersDataSet"
        Me.WatchersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FullFcsRunsTableBindingSource
        '
        Me.FullFcsRunsTableBindingSource.DataMember = "FullFcsRunsTable"
        Me.FullFcsRunsTableBindingSource.DataSource = Me.WatchersDataSet
        '
        'FullFcsRunsTableTableAdapter
        '
        Me.FullFcsRunsTableTableAdapter.ClearBeforeFill = True
        '
        'lstFcsActiveUsers
        '
        Me.lstFcsActiveUsers.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.FullFcsRunsTableBindingSource, "FcsUser", True))
        Me.lstFcsActiveUsers.DataSource = Me.FullFcsRunsTableBindingSource1
        Me.lstFcsActiveUsers.DisplayMember = "FcsUser"
        Me.lstFcsActiveUsers.FormattingEnabled = True
        Me.lstFcsActiveUsers.Location = New System.Drawing.Point(30, 28)
        Me.lstFcsActiveUsers.Name = "lstFcsActiveUsers"
        Me.lstFcsActiveUsers.Size = New System.Drawing.Size(234, 21)
        Me.lstFcsActiveUsers.TabIndex = 2
        Me.lstFcsActiveUsers.ValueMember = "FullFcsRunsTableId"
        '
        'FullFcsRunsTableBindingSource1
        '
        Me.FullFcsRunsTableBindingSource1.DataMember = "FullFcsRunsTable"
        Me.FullFcsRunsTableBindingSource1.DataSource = Me.WatchersDataSet
        '
        'frmTestDatSet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstFcsActiveUsers)
        Me.Name = "frmTestDatSet"
        Me.Text = "frmTestDatSet"
        CType(Me.WatchersDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FullFcsRunsTableBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FullFcsRunsTableBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents WatchersDataSet As WatchersDataSet
    Friend WithEvents FullFcsRunsTableBindingSource As BindingSource
    Friend WithEvents FullFcsRunsTableTableAdapter As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
    Friend WithEvents lstFcsActiveUsers As ComboBox
    Friend WithEvents FullFcsRunsTableBindingSource1 As BindingSource
End Class
