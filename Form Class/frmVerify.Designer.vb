<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerify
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
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.txtTransferStatus = New System.Windows.Forms.TextBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.lstTransferFiles = New System.Windows.Forms.ComboBox()
        Me.cmdEmail = New System.Windows.Forms.Button()
        Me.lstExistingRuns = New System.Windows.Forms.ComboBox()
        Me.cmdSelect = New System.Windows.Forms.Button()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.fbdFCSData = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdClear)
        Me.GroupBox1.Controls.Add(Me.txtTransferStatus)
        Me.GroupBox1.Controls.Add(Me.pbTransfer)
        Me.GroupBox1.Controls.Add(Me.cmdVerify)
        Me.GroupBox1.Controls.Add(Me.lstTransferFiles)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 67)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(395, 112)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "EIB Flow Server"
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(314, 45)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(75, 23)
        Me.cmdClear.TabIndex = 6
        Me.cmdClear.Text = "Remove"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'txtTransferStatus
        '
        Me.txtTransferStatus.Location = New System.Drawing.Point(6, 47)
        Me.txtTransferStatus.Name = "txtTransferStatus"
        Me.txtTransferStatus.Size = New System.Drawing.Size(302, 20)
        Me.txtTransferStatus.TabIndex = 5
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(6, 18)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(302, 23)
        Me.pbTransfer.TabIndex = 4
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(314, 19)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(75, 23)
        Me.cmdVerify.TabIndex = 3
        Me.cmdVerify.Text = "Verify"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'lstTransferFiles
        '
        Me.lstTransferFiles.FormattingEnabled = True
        Me.lstTransferFiles.Location = New System.Drawing.Point(6, 76)
        Me.lstTransferFiles.Name = "lstTransferFiles"
        Me.lstTransferFiles.Size = New System.Drawing.Size(383, 21)
        Me.lstTransferFiles.TabIndex = 0
        '
        'cmdEmail
        '
        Me.cmdEmail.Location = New System.Drawing.Point(12, 12)
        Me.cmdEmail.Name = "cmdEmail"
        Me.cmdEmail.Size = New System.Drawing.Size(75, 23)
        Me.cmdEmail.TabIndex = 1
        Me.cmdEmail.Text = "Email User"
        Me.cmdEmail.UseVisualStyleBackColor = True
        '
        'lstExistingRuns
        '
        Me.lstExistingRuns.FormattingEnabled = True
        Me.lstExistingRuns.Location = New System.Drawing.Point(12, 40)
        Me.lstExistingRuns.Name = "lstExistingRuns"
        Me.lstExistingRuns.Size = New System.Drawing.Size(395, 21)
        Me.lstExistingRuns.TabIndex = 2
        '
        'cmdSelect
        '
        Me.cmdSelect.Location = New System.Drawing.Point(326, 227)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.Size = New System.Drawing.Size(75, 23)
        Me.cmdSelect.TabIndex = 3
        Me.cmdSelect.Text = "Select"
        Me.cmdSelect.UseVisualStyleBackColor = True
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(245, 227)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
        Me.cmdCancel.TabIndex = 4
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(291, 12)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(110, 23)
        Me.cmdBrowse.TabIndex = 5
        Me.cmdBrowse.Text = "Browse or Drop"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'frmVerify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(419, 262)
        Me.Controls.Add(Me.cmdBrowse)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.lstExistingRuns)
        Me.Controls.Add(Me.cmdEmail)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmVerify"
        Me.Text = "Verify Transfer and Backup"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdVerify As System.Windows.Forms.Button
    Friend WithEvents lstTransferFiles As System.Windows.Forms.ComboBox
    Friend WithEvents cmdEmail As System.Windows.Forms.Button
    Friend WithEvents lstExistingRuns As System.Windows.Forms.ComboBox
    Friend WithEvents pbTransfer As System.Windows.Forms.ProgressBar
    Friend WithEvents txtTransferStatus As System.Windows.Forms.TextBox
    Friend WithEvents cmdSelect As System.Windows.Forms.Button
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents cmdClear As System.Windows.Forms.Button
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents fbdFCSData As System.Windows.Forms.FolderBrowserDialog
End Class
