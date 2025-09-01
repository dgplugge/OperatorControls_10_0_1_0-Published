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
        Me.lstServerRoots = New System.Windows.Forms.ComboBox()
        Me.cmdUpdateTable = New System.Windows.Forms.Button()
        Me.cmdEdit = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdExportExcel = New System.Windows.Forms.Button()
        Me.togFullTable = New System.Windows.Forms.RadioButton()
        Me.togLast10 = New System.Windows.Forms.RadioButton()
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvDBTable
        '
        Me.dgvDBTable.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDBTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDBTable.Location = New System.Drawing.Point(12, 39)
        Me.dgvDBTable.Name = "dgvDBTable"
        Me.dgvDBTable.Size = New System.Drawing.Size(776, 405)
        Me.dgvDBTable.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdClose.Location = New System.Drawing.Point(713, 454)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstServerRoots
        '
        Me.lstServerRoots.FormattingEnabled = True
        Me.lstServerRoots.Location = New System.Drawing.Point(12, 12)
        Me.lstServerRoots.Name = "lstServerRoots"
        Me.lstServerRoots.Size = New System.Drawing.Size(483, 21)
        Me.lstServerRoots.TabIndex = 2
        '
        'cmdUpdateTable
        '
        Me.cmdUpdateTable.Location = New System.Drawing.Point(501, 10)
        Me.cmdUpdateTable.Name = "cmdUpdateTable"
        Me.cmdUpdateTable.Size = New System.Drawing.Size(156, 23)
        Me.cmdUpdateTable.TabIndex = 4
        Me.cmdUpdateTable.Text = "Update Database"
        Me.cmdUpdateTable.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(663, 10)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(125, 23)
        Me.cmdEdit.TabIndex = 5
        Me.cmdEdit.Text = "Edit"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 456)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(343, 20)
        Me.txtStatus.TabIndex = 6
        '
        'cmdExportExcel
        '
        Me.cmdExportExcel.Location = New System.Drawing.Point(370, 456)
        Me.cmdExportExcel.Name = "cmdExportExcel"
        Me.cmdExportExcel.Size = New System.Drawing.Size(125, 23)
        Me.cmdExportExcel.TabIndex = 7
        Me.cmdExportExcel.Text = "Export Excel"
        Me.cmdExportExcel.UseVisualStyleBackColor = True
        '
        'togFullTable
        '
        Me.togFullTable.AutoSize = True
        Me.togFullTable.Location = New System.Drawing.Point(511, 459)
        Me.togFullTable.Name = "togFullTable"
        Me.togFullTable.Size = New System.Drawing.Size(71, 17)
        Me.togFullTable.TabIndex = 8
        Me.togFullTable.TabStop = True
        Me.togFullTable.Text = "Full Table"
        Me.togFullTable.UseVisualStyleBackColor = True
        '
        'togLast10
        '
        Me.togLast10.AutoSize = True
        Me.togLast10.Location = New System.Drawing.Point(607, 459)
        Me.togLast10.Name = "togLast10"
        Me.togLast10.Size = New System.Drawing.Size(60, 17)
        Me.togLast10.TabIndex = 9
        Me.togLast10.TabStop = True
        Me.togLast10.Text = "Last 10"
        Me.togLast10.UseVisualStyleBackColor = True
        '
        'frmDataGridTable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(800, 489)
        Me.Controls.Add(Me.togLast10)
        Me.Controls.Add(Me.togFullTable)
        Me.Controls.Add(Me.cmdExportExcel)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdEdit)
        Me.Controls.Add(Me.cmdUpdateTable)
        Me.Controls.Add(Me.lstServerRoots)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.dgvDBTable)
        Me.Name = "frmDataGridTable"
        Me.Text = "Data Grid Table"
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvDBTable As DataGridView
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstServerRoots As ComboBox
    Friend WithEvents cmdUpdateTable As Button
    Friend WithEvents cmdEdit As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdExportExcel As Button
    Friend WithEvents togFullTable As RadioButton
    Friend WithEvents togLast10 As RadioButton
End Class
