<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminDiva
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
        Me.cmdAbortScan = New System.Windows.Forms.Button()
        Me.lstRootList = New System.Windows.Forms.ListBox()
        Me.cmdIsilonTransfer = New System.Windows.Forms.Button()
        Me.cmdQueue = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdDivaExperInfo = New System.Windows.Forms.Button()
        Me.cmdDivaExperLocation = New System.Windows.Forms.Button()
        Me.lstNciUsers = New System.Windows.Forms.ComboBox()
        Me.togDBRecord = New System.Windows.Forms.CheckBox()
        Me.togAllRoots = New System.Windows.Forms.CheckBox()
        Me.cmdDBCompare = New System.Windows.Forms.Button()
        Me.lstServerRoots = New System.Windows.Forms.ComboBox()
        Me.lstTables = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.togMissing = New System.Windows.Forms.CheckBox()
        Me.cmdScanDiva = New System.Windows.Forms.Button()
        Me.cmdInsert = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdProcessAll = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdInsertUserInfo = New System.Windows.Forms.Button()
        Me.cmdUserRecord = New System.Windows.Forms.Button()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.cmdProcess = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.cmdGlobalLocate = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdAbortScan
        '
        Me.cmdAbortScan.Location = New System.Drawing.Point(125, 66)
        Me.cmdAbortScan.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdAbortScan.Name = "cmdAbortScan"
        Me.cmdAbortScan.Size = New System.Drawing.Size(103, 19)
        Me.cmdAbortScan.TabIndex = 21
        Me.cmdAbortScan.Text = "Abort Scan"
        Me.cmdAbortScan.UseVisualStyleBackColor = True
        '
        'lstRootList
        '
        Me.lstRootList.FormattingEnabled = True
        Me.lstRootList.Location = New System.Drawing.Point(11, 226)
        Me.lstRootList.Margin = New System.Windows.Forms.Padding(2)
        Me.lstRootList.Name = "lstRootList"
        Me.lstRootList.Size = New System.Drawing.Size(640, 186)
        Me.lstRootList.TabIndex = 23
        '
        'cmdIsilonTransfer
        '
        Me.cmdIsilonTransfer.Location = New System.Drawing.Point(124, 17)
        Me.cmdIsilonTransfer.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdIsilonTransfer.Name = "cmdIsilonTransfer"
        Me.cmdIsilonTransfer.Size = New System.Drawing.Size(90, 19)
        Me.cmdIsilonTransfer.TabIndex = 11
        Me.cmdIsilonTransfer.Text = "Transfer"
        Me.cmdIsilonTransfer.UseVisualStyleBackColor = True
        '
        'cmdQueue
        '
        Me.cmdQueue.Location = New System.Drawing.Point(8, 18)
        Me.cmdQueue.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdQueue.Name = "cmdQueue"
        Me.cmdQueue.Size = New System.Drawing.Size(90, 19)
        Me.cmdQueue.TabIndex = 10
        Me.cmdQueue.Text = "Queue"
        Me.cmdQueue.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdIsilonTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdQueue)
        Me.GroupBox1.Location = New System.Drawing.Point(386, 11)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(260, 62)
        Me.GroupBox1.TabIndex = 26
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Isilon"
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
        'cmdDBCompare
        '
        Me.cmdDBCompare.Location = New System.Drawing.Point(251, 90)
        Me.cmdDBCompare.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdDBCompare.Name = "cmdDBCompare"
        Me.cmdDBCompare.Size = New System.Drawing.Size(115, 19)
        Me.cmdDBCompare.TabIndex = 12
        Me.cmdDBCompare.Text = "DB Compare"
        Me.cmdDBCompare.UseVisualStyleBackColor = True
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
        'lstTables
        '
        Me.lstTables.FormattingEnabled = True
        Me.lstTables.Location = New System.Drawing.Point(4, 39)
        Me.lstTables.Margin = New System.Windows.Forms.Padding(2)
        Me.lstTables.Name = "lstTables"
        Me.lstTables.Size = New System.Drawing.Size(236, 21)
        Me.lstTables.TabIndex = 6
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstTables)
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperInfo)
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperLocation)
        Me.GroupBox2.Location = New System.Drawing.Point(386, 75)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Size = New System.Drawing.Size(260, 67)
        Me.GroupBox2.TabIndex = 25
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Load Table"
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
        'cmdScanDiva
        '
        Me.cmdScanDiva.Location = New System.Drawing.Point(5, 66)
        Me.cmdScanDiva.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdScanDiva.Name = "cmdScanDiva"
        Me.cmdScanDiva.Size = New System.Drawing.Size(116, 19)
        Me.cmdScanDiva.TabIndex = 0
        Me.cmdScanDiva.Text = "Scan Diva"
        Me.cmdScanDiva.UseVisualStyleBackColor = True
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdAbortScan)
        Me.GroupBox3.Controls.Add(Me.lstNciUsers)
        Me.GroupBox3.Controls.Add(Me.togDBRecord)
        Me.GroupBox3.Controls.Add(Me.togAllRoots)
        Me.GroupBox3.Controls.Add(Me.cmdDBCompare)
        Me.GroupBox3.Controls.Add(Me.lstServerRoots)
        Me.GroupBox3.Controls.Add(Me.togMissing)
        Me.GroupBox3.Controls.Add(Me.cmdScanDiva)
        Me.GroupBox3.Controls.Add(Me.cmdProcessAll)
        Me.GroupBox3.Controls.Add(Me.cmdInsert)
        Me.GroupBox3.Location = New System.Drawing.Point(11, 11)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Size = New System.Drawing.Size(370, 119)
        Me.GroupBox3.TabIndex = 27
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Controls"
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
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(11, 203)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(640, 20)
        Me.txtStatus.TabIndex = 22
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
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cmdInsertUserInfo)
        Me.GroupBox4.Controls.Add(Me.cmdUserRecord)
        Me.GroupBox4.Controls.Add(Me.cmdVerify)
        Me.GroupBox4.Controls.Add(Me.cmdProcess)
        Me.GroupBox4.Location = New System.Drawing.Point(11, 134)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Size = New System.Drawing.Size(375, 41)
        Me.GroupBox4.TabIndex = 24
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Database"
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(11, 179)
        Me.pbTransfer.Margin = New System.Windows.Forms.Padding(2)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(639, 19)
        Me.pbTransfer.TabIndex = 28
        '
        'cmdGlobalLocate
        '
        Me.cmdGlobalLocate.Location = New System.Drawing.Point(510, 151)
        Me.cmdGlobalLocate.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdGlobalLocate.Name = "cmdGlobalLocate"
        Me.cmdGlobalLocate.Size = New System.Drawing.Size(116, 19)
        Me.cmdGlobalLocate.TabIndex = 29
        Me.cmdGlobalLocate.Text = "Global Locate"
        Me.cmdGlobalLocate.UseVisualStyleBackColor = True
        '
        'frmAdminDiva
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Coral
        Me.ClientSize = New System.Drawing.Size(661, 454)
        Me.Controls.Add(Me.cmdGlobalLocate)
        Me.Controls.Add(Me.lstRootList)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.pbTransfer)
        Me.Name = "frmAdminDiva"
        Me.Text = "frmAdminDiva"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdAbortScan As Button
    Friend WithEvents lstRootList As ListBox
    Friend WithEvents cmdIsilonTransfer As Button
    Friend WithEvents cmdQueue As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdDivaExperInfo As Button
    Friend WithEvents cmdDivaExperLocation As Button
    Friend WithEvents lstNciUsers As ComboBox
    Friend WithEvents togDBRecord As CheckBox
    Friend WithEvents togAllRoots As CheckBox
    Friend WithEvents cmdDBCompare As Button
    Friend WithEvents lstServerRoots As ComboBox
    Friend WithEvents lstTables As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents togMissing As CheckBox
    Friend WithEvents cmdScanDiva As Button
    Friend WithEvents cmdInsert As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdProcessAll As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdInsertUserInfo As Button
    Friend WithEvents cmdUserRecord As Button
    Friend WithEvents cmdVerify As Button
    Friend WithEvents cmdProcess As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents pbTransfer As ProgressBar
    Friend WithEvents cmdGlobalLocate As Button
End Class
