<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRemove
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lstbDates = New System.Windows.Forms.ListBox()
        Me.lstbUsers = New System.Windows.Forms.ListBox()
        Me.lstbRuns = New System.Windows.Forms.ListBox()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.lstDate = New System.Windows.Forms.ComboBox()
        Me.togAllExper = New System.Windows.Forms.CheckBox()
        Me.cmdPurge = New System.Windows.Forms.Button()
        Me.cmdExporeArchive = New System.Windows.Forms.Button()
        Me.lblUniqueName = New System.Windows.Forms.Label()
        Me.lstExper = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.SpinScan = New Form_Class.SpinningProgress()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox2.Controls.Add(Me.SpinScan)
        Me.GroupBox2.Controls.Add(Me.GroupBox1)
        Me.GroupBox2.Controls.Add(Me.togAllExper)
        Me.GroupBox2.Controls.Add(Me.cmdPurge)
        Me.GroupBox2.Controls.Add(Me.cmdExporeArchive)
        Me.GroupBox2.Controls.Add(Me.lblUniqueName)
        Me.GroupBox2.Controls.Add(Me.lstExper)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(385, 410)
        Me.GroupBox2.TabIndex = 23
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Local Experiments"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstbDates)
        Me.GroupBox1.Controls.Add(Me.lstbUsers)
        Me.GroupBox1.Controls.Add(Me.lstbRuns)
        Me.GroupBox1.Controls.Add(Me.lstRuns)
        Me.GroupBox1.Controls.Add(Me.lstUsers)
        Me.GroupBox1.Controls.Add(Me.lstDate)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 134)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(372, 270)
        Me.GroupBox1.TabIndex = 43
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Experiments to Purge"
        '
        'lstbDates
        '
        Me.lstbDates.FormattingEnabled = True
        Me.lstbDates.Location = New System.Drawing.Point(6, 55)
        Me.lstbDates.Name = "lstbDates"
        Me.lstbDates.Size = New System.Drawing.Size(123, 186)
        Me.lstbDates.TabIndex = 57
        '
        'lstbUsers
        '
        Me.lstbUsers.FormattingEnabled = True
        Me.lstbUsers.Location = New System.Drawing.Point(135, 55)
        Me.lstbUsers.Name = "lstbUsers"
        Me.lstbUsers.Size = New System.Drawing.Size(109, 186)
        Me.lstbUsers.TabIndex = 56
        '
        'lstbRuns
        '
        Me.lstbRuns.FormattingEnabled = True
        Me.lstbRuns.Location = New System.Drawing.Point(252, 55)
        Me.lstbRuns.Name = "lstbRuns"
        Me.lstbRuns.Size = New System.Drawing.Size(114, 186)
        Me.lstbRuns.TabIndex = 55
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(252, 29)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(114, 21)
        Me.lstRuns.TabIndex = 54
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(135, 29)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(109, 21)
        Me.lstUsers.TabIndex = 53
        '
        'lstDate
        '
        Me.lstDate.FormattingEnabled = True
        Me.lstDate.Location = New System.Drawing.Point(6, 29)
        Me.lstDate.Name = "lstDate"
        Me.lstDate.Size = New System.Drawing.Size(123, 21)
        Me.lstDate.TabIndex = 52
        '
        'togAllExper
        '
        Me.togAllExper.AutoSize = True
        Me.togAllExper.Location = New System.Drawing.Point(18, 111)
        Me.togAllExper.Name = "togAllExper"
        Me.togAllExper.Size = New System.Drawing.Size(97, 17)
        Me.togAllExper.TabIndex = 42
        Me.togAllExper.Text = "All Experiments"
        Me.togAllExper.UseVisualStyleBackColor = True
        '
        'cmdPurge
        '
        Me.cmdPurge.Location = New System.Drawing.Point(168, 74)
        Me.cmdPurge.Name = "cmdPurge"
        Me.cmdPurge.Size = New System.Drawing.Size(75, 23)
        Me.cmdPurge.TabIndex = 41
        Me.cmdPurge.Text = "Purge"
        Me.cmdPurge.UseVisualStyleBackColor = True
        '
        'cmdExporeArchive
        '
        Me.cmdExporeArchive.Location = New System.Drawing.Point(87, 74)
        Me.cmdExporeArchive.Name = "cmdExporeArchive"
        Me.cmdExporeArchive.Size = New System.Drawing.Size(75, 23)
        Me.cmdExporeArchive.TabIndex = 40
        Me.cmdExporeArchive.Text = "Explore"
        Me.cmdExporeArchive.UseVisualStyleBackColor = True
        '
        'lblUniqueName
        '
        Me.lblUniqueName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblUniqueName.Location = New System.Drawing.Point(6, 16)
        Me.lblUniqueName.Name = "lblUniqueName"
        Me.lblUniqueName.Size = New System.Drawing.Size(372, 23)
        Me.lblUniqueName.TabIndex = 13
        '
        'lstExper
        '
        Me.lstExper.FormattingEnabled = True
        Me.lstExper.Location = New System.Drawing.Point(6, 47)
        Me.lstExper.Name = "lstExper"
        Me.lstExper.Size = New System.Drawing.Size(374, 21)
        Me.lstExper.TabIndex = 1
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(306, 439)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 43
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'SpinScan
        '
        Me.SpinScan.Location = New System.Drawing.Point(303, 74)
        Me.SpinScan.Name = "SpinScan"
        Me.SpinScan.Size = New System.Drawing.Size(30, 30)
        Me.SpinScan.TabIndex = 44
        Me.SpinScan.TransistionSegment = 6
        '
        'frmRemove
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(392, 474)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Name = "frmRemove"
        Me.Text = "Remove Experiments"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents togAllExper As System.Windows.Forms.CheckBox
    Friend WithEvents cmdPurge As System.Windows.Forms.Button
    Friend WithEvents cmdExporeArchive As System.Windows.Forms.Button
    Friend WithEvents lblUniqueName As System.Windows.Forms.Label
    Friend WithEvents lstExper As System.Windows.Forms.ComboBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lstbDates As System.Windows.Forms.ListBox
    Friend WithEvents lstbUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstbRuns As System.Windows.Forms.ListBox
    Friend WithEvents lstRuns As System.Windows.Forms.ComboBox
    Friend WithEvents lstUsers As System.Windows.Forms.ComboBox
    Friend WithEvents lstDate As System.Windows.Forms.ComboBox
    Friend WithEvents SpinScan As Form_Class.SpinningProgress
End Class
