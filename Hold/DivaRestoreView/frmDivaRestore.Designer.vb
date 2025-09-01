<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDivaRestore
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
        Me.lstInfo = New System.Windows.Forms.ListBox()
        Me.lstRuns = New System.Windows.Forms.ListBox()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.lstYYYYMMDD = New System.Windows.Forms.ListBox()
        Me.lstMachines = New System.Windows.Forms.ComboBox()
        Me.lstYears = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'lstInfo
        '
        Me.lstInfo.FormattingEnabled = True
        Me.lstInfo.ItemHeight = 20
        Me.lstInfo.Location = New System.Drawing.Point(585, 99)
        Me.lstInfo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstInfo.Name = "lstInfo"
        Me.lstInfo.Size = New System.Drawing.Size(180, 284)
        Me.lstInfo.TabIndex = 17
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.ItemHeight = 20
        Me.lstRuns.Location = New System.Drawing.Point(394, 99)
        Me.lstRuns.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(180, 284)
        Me.lstRuns.TabIndex = 16
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(13, 394)
        Me.cmdRestore.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(112, 35)
        Me.cmdRestore.TabIndex = 15
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(653, 394)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(112, 35)
        Me.cmdClose.TabIndex = 14
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.ItemHeight = 20
        Me.lstUsers.Location = New System.Drawing.Point(203, 99)
        Me.lstUsers.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(180, 284)
        Me.lstUsers.TabIndex = 13
        '
        'lstYYYYMMDD
        '
        Me.lstYYYYMMDD.FormattingEnabled = True
        Me.lstYYYYMMDD.ItemHeight = 20
        Me.lstYYYYMMDD.Location = New System.Drawing.Point(13, 99)
        Me.lstYYYYMMDD.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstYYYYMMDD.Name = "lstYYYYMMDD"
        Me.lstYYYYMMDD.Size = New System.Drawing.Size(180, 284)
        Me.lstYYYYMMDD.TabIndex = 12
        '
        'lstMachines
        '
        Me.lstMachines.FormattingEnabled = True
        Me.lstMachines.Location = New System.Drawing.Point(13, 14)
        Me.lstMachines.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstMachines.Name = "lstMachines"
        Me.lstMachines.Size = New System.Drawing.Size(180, 28)
        Me.lstMachines.TabIndex = 11
        '
        'lstYears
        '
        Me.lstYears.FormattingEnabled = True
        Me.lstYears.Location = New System.Drawing.Point(13, 56)
        Me.lstYears.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstYears.Name = "lstYears"
        Me.lstYears.Size = New System.Drawing.Size(180, 28)
        Me.lstYears.TabIndex = 10
        '
        'frmDivaRestore
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gold
        Me.ClientSize = New System.Drawing.Size(775, 440)
        Me.Controls.Add(Me.lstInfo)
        Me.Controls.Add(Me.lstRuns)
        Me.Controls.Add(Me.cmdRestore)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstUsers)
        Me.Controls.Add(Me.lstYYYYMMDD)
        Me.Controls.Add(Me.lstMachines)
        Me.Controls.Add(Me.lstYears)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmDivaRestore"
        Me.Text = "Diva Restore"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstInfo As ListBox
    Friend WithEvents lstRuns As ListBox
    Friend WithEvents cmdRestore As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstUsers As ListBox
    Friend WithEvents lstYYYYMMDD As ListBox
    Friend WithEvents lstMachines As ComboBox
    Friend WithEvents lstYears As ComboBox
End Class
