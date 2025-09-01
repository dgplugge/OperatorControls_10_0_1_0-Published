<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRunTrackerConfig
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
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstFcsUsers = New System.Windows.Forms.ComboBox()
        Me.lstRecentRuns = New System.Windows.Forms.ListBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtLastRunName = New System.Windows.Forms.TextBox()
        Me.lstReserved = New System.Windows.Forms.ListBox()
        Me.txtLockedRxxxxx = New System.Windows.Forms.Label()
        Me.txtNextRxxxxx = New System.Windows.Forms.TextBox()
        Me.cmdReserve = New System.Windows.Forms.Button()
        Me.txtLoc = New System.Windows.Forms.TextBox()
        Me.txtDesc = New System.Windows.Forms.TextBox()
        Me.txtSerial = New System.Windows.Forms.TextBox()
        Me.lstMachines = New System.Windows.Forms.ComboBox()
        Me.cmdSchedule = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdRescan = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdResetUsers = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(313, 484)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstFcsUsers
        '
        Me.lstFcsUsers.FormattingEnabled = True
        Me.lstFcsUsers.Location = New System.Drawing.Point(24, 22)
        Me.lstFcsUsers.Name = "lstFcsUsers"
        Me.lstFcsUsers.Size = New System.Drawing.Size(166, 21)
        Me.lstFcsUsers.TabIndex = 1
        '
        'lstRecentRuns
        '
        Me.lstRecentRuns.FormattingEnabled = True
        Me.lstRecentRuns.Location = New System.Drawing.Point(6, 39)
        Me.lstRecentRuns.Name = "lstRecentRuns"
        Me.lstRecentRuns.Size = New System.Drawing.Size(356, 147)
        Me.lstRecentRuns.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstRecentRuns)
        Me.GroupBox1.Controls.Add(Me.txtLastRunName)
        Me.GroupBox1.Location = New System.Drawing.Point(24, 284)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(369, 194)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Most Recent Runs"
        '
        'txtLastRunName
        '
        Me.txtLastRunName.Location = New System.Drawing.Point(7, 15)
        Me.txtLastRunName.Name = "txtLastRunName"
        Me.txtLastRunName.Size = New System.Drawing.Size(355, 20)
        Me.txtLastRunName.TabIndex = 4
        '
        'lstReserved
        '
        Me.lstReserved.FormattingEnabled = True
        Me.lstReserved.Location = New System.Drawing.Point(6, 19)
        Me.lstReserved.Name = "lstReserved"
        Me.lstReserved.Size = New System.Drawing.Size(356, 95)
        Me.lstReserved.TabIndex = 5
        '
        'txtLockedRxxxxx
        '
        Me.txtLockedRxxxxx.AutoSize = True
        Me.txtLockedRxxxxx.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLockedRxxxxx.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtLockedRxxxxx.Location = New System.Drawing.Point(300, 50)
        Me.txtLockedRxxxxx.Name = "txtLockedRxxxxx"
        Me.txtLockedRxxxxx.Size = New System.Drawing.Size(64, 17)
        Me.txtLockedRxxxxx.TabIndex = 19
        Me.txtLockedRxxxxx.Text = "R00000"
        '
        'txtNextRxxxxx
        '
        Me.txtNextRxxxxx.Location = New System.Drawing.Point(205, 49)
        Me.txtNextRxxxxx.Name = "txtNextRxxxxx"
        Me.txtNextRxxxxx.Size = New System.Drawing.Size(88, 20)
        Me.txtNextRxxxxx.TabIndex = 18
        '
        'cmdReserve
        '
        Me.cmdReserve.Location = New System.Drawing.Point(205, 20)
        Me.cmdReserve.Name = "cmdReserve"
        Me.cmdReserve.Size = New System.Drawing.Size(88, 23)
        Me.cmdReserve.TabIndex = 23
        Me.cmdReserve.Text = "Reserve"
        Me.cmdReserve.UseVisualStyleBackColor = True
        '
        'txtLoc
        '
        Me.txtLoc.Location = New System.Drawing.Point(277, 133)
        Me.txtLoc.Name = "txtLoc"
        Me.txtLoc.Size = New System.Drawing.Size(111, 20)
        Me.txtLoc.TabIndex = 33
        '
        'txtDesc
        '
        Me.txtDesc.Location = New System.Drawing.Point(150, 133)
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(121, 20)
        Me.txtDesc.TabIndex = 32
        '
        'txtSerial
        '
        Me.txtSerial.Location = New System.Drawing.Point(24, 133)
        Me.txtSerial.Name = "txtSerial"
        Me.txtSerial.Size = New System.Drawing.Size(120, 20)
        Me.txtSerial.TabIndex = 31
        '
        'lstMachines
        '
        Me.lstMachines.FormattingEnabled = True
        Me.lstMachines.Location = New System.Drawing.Point(24, 106)
        Me.lstMachines.Name = "lstMachines"
        Me.lstMachines.Size = New System.Drawing.Size(247, 21)
        Me.lstMachines.TabIndex = 30
        '
        'cmdSchedule
        '
        Me.cmdSchedule.Location = New System.Drawing.Point(300, 20)
        Me.cmdSchedule.Name = "cmdSchedule"
        Me.cmdSchedule.Size = New System.Drawing.Size(88, 23)
        Me.cmdSchedule.TabIndex = 34
        Me.cmdSchedule.Text = "Schedule"
        Me.cmdSchedule.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstReserved)
        Me.GroupBox2.Location = New System.Drawing.Point(24, 159)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(369, 119)
        Me.GroupBox2.TabIndex = 35
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Currently Reserved"
        '
        'cmdRescan
        '
        Me.cmdRescan.Location = New System.Drawing.Point(277, 106)
        Me.cmdRescan.Name = "cmdRescan"
        Me.cmdRescan.Size = New System.Drawing.Size(109, 23)
        Me.cmdRescan.TabIndex = 36
        Me.cmdRescan.Text = "ReScan"
        Me.cmdRescan.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(24, 76)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(369, 20)
        Me.txtStatus.TabIndex = 6
        '
        'cmdResetUsers
        '
        Me.cmdResetUsers.Location = New System.Drawing.Point(24, 47)
        Me.cmdResetUsers.Name = "cmdResetUsers"
        Me.cmdResetUsers.Size = New System.Drawing.Size(166, 23)
        Me.cmdResetUsers.TabIndex = 37
        Me.cmdResetUsers.Text = "Reset Users"
        Me.cmdResetUsers.UseVisualStyleBackColor = True
        '
        'frmRunTrackerConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PapayaWhip
        Me.ClientSize = New System.Drawing.Size(420, 524)
        Me.Controls.Add(Me.cmdResetUsers)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdRescan)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdSchedule)
        Me.Controls.Add(Me.txtLoc)
        Me.Controls.Add(Me.txtDesc)
        Me.Controls.Add(Me.txtSerial)
        Me.Controls.Add(Me.lstMachines)
        Me.Controls.Add(Me.cmdReserve)
        Me.Controls.Add(Me.txtLockedRxxxxx)
        Me.Controls.Add(Me.txtNextRxxxxx)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lstFcsUsers)
        Me.Controls.Add(Me.cmdClose)
        Me.Name = "frmRunTrackerConfig"
        Me.Text = "Run Tracker Config"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdClose As Button
    Friend WithEvents lstFcsUsers As ComboBox
    Friend WithEvents lstRecentRuns As ListBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstReserved As ListBox
    Friend WithEvents txtLockedRxxxxx As Label
    Friend WithEvents txtNextRxxxxx As TextBox
    Friend WithEvents txtLastRunName As TextBox
    Friend WithEvents cmdReserve As Button
    Friend WithEvents txtLoc As TextBox
    Friend WithEvents txtDesc As TextBox
    Friend WithEvents txtSerial As TextBox
    Friend WithEvents lstMachines As ComboBox
    Friend WithEvents cmdSchedule As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdRescan As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdResetUsers As Button
End Class
