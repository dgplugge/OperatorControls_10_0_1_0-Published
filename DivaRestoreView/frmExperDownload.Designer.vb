<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExperDownload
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
        Me.lstTransferFiles = New System.Windows.Forms.ListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.togMachine = New System.Windows.Forms.CheckBox()
        Me.togDate = New System.Windows.Forms.CheckBox()
        Me.togYear = New System.Windows.Forms.CheckBox()
        Me.togRun = New System.Windows.Forms.CheckBox()
        Me.togAll = New System.Windows.Forms.CheckBox()
        Me.txtRoot = New System.Windows.Forms.TextBox()
        Me.togUser = New System.Windows.Forms.CheckBox()
        Me.cmdDownload = New System.Windows.Forms.Button()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.fbdLocalRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.txtFullTarget = New System.Windows.Forms.TextBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstTransferFiles
        '
        Me.lstTransferFiles.FormattingEnabled = True
        Me.lstTransferFiles.ItemHeight = 20
        Me.lstTransferFiles.Location = New System.Drawing.Point(13, 53)
        Me.lstTransferFiles.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstTransferFiles.Name = "lstTransferFiles"
        Me.lstTransferFiles.Size = New System.Drawing.Size(989, 204)
        Me.lstTransferFiles.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.pbTransfer)
        Me.GroupBox2.Controls.Add(Me.txtFullTarget)
        Me.GroupBox2.Controls.Add(Me.cmdClose)
        Me.GroupBox2.Controls.Add(Me.togMachine)
        Me.GroupBox2.Controls.Add(Me.togDate)
        Me.GroupBox2.Controls.Add(Me.togYear)
        Me.GroupBox2.Controls.Add(Me.togRun)
        Me.GroupBox2.Controls.Add(Me.togAll)
        Me.GroupBox2.Controls.Add(Me.txtRoot)
        Me.GroupBox2.Controls.Add(Me.togUser)
        Me.GroupBox2.Controls.Add(Me.cmdDownload)
        Me.GroupBox2.Controls.Add(Me.cmdBrowse)
        Me.GroupBox2.Location = New System.Drawing.Point(13, 267)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox2.Size = New System.Drawing.Size(989, 142)
        Me.GroupBox2.TabIndex = 16
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Restore to Select Location"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(852, 98)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(112, 35)
        Me.cmdClose.TabIndex = 17
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'togMachine
        '
        Me.togMachine.AutoSize = True
        Me.togMachine.Location = New System.Drawing.Point(123, 65)
        Me.togMachine.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togMachine.Name = "togMachine"
        Me.togMachine.Size = New System.Drawing.Size(95, 24)
        Me.togMachine.TabIndex = 16
        Me.togMachine.Text = "Machine"
        Me.togMachine.UseVisualStyleBackColor = True
        '
        'togDate
        '
        Me.togDate.AutoSize = True
        Me.togDate.Location = New System.Drawing.Point(387, 65)
        Me.togDate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togDate.Name = "togDate"
        Me.togDate.Size = New System.Drawing.Size(70, 24)
        Me.togDate.TabIndex = 15
        Me.togDate.Text = "Date"
        Me.togDate.UseVisualStyleBackColor = True
        '
        'togYear
        '
        Me.togYear.AutoSize = True
        Me.togYear.Location = New System.Drawing.Point(268, 65)
        Me.togYear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togYear.Name = "togYear"
        Me.togYear.Size = New System.Drawing.Size(69, 24)
        Me.togYear.TabIndex = 14
        Me.togYear.Text = "Year"
        Me.togYear.UseVisualStyleBackColor = True
        '
        'togRun
        '
        Me.togRun.AutoSize = True
        Me.togRun.Location = New System.Drawing.Point(626, 65)
        Me.togRun.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togRun.Name = "togRun"
        Me.togRun.Size = New System.Drawing.Size(65, 24)
        Me.togRun.TabIndex = 10
        Me.togRun.Text = "Run"
        Me.togRun.UseVisualStyleBackColor = True
        '
        'togAll
        '
        Me.togAll.AutoSize = True
        Me.togAll.Location = New System.Drawing.Point(21, 65)
        Me.togAll.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togAll.Name = "togAll"
        Me.togAll.Size = New System.Drawing.Size(52, 24)
        Me.togAll.TabIndex = 11
        Me.togAll.Text = "All"
        Me.togAll.UseVisualStyleBackColor = True
        '
        'txtRoot
        '
        Me.txtRoot.Location = New System.Drawing.Point(9, 25)
        Me.txtRoot.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtRoot.Name = "txtRoot"
        Me.txtRoot.Size = New System.Drawing.Size(209, 26)
        Me.txtRoot.TabIndex = 2
        '
        'togUser
        '
        Me.togUser.AutoSize = True
        Me.togUser.Location = New System.Drawing.Point(507, 65)
        Me.togUser.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.togUser.Name = "togUser"
        Me.togUser.Size = New System.Drawing.Size(69, 24)
        Me.togUser.TabIndex = 9
        Me.togUser.Text = "User"
        Me.togUser.UseVisualStyleBackColor = True
        '
        'cmdDownload
        '
        Me.cmdDownload.Location = New System.Drawing.Point(21, 98)
        Me.cmdDownload.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmdDownload.Name = "cmdDownload"
        Me.cmdDownload.Size = New System.Drawing.Size(112, 35)
        Me.cmdDownload.TabIndex = 5
        Me.cmdDownload.Text = "Download"
        Me.cmdDownload.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(225, 21)
        Me.cmdBrowse.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(112, 35)
        Me.cmdBrowse.TabIndex = 12
        Me.cmdBrowse.Text = "Change"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 12)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(990, 26)
        Me.txtStatus.TabIndex = 17
        '
        'txtFullTarget
        '
        Me.txtFullTarget.Location = New System.Drawing.Point(346, 25)
        Me.txtFullTarget.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFullTarget.Name = "txtFullTarget"
        Me.txtFullTarget.Size = New System.Drawing.Size(635, 26)
        Me.txtFullTarget.TabIndex = 18
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(140, 106)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(705, 21)
        Me.pbTransfer.TabIndex = 19
        '
        'frmExperDownload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gold
        Me.ClientSize = New System.Drawing.Size(1015, 420)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.lstTransferFiles)
        Me.Controls.Add(Me.GroupBox2)
        Me.Name = "frmExperDownload"
        Me.Text = "Experiment Download"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstTransferFiles As ListBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents togRun As CheckBox
    Friend WithEvents togAll As CheckBox
    Friend WithEvents txtRoot As TextBox
    Friend WithEvents togUser As CheckBox
    Friend WithEvents cmdDownload As Button
    Friend WithEvents cmdBrowse As Button
    Friend WithEvents togMachine As CheckBox
    Friend WithEvents togDate As CheckBox
    Friend WithEvents togYear As CheckBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents fbdLocalRoot As FolderBrowserDialog
    Friend WithEvents txtFullTarget As TextBox
    Friend WithEvents pbTransfer As ProgressBar
End Class
