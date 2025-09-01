<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRestorevb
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
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.spinScan = New Form_Class.SpinningProgress()
        Me.lstArchived = New System.Windows.Forms.ComboBox()
        Me.pbFree = New System.Windows.Forms.ProgressBar()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox5.Controls.Add(Me.lblStatus)
        Me.GroupBox5.Controls.Add(Me.spinScan)
        Me.GroupBox5.Controls.Add(Me.lstArchived)
        Me.GroupBox5.Controls.Add(Me.pbFree)
        Me.GroupBox5.Controls.Add(Me.cmdRestore)
        Me.GroupBox5.Location = New System.Drawing.Point(9, 12)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(384, 140)
        Me.GroupBox5.TabIndex = 19
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Archived Experiments"
        '
        'spinScan
        '
        Me.spinScan.Location = New System.Drawing.Point(113, 39)
        Me.spinScan.Name = "spinScan"
        Me.spinScan.Size = New System.Drawing.Size(30, 30)
        Me.spinScan.TabIndex = 21
        Me.spinScan.TransistionSegment = 3
        '
        'lstArchived
        '
        Me.lstArchived.FormattingEnabled = True
        Me.lstArchived.Location = New System.Drawing.Point(17, 19)
        Me.lstArchived.Name = "lstArchived"
        Me.lstArchived.Size = New System.Drawing.Size(354, 21)
        Me.lstArchived.TabIndex = 11
        '
        'pbFree
        '
        Me.pbFree.Location = New System.Drawing.Point(17, 75)
        Me.pbFree.Name = "pbFree"
        Me.pbFree.Size = New System.Drawing.Size(354, 23)
        Me.pbFree.TabIndex = 6
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(17, 45)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(90, 23)
        Me.cmdRestore.TabIndex = 20
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(290, 158)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(90, 23)
        Me.cmdClose.TabIndex = 21
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStatus.Location = New System.Drawing.Point(17, 107)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(354, 23)
        Me.lblStatus.TabIndex = 22
        '
        'frmRestorevb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(401, 184)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox5)
        Me.Name = "frmRestorevb"
        Me.Text = "Restore"
        Me.GroupBox5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents lstArchived As System.Windows.Forms.ComboBox
    Friend WithEvents pbFree As System.Windows.Forms.ProgressBar
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents spinScan As Form_Class.SpinningProgress
    Friend WithEvents lblStatus As System.Windows.Forms.Label
End Class
