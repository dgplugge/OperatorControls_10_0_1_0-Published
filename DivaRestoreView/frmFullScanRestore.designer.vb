<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFullScanRestore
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
        Me.lstYears = New System.Windows.Forms.ComboBox()
        Me.lstMachines = New System.Windows.Forms.ComboBox()
        Me.lstYYYYMMDD = New System.Windows.Forms.ListBox()
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.lstRuns = New System.Windows.Forms.ListBox()
        Me.lstInfo = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'lstYears
        '
        Me.lstYears.FormattingEnabled = True
        Me.lstYears.Location = New System.Drawing.Point(12, 37)
        Me.lstYears.Name = "lstYears"
        Me.lstYears.Size = New System.Drawing.Size(121, 21)
        Me.lstYears.TabIndex = 0
        '
        'lstMachines
        '
        Me.lstMachines.FormattingEnabled = True
        Me.lstMachines.Location = New System.Drawing.Point(12, 10)
        Me.lstMachines.Name = "lstMachines"
        Me.lstMachines.Size = New System.Drawing.Size(121, 21)
        Me.lstMachines.TabIndex = 1
        '
        'lstYYYYMMDD
        '
        Me.lstYYYYMMDD.FormattingEnabled = True
        Me.lstYYYYMMDD.Location = New System.Drawing.Point(12, 65)
        Me.lstYYYYMMDD.Name = "lstYYYYMMDD"
        Me.lstYYYYMMDD.Size = New System.Drawing.Size(121, 186)
        Me.lstYYYYMMDD.TabIndex = 3
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(139, 65)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(121, 186)
        Me.lstUsers.TabIndex = 4
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(439, 257)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 5
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(12, 257)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 7
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(266, 65)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(121, 186)
        Me.lstRuns.TabIndex = 8
        '
        'lstInfo
        '
        Me.lstInfo.FormattingEnabled = True
        Me.lstInfo.Location = New System.Drawing.Point(393, 65)
        Me.lstInfo.Name = "lstInfo"
        Me.lstInfo.Size = New System.Drawing.Size(121, 186)
        Me.lstInfo.TabIndex = 9
        '
        'frmFullScanRestore
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(528, 291)
        Me.Controls.Add(Me.lstInfo)
        Me.Controls.Add(Me.lstRuns)
        Me.Controls.Add(Me.cmdRestore)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstUsers)
        Me.Controls.Add(Me.lstYYYYMMDD)
        Me.Controls.Add(Me.lstMachines)
        Me.Controls.Add(Me.lstYears)
        Me.Name = "frmFullScanRestore"
        Me.Text = "Full Scan Restore"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lstYears As System.Windows.Forms.ComboBox
    Friend WithEvents lstMachines As System.Windows.Forms.ComboBox
    Friend WithEvents lstYYYYMMDD As System.Windows.Forms.ListBox
    Friend WithEvents lstUsers As System.Windows.Forms.ListBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents lstRuns As System.Windows.Forms.ListBox
    Friend WithEvents lstInfo As System.Windows.Forms.ListBox
End Class
