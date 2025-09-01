<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSynchRuns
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
        Me.lstServerFcsRunPath = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstServerRoots = New System.Windows.Forms.ComboBox()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.txtRxxxxx = New System.Windows.Forms.TextBox()
        Me.txtFullRunName = New System.Windows.Forms.TextBox()
        Me.lstFiles = New System.Windows.Forms.ListBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdSynch = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.lstFiles)
        Me.GroupBox1.Controls.Add(Me.txtFullRunName)
        Me.GroupBox1.Controls.Add(Me.txtRxxxxx)
        Me.GroupBox1.Controls.Add(Me.txtUser)
        Me.GroupBox1.Controls.Add(Me.lstServerFcsRunPath)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 297)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "FCS Runs"
        '
        'lstServerFcsRunPath
        '
        Me.lstServerFcsRunPath.FormattingEnabled = True
        Me.lstServerFcsRunPath.Location = New System.Drawing.Point(6, 41)
        Me.lstServerFcsRunPath.Name = "lstServerFcsRunPath"
        Me.lstServerFcsRunPath.Size = New System.Drawing.Size(764, 21)
        Me.lstServerFcsRunPath.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 415)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstServerRoots
        '
        Me.lstServerRoots.FormattingEnabled = True
        Me.lstServerRoots.Location = New System.Drawing.Point(18, 315)
        Me.lstServerRoots.Name = "lstServerRoots"
        Me.lstServerRoots.Size = New System.Drawing.Size(764, 21)
        Me.lstServerRoots.TabIndex = 1
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(6, 15)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(162, 20)
        Me.txtUser.TabIndex = 2
        '
        'txtRxxxxx
        '
        Me.txtRxxxxx.Location = New System.Drawing.Point(174, 15)
        Me.txtRxxxxx.Name = "txtRxxxxx"
        Me.txtRxxxxx.Size = New System.Drawing.Size(162, 20)
        Me.txtRxxxxx.TabIndex = 3
        '
        'txtFullRunName
        '
        Me.txtFullRunName.Location = New System.Drawing.Point(342, 15)
        Me.txtFullRunName.Name = "txtFullRunName"
        Me.txtFullRunName.Size = New System.Drawing.Size(428, 20)
        Me.txtFullRunName.TabIndex = 4
        '
        'lstFiles
        '
        Me.lstFiles.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstFiles.FormattingEnabled = True
        Me.lstFiles.Location = New System.Drawing.Point(6, 72)
        Me.lstFiles.Name = "lstFiles"
        Me.lstFiles.Size = New System.Drawing.Size(764, 212)
        Me.lstFiles.TabIndex = 5
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(18, 342)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(764, 20)
        Me.txtStatus.TabIndex = 2
        '
        'cmdSynch
        '
        Me.cmdSynch.Location = New System.Drawing.Point(18, 368)
        Me.cmdSynch.Name = "cmdSynch"
        Me.cmdSynch.Size = New System.Drawing.Size(105, 23)
        Me.cmdSynch.TabIndex = 3
        Me.cmdSynch.Text = "Synch"
        Me.cmdSynch.UseVisualStyleBackColor = True
        '
        'frmSynchRuns
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmdSynch)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.lstServerRoots)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmSynchRuns"
        Me.Text = "Synch Runs"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstServerFcsRunPath As ComboBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstServerRoots As ComboBox
    Friend WithEvents txtFullRunName As TextBox
    Friend WithEvents txtRxxxxx As TextBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents lstFiles As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdSynch As Button
End Class
