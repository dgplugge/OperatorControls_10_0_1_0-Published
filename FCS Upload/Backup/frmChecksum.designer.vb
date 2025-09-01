<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChecksum
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.cmdSelect = New System.Windows.Forms.Button
        Me.lstFiles = New System.Windows.Forms.ComboBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblChecksum = New System.Windows.Forms.Label
        Me.lblChkFmt = New System.Windows.Forms.Label
        Me.cmdSaveChkSum = New System.Windows.Forms.Button
        Me.tvChkSum = New System.Windows.Forms.TreeView
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdSelect
        '
        Me.cmdSelect.AllowDrop = True
        Me.cmdSelect.Location = New System.Drawing.Point(12, 39)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.Size = New System.Drawing.Size(108, 44)
        Me.cmdSelect.TabIndex = 0
        Me.cmdSelect.Text = "Browse or Drop"
        Me.cmdSelect.UseVisualStyleBackColor = True
        '
        'lstFiles
        '
        Me.lstFiles.FormattingEnabled = True
        Me.lstFiles.Location = New System.Drawing.Point(12, 12)
        Me.lstFiles.Name = "lstFiles"
        Me.lstFiles.Size = New System.Drawing.Size(139, 21)
        Me.lstFiles.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.tvChkSum)
        Me.GroupBox1.Controls.Add(Me.lblChkFmt)
        Me.GroupBox1.Controls.Add(Me.lblChecksum)
        Me.GroupBox1.Location = New System.Drawing.Point(170, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(394, 224)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "CheckSum"
        '
        'lblChecksum
        '
        Me.lblChecksum.Location = New System.Drawing.Point(13, 18)
        Me.lblChecksum.Name = "lblChecksum"
        Me.lblChecksum.Size = New System.Drawing.Size(370, 32)
        Me.lblChecksum.TabIndex = 0
        '
        'lblChkFmt
        '
        Me.lblChkFmt.Location = New System.Drawing.Point(13, 67)
        Me.lblChkFmt.Name = "lblChkFmt"
        Me.lblChkFmt.Size = New System.Drawing.Size(370, 32)
        Me.lblChkFmt.TabIndex = 1
        '
        'cmdSaveChkSum
        '
        Me.cmdSaveChkSum.Location = New System.Drawing.Point(13, 94)
        Me.cmdSaveChkSum.Name = "cmdSaveChkSum"
        Me.cmdSaveChkSum.Size = New System.Drawing.Size(106, 44)
        Me.cmdSaveChkSum.TabIndex = 3
        Me.cmdSaveChkSum.Text = "Save Checksum"
        Me.cmdSaveChkSum.UseVisualStyleBackColor = True
        '
        'tvChkSum
        '
        Me.tvChkSum.Location = New System.Drawing.Point(6, 113)
        Me.tvChkSum.Name = "tvChkSum"
        Me.tvChkSum.Size = New System.Drawing.Size(377, 105)
        Me.tvChkSum.TabIndex = 2
        '
        'frmChecksum
        '
        Me.AllowDrop = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(575, 287)
        Me.Controls.Add(Me.cmdSaveChkSum)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lstFiles)
        Me.Controls.Add(Me.cmdSelect)
        Me.Name = "frmChecksum"
        Me.Text = "Checksum"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdSelect As System.Windows.Forms.Button
    Friend WithEvents lstFiles As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblChecksum As System.Windows.Forms.Label
    Friend WithEvents lblChkFmt As System.Windows.Forms.Label
    Friend WithEvents cmdSaveChkSum As System.Windows.Forms.Button
    Friend WithEvents tvChkSum As System.Windows.Forms.TreeView

End Class
