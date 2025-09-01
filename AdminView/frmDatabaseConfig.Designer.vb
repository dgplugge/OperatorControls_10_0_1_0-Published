<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabaseConfig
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdOpenTable = New System.Windows.Forms.Button()
        Me.lstDBTables = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdOpenTable)
        Me.GroupBox1.Controls.Add(Me.lstDBTables)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(302, 148)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Databases"
        '
        'cmdOpenTable
        '
        Me.cmdOpenTable.Location = New System.Drawing.Point(6, 46)
        Me.cmdOpenTable.Name = "cmdOpenTable"
        Me.cmdOpenTable.Size = New System.Drawing.Size(115, 23)
        Me.cmdOpenTable.TabIndex = 1
        Me.cmdOpenTable.Text = "Open Table"
        Me.cmdOpenTable.UseVisualStyleBackColor = True
        '
        'lstDBTables
        '
        Me.lstDBTables.FormattingEnabled = True
        Me.lstDBTables.Location = New System.Drawing.Point(6, 19)
        Me.lstDBTables.Name = "lstDBTables"
        Me.lstDBTables.Size = New System.Drawing.Size(290, 21)
        Me.lstDBTables.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(239, 169)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'frmDatabaseConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(326, 204)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDatabaseConfig"
        Me.Text = "Database Config"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdOpenTable As Button
    Friend WithEvents lstDBTables As ComboBox
    Friend WithEvents cmdClose As Button
End Class
