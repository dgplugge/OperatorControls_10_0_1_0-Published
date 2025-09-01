<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDivaDownload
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
        Me.txtSource = New System.Windows.Forms.TextBox()
        Me.lstTransferFiles = New System.Windows.Forms.ListBox()
        Me.txtTarget = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.cmdDownload = New System.Windows.Forms.Button()
        Me.togYear = New System.Windows.Forms.CheckBox()
        Me.togDate = New System.Windows.Forms.CheckBox()
        Me.togMachine = New System.Windows.Forms.CheckBox()
        Me.togUser = New System.Windows.Forms.CheckBox()
        Me.togRun = New System.Windows.Forms.CheckBox()
        Me.togAll = New System.Windows.Forms.CheckBox()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.fbdRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdGoTo = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.CheckBox5 = New System.Windows.Forms.CheckBox()
        Me.txtOriginal = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdGoToOriginal = New System.Windows.Forms.Button()
        Me.cmdRestoreOriginal = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtSource
        '
        Me.txtSource.Location = New System.Drawing.Point(14, 19)
        Me.txtSource.Name = "txtSource"
        Me.txtSource.Size = New System.Drawing.Size(657, 20)
        Me.txtSource.TabIndex = 0
        '
        'lstTransferFiles
        '
        Me.lstTransferFiles.FormattingEnabled = True
        Me.lstTransferFiles.Location = New System.Drawing.Point(12, 61)
        Me.lstTransferFiles.Name = "lstTransferFiles"
        Me.lstTransferFiles.Size = New System.Drawing.Size(693, 134)
        Me.lstTransferFiles.TabIndex = 1
        '
        'txtTarget
        '
        Me.txtTarget.Location = New System.Drawing.Point(6, 16)
        Me.txtTarget.Name = "txtTarget"
        Me.txtTarget.Size = New System.Drawing.Size(677, 20)
        Me.txtTarget.TabIndex = 2
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(630, 446)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(14, 417)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(693, 23)
        Me.pbTransfer.TabIndex = 4
        '
        'cmdDownload
        '
        Me.cmdDownload.Location = New System.Drawing.Point(6, 93)
        Me.cmdDownload.Name = "cmdDownload"
        Me.cmdDownload.Size = New System.Drawing.Size(75, 23)
        Me.cmdDownload.TabIndex = 5
        Me.cmdDownload.Text = "Restore"
        Me.cmdDownload.UseVisualStyleBackColor = True
        '
        'togYear
        '
        Me.togYear.AutoSize = True
        Me.togYear.Location = New System.Drawing.Point(222, 246)
        Me.togYear.Name = "togYear"
        Me.togYear.Size = New System.Drawing.Size(48, 17)
        Me.togYear.TabIndex = 6
        Me.togYear.Text = "Year"
        Me.togYear.UseVisualStyleBackColor = True
        '
        'togDate
        '
        Me.togDate.AutoSize = True
        Me.togDate.Location = New System.Drawing.Point(308, 246)
        Me.togDate.Name = "togDate"
        Me.togDate.Size = New System.Drawing.Size(49, 17)
        Me.togDate.TabIndex = 7
        Me.togDate.Text = "Date"
        Me.togDate.UseVisualStyleBackColor = True
        '
        'togMachine
        '
        Me.togMachine.AutoSize = True
        Me.togMachine.Location = New System.Drawing.Point(127, 246)
        Me.togMachine.Name = "togMachine"
        Me.togMachine.Size = New System.Drawing.Size(67, 17)
        Me.togMachine.TabIndex = 8
        Me.togMachine.Text = "Machine"
        Me.togMachine.UseVisualStyleBackColor = True
        '
        'togUser
        '
        Me.togUser.AutoSize = True
        Me.togUser.Location = New System.Drawing.Point(376, 48)
        Me.togUser.Name = "togUser"
        Me.togUser.Size = New System.Drawing.Size(48, 17)
        Me.togUser.TabIndex = 9
        Me.togUser.Text = "User"
        Me.togUser.UseVisualStyleBackColor = True
        '
        'togRun
        '
        Me.togRun.AutoSize = True
        Me.togRun.Location = New System.Drawing.Point(461, 45)
        Me.togRun.Name = "togRun"
        Me.togRun.Size = New System.Drawing.Size(46, 17)
        Me.togRun.TabIndex = 10
        Me.togRun.Text = "Run"
        Me.togRun.UseVisualStyleBackColor = True
        '
        'togAll
        '
        Me.togAll.AutoSize = True
        Me.togAll.Location = New System.Drawing.Point(14, 45)
        Me.togAll.Name = "togAll"
        Me.togAll.Size = New System.Drawing.Size(37, 17)
        Me.togAll.TabIndex = 11
        Me.togAll.Text = "All"
        Me.togAll.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(6, 64)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowse.TabIndex = 12
        Me.cmdBrowse.Text = "Change"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'cmdGoTo
        '
        Me.cmdGoTo.Location = New System.Drawing.Point(608, 64)
        Me.cmdGoTo.Name = "cmdGoTo"
        Me.cmdGoTo.Size = New System.Drawing.Size(75, 23)
        Me.cmdGoTo.TabIndex = 13
        Me.cmdGoTo.Text = "Go To"
        Me.cmdGoTo.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtSource)
        Me.GroupBox1.Location = New System.Drawing.Point(12, -1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(693, 55)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Server Location"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.togRun)
        Me.GroupBox2.Controls.Add(Me.togAll)
        Me.GroupBox2.Controls.Add(Me.CheckBox5)
        Me.GroupBox2.Controls.Add(Me.txtTarget)
        Me.GroupBox2.Controls.Add(Me.togUser)
        Me.GroupBox2.Controls.Add(Me.cmdDownload)
        Me.GroupBox2.Controls.Add(Me.cmdGoTo)
        Me.GroupBox2.Controls.Add(Me.cmdBrowse)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 201)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(693, 126)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Restore to Select Location"
        '
        'CheckBox5
        '
        Me.CheckBox5.AutoSize = True
        Me.CheckBox5.Location = New System.Drawing.Point(376, 45)
        Me.CheckBox5.Name = "CheckBox5"
        Me.CheckBox5.Size = New System.Drawing.Size(48, 17)
        Me.CheckBox5.TabIndex = 9
        Me.CheckBox5.Text = "User"
        Me.CheckBox5.UseVisualStyleBackColor = True
        '
        'txtOriginal
        '
        Me.txtOriginal.Location = New System.Drawing.Point(6, 19)
        Me.txtOriginal.Name = "txtOriginal"
        Me.txtOriginal.Size = New System.Drawing.Size(677, 20)
        Me.txtOriginal.TabIndex = 14
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdGoToOriginal)
        Me.GroupBox3.Controls.Add(Me.cmdRestoreOriginal)
        Me.GroupBox3.Controls.Add(Me.txtOriginal)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 333)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(695, 78)
        Me.GroupBox3.TabIndex = 15
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Restore to Original Location"
        '
        'cmdGoToOriginal
        '
        Me.cmdGoToOriginal.Location = New System.Drawing.Point(608, 45)
        Me.cmdGoToOriginal.Name = "cmdGoToOriginal"
        Me.cmdGoToOriginal.Size = New System.Drawing.Size(75, 23)
        Me.cmdGoToOriginal.TabIndex = 14
        Me.cmdGoToOriginal.Text = "Go To"
        Me.cmdGoToOriginal.UseVisualStyleBackColor = True
        '
        'cmdRestoreOriginal
        '
        Me.cmdRestoreOriginal.Location = New System.Drawing.Point(6, 45)
        Me.cmdRestoreOriginal.Name = "cmdRestoreOriginal"
        Me.cmdRestoreOriginal.Size = New System.Drawing.Size(75, 23)
        Me.cmdRestoreOriginal.TabIndex = 14
        Me.cmdRestoreOriginal.Text = "Restore"
        Me.cmdRestoreOriginal.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(14, 447)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(610, 20)
        Me.txtStatus.TabIndex = 1
        '
        'frmDivaDownload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(719, 477)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.togMachine)
        Me.Controls.Add(Me.togDate)
        Me.Controls.Add(Me.togYear)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.pbTransfer)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstTransferFiles)
        Me.Controls.Add(Me.GroupBox2)
        Me.Name = "frmDivaDownload"
        Me.Text = " "
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtSource As System.Windows.Forms.TextBox
    Friend WithEvents lstTransferFiles As System.Windows.Forms.ListBox
    Friend WithEvents txtTarget As System.Windows.Forms.TextBox
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents pbTransfer As System.Windows.Forms.ProgressBar
    Friend WithEvents cmdDownload As System.Windows.Forms.Button
    Friend WithEvents togYear As System.Windows.Forms.CheckBox
    Friend WithEvents togDate As System.Windows.Forms.CheckBox
    Friend WithEvents togMachine As System.Windows.Forms.CheckBox
    Friend WithEvents togUser As System.Windows.Forms.CheckBox
    Friend WithEvents togRun As System.Windows.Forms.CheckBox
    Friend WithEvents togAll As System.Windows.Forms.CheckBox
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents fbdRoot As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents cmdGoTo As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox5 As System.Windows.Forms.CheckBox
    Friend WithEvents txtOriginal As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdRestoreOriginal As System.Windows.Forms.Button
    Friend WithEvents txtStatus As System.Windows.Forms.TextBox
    Friend WithEvents cmdGoToOriginal As System.Windows.Forms.Button
End Class
