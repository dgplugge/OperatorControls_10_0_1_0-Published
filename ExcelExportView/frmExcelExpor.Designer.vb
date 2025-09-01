<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExcelExpor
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
        Me.cmdExportExcel = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.dgvDBTable = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtFilename = New System.Windows.Forms.TextBox()
        Me.lstYears = New System.Windows.Forms.ComboBox()
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdExportExcel
        '
        Me.cmdExportExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.cmdExportExcel.Location = New System.Drawing.Point(328, 471)
        Me.cmdExportExcel.Name = "cmdExportExcel"
        Me.cmdExportExcel.Size = New System.Drawing.Size(125, 23)
        Me.cmdExportExcel.TabIndex = 11
        Me.cmdExportExcel.Text = "Export Excel"
        Me.cmdExportExcel.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtStatus.Location = New System.Drawing.Point(6, 16)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtStatus.Size = New System.Drawing.Size(809, 74)
        Me.txtStatus.TabIndex = 10
        '
        'cmdClose
        '
        Me.cmdClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.cmdClose.Location = New System.Drawing.Point(732, 471)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 9
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'dgvDBTable
        '
        Me.dgvDBTable.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDBTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDBTable.Location = New System.Drawing.Point(6, 97)
        Me.dgvDBTable.Name = "dgvDBTable"
        Me.dgvDBTable.Size = New System.Drawing.Size(809, 361)
        Me.dgvDBTable.TabIndex = 8
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.dgvDBTable)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(821, 466)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Diva Table"
        '
        'txtFilename
        '
        Me.txtFilename.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.txtFilename.Location = New System.Drawing.Point(16, 473)
        Me.txtFilename.Name = "txtFilename"
        Me.txtFilename.Size = New System.Drawing.Size(297, 20)
        Me.txtFilename.TabIndex = 11
        '
        'lstYears
        '
        Me.lstYears.FormattingEnabled = True
        Me.lstYears.Location = New System.Drawing.Point(472, 472)
        Me.lstYears.Name = "lstYears"
        Me.lstYears.Size = New System.Drawing.Size(121, 21)
        Me.lstYears.TabIndex = 13
        '
        'frmExcelExpor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(839, 501)
        Me.Controls.Add(Me.lstYears)
        Me.Controls.Add(Me.txtFilename)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdExportExcel)
        Me.Controls.Add(Me.cmdClose)
        Me.Name = "frmExcelExpor"
        Me.Text = "Excel Export"
        CType(Me.dgvDBTable, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdExportExcel As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents dgvDBTable As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtFilename As TextBox
    Friend WithEvents lstYears As ComboBox
End Class
