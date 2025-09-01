<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelectProtocol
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
        Me.GBPSelect = New System.Windows.Forms.GroupBox()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        Me.lblRunCnt = New System.Windows.Forms.Label()
        Me.cmdSelect = New System.Windows.Forms.Button()
        Me.ProgressSave = New SpinningProgress()
        Me.cmdEdit = New System.Windows.Forms.Button()
        Me.lblProtocolCnt = New System.Windows.Forms.Label()
        Me.lstProtocols = New System.Windows.Forms.ComboBox()
        Me.GBProtocol = New System.Windows.Forms.GroupBox()
        Me.tbPro2 = New System.Windows.Forms.TextBox()
        Me.tbPro1 = New System.Windows.Forms.TextBox()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.GBPSelect.SuspendLayout()
        Me.GBProtocol.SuspendLayout()
        Me.SuspendLayout()
        '
        'GBPSelect
        '
        Me.GBPSelect.Controls.Add(Me.cmdCancel)
        Me.GBPSelect.Controls.Add(Me.lstUsers)
        Me.GBPSelect.Controls.Add(Me.cmdUpdate)
        Me.GBPSelect.Controls.Add(Me.lblRunCnt)
        Me.GBPSelect.Controls.Add(Me.cmdSelect)
        Me.GBPSelect.Controls.Add(Me.ProgressSave)
        Me.GBPSelect.Controls.Add(Me.cmdEdit)
        Me.GBPSelect.Controls.Add(Me.lblProtocolCnt)
        Me.GBPSelect.Controls.Add(Me.lstProtocols)
        Me.GBPSelect.Location = New System.Drawing.Point(12, 12)
        Me.GBPSelect.Name = "GBPSelect"
        Me.GBPSelect.Size = New System.Drawing.Size(244, 202)
        Me.GBPSelect.TabIndex = 15
        Me.GBPSelect.TabStop = False
        Me.GBPSelect.Text = "Experiment Protocol"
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
        Me.cmdUpdate.Location = New System.Drawing.Point(14, 168)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(70, 23)
        Me.cmdUpdate.TabIndex = 27
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'lblRunCnt
        '
        Me.lblRunCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblRunCnt.Location = New System.Drawing.Point(14, 102)
        Me.lblRunCnt.Name = "lblRunCnt"
        Me.lblRunCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblRunCnt.TabIndex = 25
        Me.lblRunCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdSelect
        '
        Me.cmdSelect.Location = New System.Drawing.Point(161, 168)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.Size = New System.Drawing.Size(70, 23)
        Me.cmdSelect.TabIndex = 23
        Me.cmdSelect.Text = "Select"
        Me.cmdSelect.UseVisualStyleBackColor = True
        '
        'ProgressSave
        '
        Me.ProgressSave.Location = New System.Drawing.Point(109, 139)
        Me.ProgressSave.Name = "ProgressSave"
        Me.ProgressSave.Size = New System.Drawing.Size(30, 30)
        Me.ProgressSave.TabIndex = 14
        Me.ProgressSave.TransistionSegment = 4
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(14, 139)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(70, 23)
        Me.cmdEdit.TabIndex = 17
        Me.cmdEdit.Text = "Edit Protocol"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'lblProtocolCnt
        '
        Me.lblProtocolCnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblProtocolCnt.Location = New System.Drawing.Point(127, 102)
        Me.lblProtocolCnt.Name = "lblProtocolCnt"
        Me.lblProtocolCnt.Size = New System.Drawing.Size(104, 23)
        Me.lblProtocolCnt.TabIndex = 16
        Me.lblProtocolCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lstProtocols
        '
        Me.lstProtocols.FormattingEnabled = True
        Me.lstProtocols.Location = New System.Drawing.Point(14, 49)
        Me.lstProtocols.Name = "lstProtocols"
        Me.lstProtocols.Size = New System.Drawing.Size(217, 21)
        Me.lstProtocols.TabIndex = 12
        '
        'GBProtocol
        '
        Me.GBProtocol.Controls.Add(Me.tbPro2)
        Me.GBProtocol.Controls.Add(Me.tbPro1)
        Me.GBProtocol.Location = New System.Drawing.Point(267, 12)
        Me.GBProtocol.Name = "GBProtocol"
        Me.GBProtocol.Size = New System.Drawing.Size(138, 81)
        Me.GBProtocol.TabIndex = 17
        Me.GBProtocol.TabStop = False
        Me.GBProtocol.Text = "Protocol Keys"
        '
        'tbPro2
        '
        Me.tbPro2.Location = New System.Drawing.Point(18, 50)
        Me.tbPro2.Name = "tbPro2"
        Me.tbPro2.Size = New System.Drawing.Size(100, 20)
        Me.tbPro2.TabIndex = 1
        '
        'tbPro1
        '
        Me.tbPro1.Location = New System.Drawing.Point(18, 21)
        Me.tbPro1.Name = "tbPro1"
        Me.tbPro1.Size = New System.Drawing.Size(100, 20)
        Me.tbPro1.TabIndex = 0
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(161, 139)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(70, 23)
        Me.cmdCancel.TabIndex = 29
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'frmSelectProtocol
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(412, 221)
        Me.Controls.Add(Me.GBProtocol)
        Me.Controls.Add(Me.GBPSelect)
        Me.Name = "frmSelectProtocol"
        Me.Text = "Post Collection"
        Me.GBPSelect.ResumeLayout(False)
        Me.GBProtocol.ResumeLayout(False)
        Me.GBProtocol.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GBPSelect As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressSave As SpinningProgress
    Friend WithEvents cmdEdit As System.Windows.Forms.Button
    Friend WithEvents lblProtocolCnt As System.Windows.Forms.Label
    Friend WithEvents lstProtocols As System.Windows.Forms.ComboBox
    Friend WithEvents cmdSelect As System.Windows.Forms.Button
    Friend WithEvents lblRunCnt As System.Windows.Forms.Label
    Friend WithEvents GBProtocol As System.Windows.Forms.GroupBox
    Friend WithEvents tbPro1 As System.Windows.Forms.TextBox
    Friend WithEvents cmdUpdate As System.Windows.Forms.Button
    Friend WithEvents lstUsers As System.Windows.Forms.ComboBox
    Friend WithEvents tbPro2 As System.Windows.Forms.TextBox
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
End Class
