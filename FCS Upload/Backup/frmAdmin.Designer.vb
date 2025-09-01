<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdmin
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
        Me.cmdGlobal = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox
        Me.cmdUserChksum = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdGlobal
        '
        Me.cmdGlobal.Location = New System.Drawing.Point(15, 19)
        Me.cmdGlobal.Name = "cmdGlobal"
        Me.cmdGlobal.Size = New System.Drawing.Size(110, 23)
        Me.cmdGlobal.TabIndex = 0
        Me.cmdGlobal.Text = "Global Checksum"
        Me.cmdGlobal.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdUserChksum)
        Me.GroupBox1.Controls.Add(Me.cmdGlobal)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 48)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(140, 108)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Explore"
        '
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(12, 12)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(140, 21)
        Me.lstNCIUsers.TabIndex = 2
        '
        'cmdUserChksum
        '
        Me.cmdUserChksum.Location = New System.Drawing.Point(15, 48)
        Me.cmdUserChksum.Name = "cmdUserChksum"
        Me.cmdUserChksum.Size = New System.Drawing.Size(110, 23)
        Me.cmdUserChksum.TabIndex = 1
        Me.cmdUserChksum.Text = "User Checksum"
        Me.cmdUserChksum.UseVisualStyleBackColor = True
        '
        'frmAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(292, 273)
        Me.Controls.Add(Me.lstNCIUsers)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmAdmin"
        Me.Text = "Administrator"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdGlobal As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lstNCIUsers As System.Windows.Forms.ComboBox
    Friend WithEvents cmdUserChksum As System.Windows.Forms.Button
End Class
