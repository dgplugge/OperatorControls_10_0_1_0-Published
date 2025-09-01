<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDivaLocalScan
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
        Me.cmdAbort = New System.Windows.Forms.Button()
        Me.cmdRecordPath = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.cmdScanDrive = New System.Windows.Forms.Button()
        Me.lstDrives = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstExperiments = New System.Windows.Forms.ListBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.togChksumFlag = New System.Windows.Forms.CheckBox()
        Me.togDivaFlag = New System.Windows.Forms.CheckBox()
        Me.cmdRecordChecksum = New System.Windows.Forms.Button()
        Me.cmdCalcChecksum = New System.Windows.Forms.Button()
        Me.cmdRecordInfo = New System.Windows.Forms.Button()
        Me.cmdReadXml = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cmdScanUNC = New System.Windows.Forms.Button()
        Me.cmdBrowseUNC = New System.Windows.Forms.Button()
        Me.txtNetworkPath = New System.Windows.Forms.TextBox()
        Me.fbdUNCPathRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdeUNCRecord = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdAbort)
        Me.GroupBox1.Controls.Add(Me.cmdRecordPath)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.pbTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdScanDrive)
        Me.GroupBox1.Controls.Add(Me.lstDrives)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(657, 101)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Drives"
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
        'cmdRecordPath
        '
        Me.cmdRecordPath.Location = New System.Drawing.Point(227, 19)
        Me.cmdRecordPath.Name = "cmdRecordPath"
        Me.cmdRecordPath.Size = New System.Drawing.Size(88, 23)
        Me.cmdRecordPath.TabIndex = 32
        Me.cmdRecordPath.Text = "Record"
        Me.cmdRecordPath.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(6, 71)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(640, 20)
        Me.txtStatus.TabIndex = 29
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(6, 47)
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
        Me.cmdClose.Location = New System.Drawing.Point(583, 532)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstExperiments)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 309)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(657, 217)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Experiments"
        '
        'lstExperiments
        '
        Me.lstExperiments.FormattingEnabled = True
        Me.lstExperiments.Location = New System.Drawing.Point(6, 18)
        Me.lstExperiments.Margin = New System.Windows.Forms.Padding(2)
        Me.lstExperiments.Name = "lstExperiments"
        Me.lstExperiments.Size = New System.Drawing.Size(640, 186)
        Me.lstExperiments.TabIndex = 31
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.togChksumFlag)
        Me.GroupBox3.Controls.Add(Me.togDivaFlag)
        Me.GroupBox3.Controls.Add(Me.cmdRecordChecksum)
        Me.GroupBox3.Controls.Add(Me.cmdCalcChecksum)
        Me.GroupBox3.Controls.Add(Me.cmdRecordInfo)
        Me.GroupBox3.Controls.Add(Me.cmdReadXml)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 123)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(658, 50)
        Me.GroupBox3.TabIndex = 34
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Process Experiments"
        '
        'togChksumFlag
        '
        Me.togChksumFlag.AutoSize = True
        Me.togChksumFlag.Location = New System.Drawing.Point(556, 23)
        Me.togChksumFlag.Name = "togChksumFlag"
        Me.togChksumFlag.Size = New System.Drawing.Size(76, 17)
        Me.togChksumFlag.TabIndex = 38
        Me.togChksumFlag.Text = "Checksum"
        Me.togChksumFlag.UseVisualStyleBackColor = True
        '
        'togDivaFlag
        '
        Me.togDivaFlag.AutoSize = True
        Me.togDivaFlag.Location = New System.Drawing.Point(481, 23)
        Me.togDivaFlag.Name = "togDivaFlag"
        Me.togDivaFlag.Size = New System.Drawing.Size(69, 17)
        Me.togDivaFlag.TabIndex = 35
        Me.togDivaFlag.Text = "Diva Info"
        Me.togDivaFlag.UseVisualStyleBackColor = True
        '
        'cmdRecordChecksum
        '
        Me.cmdRecordChecksum.Location = New System.Drawing.Point(354, 19)
        Me.cmdRecordChecksum.Name = "cmdRecordChecksum"
        Me.cmdRecordChecksum.Size = New System.Drawing.Size(121, 23)
        Me.cmdRecordChecksum.TabIndex = 37
        Me.cmdRecordChecksum.Text = "Record Checksum"
        Me.cmdRecordChecksum.UseVisualStyleBackColor = True
        '
        'cmdCalcChecksum
        '
        Me.cmdCalcChecksum.Location = New System.Drawing.Point(227, 19)
        Me.cmdCalcChecksum.Name = "cmdCalcChecksum"
        Me.cmdCalcChecksum.Size = New System.Drawing.Size(121, 23)
        Me.cmdCalcChecksum.TabIndex = 36
        Me.cmdCalcChecksum.Text = "Calc Checksum"
        Me.cmdCalcChecksum.UseVisualStyleBackColor = True
        '
        'cmdRecordInfo
        '
        Me.cmdRecordInfo.Location = New System.Drawing.Point(100, 19)
        Me.cmdRecordInfo.Name = "cmdRecordInfo"
        Me.cmdRecordInfo.Size = New System.Drawing.Size(121, 23)
        Me.cmdRecordInfo.TabIndex = 35
        Me.cmdRecordInfo.Text = "Record Info"
        Me.cmdRecordInfo.UseVisualStyleBackColor = True
        '
        'cmdReadXml
        '
        Me.cmdReadXml.Location = New System.Drawing.Point(6, 19)
        Me.cmdReadXml.Name = "cmdReadXml"
        Me.cmdReadXml.Size = New System.Drawing.Size(88, 23)
        Me.cmdReadXml.TabIndex = 34
        Me.cmdReadXml.Text = "Read Xml"
        Me.cmdReadXml.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cmdeUNCRecord)
        Me.GroupBox4.Controls.Add(Me.cmdScanUNC)
        Me.GroupBox4.Controls.Add(Me.cmdBrowseUNC)
        Me.GroupBox4.Controls.Add(Me.txtNetworkPath)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 179)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(657, 100)
        Me.GroupBox4.TabIndex = 34
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Network Path"
        '
        'cmdScanUNC
        '
        Me.cmdScanUNC.Location = New System.Drawing.Point(462, 43)
        Me.cmdScanUNC.Name = "cmdScanUNC"
        Me.cmdScanUNC.Size = New System.Drawing.Size(88, 23)
        Me.cmdScanUNC.TabIndex = 35
        Me.cmdScanUNC.Text = "Scan"
        Me.cmdScanUNC.UseVisualStyleBackColor = True
        '
        'cmdBrowseUNC
        '
        Me.cmdBrowseUNC.Location = New System.Drawing.Point(556, 43)
        Me.cmdBrowseUNC.Name = "cmdBrowseUNC"
        Me.cmdBrowseUNC.Size = New System.Drawing.Size(88, 23)
        Me.cmdBrowseUNC.TabIndex = 34
        Me.cmdBrowseUNC.Text = "Browse"
        Me.cmdBrowseUNC.UseVisualStyleBackColor = True
        '
        'txtNetworkPath
        '
        Me.txtNetworkPath.Location = New System.Drawing.Point(6, 18)
        Me.txtNetworkPath.Margin = New System.Windows.Forms.Padding(2)
        Me.txtNetworkPath.Name = "txtNetworkPath"
        Me.txtNetworkPath.Size = New System.Drawing.Size(640, 20)
        Me.txtNetworkPath.TabIndex = 34
        '
        'cmdeUNCRecord
        '
        Me.cmdeUNCRecord.Location = New System.Drawing.Point(368, 43)
        Me.cmdeUNCRecord.Name = "cmdeUNCRecord"
        Me.cmdeUNCRecord.Size = New System.Drawing.Size(88, 23)
        Me.cmdeUNCRecord.TabIndex = 36
        Me.cmdeUNCRecord.Text = "Record"
        Me.cmdeUNCRecord.UseVisualStyleBackColor = True
        '
        'frmDivaLocalScan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PapayaWhip
        Me.ClientSize = New System.Drawing.Size(682, 561)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDivaLocalScan"
        Me.Text = "Local Diva Scan"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstDrives As ComboBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdScanDrive As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents pbTransfer As ProgressBar
    Friend WithEvents cmdRecordPath As Button
    Friend WithEvents cmdAbort As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstExperiments As ListBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdRecordInfo As Button
    Friend WithEvents cmdReadXml As Button
    Friend WithEvents cmdCalcChecksum As Button
    Friend WithEvents cmdRecordChecksum As Button
    Friend WithEvents togChksumFlag As CheckBox
    Friend WithEvents togDivaFlag As CheckBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents cmdScanUNC As Button
    Friend WithEvents cmdBrowseUNC As Button
    Friend WithEvents txtNetworkPath As TextBox
    Friend WithEvents fbdUNCPathRoot As FolderBrowserDialog
    Friend WithEvents cmdeUNCRecord As Button
End Class
