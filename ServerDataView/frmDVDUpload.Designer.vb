<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDVDUpload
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
        Me.lstDVDExp = New System.Windows.Forms.ListBox()
        Me.cmdDVDScan = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdDVDScan)
        Me.GroupBox1.Controls.Add(Me.lstDVDExp)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 231)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DVD Content"
        '
        'lstDVDExp
        '
        Me.lstDVDExp.FormattingEnabled = True
        Me.lstDVDExp.Location = New System.Drawing.Point(12, 46)
        Me.lstDVDExp.Name = "lstDVDExp"
        Me.lstDVDExp.Size = New System.Drawing.Size(754, 173)
        Me.lstDVDExp.TabIndex = 0
        '
        'cmdDVDScan
        '
        Me.cmdDVDScan.Location = New System.Drawing.Point(12, 19)
        Me.cmdDVDScan.Name = "cmdDVDScan"
        Me.cmdDVDScan.Size = New System.Drawing.Size(75, 23)
        Me.cmdDVDScan.TabIndex = 1
        Me.cmdDVDScan.Text = "DVD Scan"
        Me.cmdDVDScan.UseVisualStyleBackColor = True
        '
        'frmDVDUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleTurquoise
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDVDUpload"
        Me.Text = "DVD Upload"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstDVDExp As ListBox
    Friend WithEvents cmdDVDScan As Button
End Class
