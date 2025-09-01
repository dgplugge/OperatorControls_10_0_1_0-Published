<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExper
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
        Me.lblInfo = New System.Windows.Forms.Label
        Me.tvExperiment = New System.Windows.Forms.TreeView
        Me.tvChecksum = New System.Windows.Forms.TreeView
        Me.SuspendLayout()
        '
        'lblInfo
        '
        Me.lblInfo.Location = New System.Drawing.Point(20, 18)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(255, 30)
        Me.lblInfo.TabIndex = 0
        '
        'tvExperiment
        '
        Me.tvExperiment.Location = New System.Drawing.Point(20, 73)
        Me.tvExperiment.Name = "tvExperiment"
        Me.tvExperiment.Size = New System.Drawing.Size(255, 76)
        Me.tvExperiment.TabIndex = 1
        '
        'tvChecksum
        '
        Me.tvChecksum.Location = New System.Drawing.Point(20, 167)
        Me.tvChecksum.Name = "tvChecksum"
        Me.tvChecksum.Size = New System.Drawing.Size(254, 77)
        Me.tvChecksum.TabIndex = 2
        '
        'frmExper
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(292, 266)
        Me.Controls.Add(Me.tvChecksum)
        Me.Controls.Add(Me.tvExperiment)
        Me.Controls.Add(Me.lblInfo)
        Me.Name = "frmExper"
        Me.Text = "Experiment "
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents tvExperiment As System.Windows.Forms.TreeView
    Friend WithEvents tvChecksum As System.Windows.Forms.TreeView

End Class
