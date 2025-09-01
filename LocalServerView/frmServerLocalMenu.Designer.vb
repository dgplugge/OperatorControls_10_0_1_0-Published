<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmServerLocalMenu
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
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdTransLocalFcs = New System.Windows.Forms.Button()
        Me.cmdTransLocalDiva = New System.Windows.Forms.Button()
        Me.cmdScanLocalFcs = New System.Windows.Forms.Button()
        Me.cmdScanLocalDiva = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdClose)
        Me.GroupBox1.Controls.Add(Me.cmdTransLocalFcs)
        Me.GroupBox1.Controls.Add(Me.cmdTransLocalDiva)
        Me.GroupBox1.Controls.Add(Me.cmdScanLocalFcs)
        Me.GroupBox1.Controls.Add(Me.cmdScanLocalDiva)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 340)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Server Options"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(6, 303)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(188, 31)
        Me.cmdClose.TabIndex = 4
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdTransLocalFcs
        '
        Me.cmdTransLocalFcs.Location = New System.Drawing.Point(6, 130)
        Me.cmdTransLocalFcs.Name = "cmdTransLocalFcs"
        Me.cmdTransLocalFcs.Size = New System.Drawing.Size(188, 31)
        Me.cmdTransLocalFcs.TabIndex = 3
        Me.cmdTransLocalFcs.Text = "Trans Local Fcs"
        Me.cmdTransLocalFcs.UseVisualStyleBackColor = True
        '
        'cmdTransLocalDiva
        '
        Me.cmdTransLocalDiva.Location = New System.Drawing.Point(6, 93)
        Me.cmdTransLocalDiva.Name = "cmdTransLocalDiva"
        Me.cmdTransLocalDiva.Size = New System.Drawing.Size(188, 31)
        Me.cmdTransLocalDiva.TabIndex = 2
        Me.cmdTransLocalDiva.Text = "Trans Local Diva"
        Me.cmdTransLocalDiva.UseVisualStyleBackColor = True
        '
        'cmdScanLocalFcs
        '
        Me.cmdScanLocalFcs.Location = New System.Drawing.Point(6, 56)
        Me.cmdScanLocalFcs.Name = "cmdScanLocalFcs"
        Me.cmdScanLocalFcs.Size = New System.Drawing.Size(188, 31)
        Me.cmdScanLocalFcs.TabIndex = 1
        Me.cmdScanLocalFcs.Text = "Scan Local Fcs"
        Me.cmdScanLocalFcs.UseVisualStyleBackColor = True
        '
        'cmdScanLocalDiva
        '
        Me.cmdScanLocalDiva.Location = New System.Drawing.Point(6, 19)
        Me.cmdScanLocalDiva.Name = "cmdScanLocalDiva"
        Me.cmdScanLocalDiva.Size = New System.Drawing.Size(188, 31)
        Me.cmdScanLocalDiva.TabIndex = 0
        Me.cmdScanLocalDiva.Text = "Scan Local Diva"
        Me.cmdScanLocalDiva.UseVisualStyleBackColor = True
        '
        'frmServerLocalMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PapayaWhip
        Me.ClientSize = New System.Drawing.Size(225, 363)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmServerLocalMenu"
        Me.Text = "Server Local Menu"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdTransLocalFcs As Button
    Friend WithEvents cmdTransLocalDiva As Button
    Friend WithEvents cmdScanLocalFcs As Button
    Friend WithEvents cmdScanLocalDiva As Button
End Class
