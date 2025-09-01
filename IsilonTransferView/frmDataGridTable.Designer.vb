<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDataGridTable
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
        Me.dgvDBTable = New System.Windows.Forms.DataGridView()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdTransfer = New System.Windows.Forms.Button()
        Me.numRange = New System.Windows.Forms.NumericUpDown()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdQueue = New System.Windows.Forms.Button()
        Me.cmdTransferQueued = New System.Windows.Forms.Button()
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numRange, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvDBTable
        '
        Me.dgvDBTable.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDBTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDBTable.Location = New System.Drawing.Point(12, 65)
        Me.dgvDBTable.Name = "dgvDBTable"
        Me.dgvDBTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDBTable.Size = New System.Drawing.Size(776, 445)
        Me.dgvDBTable.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdClose.Location = New System.Drawing.Point(713, 520)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdTransfer
        '
        Me.cmdTransfer.Location = New System.Drawing.Point(455, 10)
        Me.cmdTransfer.Name = "cmdTransfer"
        Me.cmdTransfer.Size = New System.Drawing.Size(156, 23)
        Me.cmdTransfer.TabIndex = 4
        Me.cmdTransfer.Text = "Transfer Exper"
        Me.cmdTransfer.UseVisualStyleBackColor = True
        '
        'numRange
        '
        Me.numRange.Location = New System.Drawing.Point(12, 10)
        Me.numRange.Name = "numRange"
        Me.numRange.Size = New System.Drawing.Size(120, 20)
        Me.numRange.TabIndex = 6
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 36)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(776, 20)
        Me.txtStatus.TabIndex = 7
        '
        'cmdQueue
        '
        Me.cmdQueue.Location = New System.Drawing.Point(293, 10)
        Me.cmdQueue.Name = "cmdQueue"
        Me.cmdQueue.Size = New System.Drawing.Size(156, 23)
        Me.cmdQueue.TabIndex = 8
        Me.cmdQueue.Text = "Queue Exper"
        Me.cmdQueue.UseVisualStyleBackColor = True
        '
        'cmdTransferQueued
        '
        Me.cmdTransferQueued.Location = New System.Drawing.Point(617, 10)
        Me.cmdTransferQueued.Name = "cmdTransferQueued"
        Me.cmdTransferQueued.Size = New System.Drawing.Size(156, 23)
        Me.cmdTransferQueued.TabIndex = 9
        Me.cmdTransferQueued.Text = "Transfer Queued"
        Me.cmdTransferQueued.UseVisualStyleBackColor = True
        '
        'frmDataGridTable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(800, 555)
        Me.Controls.Add(Me.cmdTransferQueued)
        Me.Controls.Add(Me.cmdQueue)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.numRange)
        Me.Controls.Add(Me.cmdTransfer)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.dgvDBTable)
        Me.Name = "frmDataGridTable"
        Me.Text = "Data Grid Table"
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numRange, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvDBTable As DataGridView
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdTransfer As Button
    Friend WithEvents numRange As NumericUpDown
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdQueue As Button
    Friend WithEvents cmdTransferQueued As Button
End Class
