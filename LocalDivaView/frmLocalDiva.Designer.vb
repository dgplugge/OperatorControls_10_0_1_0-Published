<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocalDiva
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
        Me.cmdScanAll = New System.Windows.Forms.Button()
        Me.cmdScanRoot = New System.Windows.Forms.Button()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.txtDVDRoot = New System.Windows.Forms.TextBox()
        Me.cmdAbort = New System.Windows.Forms.Button()
        Me.cmdLookup = New System.Windows.Forms.Button()
        Me.cmdRecord = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lstStatus = New System.Windows.Forms.ListBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtDevice = New System.Windows.Forms.TextBox()
        Me.lstDevice = New System.Windows.Forms.ListBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtDatabase = New System.Windows.Forms.TextBox()
        Me.lstDatabase = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.fbdDVDRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdPurge = New System.Windows.Forms.Button()
        Me.cmdScanRoots = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdScanRoots)
        Me.GroupBox1.Controls.Add(Me.cmdPurge)
        Me.GroupBox1.Controls.Add(Me.cmdScanAll)
        Me.GroupBox1.Controls.Add(Me.cmdScanRoot)
        Me.GroupBox1.Controls.Add(Me.cmdBrowse)
        Me.GroupBox1.Controls.Add(Me.txtDVDRoot)
        Me.GroupBox1.Controls.Add(Me.cmdAbort)
        Me.GroupBox1.Controls.Add(Me.cmdLookup)
        Me.GroupBox1.Controls.Add(Me.cmdRecord)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(204, 159)
        Me.GroupBox1.TabIndex = 17
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Drives"
        '
        'cmdScanAll
        '
        Me.cmdScanAll.Location = New System.Drawing.Point(106, 100)
        Me.cmdScanAll.Name = "cmdScanAll"
        Me.cmdScanAll.Size = New System.Drawing.Size(91, 23)
        Me.cmdScanAll.TabIndex = 19
        Me.cmdScanAll.Text = "Scan All"
        Me.cmdScanAll.UseVisualStyleBackColor = True
        '
        'cmdScanRoot
        '
        Me.cmdScanRoot.Location = New System.Drawing.Point(9, 71)
        Me.cmdScanRoot.Name = "cmdScanRoot"
        Me.cmdScanRoot.Size = New System.Drawing.Size(91, 23)
        Me.cmdScanRoot.TabIndex = 14
        Me.cmdScanRoot.Text = "Scan"
        Me.cmdScanRoot.UseVisualStyleBackColor = True
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(106, 17)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(91, 23)
        Me.cmdBrowse.TabIndex = 18
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'txtDVDRoot
        '
        Me.txtDVDRoot.Location = New System.Drawing.Point(9, 19)
        Me.txtDVDRoot.Name = "txtDVDRoot"
        Me.txtDVDRoot.Size = New System.Drawing.Size(91, 20)
        Me.txtDVDRoot.TabIndex = 17
        '
        'cmdAbort
        '
        Me.cmdAbort.Location = New System.Drawing.Point(106, 130)
        Me.cmdAbort.Name = "cmdAbort"
        Me.cmdAbort.Size = New System.Drawing.Size(91, 23)
        Me.cmdAbort.TabIndex = 16
        Me.cmdAbort.Text = "Abort"
        Me.cmdAbort.UseVisualStyleBackColor = True
        '
        'cmdLookup
        '
        Me.cmdLookup.Location = New System.Drawing.Point(9, 45)
        Me.cmdLookup.Name = "cmdLookup"
        Me.cmdLookup.Size = New System.Drawing.Size(91, 23)
        Me.cmdLookup.TabIndex = 15
        Me.cmdLookup.Text = "Lookup"
        Me.cmdLookup.UseVisualStyleBackColor = True
        '
        'cmdRecord
        '
        Me.cmdRecord.Location = New System.Drawing.Point(9, 130)
        Me.cmdRecord.Name = "cmdRecord"
        Me.cmdRecord.Size = New System.Drawing.Size(91, 23)
        Me.cmdRecord.TabIndex = 4
        Me.cmdRecord.Text = "Record"
        Me.cmdRecord.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtStatus)
        Me.GroupBox2.Controls.Add(Me.lstStatus)
        Me.GroupBox2.Location = New System.Drawing.Point(222, 7)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(552, 139)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Status"
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(6, 18)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(540, 20)
        Me.txtStatus.TabIndex = 8
        '
        'lstStatus
        '
        Me.lstStatus.FormattingEnabled = True
        Me.lstStatus.Location = New System.Drawing.Point(6, 47)
        Me.lstStatus.Name = "lstStatus"
        Me.lstStatus.Size = New System.Drawing.Size(540, 82)
        Me.lstStatus.TabIndex = 3
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtDevice)
        Me.GroupBox3.Controls.Add(Me.lstDevice)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 185)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(762, 222)
        Me.GroupBox3.TabIndex = 19
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Device"
        '
        'txtDevice
        '
        Me.txtDevice.Enabled = False
        Me.txtDevice.Location = New System.Drawing.Point(6, 17)
        Me.txtDevice.Name = "txtDevice"
        Me.txtDevice.Size = New System.Drawing.Size(750, 20)
        Me.txtDevice.TabIndex = 7
        '
        'lstDevice
        '
        Me.lstDevice.FormattingEnabled = True
        Me.lstDevice.Location = New System.Drawing.Point(6, 42)
        Me.lstDevice.Name = "lstDevice"
        Me.lstDevice.Size = New System.Drawing.Size(750, 173)
        Me.lstDevice.TabIndex = 4
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtDatabase)
        Me.GroupBox4.Controls.Add(Me.lstDatabase)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 411)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(762, 201)
        Me.GroupBox4.TabIndex = 20
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Database"
        '
        'txtDatabase
        '
        Me.txtDatabase.Enabled = False
        Me.txtDatabase.Location = New System.Drawing.Point(6, 16)
        Me.txtDatabase.Name = "txtDatabase"
        Me.txtDatabase.Size = New System.Drawing.Size(750, 20)
        Me.txtDatabase.TabIndex = 6
        '
        'lstDatabase
        '
        Me.lstDatabase.FormattingEnabled = True
        Me.lstDatabase.Location = New System.Drawing.Point(6, 46)
        Me.lstDatabase.Name = "lstDatabase"
        Me.lstDatabase.Size = New System.Drawing.Size(750, 147)
        Me.lstDatabase.TabIndex = 5
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(683, 617)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(91, 23)
        Me.cmdClose.TabIndex = 21
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdPurge
        '
        Me.cmdPurge.Location = New System.Drawing.Point(106, 45)
        Me.cmdPurge.Name = "cmdPurge"
        Me.cmdPurge.Size = New System.Drawing.Size(91, 23)
        Me.cmdPurge.TabIndex = 20
        Me.cmdPurge.Text = "Purge"
        Me.cmdPurge.UseVisualStyleBackColor = True
        '
        'cmdScanRoots
        '
        Me.cmdScanRoots.Location = New System.Drawing.Point(106, 71)
        Me.cmdScanRoots.Name = "cmdScanRoots"
        Me.cmdScanRoots.Size = New System.Drawing.Size(91, 23)
        Me.cmdScanRoots.TabIndex = 21
        Me.cmdScanRoots.Text = "Scan Roots"
        Me.cmdScanRoots.UseVisualStyleBackColor = True
        '
        'frmLocalDiva
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightPink
        Me.ClientSize = New System.Drawing.Size(783, 645)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.cmdClose)
        Me.Name = "frmLocalDiva"
        Me.Text = "Local Diva"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdAbort As Button
    Friend WithEvents cmdLookup As Button
    Friend WithEvents cmdScanRoot As Button
    Friend WithEvents cmdRecord As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstStatus As ListBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtDevice As TextBox
    Friend WithEvents lstDevice As ListBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents txtDatabase As TextBox
    Friend WithEvents lstDatabase As ListBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdBrowse As Button
    Friend WithEvents txtDVDRoot As TextBox
    Friend WithEvents fbdDVDRoot As FolderBrowserDialog
    Friend WithEvents cmdScanAll As Button
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdPurge As Button
    Friend WithEvents cmdScanRoots As Button
End Class
