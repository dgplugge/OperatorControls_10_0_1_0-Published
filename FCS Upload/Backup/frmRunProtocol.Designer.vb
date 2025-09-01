<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRunProtocol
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
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.cmdClose = New System.Windows.Forms.Button
        Me.cmdReportCache = New System.Windows.Forms.Button
        Me.cmdEdit = New System.Windows.Forms.Button
        Me.lblProtocolCnt = New System.Windows.Forms.Label
        Me.cmdMerge = New System.Windows.Forms.Button
        Me.lstProtocols = New System.Windows.Forms.ComboBox
        Me.togByteSwap = New System.Windows.Forms.CheckBox
        Me.cmdVerify = New System.Windows.Forms.Button
        Me.ProgressSave = New Form_Class.SpinningProgress
        Me.lblRunCnt = New System.Windows.Forms.Label
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblRunCnt)
        Me.GroupBox3.Controls.Add(Me.cmdVerify)
        Me.GroupBox3.Controls.Add(Me.cmdClose)
        Me.GroupBox3.Controls.Add(Me.ProgressSave)
        Me.GroupBox3.Controls.Add(Me.cmdReportCache)
        Me.GroupBox3.Controls.Add(Me.cmdEdit)
        Me.GroupBox3.Controls.Add(Me.lblProtocolCnt)
        Me.GroupBox3.Controls.Add(Me.cmdMerge)
        Me.GroupBox3.Controls.Add(Me.lstProtocols)
        Me.GroupBox3.Controls.Add(Me.togByteSwap)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 11)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(250, 203)
        Me.GroupBox3.TabIndex = 15
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Merge"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(162, 170)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(70, 23)
        Me.cmdClose.TabIndex = 23
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdReportCache
        '
        Me.cmdReportCache.Location = New System.Drawing.Point(15, 103)
        Me.cmdReportCache.Name = "cmdReportCache"
        Me.cmdReportCache.Size = New System.Drawing.Size(70, 23)
        Me.cmdReportCache.TabIndex = 19
        Me.cmdReportCache.Text = "Report"
        Me.cmdReportCache.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(89, 103)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(70, 23)
        Me.cmdEdit.TabIndex = 17
        Me.cmdEdit.Text = "Edit Protocol"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'lblProtocolCnt
        '
        Me.lblProtocolCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblProtocolCnt.Location = New System.Drawing.Point(128, 73)
        Me.lblProtocolCnt.Name = "lblProtocolCnt"
        Me.lblProtocolCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblProtocolCnt.TabIndex = 16
        Me.lblProtocolCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdMerge
        '
        Me.cmdMerge.Location = New System.Drawing.Point(162, 103)
        Me.cmdMerge.Name = "cmdMerge"
        Me.cmdMerge.Size = New System.Drawing.Size(70, 23)
        Me.cmdMerge.TabIndex = 13
        Me.cmdMerge.Text = "Merge"
        Me.cmdMerge.UseVisualStyleBackColor = True
        '
        'lstProtocols
        '
        Me.lstProtocols.FormattingEnabled = True
        Me.lstProtocols.Location = New System.Drawing.Point(15, 20)
        Me.lstProtocols.Name = "lstProtocols"
        Me.lstProtocols.Size = New System.Drawing.Size(217, 21)
        Me.lstProtocols.TabIndex = 12
        '
        'togByteSwap
        '
        Me.togByteSwap.AutoSize = True
        Me.togByteSwap.Location = New System.Drawing.Point(15, 50)
        Me.togByteSwap.Name = "togByteSwap"
        Me.togByteSwap.Size = New System.Drawing.Size(82, 17)
        Me.togByteSwap.TabIndex = 9
        Me.togByteSwap.Text = "Swap Bytes"
        Me.togByteSwap.UseVisualStyleBackColor = True
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(162, 132)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(70, 23)
        Me.cmdVerify.TabIndex = 24
        Me.cmdVerify.Text = "Verify"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'ProgressSave
        '
        Me.ProgressSave.BehindTransistionSegmentIsActive = False
        Me.ProgressSave.Location = New System.Drawing.Point(109, 132)
        Me.ProgressSave.Name = "ProgressSave"
        Me.ProgressSave.Size = New System.Drawing.Size(30, 30)
        Me.ProgressSave.TabIndex = 14
        Me.ProgressSave.TransistionSegment = 0
        '
        'lblRunCnt
        '
        Me.lblRunCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblRunCnt.Location = New System.Drawing.Point(15, 73)
        Me.lblRunCnt.Name = "lblRunCnt"
        Me.lblRunCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblRunCnt.TabIndex = 25
        Me.lblRunCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmProtocol
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(275, 224)
        Me.Controls.Add(Me.GroupBox3)
        Me.Name = "frmProtocol"
        Me.Text = "Post Collection"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressSave As Form_Class.SpinningProgress
    Friend WithEvents cmdReportCache As System.Windows.Forms.Button
    Friend WithEvents cmdEdit As System.Windows.Forms.Button
    Friend WithEvents lblProtocolCnt As System.Windows.Forms.Label
    Friend WithEvents cmdMerge As System.Windows.Forms.Button
    Friend WithEvents lstProtocols As System.Windows.Forms.ComboBox
    Friend WithEvents togByteSwap As System.Windows.Forms.CheckBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdVerify As System.Windows.Forms.Button
    Friend WithEvents lblRunCnt As System.Windows.Forms.Label
End Class
