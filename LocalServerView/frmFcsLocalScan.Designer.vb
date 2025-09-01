<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFcsLocalScan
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
        Me.cmdRecordChecksum = New System.Windows.Forms.Button()
        Me.cmdCalcChecksum = New System.Windows.Forms.Button()
        Me.cmdFcsInfoScan = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdRecordUser = New System.Windows.Forms.Button()
        Me.cmdUserScan = New System.Windows.Forms.Button()
        Me.cmdRecordInfo = New System.Windows.Forms.Button()
        Me.lstFcsRuns = New System.Windows.Forms.ListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdAbort = New System.Windows.Forms.Button()
        Me.cmdRecordNewPath = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.cmdScanDrive = New System.Windows.Forms.Button()
        Me.lstDrives = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdValidateDB = New System.Windows.Forms.Button()
        Me.togUserFlag = New System.Windows.Forms.CheckBox()
        Me.togNewPathFlag = New System.Windows.Forms.CheckBox()
        Me.togChksumFlag = New System.Windows.Forms.CheckBox()
        Me.togFcsFlag = New System.Windows.Forms.CheckBox()
        Me.cmdPurgeDB = New System.Windows.Forms.Button()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdRecordChecksum
        '
        Me.cmdRecordChecksum.Location = New System.Drawing.Point(321, 19)
        Me.cmdRecordChecksum.Name = "cmdRecordChecksum"
        Me.cmdRecordChecksum.Size = New System.Drawing.Size(113, 23)
        Me.cmdRecordChecksum.TabIndex = 37
        Me.cmdRecordChecksum.Text = "Record Checksum"
        Me.cmdRecordChecksum.UseVisualStyleBackColor = True
        '
        'cmdCalcChecksum
        '
        Me.cmdCalcChecksum.Location = New System.Drawing.Point(208, 19)
        Me.cmdCalcChecksum.Name = "cmdCalcChecksum"
        Me.cmdCalcChecksum.Size = New System.Drawing.Size(107, 23)
        Me.cmdCalcChecksum.TabIndex = 36
        Me.cmdCalcChecksum.Text = "Calc Checksum"
        Me.cmdCalcChecksum.UseVisualStyleBackColor = True
        '
        'cmdFcsInfoScan
        '
        Me.cmdFcsInfoScan.Location = New System.Drawing.Point(6, 19)
        Me.cmdFcsInfoScan.Name = "cmdFcsInfoScan"
        Me.cmdFcsInfoScan.Size = New System.Drawing.Size(88, 23)
        Me.cmdFcsInfoScan.TabIndex = 34
        Me.cmdFcsInfoScan.Text = "Fcs Info"
        Me.cmdFcsInfoScan.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdRecordUser)
        Me.GroupBox3.Controls.Add(Me.cmdUserScan)
        Me.GroupBox3.Controls.Add(Me.cmdRecordChecksum)
        Me.GroupBox3.Controls.Add(Me.cmdCalcChecksum)
        Me.GroupBox3.Controls.Add(Me.cmdRecordInfo)
        Me.GroupBox3.Controls.Add(Me.cmdFcsInfoScan)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 123)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(658, 50)
        Me.GroupBox3.TabIndex = 38
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Process Experiments"
        '
        'cmdRecordUser
        '
        Me.cmdRecordUser.Location = New System.Drawing.Point(534, 19)
        Me.cmdRecordUser.Name = "cmdRecordUser"
        Me.cmdRecordUser.Size = New System.Drawing.Size(88, 23)
        Me.cmdRecordUser.TabIndex = 39
        Me.cmdRecordUser.Text = "Record User"
        Me.cmdRecordUser.UseVisualStyleBackColor = True
        '
        'cmdUserScan
        '
        Me.cmdUserScan.Location = New System.Drawing.Point(440, 19)
        Me.cmdUserScan.Name = "cmdUserScan"
        Me.cmdUserScan.Size = New System.Drawing.Size(88, 23)
        Me.cmdUserScan.TabIndex = 38
        Me.cmdUserScan.Text = "User Scan"
        Me.cmdUserScan.UseVisualStyleBackColor = True
        '
        'cmdRecordInfo
        '
        Me.cmdRecordInfo.Location = New System.Drawing.Point(100, 19)
        Me.cmdRecordInfo.Name = "cmdRecordInfo"
        Me.cmdRecordInfo.Size = New System.Drawing.Size(102, 23)
        Me.cmdRecordInfo.TabIndex = 35
        Me.cmdRecordInfo.Text = "Record Info"
        Me.cmdRecordInfo.UseVisualStyleBackColor = True
        '
        'lstFcsRuns
        '
        Me.lstFcsRuns.FormattingEnabled = True
        Me.lstFcsRuns.Location = New System.Drawing.Point(6, 18)
        Me.lstFcsRuns.Margin = New System.Windows.Forms.Padding(2)
        Me.lstFcsRuns.Name = "lstFcsRuns"
        Me.lstFcsRuns.Size = New System.Drawing.Size(640, 186)
        Me.lstFcsRuns.TabIndex = 31
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstFcsRuns)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 179)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(657, 217)
        Me.GroupBox2.TabIndex = 37
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Experiments"
        '
        'cmdAbort
        '
        Me.cmdAbort.Location = New System.Drawing.Point(321, 19)
        Me.cmdAbort.Name = "cmdAbort"
        Me.cmdAbort.Size = New System.Drawing.Size(88, 23)
        Me.cmdAbort.TabIndex = 33
        Me.cmdAbort.Text = "Abort"
        Me.cmdAbort.UseVisualStyleBackColor = True
        '
        'cmdRecordNewPath
        '
        Me.cmdRecordNewPath.Location = New System.Drawing.Point(227, 19)
        Me.cmdRecordNewPath.Name = "cmdRecordNewPath"
        Me.cmdRecordNewPath.Size = New System.Drawing.Size(88, 23)
        Me.cmdRecordNewPath.TabIndex = 32
        Me.cmdRecordNewPath.Text = "Record"
        Me.cmdRecordNewPath.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(6, 85)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(640, 20)
        Me.txtStatus.TabIndex = 29
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(6, 61)
        Me.pbTransfer.Margin = New System.Windows.Forms.Padding(2)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(639, 19)
        Me.pbTransfer.TabIndex = 31
        '
        'cmdScanDrive
        '
        Me.cmdScanDrive.Location = New System.Drawing.Point(133, 19)
        Me.cmdScanDrive.Name = "cmdScanDrive"
        Me.cmdScanDrive.Size = New System.Drawing.Size(88, 23)
        Me.cmdScanDrive.TabIndex = 1
        Me.cmdScanDrive.Text = "Scan Drive"
        Me.cmdScanDrive.UseVisualStyleBackColor = True
        '
        'lstDrives
        '
        Me.lstDrives.FormattingEnabled = True
        Me.lstDrives.Location = New System.Drawing.Point(6, 19)
        Me.lstDrives.Name = "lstDrives"
        Me.lstDrives.Size = New System.Drawing.Size(121, 21)
        Me.lstDrives.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(582, 402)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 36
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdPurgeDB)
        Me.GroupBox1.Controls.Add(Me.cmdValidateDB)
        Me.GroupBox1.Controls.Add(Me.togUserFlag)
        Me.GroupBox1.Controls.Add(Me.togNewPathFlag)
        Me.GroupBox1.Controls.Add(Me.togChksumFlag)
        Me.GroupBox1.Controls.Add(Me.togFcsFlag)
        Me.GroupBox1.Controls.Add(Me.cmdAbort)
        Me.GroupBox1.Controls.Add(Me.cmdRecordNewPath)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.pbTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdScanDrive)
        Me.GroupBox1.Controls.Add(Me.lstDrives)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(657, 113)
        Me.GroupBox1.TabIndex = 35
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Drives"
        '
        'cmdValidateDB
        '
        Me.cmdValidateDB.Location = New System.Drawing.Point(557, 10)
        Me.cmdValidateDB.Name = "cmdValidateDB"
        Me.cmdValidateDB.Size = New System.Drawing.Size(88, 23)
        Me.cmdValidateDB.TabIndex = 43
        Me.cmdValidateDB.Text = "Validate DB"
        Me.cmdValidateDB.UseVisualStyleBackColor = True
        '
        'togUserFlag
        '
        Me.togUserFlag.AutoSize = True
        Me.togUserFlag.Location = New System.Drawing.Point(494, 39)
        Me.togUserFlag.Name = "togUserFlag"
        Me.togUserFlag.Size = New System.Drawing.Size(48, 17)
        Me.togUserFlag.TabIndex = 42
        Me.togUserFlag.Text = "User"
        Me.togUserFlag.UseVisualStyleBackColor = True
        '
        'togNewPathFlag
        '
        Me.togNewPathFlag.AutoSize = True
        Me.togNewPathFlag.Location = New System.Drawing.Point(415, 16)
        Me.togNewPathFlag.Name = "togNewPathFlag"
        Me.togNewPathFlag.Size = New System.Drawing.Size(73, 17)
        Me.togNewPathFlag.TabIndex = 41
        Me.togNewPathFlag.Text = "New Path"
        Me.togNewPathFlag.UseVisualStyleBackColor = True
        '
        'togChksumFlag
        '
        Me.togChksumFlag.AutoSize = True
        Me.togChksumFlag.Location = New System.Drawing.Point(415, 39)
        Me.togChksumFlag.Name = "togChksumFlag"
        Me.togChksumFlag.Size = New System.Drawing.Size(76, 17)
        Me.togChksumFlag.TabIndex = 40
        Me.togChksumFlag.Text = "Checksum"
        Me.togChksumFlag.UseVisualStyleBackColor = True
        '
        'togFcsFlag
        '
        Me.togFcsFlag.AutoSize = True
        Me.togFcsFlag.Location = New System.Drawing.Point(494, 16)
        Me.togFcsFlag.Name = "togFcsFlag"
        Me.togFcsFlag.Size = New System.Drawing.Size(64, 17)
        Me.togFcsFlag.TabIndex = 39
        Me.togFcsFlag.Text = "Fcs Info"
        Me.togFcsFlag.UseVisualStyleBackColor = True
        '
        'cmdPurgeDB
        '
        Me.cmdPurgeDB.Location = New System.Drawing.Point(557, 35)
        Me.cmdPurgeDB.Name = "cmdPurgeDB"
        Me.cmdPurgeDB.Size = New System.Drawing.Size(88, 23)
        Me.cmdPurgeDB.TabIndex = 44
        Me.cmdPurgeDB.Text = "Purge DB"
        Me.cmdPurgeDB.UseVisualStyleBackColor = True
        '
        'frmFcsLocalScan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PapayaWhip
        Me.ClientSize = New System.Drawing.Size(680, 432)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmFcsLocalScan"
        Me.Text = "Fcs Local Scan"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdRecordChecksum As Button
    Friend WithEvents cmdCalcChecksum As Button
    Friend WithEvents cmdFcsInfoScan As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdRecordInfo As Button
    Friend WithEvents lstFcsRuns As ListBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdAbort As Button
    Friend WithEvents cmdRecordNewPath As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents pbTransfer As ProgressBar
    Friend WithEvents cmdScanDrive As Button
    Friend WithEvents lstDrives As ComboBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents togNewPathFlag As CheckBox
    Friend WithEvents togChksumFlag As CheckBox
    Friend WithEvents togFcsFlag As CheckBox
    Friend WithEvents togUserFlag As CheckBox
    Friend WithEvents cmdRecordUser As Button
    Friend WithEvents cmdUserScan As Button
    Friend WithEvents cmdValidateDB As Button
    Friend WithEvents cmdPurgeDB As Button
End Class
