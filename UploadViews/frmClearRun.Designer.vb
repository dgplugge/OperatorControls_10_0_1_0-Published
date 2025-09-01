<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmClearRun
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
        Me.lstNciUsers = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.lstServerRuns = New System.Windows.Forms.ListBox()
        Me.lstUserRunInfo = New System.Windows.Forms.ListBox()
        Me.lstProgress = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'lstNciUsers
        '
        Me.lstNciUsers.FormattingEnabled = True
        Me.lstNciUsers.Location = New System.Drawing.Point(12, 12)
        Me.lstNciUsers.Name = "lstNciUsers"
        Me.lstNciUsers.Size = New System.Drawing.Size(173, 21)
        Me.lstNciUsers.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdClose.Location = New System.Drawing.Point(487, 425)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(191, 10)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(216, 23)
        Me.cmdClear.TabIndex = 3
        Me.cmdClear.Text = "Clear and Reserve "
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'lstServerRuns
        '
        Me.lstServerRuns.FormattingEnabled = True
        Me.lstServerRuns.Location = New System.Drawing.Point(12, 39)
        Me.lstServerRuns.Name = "lstServerRuns"
        Me.lstServerRuns.Size = New System.Drawing.Size(115, 186)
        Me.lstServerRuns.TabIndex = 5
        '
        'lstUserRunInfo
        '
        Me.lstUserRunInfo.FormattingEnabled = True
        Me.lstUserRunInfo.Location = New System.Drawing.Point(133, 39)
        Me.lstUserRunInfo.Name = "lstUserRunInfo"
        Me.lstUserRunInfo.Size = New System.Drawing.Size(428, 186)
        Me.lstUserRunInfo.TabIndex = 6
        '
        'lstProgress
        '
        Me.lstProgress.FormattingEnabled = True
        Me.lstProgress.Location = New System.Drawing.Point(12, 231)
        Me.lstProgress.Name = "lstProgress"
        Me.lstProgress.Size = New System.Drawing.Size(549, 186)
        Me.lstProgress.TabIndex = 7
        '
        'frmClearRun
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(574, 460)
        Me.Controls.Add(Me.lstProgress)
        Me.Controls.Add(Me.lstUserRunInfo)
        Me.Controls.Add(Me.lstServerRuns)
        Me.Controls.Add(Me.cmdClear)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstNciUsers)
        Me.Name = "frmClearRun"
        Me.Text = "Clear Run"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lstNciUsers As System.Windows.Forms.ComboBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdClear As System.Windows.Forms.Button
    Friend WithEvents lstServerRuns As System.Windows.Forms.ListBox
    Friend WithEvents lstUserRunInfo As ListBox
    Friend WithEvents lstProgress As ListBox
End Class
