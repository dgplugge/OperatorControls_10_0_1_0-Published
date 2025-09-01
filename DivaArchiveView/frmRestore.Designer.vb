<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRestore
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
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.lstbDates = New System.Windows.Forms.ListBox()
        Me.lstbUsers = New System.Windows.Forms.ListBox()
        Me.lstbRuns = New System.Windows.Forms.ListBox()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.spinScan = New SpinningProgress()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.lstDate = New System.Windows.Forms.ComboBox()
        Me.lstMachine = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdReset = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox1.Controls.Add(Me.lblInfo)
        Me.GroupBox1.Controls.Add(Me.lstbDates)
        Me.GroupBox1.Controls.Add(Me.lstbUsers)
        Me.GroupBox1.Controls.Add(Me.lstbRuns)
        Me.GroupBox1.Controls.Add(Me.lstRuns)
        Me.GroupBox1.Controls.Add(Me.spinScan)
        Me.GroupBox1.Controls.Add(Me.cmdRestore)
        Me.GroupBox1.Controls.Add(Me.lstUsers)
        Me.GroupBox1.Controls.Add(Me.lstDate)
        Me.GroupBox1.Controls.Add(Me.lstMachine)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(384, 308)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Restore"
        '
        'lblInfo
        '
        Me.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblInfo.Location = New System.Drawing.Point(6, 58)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(372, 23)
        Me.lblInfo.TabIndex = 52
        '
        'lstbDates
        '
        Me.lstbDates.FormattingEnabled = True
        Me.lstbDates.Location = New System.Drawing.Point(6, 116)
        Me.lstbDates.Name = "lstbDates"
        Me.lstbDates.Size = New System.Drawing.Size(129, 186)
        Me.lstbDates.TabIndex = 51
        '
        'lstbUsers
        '
        Me.lstbUsers.FormattingEnabled = True
        Me.lstbUsers.Location = New System.Drawing.Point(141, 116)
        Me.lstbUsers.Name = "lstbUsers"
        Me.lstbUsers.Size = New System.Drawing.Size(109, 186)
        Me.lstbUsers.TabIndex = 50
        '
        'lstbRuns
        '
        Me.lstbRuns.FormattingEnabled = True
        Me.lstbRuns.Location = New System.Drawing.Point(258, 116)
        Me.lstbRuns.Name = "lstbRuns"
        Me.lstbRuns.Size = New System.Drawing.Size(120, 186)
        Me.lstbRuns.TabIndex = 49
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(258, 90)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(120, 21)
        Me.lstRuns.TabIndex = 12
        '
        'spinScan
        '
        Me.spinScan.BehindTransistionSegmentIsActive = False
        Me.spinScan.Location = New System.Drawing.Point(258, 19)
        Me.spinScan.Name = "spinScan"
        Me.spinScan.Size = New System.Drawing.Size(30, 30)
        Me.spinScan.TabIndex = 11
        Me.spinScan.TransistionSegment = 5
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(303, 17)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 9
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(141, 90)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(109, 21)
        Me.lstUsers.TabIndex = 9
        '
        'lstDate
        '
        Me.lstDate.FormattingEnabled = True
        Me.lstDate.Location = New System.Drawing.Point(6, 90)
        Me.lstDate.Name = "lstDate"
        Me.lstDate.Size = New System.Drawing.Size(129, 21)
        Me.lstDate.TabIndex = 8
        '
        'lstMachine
        '
        Me.lstMachine.FormattingEnabled = True
        Me.lstMachine.Location = New System.Drawing.Point(6, 19)
        Me.lstMachine.Name = "lstMachine"
        Me.lstMachine.Size = New System.Drawing.Size(215, 21)
        Me.lstMachine.TabIndex = 7
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(315, 326)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 14
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdReset
        '
        Me.cmdReset.Location = New System.Drawing.Point(234, 326)
        Me.cmdReset.Name = "cmdReset"
        Me.cmdReset.Size = New System.Drawing.Size(75, 23)
        Me.cmdReset.TabIndex = 15
        Me.cmdReset.Text = "Reset"
        Me.cmdReset.UseVisualStyleBackColor = True
        '
        'frmRestore
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGreen
        Me.ClientSize = New System.Drawing.Size(417, 361)
        Me.Controls.Add(Me.cmdReset)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmRestore"
        Me.Text = "Restore Diva Experiment"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents lstUsers As System.Windows.Forms.ComboBox
    Friend WithEvents lstDate As System.Windows.Forms.ComboBox
    Friend WithEvents lstMachine As System.Windows.Forms.ComboBox
    Friend WithEvents spinScan As SpinningProgress
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents lstRuns As System.Windows.Forms.ComboBox
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents lstbDates As System.Windows.Forms.ListBox
    Friend WithEvents lstbUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstbRuns As System.Windows.Forms.ListBox
    Friend WithEvents cmdReset As System.Windows.Forms.Button
End Class
