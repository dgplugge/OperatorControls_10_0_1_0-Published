<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSchedule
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
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.dgvActiveReserve = New System.Windows.Forms.DataGridView()
        Me.TestCytoReserveTableAdapter1 = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.TestCytoReserveTableAdapter()

        CType(Me.dgvActiveReserve, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(795, 404)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'dgvActiveReserve
        '
        Me.dgvActiveReserve.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvActiveReserve.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvActiveReserve.Location = New System.Drawing.Point(12, 12)
        Me.dgvActiveReserve.Name = "dgvActiveReserve"
        Me.dgvActiveReserve.Size = New System.Drawing.Size(858, 386)
        Me.dgvActiveReserve.TabIndex = 2
        'TestCytoReserveTableAdapter1
        '
        Me.TestCytoReserveTableAdapter1.ClearBeforeFill = True

        '
        'frmSchedule
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(882, 433)
        Me.Controls.Add(Me.dgvActiveReserve)
        Me.Controls.Add(Me.cmdClose)
        Me.Name = "frmSchedule"
        Me.Text = "Schedule"
        CType(Me.dgvActiveReserve, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdClose As Button
    Friend WithEvents dgvActiveReserve As DataGridView
    Friend WithEvents TestCytoReserveTableAdapter1 As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.TestCytoReserveTableAdapter

End Class
