<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpload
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
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox
        Me.cmdAuth = New System.Windows.Forms.Button
        Me.cmdData = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.flgOverwrite = New System.Windows.Forms.CheckBox
        Me.cmdProtocol = New System.Windows.Forms.Button
        Me.lstReserve = New System.Windows.Forms.ComboBox
        Me.cmdTransfer = New System.Windows.Forms.Button
        Me.cmdClear = New System.Windows.Forms.Button
        Me.cmdRename = New System.Windows.Forms.Button
        Me.cmdSettings = New System.Windows.Forms.Button
        Me.cmdRefresh = New System.Windows.Forms.Button
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.lstFiles = New System.Windows.Forms.ComboBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lstExper = New System.Windows.Forms.ComboBox
        Me.cmdVantage = New System.Windows.Forms.Button
        Me.cmdHelp = New System.Windows.Forms.Button
        Me.flgBackup = New System.Windows.Forms.CheckBox
        Me.flgEmail = New System.Windows.Forms.CheckBox
        Me.cmdExper = New System.Windows.Forms.Button
        Me.cmdReport = New System.Windows.Forms.Button
        Me.cmdExit = New System.Windows.Forms.Button
        Me.fbdData = New System.Windows.Forms.FolderBrowserDialog
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.lblData = New System.Windows.Forms.Label
        Me.lblStatus = New System.Windows.Forms.Label
        Me.lblResults = New System.Windows.Forms.Label
        Me.lblVMS = New System.Windows.Forms.Label
        Me.lblRun = New System.Windows.Forms.Label
        Me.lblPC = New System.Windows.Forms.Label
        Me.lblServer = New System.Windows.Forms.Label
        Me.txtLog = New System.Windows.Forms.TextBox
        Me.waitSpin = New Form_Class.SpinningProgress
        Me.cmdAdmin = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(10, 18)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(160, 21)
        Me.lstNCIUsers.TabIndex = 0
        '
        'cmdAuth
        '
        Me.cmdAuth.Location = New System.Drawing.Point(10, 45)
        Me.cmdAuth.Name = "cmdAuth"
        Me.cmdAuth.Size = New System.Drawing.Size(160, 24)
        Me.cmdAuth.TabIndex = 2
        Me.cmdAuth.Text = "NCI Authenticate"
        Me.cmdAuth.UseVisualStyleBackColor = True
        '
        'cmdData
        '
        Me.cmdData.AllowDrop = True
        Me.cmdData.Location = New System.Drawing.Point(10, 75)
        Me.cmdData.Name = "cmdData"
        Me.cmdData.Size = New System.Drawing.Size(94, 32)
        Me.cmdData.TabIndex = 4
        Me.cmdData.Text = "Browse or Drop"
        Me.cmdData.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdAdmin)
        Me.GroupBox1.Controls.Add(Me.flgOverwrite)
        Me.GroupBox1.Controls.Add(Me.cmdProtocol)
        Me.GroupBox1.Controls.Add(Me.waitSpin)
        Me.GroupBox1.Controls.Add(Me.lstReserve)
        Me.GroupBox1.Controls.Add(Me.cmdTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdClear)
        Me.GroupBox1.Controls.Add(Me.cmdRename)
        Me.GroupBox1.Controls.Add(Me.cmdSettings)
        Me.GroupBox1.Controls.Add(Me.cmdRefresh)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.cmdVantage)
        Me.GroupBox1.Controls.Add(Me.cmdHelp)
        Me.GroupBox1.Controls.Add(Me.flgBackup)
        Me.GroupBox1.Controls.Add(Me.flgEmail)
        Me.GroupBox1.Controls.Add(Me.cmdExper)
        Me.GroupBox1.Controls.Add(Me.cmdReport)
        Me.GroupBox1.Controls.Add(Me.cmdExit)
        Me.GroupBox1.Controls.Add(Me.cmdData)
        Me.GroupBox1.Controls.Add(Me.cmdAuth)
        Me.GroupBox1.Controls.Add(Me.lstNCIUsers)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(406, 296)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Upload Settings"
        '
        'flgOverwrite
        '
        Me.flgOverwrite.AutoSize = True
        Me.flgOverwrite.Location = New System.Drawing.Point(329, 50)
        Me.flgOverwrite.Name = "flgOverwrite"
        Me.flgOverwrite.Size = New System.Drawing.Size(71, 17)
        Me.flgOverwrite.TabIndex = 27
        Me.flgOverwrite.Text = "Overwrite"
        Me.flgOverwrite.UseVisualStyleBackColor = True
        '
        'cmdProtocol
        '
        Me.cmdProtocol.Location = New System.Drawing.Point(152, 215)
        Me.cmdProtocol.Name = "cmdProtocol"
        Me.cmdProtocol.Size = New System.Drawing.Size(65, 32)
        Me.cmdProtocol.TabIndex = 26
        Me.cmdProtocol.Text = "Protocol"
        Me.cmdProtocol.UseVisualStyleBackColor = True
        '
        'lstReserve
        '
        Me.lstReserve.FormattingEnabled = True
        Me.lstReserve.Location = New System.Drawing.Point(255, 15)
        Me.lstReserve.Name = "lstReserve"
        Me.lstReserve.Size = New System.Drawing.Size(139, 21)
        Me.lstReserve.TabIndex = 24
        '
        'cmdTransfer
        '
        Me.cmdTransfer.Location = New System.Drawing.Point(186, 15)
        Me.cmdTransfer.Name = "cmdTransfer"
        Me.cmdTransfer.Size = New System.Drawing.Size(65, 32)
        Me.cmdTransfer.TabIndex = 23
        Me.cmdTransfer.Text = "Transfer"
        Me.cmdTransfer.UseVisualStyleBackColor = True
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(329, 75)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(65, 32)
        Me.cmdClear.TabIndex = 22
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'cmdRename
        '
        Me.cmdRename.Location = New System.Drawing.Point(10, 253)
        Me.cmdRename.Name = "cmdRename"
        Me.cmdRename.Size = New System.Drawing.Size(65, 32)
        Me.cmdRename.TabIndex = 21
        Me.cmdRename.Text = "Rename"
        Me.cmdRename.UseVisualStyleBackColor = True
        '
        'cmdSettings
        '
        Me.cmdSettings.Location = New System.Drawing.Point(81, 253)
        Me.cmdSettings.Name = "cmdSettings"
        Me.cmdSettings.Size = New System.Drawing.Size(65, 32)
        Me.cmdSettings.TabIndex = 20
        Me.cmdSettings.Text = "Settings"
        Me.cmdSettings.UseVisualStyleBackColor = True
        '
        'cmdRefresh
        '
        Me.cmdRefresh.Location = New System.Drawing.Point(255, 75)
        Me.cmdRefresh.Name = "cmdRefresh"
        Me.cmdRefresh.Size = New System.Drawing.Size(65, 32)
        Me.cmdRefresh.TabIndex = 19
        Me.cmdRefresh.Text = "Refresh"
        Me.cmdRefresh.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.lstFiles)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 164)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(394, 45)
        Me.GroupBox4.TabIndex = 17
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "FCS Files"
        '
        'lstFiles
        '
        Me.lstFiles.FormattingEnabled = True
        Me.lstFiles.Location = New System.Drawing.Point(6, 16)
        Me.lstFiles.Name = "lstFiles"
        Me.lstFiles.Size = New System.Drawing.Size(382, 21)
        Me.lstFiles.TabIndex = 16
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstExper)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 113)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(394, 45)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Experiments"
        '
        'lstExper
        '
        Me.lstExper.FormattingEnabled = True
        Me.lstExper.Location = New System.Drawing.Point(6, 16)
        Me.lstExper.Name = "lstExper"
        Me.lstExper.Size = New System.Drawing.Size(382, 21)
        Me.lstExper.TabIndex = 16
        '
        'cmdVantage
        '
        Me.cmdVantage.Location = New System.Drawing.Point(110, 75)
        Me.cmdVantage.Name = "cmdVantage"
        Me.cmdVantage.Size = New System.Drawing.Size(60, 32)
        Me.cmdVantage.TabIndex = 14
        Me.cmdVantage.Text = "Vantage"
        Me.cmdVantage.UseVisualStyleBackColor = True
        '
        'cmdHelp
        '
        Me.cmdHelp.Location = New System.Drawing.Point(329, 215)
        Me.cmdHelp.Name = "cmdHelp"
        Me.cmdHelp.Size = New System.Drawing.Size(65, 32)
        Me.cmdHelp.TabIndex = 13
        Me.cmdHelp.Text = "Help"
        Me.cmdHelp.UseVisualStyleBackColor = True
        '
        'flgBackup
        '
        Me.flgBackup.AutoSize = True
        Me.flgBackup.Location = New System.Drawing.Point(186, 79)
        Me.flgBackup.Name = "flgBackup"
        Me.flgBackup.Size = New System.Drawing.Size(63, 17)
        Me.flgBackup.TabIndex = 10
        Me.flgBackup.Text = "Backup"
        Me.flgBackup.UseVisualStyleBackColor = True
        '
        'flgEmail
        '
        Me.flgEmail.AutoSize = True
        Me.flgEmail.Location = New System.Drawing.Point(186, 56)
        Me.flgEmail.Name = "flgEmail"
        Me.flgEmail.Size = New System.Drawing.Size(51, 17)
        Me.flgEmail.TabIndex = 9
        Me.flgEmail.Text = "Email"
        Me.flgEmail.UseVisualStyleBackColor = True
        '
        'cmdExper
        '
        Me.cmdExper.Location = New System.Drawing.Point(81, 215)
        Me.cmdExper.Name = "cmdExper"
        Me.cmdExper.Size = New System.Drawing.Size(65, 32)
        Me.cmdExper.TabIndex = 8
        Me.cmdExper.Text = "Info"
        Me.cmdExper.UseVisualStyleBackColor = True
        '
        'cmdReport
        '
        Me.cmdReport.Location = New System.Drawing.Point(10, 215)
        Me.cmdReport.Name = "cmdReport"
        Me.cmdReport.Size = New System.Drawing.Size(65, 32)
        Me.cmdReport.TabIndex = 7
        Me.cmdReport.Text = "Report"
        Me.cmdReport.UseVisualStyleBackColor = True
        '
        'cmdExit
        '
        Me.cmdExit.Location = New System.Drawing.Point(329, 254)
        Me.cmdExit.Name = "cmdExit"
        Me.cmdExit.Size = New System.Drawing.Size(65, 32)
        Me.cmdExit.TabIndex = 5
        Me.cmdExit.Text = "Done"
        Me.cmdExit.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblData)
        Me.GroupBox3.Controls.Add(Me.lblStatus)
        Me.GroupBox3.Controls.Add(Me.lblResults)
        Me.GroupBox3.Controls.Add(Me.lblVMS)
        Me.GroupBox3.Controls.Add(Me.lblRun)
        Me.GroupBox3.Controls.Add(Me.lblPC)
        Me.GroupBox3.Controls.Add(Me.lblServer)
        Me.GroupBox3.Controls.Add(Me.txtLog)
        Me.GroupBox3.Location = New System.Drawing.Point(414, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(268, 296)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Status"
        '
        'lblData
        '
        Me.lblData.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblData.Location = New System.Drawing.Point(18, 110)
        Me.lblData.Name = "lblData"
        Me.lblData.Size = New System.Drawing.Size(223, 23)
        Me.lblData.TabIndex = 14
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.White
        Me.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStatus.Location = New System.Drawing.Point(18, 20)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(100, 23)
        Me.lblStatus.TabIndex = 13
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblResults
        '
        Me.lblResults.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblResults.Location = New System.Drawing.Point(141, 20)
        Me.lblResults.Name = "lblResults"
        Me.lblResults.Size = New System.Drawing.Size(100, 23)
        Me.lblResults.TabIndex = 12
        '
        'lblVMS
        '
        Me.lblVMS.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblVMS.Location = New System.Drawing.Point(141, 82)
        Me.lblVMS.Name = "lblVMS"
        Me.lblVMS.Size = New System.Drawing.Size(100, 23)
        Me.lblVMS.TabIndex = 11
        '
        'lblRun
        '
        Me.lblRun.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblRun.Location = New System.Drawing.Point(18, 82)
        Me.lblRun.Name = "lblRun"
        Me.lblRun.Size = New System.Drawing.Size(100, 23)
        Me.lblRun.TabIndex = 10
        '
        'lblPC
        '
        Me.lblPC.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblPC.Location = New System.Drawing.Point(141, 53)
        Me.lblPC.Name = "lblPC"
        Me.lblPC.Size = New System.Drawing.Size(100, 23)
        Me.lblPC.TabIndex = 9
        '
        'lblServer
        '
        Me.lblServer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblServer.Location = New System.Drawing.Point(18, 53)
        Me.lblServer.Name = "lblServer"
        Me.lblServer.Size = New System.Drawing.Size(100, 23)
        Me.lblServer.TabIndex = 8
        '
        'txtLog
        '
        Me.txtLog.Location = New System.Drawing.Point(18, 139)
        Me.txtLog.Multiline = True
        Me.txtLog.Name = "txtLog"
        Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLog.Size = New System.Drawing.Size(223, 148)
        Me.txtLog.TabIndex = 7
        '
        'waitSpin
        '
        Me.waitSpin.BehindTransistionSegmentIsActive = False
        Me.waitSpin.Location = New System.Drawing.Point(270, 39)
        Me.waitSpin.Name = "waitSpin"
        Me.waitSpin.Size = New System.Drawing.Size(30, 30)
        Me.waitSpin.TabIndex = 25
        Me.waitSpin.TransistionSegment = 1
        Me.waitSpin.Visible = False
        '
        'cmdAdmin
        '
        Me.cmdAdmin.Location = New System.Drawing.Point(152, 253)
        Me.cmdAdmin.Name = "cmdAdmin"
        Me.cmdAdmin.Size = New System.Drawing.Size(65, 32)
        Me.cmdAdmin.TabIndex = 28
        Me.cmdAdmin.Text = "Admin"
        Me.cmdAdmin.UseVisualStyleBackColor = True
        '
        'frmUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(694, 330)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Name = "frmUpload"
        Me.Text = "FCS Upload 1.3"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lstNCIUsers As System.Windows.Forms.ComboBox
    Friend WithEvents cmdAuth As System.Windows.Forms.Button
    Friend WithEvents cmdData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdExit As System.Windows.Forms.Button
    Friend WithEvents fbdData As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents cmdReport As System.Windows.Forms.Button
    Friend WithEvents cmdExper As System.Windows.Forms.Button
    Friend WithEvents flgEmail As System.Windows.Forms.CheckBox
    Friend WithEvents flgBackup As System.Windows.Forms.CheckBox
    Friend WithEvents cmdHelp As System.Windows.Forms.Button
    Friend WithEvents cmdVantage As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtLog As System.Windows.Forms.TextBox
    Friend WithEvents lblResults As System.Windows.Forms.Label
    Friend WithEvents lblVMS As System.Windows.Forms.Label
    Friend WithEvents lblRun As System.Windows.Forms.Label
    Friend WithEvents lblPC As System.Windows.Forms.Label
    Friend WithEvents lblServer As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents lstFiles As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lstExper As System.Windows.Forms.ComboBox
    Friend WithEvents cmdRefresh As System.Windows.Forms.Button
    Friend WithEvents cmdSettings As System.Windows.Forms.Button
    Friend WithEvents cmdRename As System.Windows.Forms.Button
    Friend WithEvents cmdClear As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cmdTransfer As System.Windows.Forms.Button
    Friend WithEvents lstReserve As System.Windows.Forms.ComboBox
    Friend WithEvents waitSpin As Form_Class.SpinningProgress
    Friend WithEvents lblData As System.Windows.Forms.Label
    Friend WithEvents cmdProtocol As System.Windows.Forms.Button
    Friend WithEvents flgOverwrite As System.Windows.Forms.CheckBox
    Friend WithEvents cmdAdmin As System.Windows.Forms.Button

End Class
