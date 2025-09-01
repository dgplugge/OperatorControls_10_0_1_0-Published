<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrackerConfig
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
        Me.cmdScanWatcher2 = New System.Windows.Forms.Button()
        Me.cmdScanWatcher1 = New System.Windows.Forms.Button()
        Me.lstWatcherRuns = New System.Windows.Forms.ListBox()
        Me.cmdScanLogs = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdProcessWatcher1 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdProcessWatcher1)
        Me.GroupBox1.Controls.Add(Me.cmdScanWatcher2)
        Me.GroupBox1.Controls.Add(Me.cmdScanWatcher1)
        Me.GroupBox1.Controls.Add(Me.lstWatcherRuns)
        Me.GroupBox1.Controls.Add(Me.cmdScanLogs)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(595, 349)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Watcher Logs"
        '
        'cmdScanWatcher2
        '
        Me.cmdScanWatcher2.Location = New System.Drawing.Point(340, 19)
        Me.cmdScanWatcher2.Name = "cmdScanWatcher2"
        Me.cmdScanWatcher2.Size = New System.Drawing.Size(161, 23)
        Me.cmdScanWatcher2.TabIndex = 4
        Me.cmdScanWatcher2.Text = "Scan Watcher 2"
        Me.cmdScanWatcher2.UseVisualStyleBackColor = True
        '
        'cmdScanWatcher1
        '
        Me.cmdScanWatcher1.Location = New System.Drawing.Point(173, 19)
        Me.cmdScanWatcher1.Name = "cmdScanWatcher1"
        Me.cmdScanWatcher1.Size = New System.Drawing.Size(161, 23)
        Me.cmdScanWatcher1.TabIndex = 3
        Me.cmdScanWatcher1.Text = "Scan Watcher 1"
        Me.cmdScanWatcher1.UseVisualStyleBackColor = True
        '
        'lstWatcherRuns
        '
        Me.lstWatcherRuns.FormattingEnabled = True
        Me.lstWatcherRuns.Location = New System.Drawing.Point(6, 82)
        Me.lstWatcherRuns.Name = "lstWatcherRuns"
        Me.lstWatcherRuns.Size = New System.Drawing.Size(583, 251)
        Me.lstWatcherRuns.TabIndex = 2
        '
        'cmdScanLogs
        '
        Me.cmdScanLogs.Location = New System.Drawing.Point(6, 19)
        Me.cmdScanLogs.Name = "cmdScanLogs"
        Me.cmdScanLogs.Size = New System.Drawing.Size(161, 23)
        Me.cmdScanLogs.TabIndex = 0
        Me.cmdScanLogs.Text = "Scan Logs"
        Me.cmdScanLogs.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(532, 367)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdProcessWatcher1
        '
        Me.cmdProcessWatcher1.Location = New System.Drawing.Point(173, 48)
        Me.cmdProcessWatcher1.Name = "cmdProcessWatcher1"
        Me.cmdProcessWatcher1.Size = New System.Drawing.Size(161, 23)
        Me.cmdProcessWatcher1.TabIndex = 5
        Me.cmdProcessWatcher1.Text = "Process Watcher 1"
        Me.cmdProcessWatcher1.UseVisualStyleBackColor = True
        '
        'frmTrackerConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(619, 402)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmTrackerConfig"
        Me.Text = "Tracker Config"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdScanLogs As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdScanWatcher2 As Button
    Friend WithEvents cmdScanWatcher1 As Button
    Friend WithEvents lstWatcherRuns As ListBox
    Friend WithEvents cmdProcessWatcher1 As Button
End Class
