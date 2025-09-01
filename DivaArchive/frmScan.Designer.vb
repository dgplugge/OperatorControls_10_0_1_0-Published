<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmScan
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
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstExper = New System.Windows.Forms.ComboBox()
        Me.spinScan = New Form_Class.SpinningProgress()
        Me.cmdScan = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtRoot = New System.Windows.Forms.TextBox()
        Me.cmdRoot = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.fbdRootPath = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.lstDates = New System.Windows.Forms.ListBox()
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.lstRuns = New System.Windows.Forms.ListBox()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox3.Controls.Add(Me.GroupBox2)
        Me.GroupBox3.Controls.Add(Me.spinScan)
        Me.GroupBox3.Controls.Add(Me.cmdScan)
        Me.GroupBox3.Controls.Add(Me.GroupBox1)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(386, 337)
        Me.GroupBox3.TabIndex = 17
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Scan Experiments"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstDates)
        Me.GroupBox2.Controls.Add(Me.lstUsers)
        Me.GroupBox2.Controls.Add(Me.lstRuns)
        Me.GroupBox2.Controls.Add(Me.lstExper)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 138)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(374, 191)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Scan Results"
        '
        'lstExper
        '
        Me.lstExper.FormattingEnabled = True
        Me.lstExper.Location = New System.Drawing.Point(6, 19)
        Me.lstExper.Name = "lstExper"
        Me.lstExper.Size = New System.Drawing.Size(362, 21)
        Me.lstExper.TabIndex = 13
        '
        'spinScan
        '
        Me.spinScan.BehindTransistionSegmentIsActive = False
        Me.spinScan.Location = New System.Drawing.Point(113, 95)
        Me.spinScan.Name = "spinScan"
        Me.spinScan.Size = New System.Drawing.Size(30, 30)
        Me.spinScan.TabIndex = 12
        Me.spinScan.TransistionSegment = 1
        '
        'cmdScan
        '
        Me.cmdScan.Location = New System.Drawing.Point(12, 102)
        Me.cmdScan.Name = "cmdScan"
        Me.cmdScan.Size = New System.Drawing.Size(65, 23)
        Me.cmdScan.TabIndex = 0
        Me.cmdScan.Text = "Scan"
        Me.cmdScan.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdSave)
        Me.GroupBox1.Controls.Add(Me.txtRoot)
        Me.GroupBox1.Controls.Add(Me.cmdRoot)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 16)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(374, 73)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Base Scan Location"
        '
        'txtRoot
        '
        Me.txtRoot.Location = New System.Drawing.Point(6, 19)
        Me.txtRoot.Name = "txtRoot"
        Me.txtRoot.Size = New System.Drawing.Size(362, 20)
        Me.txtRoot.TabIndex = 10
        '
        'cmdRoot
        '
        Me.cmdRoot.Location = New System.Drawing.Point(6, 45)
        Me.cmdRoot.Name = "cmdRoot"
        Me.cmdRoot.Size = New System.Drawing.Size(75, 23)
        Me.cmdRoot.TabIndex = 11
        Me.cmdRoot.Text = "Change"
        Me.cmdRoot.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(333, 355)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(65, 23)
        Me.cmdClose.TabIndex = 12
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(87, 44)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 12
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'lstDates
        '
        Me.lstDates.FormattingEnabled = True
        Me.lstDates.Location = New System.Drawing.Point(6, 59)
        Me.lstDates.Name = "lstDates"
        Me.lstDates.Size = New System.Drawing.Size(124, 121)
        Me.lstDates.TabIndex = 51
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(136, 59)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(109, 121)
        Me.lstUsers.TabIndex = 50
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(253, 59)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(115, 121)
        Me.lstRuns.TabIndex = 49
        '
        'frmScan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGreen
        Me.ClientSize = New System.Drawing.Size(404, 384)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox3)
        Me.Name = "frmScan"
        Me.Text = "Scan Experiments"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdRoot As System.Windows.Forms.Button
    Friend WithEvents txtRoot As System.Windows.Forms.TextBox
    Friend WithEvents cmdScan As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents fbdRootPath As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents spinScan As Form_Class.SpinningProgress
    Friend WithEvents lstExper As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdSave As System.Windows.Forms.Button
    Friend WithEvents lstDates As System.Windows.Forms.ListBox
    Friend WithEvents lstUsers As System.Windows.Forms.ListBox
    Friend WithEvents lstRuns As System.Windows.Forms.ListBox
End Class
