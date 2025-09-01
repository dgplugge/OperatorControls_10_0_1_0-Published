<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDVDMain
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
        Me.togPruneDiva = New System.Windows.Forms.CheckBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lstDivaPaths = New System.Windows.Forms.ListBox()
        Me.cmdDivaRootBrowse = New System.Windows.Forms.Button()
        Me.cmdDivaRootScan = New System.Windows.Forms.Button()
        Me.txtDivaRoot = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.fbdDivaRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.togPrune = New System.Windows.Forms.CheckBox()
        Me.lstDVDRoot = New System.Windows.Forms.ListBox()
        Me.cmdDVDRootBrowse = New System.Windows.Forms.Button()
        Me.cmdDVDRootScan = New System.Windows.Forms.Button()
        Me.txtDVDRoot = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdShowDatabases = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.numMax = New System.Windows.Forms.NumericUpDown()
        Me.cmdRename = New System.Windows.Forms.Button()
        Me.cmdRecalculate = New System.Windows.Forms.Button()
        Me.cmdRefresh = New System.Windows.Forms.Button()
        Me.cmdOrganizeDVD = New System.Windows.Forms.Button()
        Me.cmdBackupMedia = New System.Windows.Forms.Button()
        Me.cmdScanLocal = New System.Windows.Forms.Button()
        Me.cmdDeleteLocal = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.numMax, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.togPruneDiva)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.lstDivaPaths)
        Me.GroupBox1.Controls.Add(Me.cmdDivaRootBrowse)
        Me.GroupBox1.Controls.Add(Me.cmdDivaRootScan)
        Me.GroupBox1.Controls.Add(Me.txtDivaRoot)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(630, 217)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Diva"
        '
        'togPruneDiva
        '
        Me.togPruneDiva.AutoSize = True
        Me.togPruneDiva.Location = New System.Drawing.Point(488, 23)
        Me.togPruneDiva.Name = "togPruneDiva"
        Me.togPruneDiva.Size = New System.Drawing.Size(54, 17)
        Me.togPruneDiva.TabIndex = 9
        Me.togPruneDiva.Text = "Prune"
        Me.togPruneDiva.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(6, 47)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(617, 20)
        Me.txtStatus.TabIndex = 4
        '
        'lstDivaPaths
        '
        Me.lstDivaPaths.FormattingEnabled = True
        Me.lstDivaPaths.Location = New System.Drawing.Point(6, 74)
        Me.lstDivaPaths.Name = "lstDivaPaths"
        Me.lstDivaPaths.Size = New System.Drawing.Size(617, 134)
        Me.lstDivaPaths.TabIndex = 3
        '
        'cmdDivaRootBrowse
        '
        Me.cmdDivaRootBrowse.Location = New System.Drawing.Point(548, 19)
        Me.cmdDivaRootBrowse.Name = "cmdDivaRootBrowse"
        Me.cmdDivaRootBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdDivaRootBrowse.TabIndex = 2
        Me.cmdDivaRootBrowse.Text = "Browse"
        Me.cmdDivaRootBrowse.UseVisualStyleBackColor = True
        '
        'cmdDivaRootScan
        '
        Me.cmdDivaRootScan.Location = New System.Drawing.Point(6, 19)
        Me.cmdDivaRootScan.Name = "cmdDivaRootScan"
        Me.cmdDivaRootScan.Size = New System.Drawing.Size(75, 23)
        Me.cmdDivaRootScan.TabIndex = 1
        Me.cmdDivaRootScan.Text = "Scan"
        Me.cmdDivaRootScan.UseVisualStyleBackColor = True
        '
        'txtDivaRoot
        '
        Me.txtDivaRoot.Location = New System.Drawing.Point(87, 21)
        Me.txtDivaRoot.Name = "txtDivaRoot"
        Me.txtDivaRoot.Size = New System.Drawing.Size(378, 20)
        Me.txtDivaRoot.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(560, 546)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.togPrune)
        Me.GroupBox2.Controls.Add(Me.lstDVDRoot)
        Me.GroupBox2.Controls.Add(Me.cmdDVDRootBrowse)
        Me.GroupBox2.Controls.Add(Me.cmdDVDRootScan)
        Me.GroupBox2.Controls.Add(Me.txtDVDRoot)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 328)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(630, 212)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "DVD Root"
        '
        'togPrune
        '
        Me.togPrune.AutoSize = True
        Me.togPrune.Location = New System.Drawing.Point(471, 19)
        Me.togPrune.Name = "togPrune"
        Me.togPrune.Size = New System.Drawing.Size(54, 17)
        Me.togPrune.TabIndex = 8
        Me.togPrune.Text = "Prune"
        Me.togPrune.UseVisualStyleBackColor = True
        '
        'lstDVDRoot
        '
        Me.lstDVDRoot.FormattingEnabled = True
        Me.lstDVDRoot.Location = New System.Drawing.Point(7, 46)
        Me.lstDVDRoot.Name = "lstDVDRoot"
        Me.lstDVDRoot.Size = New System.Drawing.Size(617, 160)
        Me.lstDVDRoot.TabIndex = 7
        '
        'cmdDVDRootBrowse
        '
        Me.cmdDVDRootBrowse.Location = New System.Drawing.Point(548, 17)
        Me.cmdDVDRootBrowse.Name = "cmdDVDRootBrowse"
        Me.cmdDVDRootBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdDVDRootBrowse.TabIndex = 6
        Me.cmdDVDRootBrowse.Text = "Browse"
        Me.cmdDVDRootBrowse.UseVisualStyleBackColor = True
        '
        'cmdDVDRootScan
        '
        Me.cmdDVDRootScan.Location = New System.Drawing.Point(7, 17)
        Me.cmdDVDRootScan.Name = "cmdDVDRootScan"
        Me.cmdDVDRootScan.Size = New System.Drawing.Size(75, 23)
        Me.cmdDVDRootScan.TabIndex = 5
        Me.cmdDVDRootScan.Text = "Scan"
        Me.cmdDVDRootScan.UseVisualStyleBackColor = True
        '
        'txtDVDRoot
        '
        Me.txtDVDRoot.Location = New System.Drawing.Point(88, 17)
        Me.txtDVDRoot.Name = "txtDVDRoot"
        Me.txtDVDRoot.Size = New System.Drawing.Size(377, 20)
        Me.txtDVDRoot.TabIndex = 4
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdShowDatabases)
        Me.GroupBox3.Controls.Add(Me.TextBox1)
        Me.GroupBox3.Controls.Add(Me.numMax)
        Me.GroupBox3.Controls.Add(Me.cmdRename)
        Me.GroupBox3.Controls.Add(Me.cmdRecalculate)
        Me.GroupBox3.Controls.Add(Me.cmdRefresh)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 229)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(630, 93)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Controls"
        '
        'cmdShowDatabases
        '
        Me.cmdShowDatabases.Location = New System.Drawing.Point(104, 30)
        Me.cmdShowDatabases.Name = "cmdShowDatabases"
        Me.cmdShowDatabases.Size = New System.Drawing.Size(107, 23)
        Me.cmdShowDatabases.TabIndex = 21
        Me.cmdShowDatabases.Text = "Show Databases"
        Me.cmdShowDatabases.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Enabled = False
        Me.TextBox1.Location = New System.Drawing.Point(377, 62)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(220, 20)
        Me.TextBox1.TabIndex = 14
        Me.TextBox1.Text = "<- DVD Size Maximum"
        '
        'numMax
        '
        Me.numMax.Location = New System.Drawing.Point(264, 62)
        Me.numMax.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.numMax.Name = "numMax"
        Me.numMax.Size = New System.Drawing.Size(107, 20)
        Me.numMax.TabIndex = 18
        '
        'cmdRename
        '
        Me.cmdRename.Location = New System.Drawing.Point(264, 36)
        Me.cmdRename.Name = "cmdRename"
        Me.cmdRename.Size = New System.Drawing.Size(107, 23)
        Me.cmdRename.TabIndex = 13
        Me.cmdRename.Text = "Rename"
        Me.cmdRename.UseVisualStyleBackColor = True
        '
        'cmdRecalculate
        '
        Me.cmdRecalculate.Location = New System.Drawing.Point(264, 11)
        Me.cmdRecalculate.Name = "cmdRecalculate"
        Me.cmdRecalculate.Size = New System.Drawing.Size(107, 23)
        Me.cmdRecalculate.TabIndex = 12
        Me.cmdRecalculate.Text = "Recalculate"
        Me.cmdRecalculate.UseVisualStyleBackColor = True
        '
        'cmdRefresh
        '
        Me.cmdRefresh.Location = New System.Drawing.Point(7, 30)
        Me.cmdRefresh.Name = "cmdRefresh"
        Me.cmdRefresh.Size = New System.Drawing.Size(91, 23)
        Me.cmdRefresh.TabIndex = 9
        Me.cmdRefresh.Text = "Refresh DB"
        Me.cmdRefresh.UseVisualStyleBackColor = True
        '
        'cmdOrganizeDVD
        '
        Me.cmdOrganizeDVD.Enabled = True
        Me.cmdOrganizeDVD.Location = New System.Drawing.Point(19, 546)
        Me.cmdOrganizeDVD.Name = "cmdOrganizeDVD"
        Me.cmdOrganizeDVD.Size = New System.Drawing.Size(124, 23)
        Me.cmdOrganizeDVD.TabIndex = 19
        Me.cmdOrganizeDVD.Text = "Organize DVD"
        Me.cmdOrganizeDVD.UseVisualStyleBackColor = True
        '
        'cmdBackupMedia
        '
        Me.cmdBackupMedia.Location = New System.Drawing.Point(149, 546)
        Me.cmdBackupMedia.Name = "cmdBackupMedia"
        Me.cmdBackupMedia.Size = New System.Drawing.Size(124, 23)
        Me.cmdBackupMedia.TabIndex = 20
        Me.cmdBackupMedia.Text = "Backup Media"
        Me.cmdBackupMedia.UseVisualStyleBackColor = True
        '
        'cmdScanLocal
        '
        Me.cmdScanLocal.Location = New System.Drawing.Point(279, 546)
        Me.cmdScanLocal.Name = "cmdScanLocal"
        Me.cmdScanLocal.Size = New System.Drawing.Size(124, 23)
        Me.cmdScanLocal.TabIndex = 21
        Me.cmdScanLocal.Text = "Scan Local"
        Me.cmdScanLocal.UseVisualStyleBackColor = True
        '
        'cmdDeleteLocal
        '
        Me.cmdDeleteLocal.Location = New System.Drawing.Point(409, 546)
        Me.cmdDeleteLocal.Name = "cmdDeleteLocal"
        Me.cmdDeleteLocal.Size = New System.Drawing.Size(124, 23)
        Me.cmdDeleteLocal.TabIndex = 22
        Me.cmdDeleteLocal.Text = "Delete Local"
        Me.cmdDeleteLocal.UseVisualStyleBackColor = True
        '
        'frmDVDMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Lavender
        Me.ClientSize = New System.Drawing.Size(659, 578)
        Me.Controls.Add(Me.cmdDeleteLocal)
        Me.Controls.Add(Me.cmdScanLocal)
        Me.Controls.Add(Me.cmdBackupMedia)
        Me.Controls.Add(Me.cmdOrganizeDVD)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDVDMain"
        Me.Text = "DVD Backup"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.numMax, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstDivaPaths As ListBox
    Friend WithEvents cmdDivaRootBrowse As Button
    Friend WithEvents cmdDivaRootScan As Button
    Friend WithEvents txtDivaRoot As TextBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents fbdDivaRoot As FolderBrowserDialog
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstDVDRoot As ListBox
    Friend WithEvents cmdDVDRootBrowse As Button
    Friend WithEvents cmdDVDRootScan As Button
    Friend WithEvents txtDVDRoot As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdRefresh As Button
    Friend WithEvents cmdRecalculate As Button
    Friend WithEvents cmdRename As Button
    Friend WithEvents numMax As NumericUpDown
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents cmdShowDatabases As Button
    Friend WithEvents togPrune As CheckBox
    Friend WithEvents togPruneDiva As CheckBox
    Friend WithEvents cmdOrganizeDVD As Button
    Friend WithEvents cmdBackupMedia As Button
    Friend WithEvents cmdScanLocal As Button
    Friend WithEvents cmdDeleteLocal As Button
End Class
