<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOperator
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
        Me.lstNIHUsers = New System.Windows.Forms.ComboBox()
        Me.cmdLeave = New System.Windows.Forms.Button()
        Me.cmdRemove = New System.Windows.Forms.Button()
        Me.cmdAdd = New System.Windows.Forms.Button()
        Me.txtOperator = New System.Windows.Forms.TextBox()
        Me.lstOperators = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstNIHUsers)
        Me.GroupBox1.Controls.Add(Me.cmdLeave)
        Me.GroupBox1.Controls.Add(Me.cmdRemove)
        Me.GroupBox1.Controls.Add(Me.cmdAdd)
        Me.GroupBox1.Controls.Add(Me.txtOperator)
        Me.GroupBox1.Controls.Add(Me.lstOperators)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(568, 304)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Operators"
        '
        'lstNIHUsers
        '
        Me.lstNIHUsers.FormattingEnabled = True
        Me.lstNIHUsers.Location = New System.Drawing.Point(168, 19)
        Me.lstNIHUsers.Name = "lstNIHUsers"
        Me.lstNIHUsers.Size = New System.Drawing.Size(121, 21)
        Me.lstNIHUsers.TabIndex = 1
        '
        'cmdLeave
        '
        Me.cmdLeave.Location = New System.Drawing.Point(168, 105)
        Me.cmdLeave.Name = "cmdLeave"
        Me.cmdLeave.Size = New System.Drawing.Size(75, 23)
        Me.cmdLeave.TabIndex = 5
        Me.cmdLeave.Text = "Leave"
        Me.cmdLeave.UseVisualStyleBackColor = True
        '
        'cmdRemove
        '
        Me.cmdRemove.Location = New System.Drawing.Point(168, 76)
        Me.cmdRemove.Name = "cmdRemove"
        Me.cmdRemove.Size = New System.Drawing.Size(75, 23)
        Me.cmdRemove.TabIndex = 4
        Me.cmdRemove.Text = "Remove"
        Me.cmdRemove.UseVisualStyleBackColor = True
        '
        'cmdAdd
        '
        Me.cmdAdd.Location = New System.Drawing.Point(168, 47)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.Size = New System.Drawing.Size(75, 23)
        Me.cmdAdd.TabIndex = 3
        Me.cmdAdd.Text = "Add"
        Me.cmdAdd.UseVisualStyleBackColor = True
        '
        'txtOperator
        '
        Me.txtOperator.Location = New System.Drawing.Point(6, 211)
        Me.txtOperator.Name = "txtOperator"
        Me.txtOperator.Size = New System.Drawing.Size(156, 20)
        Me.txtOperator.TabIndex = 2
        '
        'lstOperators
        '
        Me.lstOperators.FormattingEnabled = True
        Me.lstOperators.Location = New System.Drawing.Point(6, 19)
        Me.lstOperators.Name = "lstOperators"
        Me.lstOperators.Size = New System.Drawing.Size(156, 186)
        Me.lstOperators.TabIndex = 1
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(505, 322)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'frmOperator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Beige
        Me.ClientSize = New System.Drawing.Size(593, 354)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmOperator"
        Me.Text = "Operator"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstNIHUsers As ComboBox
    Friend WithEvents cmdLeave As Button
    Friend WithEvents cmdRemove As Button
    Friend WithEvents cmdAdd As Button
    Friend WithEvents txtOperator As TextBox
    Friend WithEvents lstOperators As ListBox
End Class
