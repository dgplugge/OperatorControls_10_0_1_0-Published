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
        Me.GBMerge = New System.Windows.Forms.GroupBox()
        Me.lstDates = New System.Windows.Forms.ComboBox()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        Me.lblMatches = New System.Windows.Forms.Label()
        Me.lblRunCnt = New System.Windows.Forms.Label()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdEdit = New System.Windows.Forms.Button()
        Me.lblProtocolCnt = New System.Windows.Forms.Label()
        Me.cmdMerge = New System.Windows.Forms.Button()
        Me.lstprotocols = New System.Windows.Forms.ComboBox()
        Me.togByteSwap = New System.Windows.Forms.CheckBox()
        Me.GBPars = New System.Windows.Forms.GroupBox()
        Me.tbPar2 = New System.Windows.Forms.TextBox()
        Me.tbPar1 = New System.Windows.Forms.TextBox()
        Me.GBProtocol = New System.Windows.Forms.GroupBox()
        Me.tbPro1 = New System.Windows.Forms.TextBox()
        Me.tbMatch1 = New System.Windows.Forms.TextBox()
        Me.GBMatches = New System.Windows.Forms.GroupBox()
        Me.ProgressSave = New SpinningProgress()
        Me.GBMerge.SuspendLayout()
        Me.GBPars.SuspendLayout()
        Me.GBProtocol.SuspendLayout()
        Me.GBMatches.SuspendLayout()
        Me.SuspendLayout()
        '
        'GBMerge
        '
        Me.GBMerge.Controls.Add(Me.lstDates)
        Me.GBMerge.Controls.Add(Me.lstUsers)
        Me.GBMerge.Controls.Add(Me.cmdUpdate)
        Me.GBMerge.Controls.Add(Me.lblMatches)
        Me.GBMerge.Controls.Add(Me.lblRunCnt)
        Me.GBMerge.Controls.Add(Me.cmdVerify)
        Me.GBMerge.Controls.Add(Me.cmdClose)
        Me.GBMerge.Controls.Add(Me.ProgressSave)
        Me.GBMerge.Controls.Add(Me.cmdEdit)
        Me.GBMerge.Controls.Add(Me.lblProtocolCnt)
        Me.GBMerge.Controls.Add(Me.cmdMerge)
        Me.GBMerge.Controls.Add(Me.lstprotocols)
        Me.GBMerge.Controls.Add(Me.togByteSwap)
        Me.GBMerge.Location = New System.Drawing.Point(12, 12)
        Me.GBMerge.Name = "GBMerge"
        Me.GBMerge.Size = New System.Drawing.Size(244, 255)
        Me.GBMerge.TabIndex = 15
        Me.GBMerge.TabStop = False
        Me.GBMerge.Text = "Merge"
        '
        'lstDates
        '
        Me.lstDates.FormattingEnabled = True
        Me.lstDates.Location = New System.Drawing.Point(14, 76)
        Me.lstDates.Name = "lstDates"
        Me.lstDates.Size = New System.Drawing.Size(217, 21)
        Me.lstDates.TabIndex = 29
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(14, 18)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(217, 21)
        Me.lstUsers.TabIndex = 28
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Location = New System.Drawing.Point(14, 220)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(70, 23)
        Me.cmdUpdate.TabIndex = 27
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'lblMatches
        '
        Me.lblMatches.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblMatches.Location = New System.Drawing.Point(127, 105)
        Me.lblMatches.Name = "lblMatches"
        Me.lblMatches.Size = New System.Drawing.Size(104, 23)
        Me.lblMatches.TabIndex = 26
        Me.lblMatches.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblRunCnt
        '
        Me.lblRunCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblRunCnt.Location = New System.Drawing.Point(14, 132)
        Me.lblRunCnt.Name = "lblRunCnt"
        Me.lblRunCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblRunCnt.TabIndex = 25
        Me.lblRunCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(14, 162)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(70, 23)
        Me.cmdVerify.TabIndex = 24
        Me.cmdVerify.Text = "Verify"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(161, 220)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(70, 23)
        Me.cmdClose.TabIndex = 23
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(14, 191)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(70, 23)
        Me.cmdEdit.TabIndex = 17
        Me.cmdEdit.Text = "Edit Protocol"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'lblProtocolCnt
        '
        Me.lblProtocolCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblProtocolCnt.Location = New System.Drawing.Point(127, 132)
        Me.lblProtocolCnt.Name = "lblProtocolCnt"
        Me.lblProtocolCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblProtocolCnt.TabIndex = 16
        Me.lblProtocolCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdMerge
        '
        Me.cmdMerge.Location = New System.Drawing.Point(161, 162)
        Me.cmdMerge.Name = "cmdMerge"
        Me.cmdMerge.Size = New System.Drawing.Size(70, 23)
        Me.cmdMerge.TabIndex = 13
        Me.cmdMerge.Text = "Merge"
        Me.cmdMerge.UseVisualStyleBackColor = True
        '
        'lstprotocols
        '
        Me.lstprotocols.FormattingEnabled = True
        Me.lstprotocols.Location = New System.Drawing.Point(14, 49)
        Me.lstprotocols.Name = "lstprotocols"
        Me.lstprotocols.Size = New System.Drawing.Size(217, 21)
        Me.lstprotocols.TabIndex = 12
        '
        'togByteSwap
        '
        Me.togByteSwap.AutoSize = True
        Me.togByteSwap.Location = New System.Drawing.Point(14, 109)
        Me.togByteSwap.Name = "togByteSwap"
        Me.togByteSwap.Size = New System.Drawing.Size(82, 17)
        Me.togByteSwap.TabIndex = 9
        Me.togByteSwap.Text = "Swap Bytes"
        Me.togByteSwap.UseVisualStyleBackColor = True
        '
        'GBPars
        '
        Me.GBPars.Controls.Add(Me.tbPar2)
        Me.GBPars.Controls.Add(Me.tbPar1)
        Me.GBPars.Location = New System.Drawing.Point(514, 12)
        Me.GBPars.Name = "GBPars"
        Me.GBPars.Size = New System.Drawing.Size(133, 85)
        Me.GBPars.TabIndex = 16
        Me.GBPars.TabStop = False
        Me.GBPars.Text = "Parameters"
        '
        'tbPar2
        '
        Me.tbPar2.Location = New System.Drawing.Point(18, 50)
        Me.tbPar2.Name = "tbPar2"
        Me.tbPar2.ReadOnly = True
        Me.tbPar2.Size = New System.Drawing.Size(100, 20)
        Me.tbPar2.TabIndex = 1
        '
        'tbPar1
        '
        Me.tbPar1.Location = New System.Drawing.Point(18, 21)
        Me.tbPar1.Name = "tbPar1"
        Me.tbPar1.ReadOnly = True
        Me.tbPar1.Size = New System.Drawing.Size(100, 20)
        Me.tbPar1.TabIndex = 0
        '
        'GBProtocol
        '
        Me.GBProtocol.Controls.Add(Me.tbPro1)
        Me.GBProtocol.Location = New System.Drawing.Point(267, 12)
        Me.GBProtocol.Name = "GBProtocol"
        Me.GBProtocol.Size = New System.Drawing.Size(138, 55)
        Me.GBProtocol.TabIndex = 17
        Me.GBProtocol.TabStop = False
        Me.GBProtocol.Text = "Protocol"
        '
        'tbPro1
        '
        Me.tbPro1.Location = New System.Drawing.Point(18, 21)
        Me.tbPro1.Name = "tbPro1"
        Me.tbPro1.Size = New System.Drawing.Size(100, 20)
        Me.tbPro1.TabIndex = 0
        '
        'tbMatch1
        '
        Me.tbMatch1.AllowDrop = True
        Me.tbMatch1.Location = New System.Drawing.Point(10, 21)
        Me.tbMatch1.Name = "tbMatch1"
        Me.tbMatch1.ReadOnly = True
        Me.tbMatch1.Size = New System.Drawing.Size(80, 20)
        Me.tbMatch1.TabIndex = 2
        '
        'GBMatches
        '
        Me.GBMatches.Controls.Add(Me.tbMatch1)
        Me.GBMatches.Location = New System.Drawing.Point(411, 12)
        Me.GBMatches.Name = "GBMatches"
        Me.GBMatches.Size = New System.Drawing.Size(97, 55)
        Me.GBMatches.TabIndex = 18
        Me.GBMatches.TabStop = False
        Me.GBMatches.Text = "Matches"
        '
        'ProgressSave
        '
        Me.ProgressSave.Location = New System.Drawing.Point(108, 191)
        Me.ProgressSave.Name = "ProgressSave"
        Me.ProgressSave.Size = New System.Drawing.Size(30, 30)
        Me.ProgressSave.TabIndex = 14
        Me.ProgressSave.TransistionSegment = 7
        '
        'frmRunProtocol
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 274)
        Me.Controls.Add(Me.GBMatches)
        Me.Controls.Add(Me.GBProtocol)
        Me.Controls.Add(Me.GBPars)
        Me.Controls.Add(Me.GBMerge)
        Me.Name = "frmRunProtocol"
        Me.Text = "Post Collection"
        Me.GBMerge.ResumeLayout(False)
        Me.GBMerge.PerformLayout()
        Me.GBPars.ResumeLayout(False)
        Me.GBPars.PerformLayout()
        Me.GBProtocol.ResumeLayout(False)
        Me.GBProtocol.PerformLayout()
        Me.GBMatches.ResumeLayout(False)
        Me.GBMatches.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GBMerge As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressSave As SpinningProgress
    Friend WithEvents cmdEdit As System.Windows.Forms.Button
    Friend WithEvents lblProtocolCnt As System.Windows.Forms.Label
    Friend WithEvents cmdMerge As System.Windows.Forms.Button
    Friend WithEvents lstprotocols As System.Windows.Forms.ComboBox
    Friend WithEvents togByteSwap As System.Windows.Forms.CheckBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdVerify As System.Windows.Forms.Button
    Friend WithEvents lblRunCnt As System.Windows.Forms.Label
    Friend WithEvents GBPars As System.Windows.Forms.GroupBox
    Friend WithEvents tbPar2 As System.Windows.Forms.TextBox
    Friend WithEvents tbPar1 As System.Windows.Forms.TextBox
    Friend WithEvents GBProtocol As System.Windows.Forms.GroupBox
    Friend WithEvents tbPro1 As System.Windows.Forms.TextBox
    Friend WithEvents tbMatch1 As System.Windows.Forms.TextBox
    Friend WithEvents lblMatches As System.Windows.Forms.Label
    Friend WithEvents GBMatches As System.Windows.Forms.GroupBox
    Friend WithEvents cmdUpdate As System.Windows.Forms.Button
    Friend WithEvents lstUsers As System.Windows.Forms.ComboBox
    Friend WithEvents lstDates As System.Windows.Forms.ComboBox
End Class
