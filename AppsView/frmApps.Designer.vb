<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmApps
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
        Me.lstCurrentApps = New System.Windows.Forms.ListBox()
        Me.gbControls = New System.Windows.Forms.GroupBox()
        Me.cmdDeleteApp = New System.Windows.Forms.Button()
        Me.cmdAddApp = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtInfo = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.lstAvailableApps = New System.Windows.Forms.ListBox()
        Me.GroupBox1.SuspendLayout()
        Me.gbControls.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstCurrentApps)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(220, 164)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Installed Apps"
        '
        'lstCurrentApps
        '
        Me.lstCurrentApps.FormattingEnabled = True
        Me.lstCurrentApps.Location = New System.Drawing.Point(6, 19)
        Me.lstCurrentApps.Name = "lstCurrentApps"
        Me.lstCurrentApps.Size = New System.Drawing.Size(204, 134)
        Me.lstCurrentApps.TabIndex = 0
        '
        'gbControls
        '
        Me.gbControls.Controls.Add(Me.cmdDeleteApp)
        Me.gbControls.Controls.Add(Me.cmdAddApp)
        Me.gbControls.Location = New System.Drawing.Point(248, 12)
        Me.gbControls.Name = "gbControls"
        Me.gbControls.Size = New System.Drawing.Size(200, 164)
        Me.gbControls.TabIndex = 1
        Me.gbControls.TabStop = False
        Me.gbControls.Text = "Controls"
        '
        'cmdDeleteApp
        '
        Me.cmdDeleteApp.Location = New System.Drawing.Point(6, 48)
        Me.cmdDeleteApp.Name = "cmdDeleteApp"
        Me.cmdDeleteApp.Size = New System.Drawing.Size(75, 23)
        Me.cmdDeleteApp.TabIndex = 1
        Me.cmdDeleteApp.Text = "Delete App"
        Me.cmdDeleteApp.UseVisualStyleBackColor = True
        '
        'cmdAddApp
        '
        Me.cmdAddApp.Location = New System.Drawing.Point(6, 19)
        Me.cmdAddApp.Name = "cmdAddApp"
        Me.cmdAddApp.Size = New System.Drawing.Size(75, 23)
        Me.cmdAddApp.TabIndex = 0
        Me.cmdAddApp.Text = "Add App"
        Me.cmdAddApp.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtInfo)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 348)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(436, 100)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Info"
        '
        'txtInfo
        '
        Me.txtInfo.Location = New System.Drawing.Point(6, 16)
        Me.txtInfo.Name = "txtInfo"
        Me.txtInfo.Size = New System.Drawing.Size(424, 20)
        Me.txtInfo.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(373, 454)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.lstAvailableApps)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 179)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(220, 164)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Available Apps"
        '
        'lstAvailableApps
        '
        Me.lstAvailableApps.FormattingEnabled = True
        Me.lstAvailableApps.Location = New System.Drawing.Point(6, 19)
        Me.lstAvailableApps.Name = "lstAvailableApps"
        Me.lstAvailableApps.Size = New System.Drawing.Size(204, 134)
        Me.lstAvailableApps.TabIndex = 0
        '
        'frmApps
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(460, 482)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.gbControls)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmApps"
        Me.Text = "Applications"
        Me.GroupBox1.ResumeLayout(False)
        Me.gbControls.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstCurrentApps As ListBox
    Friend WithEvents gbControls As GroupBox
    Friend WithEvents cmdDeleteApp As Button
    Friend WithEvents cmdAddApp As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lstAvailableApps As ListBox
    Friend WithEvents txtInfo As TextBox
End Class
