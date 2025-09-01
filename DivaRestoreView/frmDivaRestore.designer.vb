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
        Me.cmdRefreshScan = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lstInfo
        '
        Me.lstInfo.FormattingEnabled = True
        Me.lstInfo.Location = New System.Drawing.Point(390, 77)
        Me.lstInfo.Name = "lstInfo"
        Me.lstInfo.Size = New System.Drawing.Size(121, 173)
        Me.lstInfo.TabIndex = 17
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(263, 77)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(121, 173)
        Me.lstRuns.TabIndex = 16
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(9, 256)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 15
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(435, 256)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 14
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(135, 77)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(121, 173)
        Me.lstUsers.TabIndex = 13
        '
        'lstYYYYMMDD
        '
        Me.lstYYYYMMDD.FormattingEnabled = True
        Me.lstYYYYMMDD.Location = New System.Drawing.Point(9, 77)
        Me.lstYYYYMMDD.Name = "lstYYYYMMDD"
        Me.lstYYYYMMDD.Size = New System.Drawing.Size(121, 173)
        Me.lstYYYYMMDD.TabIndex = 12
        '
        'lstMachines
        '
        Me.lstMachines.FormattingEnabled = True
        Me.lstMachines.Location = New System.Drawing.Point(9, 9)
        Me.lstMachines.Name = "lstMachines"
        Me.lstMachines.Size = New System.Drawing.Size(121, 21)
        Me.lstMachines.TabIndex = 11
        '
        'lstYears
        '
        Me.lstYears.FormattingEnabled = True
        Me.lstYears.Location = New System.Drawing.Point(9, 32)
        Me.lstYears.Name = "lstYears"
        Me.lstYears.Size = New System.Drawing.Size(121, 21)
        Me.lstYears.TabIndex = 10
        '
        'cmdRefreshScan
        '
        Me.cmdRefreshScan.Location = New System.Drawing.Point(135, 31)
        Me.cmdRefreshScan.Name = "cmdRefreshScan"
        Me.cmdRefreshScan.Size = New System.Drawing.Size(120, 22)
        Me.cmdRefreshScan.TabIndex = 18
        Me.cmdRefreshScan.Text = "Refresh Scan"
        Me.cmdRefreshScan.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(9, 54)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(501, 20)
        Me.txtStatus.TabIndex = 19
        '
        'frmDivaRestore
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gold
        Me.ClientSize = New System.Drawing.Size(517, 286)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdRefreshScan)
        Me.Controls.Add(Me.lstInfo)
        Me.Controls.Add(Me.lstRuns)
        Me.Controls.Add(Me.cmdRestore)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstUsers)
        Me.Controls.Add(Me.lstYYYYMMDD)
        Me.Controls.Add(Me.lstMachines)
        Me.Controls.Add(Me.lstYears)
        Me.Name = "frmDivaRestore"
        Me.Text = "Diva Restore"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstInfo As ListBox
    Friend WithEvents lstRuns As ListBox
    Friend WithEvents cmdRestore As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstUsers As ListBox
    Friend WithEvents lstYYYYMMDD As ListBox
    Friend WithEvents lstMachines As ComboBox
    Friend WithEvents lstYears As ComboBox
    Friend WithEvents cmdRefreshScan As Button
    Friend WithEvents txtStatus As TextBox
End Class
