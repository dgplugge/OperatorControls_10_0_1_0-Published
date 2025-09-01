<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRunManagement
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
        Me.SuspendLayout()
        '
        'lstNciUsers
        '
        Me.lstNciUsers.FormattingEnabled = True
        Me.lstNciUsers.Location = New System.Drawing.Point(12, 24)
        Me.lstNciUsers.Name = "lstNciUsers"
        Me.lstNciUsers.Size = New System.Drawing.Size(121, 21)
        Me.lstNciUsers.TabIndex = 0
        '
        'frmRunManagement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LavenderBlush
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstNciUsers)
        Me.Name = "frmRunManagement"
        Me.Text = "Run Management"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstNciUsers As ComboBox
End Class
