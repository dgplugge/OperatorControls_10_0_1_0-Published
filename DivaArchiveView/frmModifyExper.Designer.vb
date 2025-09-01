<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmModifyExper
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
        Me.txtLocalPath = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtRxxxxx = New System.Windows.Forms.TextBox()
        Me.txtRunNum = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtRunNum)
        Me.GroupBox1.Controls.Add(Me.txtRxxxxx)
        Me.GroupBox1.Controls.Add(Me.txtLocalPath)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(645, 161)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Experiment"
        '
        'txtLocalPath
        '
        Me.txtLocalPath.Location = New System.Drawing.Point(6, 19)
        Me.txtLocalPath.Name = "txtLocalPath"
        Me.txtLocalPath.Size = New System.Drawing.Size(633, 20)
        Me.txtLocalPath.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(576, 179)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtRxxxxx
        '
        Me.txtRxxxxx.Location = New System.Drawing.Point(6, 45)
        Me.txtRxxxxx.Name = "txtRxxxxx"
        Me.txtRxxxxx.Size = New System.Drawing.Size(137, 20)
        Me.txtRxxxxx.TabIndex = 2
        '
        'txtRunNum
        '
        Me.txtRunNum.Location = New System.Drawing.Point(149, 45)
        Me.txtRunNum.Name = "txtRunNum"
        Me.txtRunNum.Size = New System.Drawing.Size(137, 20)
        Me.txtRunNum.TabIndex = 3
        '
        'frmModifyExper
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(669, 208)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmModifyExper"
        Me.Text = "Modify Exper"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents txtLocalPath As Windows.Forms.TextBox
    Friend WithEvents cmdClose As Windows.Forms.Button
    Friend WithEvents txtRxxxxx As Windows.Forms.TextBox
    Friend WithEvents txtRunNum As Windows.Forms.TextBox
End Class
