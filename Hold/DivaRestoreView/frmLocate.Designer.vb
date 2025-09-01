<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocate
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
        Me.togMachine = New System.Windows.Forms.CheckBox()
        Me.togRuns = New System.Windows.Forms.CheckBox()
        Me.togUsers = New System.Windows.Forms.CheckBox()
        Me.togDates = New System.Windows.Forms.CheckBox()
        Me.lstUniqueMachines = New System.Windows.Forms.ListBox()
        Me.txtMachine = New System.Windows.Forms.TextBox()
        Me.lstFullMachines = New System.Windows.Forms.ListBox()
        Me.txtRestoreRoot = New System.Windows.Forms.Label()
        Me.lstUniqueRuns = New System.Windows.Forms.ListBox()
        Me.lstUniqueUsers = New System.Windows.Forms.ListBox()
        Me.lstUniqueDates = New System.Windows.Forms.ListBox()
        Me.pbTransferStatus = New System.Windows.Forms.ProgressBar()
        Me.txtRuns = New System.Windows.Forms.TextBox()
        Me.txtUsers = New System.Windows.Forms.TextBox()
        Me.txtDates = New System.Windows.Forms.TextBox()
        Me.lstFullDates = New System.Windows.Forms.ListBox()
        Me.lstFullUsers = New System.Windows.Forms.ListBox()
        Me.lstFullRuns = New System.Windows.Forms.ListBox()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdExplore = New System.Windows.Forms.Button()
        Me.fbdTarget = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.spinScan = New SpinningProgress()
        Me.cmdConfig = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'togMachine
        '
        Me.togMachine.AutoSize = True
        Me.togMachine.Location = New System.Drawing.Point(386, 40)
        Me.togMachine.Name = "togMachine"
        Me.togMachine.Size = New System.Drawing.Size(63, 17)
        Me.togMachine.TabIndex = 90
        Me.togMachine.Text = "Filter By"
        Me.togMachine.UseVisualStyleBackColor = True
        '
        'togRuns
        '
        Me.togRuns.AutoSize = True
        Me.togRuns.Location = New System.Drawing.Point(260, 40)
        Me.togRuns.Name = "togRuns"
        Me.togRuns.Size = New System.Drawing.Size(63, 17)
        Me.togRuns.TabIndex = 89
        Me.togRuns.Text = "Filter By"
        Me.togRuns.UseVisualStyleBackColor = True
        '
        'togUsers
        '
        Me.togUsers.AutoSize = True
        Me.togUsers.Location = New System.Drawing.Point(143, 40)
        Me.togUsers.Name = "togUsers"
        Me.togUsers.Size = New System.Drawing.Size(63, 17)
        Me.togUsers.TabIndex = 88
        Me.togUsers.Text = "Filter By"
        Me.togUsers.UseVisualStyleBackColor = True
        '
        'togDates
        '
        Me.togDates.AutoSize = True
        Me.togDates.Location = New System.Drawing.Point(8, 40)
        Me.togDates.Name = "togDates"
        Me.togDates.Size = New System.Drawing.Size(63, 17)
        Me.togDates.TabIndex = 87
        Me.togDates.Text = "Filter By"
        Me.togDates.UseVisualStyleBackColor = True
        '
        'lstUniqueMachines
        '
        Me.lstUniqueMachines.FormattingEnabled = True
        Me.lstUniqueMachines.Location = New System.Drawing.Point(386, 84)
        Me.lstUniqueMachines.Name = "lstUniqueMachines"
        Me.lstUniqueMachines.Size = New System.Drawing.Size(120, 134)
        Me.lstUniqueMachines.TabIndex = 86
        '
        'txtMachine
        '
        Me.txtMachine.Location = New System.Drawing.Point(386, 58)
        Me.txtMachine.Name = "txtMachine"
        Me.txtMachine.Size = New System.Drawing.Size(120, 20)
        Me.txtMachine.TabIndex = 85
        '
        'lstFullMachines
        '
        Me.lstFullMachines.FormattingEnabled = True
        Me.lstFullMachines.Location = New System.Drawing.Point(386, 224)
        Me.lstFullMachines.Name = "lstFullMachines"
        Me.lstFullMachines.Size = New System.Drawing.Size(120, 199)
        Me.lstFullMachines.TabIndex = 84
        '
        'txtRestoreRoot
        '
        Me.txtRestoreRoot.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtRestoreRoot.Location = New System.Drawing.Point(8, 431)
        Me.txtRestoreRoot.Name = "txtRestoreRoot"
        Me.txtRestoreRoot.Size = New System.Drawing.Size(498, 23)
        Me.txtRestoreRoot.TabIndex = 83
        '
        'lstUniqueRuns
        '
        Me.lstUniqueRuns.FormattingEnabled = True
        Me.lstUniqueRuns.Location = New System.Drawing.Point(260, 84)
        Me.lstUniqueRuns.Name = "lstUniqueRuns"
        Me.lstUniqueRuns.Size = New System.Drawing.Size(120, 134)
        Me.lstUniqueRuns.TabIndex = 82
        '
        'lstUniqueUsers
        '
        Me.lstUniqueUsers.FormattingEnabled = True
        Me.lstUniqueUsers.Location = New System.Drawing.Point(143, 85)
        Me.lstUniqueUsers.Name = "lstUniqueUsers"
        Me.lstUniqueUsers.Size = New System.Drawing.Size(111, 134)
        Me.lstUniqueUsers.TabIndex = 81
        '
        'lstUniqueDates
        '
        Me.lstUniqueDates.FormattingEnabled = True
        Me.lstUniqueDates.Location = New System.Drawing.Point(8, 84)
        Me.lstUniqueDates.Name = "lstUniqueDates"
        Me.lstUniqueDates.Size = New System.Drawing.Size(129, 134)
        Me.lstUniqueDates.TabIndex = 80
        '
        'pbTransferStatus
        '
        Me.pbTransferStatus.Location = New System.Drawing.Point(8, 11)
        Me.pbTransferStatus.Name = "pbTransferStatus"
        Me.pbTransferStatus.Size = New System.Drawing.Size(372, 23)
        Me.pbTransferStatus.TabIndex = 79
        '
        'txtRuns
        '
        Me.txtRuns.Location = New System.Drawing.Point(260, 58)
        Me.txtRuns.Name = "txtRuns"
        Me.txtRuns.Size = New System.Drawing.Size(120, 20)
        Me.txtRuns.TabIndex = 78
        '
        'txtUsers
        '
        Me.txtUsers.Location = New System.Drawing.Point(143, 58)
        Me.txtUsers.Name = "txtUsers"
        Me.txtUsers.Size = New System.Drawing.Size(109, 20)
        Me.txtUsers.TabIndex = 77
        '
        'txtDates
        '
        Me.txtDates.Location = New System.Drawing.Point(8, 58)
        Me.txtDates.Name = "txtDates"
        Me.txtDates.Size = New System.Drawing.Size(129, 20)
        Me.txtDates.TabIndex = 76
        '
        'lstFullDates
        '
        Me.lstFullDates.FormattingEnabled = True
        Me.lstFullDates.Location = New System.Drawing.Point(8, 225)
        Me.lstFullDates.Name = "lstFullDates"
        Me.lstFullDates.Size = New System.Drawing.Size(129, 199)
        Me.lstFullDates.TabIndex = 75
        '
        'lstFullUsers
        '
        Me.lstFullUsers.FormattingEnabled = True
        Me.lstFullUsers.Location = New System.Drawing.Point(143, 225)
        Me.lstFullUsers.Name = "lstFullUsers"
        Me.lstFullUsers.Size = New System.Drawing.Size(109, 199)
        Me.lstFullUsers.TabIndex = 74
        '
        'lstFullRuns
        '
        Me.lstFullRuns.FormattingEnabled = True
        Me.lstFullRuns.Location = New System.Drawing.Point(260, 224)
        Me.lstFullRuns.Name = "lstFullRuns"
        Me.lstFullRuns.Size = New System.Drawing.Size(120, 199)
        Me.lstFullRuns.TabIndex = 73
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(151, 493)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 71
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(433, 493)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 69
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdExplore
        '
        Me.cmdExplore.Location = New System.Drawing.Point(232, 493)
        Me.cmdExplore.Name = "cmdExplore"
        Me.cmdExplore.Size = New System.Drawing.Size(75, 23)
        Me.cmdExplore.TabIndex = 70
        Me.cmdExplore.Text = "Explorer"
        Me.cmdExplore.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(10, 493)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowse.TabIndex = 72
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'spinScan
        '
        Me.spinScan.BehindTransistionSegmentIsActive = False
        Me.spinScan.Location = New System.Drawing.Point(349, 476)
        Me.spinScan.Name = "spinScan"
        Me.spinScan.Size = New System.Drawing.Size(30, 30)
        Me.spinScan.TabIndex = 91
        Me.spinScan.TransistionSegment = 2
        '
        'cmdConfig
        '
        Me.cmdConfig.Location = New System.Drawing.Point(10, 464)
        Me.cmdConfig.Name = "cmdConfig"
        Me.cmdConfig.Size = New System.Drawing.Size(75, 23)
        Me.cmdConfig.TabIndex = 92
        Me.cmdConfig.Text = "Configure"
        Me.cmdConfig.UseVisualStyleBackColor = True
        '
        'frmLocate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(221, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(516, 526)
        Me.Controls.Add(Me.cmdConfig)
        Me.Controls.Add(Me.spinScan)
        Me.Controls.Add(Me.togMachine)
        Me.Controls.Add(Me.togRuns)
        Me.Controls.Add(Me.togUsers)
        Me.Controls.Add(Me.togDates)
        Me.Controls.Add(Me.lstUniqueMachines)
        Me.Controls.Add(Me.txtMachine)
        Me.Controls.Add(Me.lstFullMachines)
        Me.Controls.Add(Me.txtRestoreRoot)
        Me.Controls.Add(Me.lstUniqueRuns)
        Me.Controls.Add(Me.lstUniqueUsers)
        Me.Controls.Add(Me.lstUniqueDates)
        Me.Controls.Add(Me.pbTransferStatus)
        Me.Controls.Add(Me.txtRuns)
        Me.Controls.Add(Me.txtUsers)
        Me.Controls.Add(Me.txtDates)
        Me.Controls.Add(Me.lstFullDates)
        Me.Controls.Add(Me.lstFullUsers)
        Me.Controls.Add(Me.lstFullRuns)
        Me.Controls.Add(Me.cmdRestore)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdExplore)
        Me.Controls.Add(Me.cmdBrowse)
        Me.Name = "frmLocate"
        Me.Text = "Diva Restore"
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents togMachine As System.Windows.Forms.CheckBox
    Friend WithEvents togRuns As System.Windows.Forms.CheckBox
    Friend WithEvents togUsers As System.Windows.Forms.CheckBox
    Friend WithEvents togDates As System.Windows.Forms.CheckBox
    Friend WithEvents lstUniqueMachines As System.Windows.Forms.ListBox
    Friend WithEvents txtMachine As System.Windows.Forms.TextBox
    Friend WithEvents lstFullMachines As System.Windows.Forms.ListBox
    Friend WithEvents txtRestoreRoot As System.Windows.Forms.Label
    Friend WithEvents lstUniqueRuns As System.Windows.Forms.ListBox
    Friend WithEvents lstUniqueUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstUniqueDates As System.Windows.Forms.ListBox
    Friend WithEvents pbTransferStatus As System.Windows.Forms.ProgressBar
    Friend WithEvents txtRuns As System.Windows.Forms.TextBox
    Friend WithEvents txtUsers As System.Windows.Forms.TextBox
    Friend WithEvents txtDates As System.Windows.Forms.TextBox
    Friend WithEvents lstFullDates As System.Windows.Forms.ListBox
    Friend WithEvents lstFullUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstFullRuns As System.Windows.Forms.ListBox
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdExplore As System.Windows.Forms.Button
    Friend WithEvents fbdTarget As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents spinScan As SpinningProgress
    Friend WithEvents cmdConfig As System.Windows.Forms.Button
End Class
