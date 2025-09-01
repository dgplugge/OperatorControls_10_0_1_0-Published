<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDeleteLocal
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
        Me.lstLocalPaths = New System.Windows.Forms.ListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstRemovablePaths = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdSetting = New System.Windows.Forms.Button()
        Me.cmdValidateMedia = New System.Windows.Forms.Button()
        Me.cmdReadRemovableMedia = New System.Windows.Forms.Button()
        Me.cmdDeleteDVD = New System.Windows.Forms.Button()
        Me.togDeleteOnlyFlag = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstLocalPaths)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 188)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Experiments"
        '
        'lstLocalPaths
        '
        Me.lstLocalPaths.FormattingEnabled = True
        Me.lstLocalPaths.Location = New System.Drawing.Point(6, 19)
        Me.lstLocalPaths.Name = "lstLocalPaths"
        Me.lstLocalPaths.Size = New System.Drawing.Size(764, 134)
        Me.lstLocalPaths.TabIndex = 4
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstRemovablePaths)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 231)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(776, 188)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Removable Matches"
        '
        'lstRemovablePaths
        '
        Me.lstRemovablePaths.FormattingEnabled = True
        Me.lstRemovablePaths.Location = New System.Drawing.Point(6, 19)
        Me.lstRemovablePaths.Name = "lstRemovablePaths"
        Me.lstRemovablePaths.Size = New System.Drawing.Size(764, 134)
        Me.lstRemovablePaths.TabIndex = 5
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 430)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(12, 11)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(776, 20)
        Me.txtStatus.TabIndex = 3
        '
        'cmdSetting
        '
        Me.cmdSetting.Location = New System.Drawing.Point(404, 430)
        Me.cmdSetting.Name = "cmdSetting"
        Me.cmdSetting.Size = New System.Drawing.Size(126, 23)
        Me.cmdSetting.TabIndex = 20
        Me.cmdSetting.Text = "Setting"
        Me.cmdSetting.UseVisualStyleBackColor = True
        '
        'cmdValidateMedia
        '
        Me.cmdValidateMedia.Location = New System.Drawing.Point(142, 430)
        Me.cmdValidateMedia.Name = "cmdValidateMedia"
        Me.cmdValidateMedia.Size = New System.Drawing.Size(126, 23)
        Me.cmdValidateMedia.TabIndex = 19
        Me.cmdValidateMedia.Text = "Validate Media"
        Me.cmdValidateMedia.UseVisualStyleBackColor = True
        '
        'cmdReadRemovableMedia
        '
        Me.cmdReadRemovableMedia.Location = New System.Drawing.Point(12, 430)
        Me.cmdReadRemovableMedia.Name = "cmdReadRemovableMedia"
        Me.cmdReadRemovableMedia.Size = New System.Drawing.Size(124, 23)
        Me.cmdReadRemovableMedia.TabIndex = 18
        Me.cmdReadRemovableMedia.Text = "Read Media"
        Me.cmdReadRemovableMedia.UseVisualStyleBackColor = True
        '
        'cmdDeleteDVD
        '
        Me.cmdDeleteDVD.Location = New System.Drawing.Point(274, 430)
        Me.cmdDeleteDVD.Name = "cmdDeleteDVD"
        Me.cmdDeleteDVD.Size = New System.Drawing.Size(126, 23)
        Me.cmdDeleteDVD.TabIndex = 17
        Me.cmdDeleteDVD.Text = "Delete Local"
        Me.cmdDeleteDVD.UseVisualStyleBackColor = True
        '
        'togDeleteOnlyFlag
        '
        Me.togDeleteOnlyFlag.AutoSize = True
        Me.togDeleteOnlyFlag.Location = New System.Drawing.Point(553, 434)
        Me.togDeleteOnlyFlag.Name = "togDeleteOnlyFlag"
        Me.togDeleteOnlyFlag.Size = New System.Drawing.Size(147, 17)
        Me.togDeleteOnlyFlag.TabIndex = 21
        Me.togDeleteOnlyFlag.Text = "Show Only Files to Delete"
        Me.togDeleteOnlyFlag.UseVisualStyleBackColor = True
        '
        'frmDeleteLocal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(800, 465)
        Me.Controls.Add(Me.togDeleteOnlyFlag)
        Me.Controls.Add(Me.cmdSetting)
        Me.Controls.Add(Me.cmdValidateMedia)
        Me.Controls.Add(Me.cmdReadRemovableMedia)
        Me.Controls.Add(Me.cmdDeleteDVD)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDeleteLocal"
        Me.Text = "Delete Local"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdSetting As Button
    Friend WithEvents cmdValidateMedia As Button
    Friend WithEvents cmdReadRemovableMedia As Button
    Friend WithEvents cmdDeleteDVD As Button
    Friend WithEvents lstLocalPaths As ListBox
    Friend WithEvents lstRemovablePaths As ListBox
    Friend WithEvents togDeleteOnlyFlag As CheckBox
End Class
