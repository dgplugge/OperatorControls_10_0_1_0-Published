<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrackerScan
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
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cmdInsertUserInfo = New System.Windows.Forms.Button()
        Me.cmdUserRecord = New System.Windows.Forms.Button()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.cmdProcess = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdCompare = New System.Windows.Forms.Button()
        Me.lstNciUsers = New System.Windows.Forms.ComboBox()
        Me.togDBRecord = New System.Windows.Forms.CheckBox()
        Me.togAllRoots = New System.Windows.Forms.CheckBox()
        Me.cmdScanReserved = New System.Windows.Forms.Button()
        Me.lstServerRoots = New System.Windows.Forms.ComboBox()
        Me.togMissing = New System.Windows.Forms.CheckBox()
        Me.cmdScanFcs = New System.Windows.Forms.Button()
        Me.cmdProcessAll = New System.Windows.Forms.Button()
        Me.cmdInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstTables = New System.Windows.Forms.ComboBox()
        Me.cmdDivaExperInfo = New System.Windows.Forms.Button()
        Me.cmdDivaExperLocation = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdArchiveIsilon = New System.Windows.Forms.Button()
        Me.cmdCheckIsilon = New System.Windows.Forms.Button()
        Me.lstRootList = New System.Windows.Forms.ListBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdAbortScan = New System.Windows.Forms.Button()
        Me.togDeepScan = New System.Windows.Forms.CheckBox()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(9, 178)
        Me.pbTransfer.Margin = New System.Windows.Forms.Padding(2)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(639, 19)
        Me.pbTransfer.TabIndex = 20
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cmdInsertUserInfo)
        Me.GroupBox4.Controls.Add(Me.cmdUserRecord)
        Me.GroupBox4.Controls.Add(Me.cmdVerify)
        Me.GroupBox4.Controls.Add(Me.cmdProcess)
        Me.GroupBox4.Location = New System.Drawing.Point(9, 133)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Size = New System.Drawing.Size(375, 41)
        Me.GroupBox4.TabIndex = 16
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Database"
        '
        'cmdInsertUserInfo
        '
        Me.cmdInsertUserInfo.Location = New System.Drawing.Point(280, 17)
        Me.cmdInsertUserInfo.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdInsertUserInfo.Name = "cmdInsertUserInfo"
        Me.cmdInsertUserInfo.Size = New System.Drawing.Size(90, 19)
        Me.cmdInsertUserInfo.TabIndex = 22
        Me.cmdInsertUserInfo.Text = "User Info"
        Me.cmdInsertUserInfo.UseVisualStyleBackColor = True
        '
        'cmdUserRecord
        '
        Me.cmdUserRecord.Location = New System.Drawing.Point(178, 17)
        Me.cmdUserRecord.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdUserRecord.Name = "cmdUserRecord"
        Me.cmdUserRecord.Size = New System.Drawing.Size(100, 19)
        Me.cmdUserRecord.TabIndex = 21
        Me.cmdUserRecord.Text = "User Record"
        Me.cmdUserRecord.UseVisualStyleBackColor = True
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(5, 17)
        Me.cmdVerify.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(74, 19)
        Me.cmdVerify.TabIndex = 7
        Me.cmdVerify.Text = "Verify Info"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'cmdProcess
        '
        Me.cmdProcess.Location = New System.Drawing.Point(84, 17)
        Me.cmdProcess.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdProcess.Name = "cmdProcess"
        Me.cmdProcess.Size = New System.Drawing.Size(90, 19)
        Me.cmdProcess.TabIndex = 8
        Me.cmdProcess.Text = "Fill Info"
        Me.cmdProcess.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.togDeepScan)
        Me.GroupBox3.Controls.Add(Me.cmdCompare)
        Me.GroupBox3.Controls.Add(Me.lstNciUsers)
        Me.GroupBox3.Controls.Add(Me.togDBRecord)
        Me.GroupBox3.Controls.Add(Me.togAllRoots)
        Me.GroupBox3.Controls.Add(Me.cmdScanReserved)
        Me.GroupBox3.Controls.Add(Me.lstServerRoots)
        Me.GroupBox3.Controls.Add(Me.togMissing)
        Me.GroupBox3.Controls.Add(Me.cmdScanFcs)
        Me.GroupBox3.Controls.Add(Me.cmdProcessAll)
        Me.GroupBox3.Controls.Add(Me.cmdInsert)
        Me.GroupBox3.Location = New System.Drawing.Point(9, 10)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Size = New System.Drawing.Size(370, 119)
        Me.GroupBox3.TabIndex = 19
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Controls"
        '
        'cmdCompare
        '
        Me.cmdCompare.Location = New System.Drawing.Point(251, 90)
        Me.cmdCompare.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdCompare.Name = "cmdCompare"
        Me.cmdCompare.Size = New System.Drawing.Size(115, 19)
        Me.cmdCompare.TabIndex = 16
        Me.cmdCompare.Text = "DB Compare"
        Me.cmdCompare.UseVisualStyleBackColor = True
        '
        'lstNciUsers
        '
        Me.lstNciUsers.FormattingEnabled = True
        Me.lstNciUsers.Location = New System.Drawing.Point(5, 90)
        Me.lstNciUsers.Name = "lstNciUsers"
        Me.lstNciUsers.Size = New System.Drawing.Size(121, 21)
        Me.lstNciUsers.TabIndex = 15
        '
        'togDBRecord
        '
        Me.togDBRecord.AutoSize = True
        Me.togDBRecord.Location = New System.Drawing.Point(94, 17)
        Me.togDBRecord.Name = "togDBRecord"
        Me.togDBRecord.Size = New System.Drawing.Size(101, 17)
        Me.togDBRecord.TabIndex = 14
        Me.togDBRecord.Text = "Insert Database"
        Me.togDBRecord.UseVisualStyleBackColor = True
        '
        'togAllRoots
        '
        Me.togAllRoots.AutoSize = True
        Me.togAllRoots.Location = New System.Drawing.Point(280, 18)
        Me.togAllRoots.Name = "togAllRoots"
        Me.togAllRoots.Size = New System.Drawing.Size(68, 17)
        Me.togAllRoots.TabIndex = 13
        Me.togAllRoots.Text = "All Roots"
        Me.togAllRoots.UseVisualStyleBackColor = True
        '
        'cmdScanReserved
        '
        Me.cmdScanReserved.Location = New System.Drawing.Point(126, 66)
        Me.cmdScanReserved.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdScanReserved.Name = "cmdScanReserved"
        Me.cmdScanReserved.Size = New System.Drawing.Size(120, 19)
        Me.cmdScanReserved.TabIndex = 12
        Me.cmdScanReserved.Text = "Scan Reserved"
        Me.cmdScanReserved.UseVisualStyleBackColor = True
        '
        'lstServerRoots
        '
        Me.lstServerRoots.FormattingEnabled = True
        Me.lstServerRoots.Location = New System.Drawing.Point(5, 41)
        Me.lstServerRoots.Margin = New System.Windows.Forms.Padding(2)
        Me.lstServerRoots.Name = "lstServerRoots"
        Me.lstServerRoots.Size = New System.Drawing.Size(362, 21)
        Me.lstServerRoots.TabIndex = 11
        '
        'togMissing
        '
        Me.togMissing.AutoSize = True
        Me.togMissing.Location = New System.Drawing.Point(200, 17)
        Me.togMissing.Margin = New System.Windows.Forms.Padding(2)
        Me.togMissing.Name = "togMissing"
        Me.togMissing.Size = New System.Drawing.Size(61, 17)
        Me.togMissing.TabIndex = 10
        Me.togMissing.Text = "Missing"
        Me.togMissing.UseVisualStyleBackColor = True
        '
        'cmdScanFcs
        '
        Me.cmdScanFcs.Location = New System.Drawing.Point(5, 66)
        Me.cmdScanFcs.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdScanFcs.Name = "cmdScanFcs"
        Me.cmdScanFcs.Size = New System.Drawing.Size(116, 19)
        Me.cmdScanFcs.TabIndex = 0
        Me.cmdScanFcs.Text = "Scan Fcs"
        Me.cmdScanFcs.UseVisualStyleBackColor = True
        '
        'cmdProcessAll
        '
        Me.cmdProcessAll.Location = New System.Drawing.Point(251, 66)
        Me.cmdProcessAll.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdProcessAll.Name = "cmdProcessAll"
        Me.cmdProcessAll.Size = New System.Drawing.Size(115, 19)
        Me.cmdProcessAll.TabIndex = 9
        Me.cmdProcessAll.Text = "ProcessAll"
        Me.cmdProcessAll.UseVisualStyleBackColor = True
        '
        'cmdInsert
        '
        Me.cmdInsert.Location = New System.Drawing.Point(5, 17)
        Me.cmdInsert.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdInsert.Name = "cmdInsert"
        Me.cmdInsert.Size = New System.Drawing.Size(74, 19)
        Me.cmdInsert.TabIndex = 6
        Me.cmdInsert.Text = "Insert"
        Me.cmdInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstTables)
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperInfo)
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperLocation)
        Me.GroupBox2.Location = New System.Drawing.Point(388, 74)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Size = New System.Drawing.Size(260, 67)
        Me.GroupBox2.TabIndex = 17
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Load Table"
        '
        'lstTables
        '
        Me.lstTables.FormattingEnabled = True
        Me.lstTables.Location = New System.Drawing.Point(4, 39)
        Me.lstTables.Margin = New System.Windows.Forms.Padding(2)
        Me.lstTables.Name = "lstTables"
        Me.lstTables.Size = New System.Drawing.Size(236, 21)
        Me.lstTables.TabIndex = 6
        '
        'cmdDivaExperInfo
        '
        Me.cmdDivaExperInfo.Location = New System.Drawing.Point(4, 17)
        Me.cmdDivaExperInfo.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdDivaExperInfo.Name = "cmdDivaExperInfo"
        Me.cmdDivaExperInfo.Size = New System.Drawing.Size(116, 19)
        Me.cmdDivaExperInfo.TabIndex = 3
        Me.cmdDivaExperInfo.Text = "Diva Exper Info"
        Me.cmdDivaExperInfo.UseVisualStyleBackColor = True
        '
        'cmdDivaExperLocation
        '
        Me.cmdDivaExperLocation.Location = New System.Drawing.Point(124, 16)
        Me.cmdDivaExperLocation.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdDivaExperLocation.Name = "cmdDivaExperLocation"
        Me.cmdDivaExperLocation.Size = New System.Drawing.Size(116, 19)
        Me.cmdDivaExperLocation.TabIndex = 5
        Me.cmdDivaExperLocation.Text = "Diva Exper Location"
        Me.cmdDivaExperLocation.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdArchiveIsilon)
        Me.GroupBox1.Controls.Add(Me.cmdCheckIsilon)
        Me.GroupBox1.Location = New System.Drawing.Point(384, 10)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(260, 43)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Isilon"
        '
        'cmdArchiveIsilon
        '
        Me.cmdArchiveIsilon.Location = New System.Drawing.Point(124, 17)
        Me.cmdArchiveIsilon.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdArchiveIsilon.Name = "cmdArchiveIsilon"
        Me.cmdArchiveIsilon.Size = New System.Drawing.Size(90, 19)
        Me.cmdArchiveIsilon.TabIndex = 11
        Me.cmdArchiveIsilon.Text = "Isilon Archive"
        Me.cmdArchiveIsilon.UseVisualStyleBackColor = True
        '
        'cmdCheckIsilon
        '
        Me.cmdCheckIsilon.Location = New System.Drawing.Point(4, 17)
        Me.cmdCheckIsilon.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdCheckIsilon.Name = "cmdCheckIsilon"
        Me.cmdCheckIsilon.Size = New System.Drawing.Size(90, 19)
        Me.cmdCheckIsilon.TabIndex = 10
        Me.cmdCheckIsilon.Text = "Check Isilon"
        Me.cmdCheckIsilon.UseVisualStyleBackColor = True
        '
        'lstRootList
        '
        Me.lstRootList.FormattingEnabled = True
        Me.lstRootList.Location = New System.Drawing.Point(9, 225)
        Me.lstRootList.Margin = New System.Windows.Forms.Padding(2)
        Me.lstRootList.Name = "lstRootList"
        Me.lstRootList.Size = New System.Drawing.Size(640, 186)
        Me.lstRootList.TabIndex = 15
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(9, 202)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(640, 20)
        Me.txtStatus.TabIndex = 14
        '
        'cmdAbortScan
        '
        Me.cmdAbortScan.Location = New System.Drawing.Point(388, 50)
        Me.cmdAbortScan.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdAbortScan.Name = "cmdAbortScan"
        Me.cmdAbortScan.Size = New System.Drawing.Size(90, 19)
        Me.cmdAbortScan.TabIndex = 13
        Me.cmdAbortScan.Text = "Abort Scan"
        Me.cmdAbortScan.UseVisualStyleBackColor = True
        '
        'togDeepScan
        '
        Me.togDeepScan.AutoSize = True
        Me.togDeepScan.Location = New System.Drawing.Point(132, 92)
        Me.togDeepScan.Name = "togDeepScan"
        Me.togDeepScan.Size = New System.Drawing.Size(80, 17)
        Me.togDeepScan.TabIndex = 17
        Me.togDeepScan.Text = "Deep Scan"
        Me.togDeepScan.UseVisualStyleBackColor = True
        '
        'frmTrackerScan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SkyBlue
        Me.ClientSize = New System.Drawing.Size(659, 438)
        Me.Controls.Add(Me.cmdAbortScan)
        Me.Controls.Add(Me.pbTransfer)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lstRootList)
        Me.Controls.Add(Me.txtStatus)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmTrackerScan"
        Me.Text = "FCS Runs"
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pbTransfer As ProgressBar
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents cmdVerify As Button
    Friend WithEvents cmdProcess As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents togMissing As CheckBox
    Friend WithEvents cmdScanFcs As Button
    Friend WithEvents cmdProcessAll As Button
    Friend WithEvents cmdInsert As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdDivaExperInfo As Button
    Friend WithEvents cmdDivaExperLocation As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdArchiveIsilon As Button
    Friend WithEvents cmdCheckIsilon As Button
    Friend WithEvents lstRootList As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents lstServerRoots As ComboBox
    Friend WithEvents cmdUserRecord As Button
    Friend WithEvents cmdScanReserved As Button
    Friend WithEvents cmdAbortScan As Button
    Friend WithEvents cmdInsertUserInfo As Button
    Friend WithEvents lstTables As ComboBox
    Friend WithEvents togAllRoots As CheckBox
    Friend WithEvents togDBRecord As CheckBox
    Friend WithEvents lstNciUsers As ComboBox
    Friend WithEvents cmdCompare As Button
    Friend WithEvents togDeepScan As CheckBox
End Class
