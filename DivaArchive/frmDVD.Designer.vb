<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDVD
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
        Me.SpinProg = New Form_Class.SpinningProgress()
        Me.lblDVDsReady = New System.Windows.Forms.Label()
        Me.pbDVD = New System.Windows.Forms.ProgressBar()
        Me.lblDVDSpace = New System.Windows.Forms.Label()
        Me.lblDVDPath = New System.Windows.Forms.Label()
        Me.cmdExploreDVD = New System.Windows.Forms.Button()
        Me.lstDVD = New System.Windows.Forms.ComboBox()
        Me.pbDVDSpace = New System.Windows.Forms.ProgressBar()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdReorder = New System.Windows.Forms.Button()
        Me.TreeView1 = New System.Windows.Forms.TreeView()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox1.Controls.Add(Me.SpinProg)
        Me.GroupBox1.Controls.Add(Me.lblDVDsReady)
        Me.GroupBox1.Controls.Add(Me.pbDVD)
        Me.GroupBox1.Controls.Add(Me.lblDVDSpace)
        Me.GroupBox1.Controls.Add(Me.lblDVDPath)
        Me.GroupBox1.Controls.Add(Me.cmdExploreDVD)
        Me.GroupBox1.Controls.Add(Me.lstDVD)
        Me.GroupBox1.Controls.Add(Me.pbDVDSpace)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(384, 208)
        Me.GroupBox1.TabIndex = 22
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DVD Cache"
        '
        'SpinProg
        '
        Me.SpinProg.Location = New System.Drawing.Point(332, 12)
        Me.SpinProg.Name = "SpinProg"
        Me.SpinProg.Size = New System.Drawing.Size(30, 30)
        Me.SpinProg.TabIndex = 41
        Me.SpinProg.TransistionSegment = 4
        '
        'lblDVDsReady
        '
        Me.lblDVDsReady.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblDVDsReady.Location = New System.Drawing.Point(12, 176)
        Me.lblDVDsReady.Name = "lblDVDsReady"
        Me.lblDVDsReady.Size = New System.Drawing.Size(366, 23)
        Me.lblDVDsReady.TabIndex = 40
        '
        'pbDVD
        '
        Me.pbDVD.Location = New System.Drawing.Point(12, 145)
        Me.pbDVD.Name = "pbDVD"
        Me.pbDVD.Size = New System.Drawing.Size(366, 23)
        Me.pbDVD.TabIndex = 21
        '
        'lblDVDSpace
        '
        Me.lblDVDSpace.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblDVDSpace.Location = New System.Drawing.Point(93, 79)
        Me.lblDVDSpace.Name = "lblDVDSpace"
        Me.lblDVDSpace.Size = New System.Drawing.Size(285, 23)
        Me.lblDVDSpace.TabIndex = 39
        Me.lblDVDSpace.Text = "Free DVD Space:"
        '
        'lblDVDPath
        '
        Me.lblDVDPath.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblDVDPath.Location = New System.Drawing.Point(12, 19)
        Me.lblDVDPath.Name = "lblDVDPath"
        Me.lblDVDPath.Size = New System.Drawing.Size(302, 23)
        Me.lblDVDPath.TabIndex = 38
        '
        'cmdExploreDVD
        '
        Me.cmdExploreDVD.Location = New System.Drawing.Point(12, 79)
        Me.cmdExploreDVD.Name = "cmdExploreDVD"
        Me.cmdExploreDVD.Size = New System.Drawing.Size(75, 23)
        Me.cmdExploreDVD.TabIndex = 37
        Me.cmdExploreDVD.Text = "Explore"
        Me.cmdExploreDVD.UseVisualStyleBackColor = True
        '
        'lstDVD
        '
        Me.lstDVD.FormattingEnabled = True
        Me.lstDVD.Location = New System.Drawing.Point(12, 48)
        Me.lstDVD.Name = "lstDVD"
        Me.lstDVD.Size = New System.Drawing.Size(366, 21)
        Me.lstDVD.TabIndex = 12
        '
        'pbDVDSpace
        '
        Me.pbDVDSpace.Location = New System.Drawing.Point(12, 108)
        Me.pbDVDSpace.Name = "pbDVDSpace"
        Me.pbDVDSpace.Size = New System.Drawing.Size(366, 31)
        Me.pbDVDSpace.Step = 25
        Me.pbDVDSpace.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbDVDSpace.TabIndex = 36
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(321, 226)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 40
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdReorder
        '
        Me.cmdReorder.Location = New System.Drawing.Point(240, 226)
        Me.cmdReorder.Name = "cmdReorder"
        Me.cmdReorder.Size = New System.Drawing.Size(75, 23)
        Me.cmdReorder.TabIndex = 41
        Me.cmdReorder.Text = "Reorder"
        Me.cmdReorder.UseVisualStyleBackColor = True
        '
        'TreeView1
        '
        Me.TreeView1.Location = New System.Drawing.Point(12, 270)
        Me.TreeView1.Name = "TreeView1"
        Me.TreeView1.Size = New System.Drawing.Size(378, 197)
        Me.TreeView1.TabIndex = 43
        '
        'frmDVD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(409, 479)
        Me.Controls.Add(Me.TreeView1)
        Me.Controls.Add(Me.cmdReorder)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDVD"
        Me.Text = "DVD Burning"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pbDVD As System.Windows.Forms.ProgressBar
    Friend WithEvents lblDVDSpace As System.Windows.Forms.Label
    Friend WithEvents lblDVDPath As System.Windows.Forms.Label
    Friend WithEvents cmdExploreDVD As System.Windows.Forms.Button
    Friend WithEvents lstDVD As System.Windows.Forms.ComboBox
    Friend WithEvents pbDVDSpace As System.Windows.Forms.ProgressBar
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdReorder As System.Windows.Forms.Button
    Friend WithEvents lblDVDsReady As System.Windows.Forms.Label
    Friend WithEvents SpinProg As Form_Class.SpinningProgress
    Friend WithEvents TreeView1 As System.Windows.Forms.TreeView
End Class
