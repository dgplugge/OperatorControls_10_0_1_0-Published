<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIsilonTransferQueue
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
        Me.txtSourceExper = New System.Windows.Forms.TextBox()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.cmdQueue = New System.Windows.Forms.Button()
        Me.cmdValidate = New System.Windows.Forms.Button()
        Me.cmdTransfer = New System.Windows.Forms.Button()
        Me.dgvQueue = New System.Windows.Forms.DataGridView()
        Me.lstStatus = New System.Windows.Forms.ListBox()
        CType(Me.dgvQueue, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSourceExper
        '
        Me.txtSourceExper.Location = New System.Drawing.Point(12, 12)
        Me.txtSourceExper.Name = "txtSourceExper"
        Me.txtSourceExper.Size = New System.Drawing.Size(686, 20)
        Me.txtSourceExper.TabIndex = 0
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(704, 10)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(84, 23)
        Me.cmdBrowse.TabIndex = 1
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'cmdQueue
        '
        Me.cmdQueue.Location = New System.Drawing.Point(116, 38)
        Me.cmdQueue.Name = "cmdQueue"
        Me.cmdQueue.Size = New System.Drawing.Size(99, 23)
        Me.cmdQueue.TabIndex = 2
        Me.cmdQueue.Text = "Queue"
        Me.cmdQueue.UseVisualStyleBackColor = True
        '
        'cmdValidate
        '
        Me.cmdValidate.Location = New System.Drawing.Point(12, 38)
        Me.cmdValidate.Name = "cmdValidate"
        Me.cmdValidate.Size = New System.Drawing.Size(98, 23)
        Me.cmdValidate.TabIndex = 3
        Me.cmdValidate.Text = "Validate"
        Me.cmdValidate.UseVisualStyleBackColor = True
        '
        'cmdTransfer
        '
        Me.cmdTransfer.Location = New System.Drawing.Point(221, 38)
        Me.cmdTransfer.Name = "cmdTransfer"
        Me.cmdTransfer.Size = New System.Drawing.Size(99, 23)
        Me.cmdTransfer.TabIndex = 4
        Me.cmdTransfer.Text = "Transfer"
        Me.cmdTransfer.UseVisualStyleBackColor = True
        '
        'dgvQueue
        '
        Me.dgvQueue.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvQueue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQueue.Location = New System.Drawing.Point(12, 171)
        Me.dgvQueue.Name = "dgvQueue"
        Me.dgvQueue.Size = New System.Drawing.Size(776, 371)
        Me.dgvQueue.TabIndex = 5
        '
        'lstStatus
        '
        Me.lstStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstStatus.FormattingEnabled = True
        Me.lstStatus.Location = New System.Drawing.Point(12, 67)
        Me.lstStatus.Name = "lstStatus"
        Me.lstStatus.Size = New System.Drawing.Size(776, 95)
        Me.lstStatus.TabIndex = 6
        '
        'frmIsilonTransferQueue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(800, 554)
        Me.Controls.Add(Me.lstStatus)
        Me.Controls.Add(Me.dgvQueue)
        Me.Controls.Add(Me.cmdTransfer)
        Me.Controls.Add(Me.cmdValidate)
        Me.Controls.Add(Me.cmdQueue)
        Me.Controls.Add(Me.cmdBrowse)
        Me.Controls.Add(Me.txtSourceExper)
        Me.Name = "frmIsilonTransferQueue"
        Me.Text = "Isilon Queue"
        CType(Me.dgvQueue, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtSourceExper As TextBox
    Friend WithEvents cmdBrowse As Button
    Friend WithEvents cmdQueue As Button
    Friend WithEvents cmdValidate As Button
    Friend WithEvents cmdTransfer As Button
    Friend WithEvents dgvQueue As DataGridView
    Friend WithEvents lstStatus As ListBox
End Class
