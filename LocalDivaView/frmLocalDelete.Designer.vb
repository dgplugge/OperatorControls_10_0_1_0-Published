<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocalDelete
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
        Me.fbdDVDRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtBackup = New System.Windows.Forms.TextBox()
        Me.lstBackupDB = New System.Windows.Forms.ListBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtLocal = New System.Windows.Forms.TextBox()
        Me.lstStatus = New System.Windows.Forms.ListBox()
        Me.lstLocalDB = New System.Windows.Forms.ListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdLookup = New System.Windows.Forms.Button()
        Me.cmdDeleteSelect = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdPurge = New System.Windows.Forms.Button()
        Me.cmdDeleteAll = New System.Windows.Forms.Button()
        Me.cmdMatch = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.togVerify = New System.Windows.Forms.CheckBox()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(683, 585)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(91, 23)
        Me.cmdClose.TabIndex = 26
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtBackup
        '
        Me.txtBackup.Enabled = False
        Me.txtBackup.Location = New System.Drawing.Point(6, 15)
        Me.txtBackup.Name = "txtBackup"
        Me.txtBackup.Size = New System.Drawing.Size(750, 20)
        Me.txtBackup.TabIndex = 6
        '
        'lstBackupDB
        '
        Me.lstBackupDB.FormattingEnabled = True
        Me.lstBackupDB.Location = New System.Drawing.Point(6, 45)
        Me.lstBackupDB.Name = "lstBackupDB"
        Me.lstBackupDB.Size = New System.Drawing.Size(750, 147)
        Me.lstBackupDB.TabIndex = 5
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtBackup)
        Me.GroupBox4.Controls.Add(Me.lstBackupDB)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 378)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(762, 201)
        Me.GroupBox4.TabIndex = 25
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Backup Database Checksum Matches"
        '
        'txtLocal
        '
        Me.txtLocal.Enabled = False
        Me.txtLocal.Location = New System.Drawing.Point(6, 15)
        Me.txtLocal.Name = "txtLocal"
        Me.txtLocal.Size = New System.Drawing.Size(750, 20)
        Me.txtLocal.TabIndex = 7
        '
        'lstStatus
        '
        Me.lstStatus.FormattingEnabled = True
        Me.lstStatus.Location = New System.Drawing.Point(6, 19)
        Me.lstStatus.Name = "lstStatus"
        Me.lstStatus.Size = New System.Drawing.Size(540, 69)
        Me.lstStatus.TabIndex = 3
        '
        'lstLocalDB
        '
        Me.lstLocalDB.FormattingEnabled = True
        Me.lstLocalDB.Location = New System.Drawing.Point(6, 40)
        Me.lstLocalDB.Name = "lstLocalDB"
        Me.lstLocalDB.Size = New System.Drawing.Size(750, 173)
        Me.lstLocalDB.TabIndex = 4
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstStatus)
        Me.GroupBox2.Location = New System.Drawing.Point(222, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(552, 100)
        Me.GroupBox2.TabIndex = 23
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Status"
        '
        'cmdLookup
        '
        Me.cmdLookup.Location = New System.Drawing.Point(6, 19)
        Me.cmdLookup.Name = "cmdLookup"
        Me.cmdLookup.Size = New System.Drawing.Size(91, 23)
        Me.cmdLookup.TabIndex = 15
        Me.cmdLookup.Text = "Lookup"
        Me.cmdLookup.UseVisualStyleBackColor = True
        '
        'cmdDeleteSelect
        '
        Me.cmdDeleteSelect.Location = New System.Drawing.Point(6, 71)
        Me.cmdDeleteSelect.Name = "cmdDeleteSelect"
        Me.cmdDeleteSelect.Size = New System.Drawing.Size(91, 23)
        Me.cmdDeleteSelect.TabIndex = 14
        Me.cmdDeleteSelect.Text = "Delete"
        Me.cmdDeleteSelect.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.togVerify)
        Me.GroupBox1.Controls.Add(Me.cmdPurge)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteAll)
        Me.GroupBox1.Controls.Add(Me.cmdMatch)
        Me.GroupBox1.Controls.Add(Me.cmdLookup)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteSelect)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(204, 100)
        Me.GroupBox1.TabIndex = 22
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Drives"
        '
        'cmdPurge
        '
        Me.cmdPurge.Location = New System.Drawing.Point(103, 19)
        Me.cmdPurge.Name = "cmdPurge"
        Me.cmdPurge.Size = New System.Drawing.Size(91, 23)
        Me.cmdPurge.TabIndex = 18
        Me.cmdPurge.Text = "Purge"
        Me.cmdPurge.UseVisualStyleBackColor = True
        '
        'cmdDeleteAll
        '
        Me.cmdDeleteAll.Location = New System.Drawing.Point(103, 71)
        Me.cmdDeleteAll.Name = "cmdDeleteAll"
        Me.cmdDeleteAll.Size = New System.Drawing.Size(91, 23)
        Me.cmdDeleteAll.TabIndex = 17
        Me.cmdDeleteAll.Text = "Delete All"
        Me.cmdDeleteAll.UseVisualStyleBackColor = True
        '
        'cmdMatch
        '
        Me.cmdMatch.Location = New System.Drawing.Point(6, 45)
        Me.cmdMatch.Name = "cmdMatch"
        Me.cmdMatch.Size = New System.Drawing.Size(91, 23)
        Me.cmdMatch.TabIndex = 16
        Me.cmdMatch.Text = "Match"
        Me.cmdMatch.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtLocal)
        Me.GroupBox3.Controls.Add(Me.lstLocalDB)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 151)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(762, 222)
        Me.GroupBox3.TabIndex = 24
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Local Database"
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(18, 125)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(750, 20)
        Me.txtStatus.TabIndex = 8
        '
        'togVerify
        '
        Me.togVerify.AutoSize = True
        Me.togVerify.Location = New System.Drawing.Point(103, 48)
        Me.togVerify.Name = "togVerify"
        Me.togVerify.Size = New System.Drawing.Size(52, 17)
        Me.togVerify.TabIndex = 19
        Me.togVerify.Text = "Verify"
        Me.togVerify.UseVisualStyleBackColor = True
        '
        'frmLocalDelete
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightPink
        Me.ClientSize = New System.Drawing.Size(788, 615)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Name = "frmLocalDelete"
        Me.Text = "Local Delete"
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents fbdDVDRoot As FolderBrowserDialog
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtBackup As TextBox
    Friend WithEvents lstBackupDB As ListBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents txtLocal As TextBox
    Friend WithEvents lstStatus As ListBox
    Friend WithEvents lstLocalDB As ListBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdLookup As Button
    Friend WithEvents cmdDeleteSelect As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdMatch As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdDeleteAll As Button
    Friend WithEvents cmdPurge As Button
    Friend WithEvents togVerify As CheckBox
End Class
