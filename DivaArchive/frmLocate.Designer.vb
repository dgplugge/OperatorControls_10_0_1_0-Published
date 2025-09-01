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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtRuns = New System.Windows.Forms.TextBox()
        Me.txtUsers = New System.Windows.Forms.TextBox()
        Me.txtDates = New System.Windows.Forms.TextBox()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.lstbDates = New System.Windows.Forms.ListBox()
        Me.lstbUsers = New System.Windows.Forms.ListBox()
        Me.lstbRuns = New System.Windows.Forms.ListBox()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.spinScan = New Form_Class.SpinningProgress()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.lstDate = New System.Windows.Forms.ComboBox()
        Me.lstMachine = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdExplore = New System.Windows.Forms.Button()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.fbdTarget = New System.Windows.Forms.FolderBrowserDialog()
        Me.pbTransferStatus = New System.Windows.Forms.ProgressBar()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox1.Controls.Add(Me.pbTransferStatus)
        Me.GroupBox1.Controls.Add(Me.txtRuns)
        Me.GroupBox1.Controls.Add(Me.txtUsers)
        Me.GroupBox1.Controls.Add(Me.txtDates)
        Me.GroupBox1.Controls.Add(Me.lblInfo)
        Me.GroupBox1.Controls.Add(Me.lstbDates)
        Me.GroupBox1.Controls.Add(Me.lstbUsers)
        Me.GroupBox1.Controls.Add(Me.lstbRuns)
        Me.GroupBox1.Controls.Add(Me.lstRuns)
        Me.GroupBox1.Controls.Add(Me.spinScan)
        Me.GroupBox1.Controls.Add(Me.lstUsers)
        Me.GroupBox1.Controls.Add(Me.lstDate)
        Me.GroupBox1.Controls.Add(Me.lstMachine)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(384, 380)
        Me.GroupBox1.TabIndex = 16
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Server Experiments"
        '
        'txtRuns
        '
        Me.txtRuns.Location = New System.Drawing.Point(258, 117)
        Me.txtRuns.Name = "txtRuns"
        Me.txtRuns.Size = New System.Drawing.Size(120, 20)
        Me.txtRuns.TabIndex = 55
        '
        'txtUsers
        '
        Me.txtUsers.Location = New System.Drawing.Point(141, 117)
        Me.txtUsers.Name = "txtUsers"
        Me.txtUsers.Size = New System.Drawing.Size(109, 20)
        Me.txtUsers.TabIndex = 54
        '
        'txtDates
        '
        Me.txtDates.Location = New System.Drawing.Point(6, 117)
        Me.txtDates.Name = "txtDates"
        Me.txtDates.Size = New System.Drawing.Size(129, 20)
        Me.txtDates.TabIndex = 53
        '
        'lblInfo
        '
        Me.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblInfo.Location = New System.Drawing.Point(6, 89)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(372, 23)
        Me.lblInfo.TabIndex = 52
        '
        'lstbDates
        '
        Me.lstbDates.FormattingEnabled = True
        Me.lstbDates.Location = New System.Drawing.Point(6, 170)
        Me.lstbDates.Name = "lstbDates"
        Me.lstbDates.Size = New System.Drawing.Size(129, 199)
        Me.lstbDates.TabIndex = 51
        '
        'lstbUsers
        '
        Me.lstbUsers.FormattingEnabled = True
        Me.lstbUsers.Location = New System.Drawing.Point(141, 170)
        Me.lstbUsers.Name = "lstbUsers"
        Me.lstbUsers.Size = New System.Drawing.Size(109, 199)
        Me.lstbUsers.TabIndex = 50
        '
        'lstbRuns
        '
        Me.lstbRuns.FormattingEnabled = True
        Me.lstbRuns.Location = New System.Drawing.Point(258, 170)
        Me.lstbRuns.Name = "lstbRuns"
        Me.lstbRuns.Size = New System.Drawing.Size(120, 199)
        Me.lstbRuns.TabIndex = 49
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(258, 143)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(120, 21)
        Me.lstRuns.TabIndex = 12
        '
        'spinScan
        '
        Me.spinScan.Location = New System.Drawing.Point(258, 19)
        Me.spinScan.Name = "spinScan"
        Me.spinScan.Size = New System.Drawing.Size(30, 30)
        Me.spinScan.TabIndex = 11
        Me.spinScan.TransistionSegment = 11
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(141, 143)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(109, 21)
        Me.lstUsers.TabIndex = 9
        '
        'lstDate
        '
        Me.lstDate.FormattingEnabled = True
        Me.lstDate.Location = New System.Drawing.Point(6, 143)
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
        Me.cmdClose.Location = New System.Drawing.Point(315, 398)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 17
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdExplore
        '
        Me.cmdExplore.Location = New System.Drawing.Point(234, 398)
        Me.cmdExplore.Name = "cmdExplore"
        Me.cmdExplore.Size = New System.Drawing.Size(75, 23)
        Me.cmdExplore.TabIndex = 18
        Me.cmdExplore.Text = "Explorer"
        Me.cmdExplore.UseVisualStyleBackColor = True
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(153, 398)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 19
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'pbTransferStatus
        '
        Me.pbTransferStatus.Location = New System.Drawing.Point(6, 57)
        Me.pbTransferStatus.Name = "pbTransferStatus"
        Me.pbTransferStatus.Size = New System.Drawing.Size(372, 23)
        Me.pbTransferStatus.TabIndex = 56
        '
        'frmLocate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGreen
        Me.ClientSize = New System.Drawing.Size(408, 428)
        Me.Controls.Add(Me.cmdRestore)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdExplore)
        Me.Name = "frmLocate"
        Me.Text = "Experiment Locate"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents lstbDates As System.Windows.Forms.ListBox
    Friend WithEvents lstbUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstbRuns As System.Windows.Forms.ListBox
    Friend WithEvents lstRuns As System.Windows.Forms.ComboBox
    Friend WithEvents spinScan As Form_Class.SpinningProgress
    Friend WithEvents lstUsers As System.Windows.Forms.ComboBox
    Friend WithEvents lstDate As System.Windows.Forms.ComboBox
    Friend WithEvents lstMachine As System.Windows.Forms.ComboBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdExplore As System.Windows.Forms.Button
    Friend WithEvents txtRuns As System.Windows.Forms.TextBox
    Friend WithEvents txtUsers As System.Windows.Forms.TextBox
    Friend WithEvents txtDates As System.Windows.Forms.TextBox
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents fbdTarget As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents pbTransferStatus As System.Windows.Forms.ProgressBar
End Class
