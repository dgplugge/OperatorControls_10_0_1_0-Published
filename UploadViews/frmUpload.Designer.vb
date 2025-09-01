<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpload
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
        Me.cmdFcsScanBrowse = New System.Windows.Forms.Button()
        Me.txtFcsRoot = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdScanFcs = New System.Windows.Forms.Button()
        Me.lstRuns = New System.Windows.Forms.ListBox()
        Me.cmdRescanRuns = New System.Windows.Forms.Button()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.cmdChecksum = New System.Windows.Forms.Button()
        Me.pbFreeRatio = New System.Windows.Forms.ProgressBar()
        Me.cmdDiskSpace = New System.Windows.Forms.Button()
        Me.cmdCST = New System.Windows.Forms.Button()
        Me.cmdWatcher = New System.Windows.Forms.Button()
        Me.cmdAdmin = New System.Windows.Forms.Button()
        Me.flgOverwrite = New System.Windows.Forms.CheckBox()
        Me.cmdProtocol = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblPCUser = New System.Windows.Forms.Label()
        Me.lblServer = New System.Windows.Forms.Label()
        Me.txtLog = New System.Windows.Forms.TextBox()
        Me.lstReserve = New System.Windows.Forms.ComboBox()
        Me.cmdTransfer = New System.Windows.Forms.Button()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.cmdRename = New System.Windows.Forms.Button()
        Me.cmdRefresh = New System.Windows.Forms.Button()
        Me.cmdHelp = New System.Windows.Forms.Button()
        Me.lblRun = New System.Windows.Forms.Label()
        Me.ProgScan = New System.Windows.Forms.ProgressBar()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdSettings = New System.Windows.Forms.Button()
        Me.fbdFcsScanRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.flgBackup = New System.Windows.Forms.CheckBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblMerged = New System.Windows.Forms.Label()
        Me.lblProtocol = New System.Windows.Forms.Label()
        Me.lblData = New System.Windows.Forms.Label()
        Me.fbdData = New System.Windows.Forms.FolderBrowserDialog()
        Me.flgEmail = New System.Windows.Forms.CheckBox()
        Me.cmdExper = New System.Windows.Forms.Button()
        Me.cmdReport = New System.Windows.Forms.Button()
        Me.cmdRemove = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.waitSpin = New UploadViews.SpinningProgress()
        Me.cmdData = New System.Windows.Forms.Button()
        Me.cmdAuth = New System.Windows.Forms.Button()
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox()
        Me.cmdSync = New System.Windows.Forms.Button()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdFcsScanBrowse
        '
        Me.cmdFcsScanBrowse.Location = New System.Drawing.Point(6, 159)
        Me.cmdFcsScanBrowse.Name = "cmdFcsScanBrowse"
        Me.cmdFcsScanBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdFcsScanBrowse.TabIndex = 5
        Me.cmdFcsScanBrowse.Text = "Browse"
        Me.cmdFcsScanBrowse.UseVisualStyleBackColor = True
        '
        'txtFcsRoot
        '
        Me.txtFcsRoot.Location = New System.Drawing.Point(6, 133)
        Me.txtFcsRoot.Name = "txtFcsRoot"
        Me.txtFcsRoot.Size = New System.Drawing.Size(302, 20)
        Me.txtFcsRoot.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdFcsScanBrowse)
        Me.GroupBox2.Controls.Add(Me.cmdScanFcs)
        Me.GroupBox2.Controls.Add(Me.txtFcsRoot)
        Me.GroupBox2.Controls.Add(Me.lstRuns)
        Me.GroupBox2.Location = New System.Drawing.Point(9, 244)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(406, 188)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "FCS Runs"
        '
        'cmdScanFcs
        '
        Me.cmdScanFcs.Location = New System.Drawing.Point(87, 159)
        Me.cmdScanFcs.Name = "cmdScanFcs"
        Me.cmdScanFcs.Size = New System.Drawing.Size(75, 23)
        Me.cmdScanFcs.TabIndex = 4
        Me.cmdScanFcs.Text = "Scan"
        Me.cmdScanFcs.UseVisualStyleBackColor = True
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(6, 19)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(388, 108)
        Me.lstRuns.TabIndex = 1
        '
        'cmdRescanRuns
        '
        Me.cmdRescanRuns.Location = New System.Drawing.Point(12, 113)
        Me.cmdRescanRuns.Name = "cmdRescanRuns"
        Me.cmdRescanRuns.Size = New System.Drawing.Size(97, 32)
        Me.cmdRescanRuns.TabIndex = 35
        Me.cmdRescanRuns.Text = "Rescan Runs"
        Me.cmdRescanRuns.UseVisualStyleBackColor = True
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(122, 187)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(65, 32)
        Me.cmdVerify.TabIndex = 34
        Me.cmdVerify.Text = "Verify"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'cmdChecksum
        '
        Me.cmdChecksum.Location = New System.Drawing.Point(122, 150)
        Me.cmdChecksum.Name = "cmdChecksum"
        Me.cmdChecksum.Size = New System.Drawing.Size(65, 32)
        Me.cmdChecksum.TabIndex = 33
        Me.cmdChecksum.Text = "DataInfo"
        Me.cmdChecksum.UseVisualStyleBackColor = True
        '
        'pbFreeRatio
        '
        Me.pbFreeRatio.Location = New System.Drawing.Point(12, 187)
        Me.pbFreeRatio.Name = "pbFreeRatio"
        Me.pbFreeRatio.Size = New System.Drawing.Size(97, 31)
        Me.pbFreeRatio.Step = 25
        Me.pbFreeRatio.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbFreeRatio.TabIndex = 32
        '
        'cmdDiskSpace
        '
        Me.cmdDiskSpace.Location = New System.Drawing.Point(12, 150)
        Me.cmdDiskSpace.Name = "cmdDiskSpace"
        Me.cmdDiskSpace.Size = New System.Drawing.Size(97, 32)
        Me.cmdDiskSpace.TabIndex = 31
        Me.cmdDiskSpace.Text = "Free Space"
        Me.cmdDiskSpace.UseVisualStyleBackColor = True
        '
        'cmdCST
        '
        Me.cmdCST.Location = New System.Drawing.Point(335, 150)
        Me.cmdCST.Name = "cmdCST"
        Me.cmdCST.Size = New System.Drawing.Size(65, 32)
        Me.cmdCST.TabIndex = 30
        Me.cmdCST.Text = "CST"
        Me.cmdCST.UseVisualStyleBackColor = True
        '
        'cmdWatcher
        '
        Me.cmdWatcher.Location = New System.Drawing.Point(193, 187)
        Me.cmdWatcher.Name = "cmdWatcher"
        Me.cmdWatcher.Size = New System.Drawing.Size(65, 32)
        Me.cmdWatcher.TabIndex = 29
        Me.cmdWatcher.Text = "Watcher"
        Me.cmdWatcher.UseVisualStyleBackColor = True
        '
        'cmdAdmin
        '
        Me.cmdAdmin.Location = New System.Drawing.Point(264, 187)
        Me.cmdAdmin.Name = "cmdAdmin"
        Me.cmdAdmin.Size = New System.Drawing.Size(65, 32)
        Me.cmdAdmin.TabIndex = 28
        Me.cmdAdmin.Text = "Admin"
        Me.cmdAdmin.UseVisualStyleBackColor = True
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
        Me.cmdProtocol.Location = New System.Drawing.Point(264, 112)
        Me.cmdProtocol.Name = "cmdProtocol"
        Me.cmdProtocol.Size = New System.Drawing.Size(65, 32)
        Me.cmdProtocol.TabIndex = 26
        Me.cmdProtocol.Text = "Protocol"
        Me.cmdProtocol.UseVisualStyleBackColor = True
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
        'lblPCUser
        '
        Me.lblPCUser.BackColor = System.Drawing.Color.Gold
        Me.lblPCUser.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblPCUser.Location = New System.Drawing.Point(6, 53)
        Me.lblPCUser.Name = "lblPCUser"
        Me.lblPCUser.Size = New System.Drawing.Size(235, 23)
        Me.lblPCUser.TabIndex = 9
        Me.lblPCUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblServer
        '
        Me.lblServer.BackColor = System.Drawing.Color.Gold
        Me.lblServer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblServer.Location = New System.Drawing.Point(141, 18)
        Me.lblServer.Name = "lblServer"
        Me.lblServer.Size = New System.Drawing.Size(304, 23)
        Me.lblServer.TabIndex = 8
        Me.lblServer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtLog
        '
        Me.txtLog.Location = New System.Drawing.Point(6, 180)
        Me.txtLog.Multiline = True
        Me.txtLog.Name = "txtLog"
        Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLog.Size = New System.Drawing.Size(439, 143)
        Me.txtLog.TabIndex = 7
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
        Me.cmdTransfer.Location = New System.Drawing.Point(180, 14)
        Me.cmdTransfer.Name = "cmdTransfer"
        Me.cmdTransfer.Size = New System.Drawing.Size(65, 32)
        Me.cmdTransfer.TabIndex = 23
        Me.cmdTransfer.Text = "Transfer"
        Me.cmdTransfer.UseVisualStyleBackColor = True
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(335, 75)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(65, 32)
        Me.cmdClear.TabIndex = 22
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'cmdRename
        '
        Me.cmdRename.Location = New System.Drawing.Point(193, 150)
        Me.cmdRename.Name = "cmdRename"
        Me.cmdRename.Size = New System.Drawing.Size(65, 32)
        Me.cmdRename.TabIndex = 21
        Me.cmdRename.Text = "Rename"
        Me.cmdRename.UseVisualStyleBackColor = True
        '
        'cmdRefresh
        '
        Me.cmdRefresh.Location = New System.Drawing.Point(264, 75)
        Me.cmdRefresh.Name = "cmdRefresh"
        Me.cmdRefresh.Size = New System.Drawing.Size(65, 32)
        Me.cmdRefresh.TabIndex = 19
        Me.cmdRefresh.Text = "Refresh"
        Me.cmdRefresh.UseVisualStyleBackColor = True
        '
        'cmdHelp
        '
        Me.cmdHelp.Location = New System.Drawing.Point(335, 112)
        Me.cmdHelp.Name = "cmdHelp"
        Me.cmdHelp.Size = New System.Drawing.Size(65, 32)
        Me.cmdHelp.TabIndex = 13
        Me.cmdHelp.Text = "Help"
        Me.cmdHelp.UseVisualStyleBackColor = True
        '
        'lblRun
        '
        Me.lblRun.BackColor = System.Drawing.Color.Gold
        Me.lblRun.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblRun.Location = New System.Drawing.Point(247, 53)
        Me.lblRun.Name = "lblRun"
        Me.lblRun.Size = New System.Drawing.Size(198, 23)
        Me.lblRun.TabIndex = 10
        Me.lblRun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ProgScan
        '
        Me.ProgScan.Location = New System.Drawing.Point(421, 348)
        Me.ProgScan.Name = "ProgScan"
        Me.ProgScan.Size = New System.Drawing.Size(451, 23)
        Me.ProgScan.TabIndex = 13
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(797, 410)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 12
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdSettings
        '
        Me.cmdSettings.Location = New System.Drawing.Point(264, 150)
        Me.cmdSettings.Name = "cmdSettings"
        Me.cmdSettings.Size = New System.Drawing.Size(65, 32)
        Me.cmdSettings.TabIndex = 20
        Me.cmdSettings.Text = "Settings"
        Me.cmdSettings.UseVisualStyleBackColor = True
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdSync)
        Me.GroupBox3.Controls.Add(Me.lblMerged)
        Me.GroupBox3.Controls.Add(Me.lblProtocol)
        Me.GroupBox3.Controls.Add(Me.lblData)
        Me.GroupBox3.Controls.Add(Me.lblStatus)
        Me.GroupBox3.Controls.Add(Me.lblRun)
        Me.GroupBox3.Controls.Add(Me.lblPCUser)
        Me.GroupBox3.Controls.Add(Me.lblServer)
        Me.GroupBox3.Controls.Add(Me.txtLog)
        Me.GroupBox3.Location = New System.Drawing.Point(421, 9)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(451, 332)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Status"
        '
        'lblMerged
        '
        Me.lblMerged.BackColor = System.Drawing.Color.Gold
        Me.lblMerged.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblMerged.Location = New System.Drawing.Point(6, 116)
        Me.lblMerged.Name = "lblMerged"
        Me.lblMerged.Size = New System.Drawing.Size(235, 23)
        Me.lblMerged.TabIndex = 30
        Me.lblMerged.Text = "Not Merged"
        Me.lblMerged.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblProtocol
        '
        Me.lblProtocol.BackColor = System.Drawing.Color.Gold
        Me.lblProtocol.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblProtocol.Location = New System.Drawing.Point(6, 149)
        Me.lblProtocol.Name = "lblProtocol"
        Me.lblProtocol.Size = New System.Drawing.Size(439, 23)
        Me.lblProtocol.TabIndex = 32
        Me.lblProtocol.Text = "No Protocol"
        Me.lblProtocol.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblData
        '
        Me.lblData.BackColor = System.Drawing.Color.Gold
        Me.lblData.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblData.Location = New System.Drawing.Point(6, 84)
        Me.lblData.Name = "lblData"
        Me.lblData.Size = New System.Drawing.Size(439, 23)
        Me.lblData.TabIndex = 14
        Me.lblData.Text = "No Data"
        Me.lblData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.cmdExper.Location = New System.Drawing.Point(122, 112)
        Me.cmdExper.Name = "cmdExper"
        Me.cmdExper.Size = New System.Drawing.Size(65, 32)
        Me.cmdExper.TabIndex = 8
        Me.cmdExper.Text = "Info"
        Me.cmdExper.UseVisualStyleBackColor = True
        '
        'cmdReport
        '
        Me.cmdReport.Location = New System.Drawing.Point(193, 112)
        Me.cmdReport.Name = "cmdReport"
        Me.cmdReport.Size = New System.Drawing.Size(65, 32)
        Me.cmdReport.TabIndex = 7
        Me.cmdReport.Text = "Report"
        Me.cmdReport.UseVisualStyleBackColor = True
        '
        'cmdRemove
        '
        Me.cmdRemove.Location = New System.Drawing.Point(335, 187)
        Me.cmdRemove.Name = "cmdRemove"
        Me.cmdRemove.Size = New System.Drawing.Size(65, 32)
        Me.cmdRemove.TabIndex = 5
        Me.cmdRemove.Text = "Remove"
        Me.cmdRemove.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(421, 377)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(451, 20)
        Me.txtStatus.TabIndex = 14
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.waitSpin)
        Me.GroupBox1.Controls.Add(Me.cmdRescanRuns)
        Me.GroupBox1.Controls.Add(Me.cmdVerify)
        Me.GroupBox1.Controls.Add(Me.cmdChecksum)
        Me.GroupBox1.Controls.Add(Me.pbFreeRatio)
        Me.GroupBox1.Controls.Add(Me.cmdDiskSpace)
        Me.GroupBox1.Controls.Add(Me.cmdCST)
        Me.GroupBox1.Controls.Add(Me.cmdWatcher)
        Me.GroupBox1.Controls.Add(Me.cmdAdmin)
        Me.GroupBox1.Controls.Add(Me.flgOverwrite)
        Me.GroupBox1.Controls.Add(Me.cmdProtocol)
        Me.GroupBox1.Controls.Add(Me.lstReserve)
        Me.GroupBox1.Controls.Add(Me.cmdTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdClear)
        Me.GroupBox1.Controls.Add(Me.cmdRename)
        Me.GroupBox1.Controls.Add(Me.cmdSettings)
        Me.GroupBox1.Controls.Add(Me.cmdRefresh)
        Me.GroupBox1.Controls.Add(Me.cmdHelp)
        Me.GroupBox1.Controls.Add(Me.flgBackup)
        Me.GroupBox1.Controls.Add(Me.flgEmail)
        Me.GroupBox1.Controls.Add(Me.cmdExper)
        Me.GroupBox1.Controls.Add(Me.cmdReport)
        Me.GroupBox1.Controls.Add(Me.cmdRemove)
        Me.GroupBox1.Controls.Add(Me.cmdData)
        Me.GroupBox1.Controls.Add(Me.cmdAuth)
        Me.GroupBox1.Controls.Add(Me.lstNCIUsers)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(406, 229)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Upload Settings"
        '
        'waitSpin
        '
        Me.waitSpin.Location = New System.Drawing.Point(276, 39)
        Me.waitSpin.Name = "waitSpin"
        Me.waitSpin.Size = New System.Drawing.Size(30, 30)
        Me.waitSpin.TabIndex = 36
        Me.waitSpin.TransistionSegment = 2
        '
        'cmdData
        '
        Me.cmdData.AllowDrop = True
        Me.cmdData.Location = New System.Drawing.Point(12, 75)
        Me.cmdData.Name = "cmdData"
        Me.cmdData.Size = New System.Drawing.Size(94, 32)
        Me.cmdData.TabIndex = 4
        Me.cmdData.Text = "Browse or Drop"
        Me.cmdData.UseVisualStyleBackColor = True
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
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(10, 18)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(160, 21)
        Me.lstNCIUsers.TabIndex = 0
        '
        'cmdSync
        '
        Me.cmdSync.Location = New System.Drawing.Point(336, 110)
        Me.cmdSync.Name = "cmdSync"
        Me.cmdSync.Size = New System.Drawing.Size(109, 32)
        Me.cmdSync.TabIndex = 37
        Me.cmdSync.Text = "Synch"
        Me.cmdSync.UseVisualStyleBackColor = True
        '
        'frmUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(903, 439)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.ProgScan)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmUpload"
        Me.Text = "frmUpload"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdFcsScanBrowse As Button
    Friend WithEvents txtFcsRoot As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdScanFcs As Button
    Friend WithEvents lstRuns As ListBox
    Friend WithEvents cmdRescanRuns As Button
    Friend WithEvents cmdVerify As Button
    Friend WithEvents cmdChecksum As Button
    Friend WithEvents pbFreeRatio As ProgressBar
    Friend WithEvents cmdDiskSpace As Button
    Friend WithEvents cmdCST As Button
    Friend WithEvents cmdWatcher As Button
    Friend WithEvents cmdAdmin As Button
    Friend WithEvents flgOverwrite As CheckBox
    Friend WithEvents cmdProtocol As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblPCUser As Label
    Friend WithEvents lblServer As Label
    Friend WithEvents txtLog As TextBox
    Friend WithEvents lstReserve As ComboBox
    Friend WithEvents cmdTransfer As Button
    Friend WithEvents cmdClear As Button
    Friend WithEvents cmdRename As Button
    Friend WithEvents cmdRefresh As Button
    Friend WithEvents cmdHelp As Button
    Friend WithEvents lblRun As Label
    Friend WithEvents ProgScan As ProgressBar
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdSettings As Button
    Friend WithEvents fbdFcsScanRoot As FolderBrowserDialog
    Friend WithEvents flgBackup As CheckBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblMerged As Label
    Friend WithEvents lblProtocol As Label
    Friend WithEvents lblData As Label
    Friend WithEvents fbdData As FolderBrowserDialog
    Friend WithEvents flgEmail As CheckBox
    Friend WithEvents cmdExper As Button
    Friend WithEvents cmdReport As Button
    Friend WithEvents cmdRemove As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdData As Button
    Friend WithEvents cmdAuth As Button
    Friend WithEvents lstNCIUsers As ComboBox
    Friend WithEvents waitSpin As SpinningProgress
    Friend WithEvents cmdSync As Button
End Class
