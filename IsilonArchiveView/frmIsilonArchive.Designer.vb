<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIsilonArchive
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
        Me.lblFreeSpace = New System.Windows.Forms.Label()
        Me.lblTotalSpace = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.cmdExploreServer = New System.Windows.Forms.Button()
        Me.pbFreeRatio = New System.Windows.Forms.ProgressBar()
        Me.cmdHelp = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.flgOverWrite = New System.Windows.Forms.CheckBox()
        Me.flgProtocol = New System.Windows.Forms.CheckBox()
        Me.lstExper = New System.Windows.Forms.ComboBox()
        Me.cmdArchive = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.togAllExper = New System.Windows.Forms.CheckBox()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.txtRoot = New System.Windows.Forms.TextBox()
        Me.cmdRescan = New System.Windows.Forms.Button()
        Me.cmdPurge = New System.Windows.Forms.Button()
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox()
        Me.lstNCIUser = New System.Windows.Forms.ListBox()
        Me.DatePicker = New System.Windows.Forms.DateTimePicker()
        Me.lstDates = New System.Windows.Forms.ListBox()
        Me.togAll = New System.Windows.Forms.CheckBox()
        Me.txtDays = New System.Windows.Forms.TextBox()
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.progUpload = New System.Windows.Forms.ProgressBar()
        Me.lstRuns = New System.Windows.Forms.ListBox()
        Me.togIncludeArchived = New System.Windows.Forms.CheckBox()
        Me.cmdExporeArchive = New System.Windows.Forms.Button()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.lblStatus = New System.Windows.Forms.TextBox()
        Me.lstStatus = New System.Windows.Forms.ListBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.cmdLocate = New System.Windows.Forms.Button()
        Me.cmdVerification = New System.Windows.Forms.Button()
        Me.cmdSettings = New System.Windows.Forms.Button()
        Me.cmdFilter = New System.Windows.Forms.Button()
        Me.cmdRemove = New System.Windows.Forms.Button()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.cmdScan = New System.Windows.Forms.Button()
        Me.cmdDVD = New System.Windows.Forms.Button()
        Me.fbdSourceRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.progOverall = New System.Windows.Forms.ProgressBar()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblFreeSpace
        '
        Me.lblFreeSpace.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFreeSpace.Location = New System.Drawing.Point(18, 46)
        Me.lblFreeSpace.Name = "lblFreeSpace"
        Me.lblFreeSpace.Size = New System.Drawing.Size(182, 23)
        Me.lblFreeSpace.TabIndex = 35
        Me.lblFreeSpace.Text = "Free Space:"
        '
        'lblTotalSpace
        '
        Me.lblTotalSpace.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalSpace.Location = New System.Drawing.Point(18, 16)
        Me.lblTotalSpace.Name = "lblTotalSpace"
        Me.lblTotalSpace.Size = New System.Drawing.Size(182, 23)
        Me.lblTotalSpace.TabIndex = 34
        Me.lblTotalSpace.Text = "Total Space:"
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox4.Controls.Add(Me.ComboBox1)
        Me.GroupBox4.Controls.Add(Me.cmdExploreServer)
        Me.GroupBox4.Controls.Add(Me.lblFreeSpace)
        Me.GroupBox4.Controls.Add(Me.lblTotalSpace)
        Me.GroupBox4.Controls.Add(Me.pbFreeRatio)
        Me.GroupBox4.Location = New System.Drawing.Point(8, 438)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(511, 79)
        Me.GroupBox4.TabIndex = 19
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Server Space"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(309, 18)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(196, 21)
        Me.ComboBox1.TabIndex = 43
        '
        'cmdExploreServer
        '
        Me.cmdExploreServer.Location = New System.Drawing.Point(228, 16)
        Me.cmdExploreServer.Name = "cmdExploreServer"
        Me.cmdExploreServer.Size = New System.Drawing.Size(75, 23)
        Me.cmdExploreServer.TabIndex = 42
        Me.cmdExploreServer.Text = "Explore"
        Me.cmdExploreServer.UseVisualStyleBackColor = True
        '
        'pbFreeRatio
        '
        Me.pbFreeRatio.Location = New System.Drawing.Point(228, 45)
        Me.pbFreeRatio.Name = "pbFreeRatio"
        Me.pbFreeRatio.Size = New System.Drawing.Size(276, 25)
        Me.pbFreeRatio.Step = 25
        Me.pbFreeRatio.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbFreeRatio.TabIndex = 33
        '
        'cmdHelp
        '
        Me.cmdHelp.Location = New System.Drawing.Point(303, 12)
        Me.cmdHelp.Name = "cmdHelp"
        Me.cmdHelp.Size = New System.Drawing.Size(75, 23)
        Me.cmdHelp.TabIndex = 17
        Me.cmdHelp.Text = "Help"
        Me.cmdHelp.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(429, 41)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 15
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'flgOverWrite
        '
        Me.flgOverWrite.AutoSize = True
        Me.flgOverWrite.Location = New System.Drawing.Point(384, 141)
        Me.flgOverWrite.Name = "flgOverWrite"
        Me.flgOverWrite.Size = New System.Drawing.Size(110, 17)
        Me.flgOverWrite.TabIndex = 9
        Me.flgOverWrite.Text = "Overwrite Existing"
        Me.flgOverWrite.UseVisualStyleBackColor = True
        '
        'flgProtocol
        '
        Me.flgProtocol.AutoSize = True
        Me.flgProtocol.Location = New System.Drawing.Point(127, 141)
        Me.flgProtocol.Name = "flgProtocol"
        Me.flgProtocol.Size = New System.Drawing.Size(103, 17)
        Me.flgProtocol.TabIndex = 7
        Me.flgProtocol.Text = "Include Protocol"
        Me.flgProtocol.UseVisualStyleBackColor = True
        '
        'lstExper
        '
        Me.lstExper.FormattingEnabled = True
        Me.lstExper.Location = New System.Drawing.Point(6, 77)
        Me.lstExper.Name = "lstExper"
        Me.lstExper.Size = New System.Drawing.Size(498, 21)
        Me.lstExper.TabIndex = 1
        '
        'cmdArchive
        '
        Me.cmdArchive.Location = New System.Drawing.Point(6, 104)
        Me.cmdArchive.Name = "cmdArchive"
        Me.cmdArchive.Size = New System.Drawing.Size(75, 23)
        Me.cmdArchive.TabIndex = 5
        Me.cmdArchive.Text = "Archive"
        Me.cmdArchive.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox2.Controls.Add(Me.progOverall)
        Me.GroupBox2.Controls.Add(Me.togAllExper)
        Me.GroupBox2.Controls.Add(Me.cmdBrowse)
        Me.GroupBox2.Controls.Add(Me.txtRoot)
        Me.GroupBox2.Controls.Add(Me.cmdRescan)
        Me.GroupBox2.Controls.Add(Me.cmdPurge)
        Me.GroupBox2.Controls.Add(Me.lstNCIUsers)
        Me.GroupBox2.Controls.Add(Me.lstNCIUser)
        Me.GroupBox2.Controls.Add(Me.DatePicker)
        Me.GroupBox2.Controls.Add(Me.lstDates)
        Me.GroupBox2.Controls.Add(Me.togAll)
        Me.GroupBox2.Controls.Add(Me.txtDays)
        Me.GroupBox2.Controls.Add(Me.lstUsers)
        Me.GroupBox2.Controls.Add(Me.progUpload)
        Me.GroupBox2.Controls.Add(Me.lstRuns)
        Me.GroupBox2.Controls.Add(Me.togIncludeArchived)
        Me.GroupBox2.Controls.Add(Me.cmdExporeArchive)
        Me.GroupBox2.Controls.Add(Me.lstExper)
        Me.GroupBox2.Controls.Add(Me.cmdArchive)
        Me.GroupBox2.Controls.Add(Me.flgOverWrite)
        Me.GroupBox2.Controls.Add(Me.flgProtocol)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 108)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(511, 324)
        Me.GroupBox2.TabIndex = 22
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Local Experiments"
        '
        'togAllExper
        '
        Me.togAllExper.AutoSize = True
        Me.togAllExper.Location = New System.Drawing.Point(258, 108)
        Me.togAllExper.Name = "togAllExper"
        Me.togAllExper.Size = New System.Drawing.Size(110, 17)
        Me.togAllExper.TabIndex = 55
        Me.togAllExper.Text = "Archive All Ready"
        Me.togAllExper.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(384, 50)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowse.TabIndex = 54
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'txtRoot
        '
        Me.txtRoot.Location = New System.Drawing.Point(6, 51)
        Me.txtRoot.Name = "txtRoot"
        Me.txtRoot.Size = New System.Drawing.Size(244, 20)
        Me.txtRoot.TabIndex = 53
        '
        'cmdRescan
        '
        Me.cmdRescan.Location = New System.Drawing.Point(258, 50)
        Me.cmdRescan.Name = "cmdRescan"
        Me.cmdRescan.Size = New System.Drawing.Size(120, 23)
        Me.cmdRescan.TabIndex = 52
        Me.cmdRescan.Text = "Rescan Local"
        Me.cmdRescan.UseVisualStyleBackColor = True
        '
        'cmdPurge
        '
        Me.cmdPurge.Location = New System.Drawing.Point(168, 104)
        Me.cmdPurge.Name = "cmdPurge"
        Me.cmdPurge.Size = New System.Drawing.Size(75, 23)
        Me.cmdPurge.TabIndex = 24
        Me.cmdPurge.Text = "Purge"
        Me.cmdPurge.UseVisualStyleBackColor = True
        '
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(258, 137)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(120, 21)
        Me.lstNCIUsers.TabIndex = 51
        '
        'lstNCIUser
        '
        Me.lstNCIUser.FormattingEnabled = True
        Me.lstNCIUser.Location = New System.Drawing.Point(258, 164)
        Me.lstNCIUser.Name = "lstNCIUser"
        Me.lstNCIUser.Size = New System.Drawing.Size(120, 121)
        Me.lstNCIUser.TabIndex = 50
        '
        'DatePicker
        '
        Me.DatePicker.Location = New System.Drawing.Point(6, 19)
        Me.DatePicker.Name = "DatePicker"
        Me.DatePicker.Size = New System.Drawing.Size(200, 20)
        Me.DatePicker.TabIndex = 49
        '
        'lstDates
        '
        Me.lstDates.FormattingEnabled = True
        Me.lstDates.Location = New System.Drawing.Point(6, 164)
        Me.lstDates.Name = "lstDates"
        Me.lstDates.Size = New System.Drawing.Size(129, 121)
        Me.lstDates.TabIndex = 48
        '
        'togAll
        '
        Me.togAll.AutoSize = True
        Me.togAll.Location = New System.Drawing.Point(258, 22)
        Me.togAll.Name = "togAll"
        Me.togAll.Size = New System.Drawing.Size(170, 17)
        Me.togAll.TabIndex = 47
        Me.togAll.Text = "All Experiments (or Days Back)"
        Me.togAll.UseVisualStyleBackColor = True
        '
        'txtDays
        '
        Me.txtDays.Location = New System.Drawing.Point(455, 19)
        Me.txtDays.Name = "txtDays"
        Me.txtDays.Size = New System.Drawing.Size(39, 20)
        Me.txtDays.TabIndex = 46
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(141, 164)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(109, 121)
        Me.lstUsers.TabIndex = 45
        '
        'progUpload
        '
        Me.progUpload.Location = New System.Drawing.Point(6, 291)
        Me.progUpload.Name = "progUpload"
        Me.progUpload.Size = New System.Drawing.Size(244, 23)
        Me.progUpload.TabIndex = 25
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(384, 164)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(120, 121)
        Me.lstRuns.TabIndex = 25
        '
        'togIncludeArchived
        '
        Me.togIncludeArchived.AutoSize = True
        Me.togIncludeArchived.Location = New System.Drawing.Point(18, 141)
        Me.togIncludeArchived.Name = "togIncludeArchived"
        Me.togIncludeArchived.Size = New System.Drawing.Size(106, 17)
        Me.togIncludeArchived.TabIndex = 42
        Me.togIncludeArchived.Text = "Include Archived"
        Me.togIncludeArchived.UseVisualStyleBackColor = True
        '
        'cmdExporeArchive
        '
        Me.cmdExporeArchive.Location = New System.Drawing.Point(87, 104)
        Me.cmdExporeArchive.Name = "cmdExporeArchive"
        Me.cmdExporeArchive.Size = New System.Drawing.Size(75, 23)
        Me.cmdExporeArchive.TabIndex = 40
        Me.cmdExporeArchive.Text = "Explore"
        Me.cmdExporeArchive.UseVisualStyleBackColor = True
        '
        'GroupBox6
        '
        Me.GroupBox6.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox6.Controls.Add(Me.lblStatus)
        Me.GroupBox6.Controls.Add(Me.lstStatus)
        Me.GroupBox6.Location = New System.Drawing.Point(8, 12)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(511, 90)
        Me.GroupBox6.TabIndex = 23
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Status"
        '
        'lblStatus
        '
        Me.lblStatus.Location = New System.Drawing.Point(6, 64)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(452, 20)
        Me.lblStatus.TabIndex = 13
        '
        'lstStatus
        '
        Me.lstStatus.FormattingEnabled = True
        Me.lstStatus.Location = New System.Drawing.Point(6, 16)
        Me.lstStatus.Name = "lstStatus"
        Me.lstStatus.Size = New System.Drawing.Size(452, 43)
        Me.lstStatus.TabIndex = 12
        '
        'GroupBox7
        '
        Me.GroupBox7.BackColor = System.Drawing.Color.Khaki
        Me.GroupBox7.Controls.Add(Me.cmdLocate)
        Me.GroupBox7.Controls.Add(Me.cmdVerification)
        Me.GroupBox7.Controls.Add(Me.cmdSettings)
        Me.GroupBox7.Controls.Add(Me.cmdFilter)
        Me.GroupBox7.Controls.Add(Me.cmdRemove)
        Me.GroupBox7.Controls.Add(Me.cmdRestore)
        Me.GroupBox7.Controls.Add(Me.cmdScan)
        Me.GroupBox7.Controls.Add(Me.cmdDVD)
        Me.GroupBox7.Controls.Add(Me.cmdHelp)
        Me.GroupBox7.Controls.Add(Me.cmdClose)
        Me.GroupBox7.Location = New System.Drawing.Point(8, 523)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(511, 79)
        Me.GroupBox7.TabIndex = 24
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Controls"
        '
        'cmdLocate
        '
        Me.cmdLocate.Location = New System.Drawing.Point(430, 12)
        Me.cmdLocate.Name = "cmdLocate"
        Me.cmdLocate.Size = New System.Drawing.Size(75, 23)
        Me.cmdLocate.TabIndex = 25
        Me.cmdLocate.Text = "Locate"
        Me.cmdLocate.UseVisualStyleBackColor = True
        '
        'cmdVerification
        '
        Me.cmdVerification.Location = New System.Drawing.Point(303, 41)
        Me.cmdVerification.Name = "cmdVerification"
        Me.cmdVerification.Size = New System.Drawing.Size(75, 23)
        Me.cmdVerification.TabIndex = 24
        Me.cmdVerification.Text = "Server Scan"
        Me.cmdVerification.UseVisualStyleBackColor = True
        '
        'cmdSettings
        '
        Me.cmdSettings.Location = New System.Drawing.Point(222, 41)
        Me.cmdSettings.Name = "cmdSettings"
        Me.cmdSettings.Size = New System.Drawing.Size(75, 23)
        Me.cmdSettings.TabIndex = 23
        Me.cmdSettings.Text = "Settings"
        Me.cmdSettings.UseVisualStyleBackColor = True
        '
        'cmdFilter
        '
        Me.cmdFilter.Location = New System.Drawing.Point(141, 41)
        Me.cmdFilter.Name = "cmdFilter"
        Me.cmdFilter.Size = New System.Drawing.Size(75, 23)
        Me.cmdFilter.TabIndex = 22
        Me.cmdFilter.Text = "Filter"
        Me.cmdFilter.UseVisualStyleBackColor = True
        '
        'cmdRemove
        '
        Me.cmdRemove.Location = New System.Drawing.Point(60, 41)
        Me.cmdRemove.Name = "cmdRemove"
        Me.cmdRemove.Size = New System.Drawing.Size(75, 23)
        Me.cmdRemove.TabIndex = 21
        Me.cmdRemove.Text = "Remove"
        Me.cmdRemove.UseVisualStyleBackColor = True
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(60, 12)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestore.TabIndex = 20
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'cmdScan
        '
        Me.cmdScan.Location = New System.Drawing.Point(141, 12)
        Me.cmdScan.Name = "cmdScan"
        Me.cmdScan.Size = New System.Drawing.Size(75, 23)
        Me.cmdScan.TabIndex = 19
        Me.cmdScan.Text = "Scan"
        Me.cmdScan.UseVisualStyleBackColor = True
        '
        'cmdDVD
        '
        Me.cmdDVD.Location = New System.Drawing.Point(222, 12)
        Me.cmdDVD.Name = "cmdDVD"
        Me.cmdDVD.Size = New System.Drawing.Size(75, 23)
        Me.cmdDVD.TabIndex = 18
        Me.cmdDVD.Text = "DVD"
        Me.cmdDVD.UseVisualStyleBackColor = True
        '
        'progOverall
        '
        Me.progOverall.Location = New System.Drawing.Point(258, 291)
        Me.progOverall.Name = "progOverall"
        Me.progOverall.Size = New System.Drawing.Size(247, 23)
        Me.progOverall.TabIndex = 56
        '
        'frmIsilonArchive
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(525, 609)
        Me.Controls.Add(Me.GroupBox7)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox4)
        Me.Name = "frmIsilonArchive"
        Me.Text = "Archive Control"
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblFreeSpace As System.Windows.Forms.Label
    Friend WithEvents lblTotalSpace As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents pbFreeRatio As System.Windows.Forms.ProgressBar
    Friend WithEvents cmdHelp As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents flgOverWrite As System.Windows.Forms.CheckBox
    Friend WithEvents flgProtocol As System.Windows.Forms.CheckBox
    Friend WithEvents lstExper As System.Windows.Forms.ComboBox
    Friend WithEvents cmdArchive As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdExporeArchive As System.Windows.Forms.Button
    Friend WithEvents cmdExploreServer As System.Windows.Forms.Button
    Friend WithEvents togIncludeArchived As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdRestore As System.Windows.Forms.Button
    Friend WithEvents cmdScan As System.Windows.Forms.Button
    Friend WithEvents cmdDVD As System.Windows.Forms.Button
    Friend WithEvents lstRuns As System.Windows.Forms.ListBox
    Friend WithEvents cmdRemove As System.Windows.Forms.Button
    Friend WithEvents progUpload As System.Windows.Forms.ProgressBar
    Friend WithEvents lstUsers As System.Windows.Forms.ListBox
    Friend WithEvents togAll As System.Windows.Forms.CheckBox
    Friend WithEvents txtDays As System.Windows.Forms.TextBox
    Friend WithEvents cmdFilter As System.Windows.Forms.Button
    Friend WithEvents lstDates As System.Windows.Forms.ListBox
    Friend WithEvents DatePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SpinScan As SpinningProgress
    Friend WithEvents cmdSettings As System.Windows.Forms.Button
    Friend WithEvents lstNCIUser As System.Windows.Forms.ListBox
    Friend WithEvents lstNCIUsers As System.Windows.Forms.ComboBox
    Friend WithEvents cmdPurge As System.Windows.Forms.Button
    Friend WithEvents cmdVerification As System.Windows.Forms.Button
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents cmdLocate As System.Windows.Forms.Button
    Friend WithEvents cmdRescan As System.Windows.Forms.Button
    Friend WithEvents lstStatus As System.Windows.Forms.ListBox
    Friend WithEvents lblStatus As System.Windows.Forms.TextBox
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents txtRoot As System.Windows.Forms.TextBox
    Friend WithEvents fbdSourceRoot As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents togAllExper As System.Windows.Forms.CheckBox
    Friend WithEvents progOverall As Windows.Forms.ProgressBar
End Class
