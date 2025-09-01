<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBackupInfo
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
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.txtSize = New System.Windows.Forms.TextBox()
        Me.txtType = New System.Windows.Forms.TextBox()
        Me.txtFormat = New System.Windows.Forms.TextBox()
        Me.txtLabel = New System.Windows.Forms.TextBox()
        Me.txtSerial = New System.Windows.Forms.TextBox()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtDescription)
        Me.GroupBox1.Controls.Add(Me.txtSize)
        Me.GroupBox1.Controls.Add(Me.txtType)
        Me.GroupBox1.Controls.Add(Me.txtFormat)
        Me.GroupBox1.Controls.Add(Me.txtLabel)
        Me.GroupBox1.Controls.Add(Me.txtSerial)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(517, 152)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Device Info"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(163, 19)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(348, 124)
        Me.txtDescription.TabIndex = 5
        '
        'txtSize
        '
        Me.txtSize.Enabled = False
        Me.txtSize.Location = New System.Drawing.Point(6, 123)
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Size = New System.Drawing.Size(151, 20)
        Me.txtSize.TabIndex = 4
        '
        'txtType
        '
        Me.txtType.Enabled = False
        Me.txtType.Location = New System.Drawing.Point(6, 97)
        Me.txtType.Name = "txtType"
        Me.txtType.Size = New System.Drawing.Size(151, 20)
        Me.txtType.TabIndex = 3
        '
        'txtFormat
        '
        Me.txtFormat.Enabled = False
        Me.txtFormat.Location = New System.Drawing.Point(6, 71)
        Me.txtFormat.Name = "txtFormat"
        Me.txtFormat.Size = New System.Drawing.Size(151, 20)
        Me.txtFormat.TabIndex = 2
        '
        'txtLabel
        '
        Me.txtLabel.Enabled = False
        Me.txtLabel.Location = New System.Drawing.Point(6, 45)
        Me.txtLabel.Name = "txtLabel"
        Me.txtLabel.Size = New System.Drawing.Size(151, 20)
        Me.txtLabel.TabIndex = 1
        '
        'txtSerial
        '
        Me.txtSerial.Enabled = False
        Me.txtSerial.Location = New System.Drawing.Point(6, 19)
        Me.txtSerial.Name = "txtSerial"
        Me.txtSerial.Size = New System.Drawing.Size(151, 20)
        Me.txtSerial.TabIndex = 0
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(448, 170)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 1
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'frmBackupInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(542, 203)
        Me.Controls.Add(Me.cmdSave)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmBackupInfo"
        Me.Text = "Backup Info"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtSize As TextBox
    Friend WithEvents txtType As TextBox
    Friend WithEvents txtFormat As TextBox
    Friend WithEvents txtLabel As TextBox
    Friend WithEvents txtSerial As TextBox
    Friend WithEvents cmdSave As Button
    Friend WithEvents txtDescription As TextBox
End Class
