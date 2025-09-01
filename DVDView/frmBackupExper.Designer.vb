<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBackupExper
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
        Me.cmdLookup = New System.Windows.Forms.Button()
        Me.cmdDeviceScan = New System.Windows.Forms.Button()
        Me.cmdRecord = New System.Windows.Forms.Button()
        Me.lstDVDDrive = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstStatus = New System.Windows.Forms.ListBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtDevice = New System.Windows.Forms.TextBox()
        Me.lstDevice = New System.Windows.Forms.ListBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtDatabase = New System.Windows.Forms.TextBox()
        Me.lstDatabase = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdCheck = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdCheck)
        Me.GroupBox1.Controls.Add(Me.cmdAbort)
        Me.GroupBox1.Controls.Add(Me.cmdLookup)
        Me.GroupBox1.Controls.Add(Me.cmdDeviceScan)
        Me.GroupBox1.Controls.Add(Me.cmdRecord)
        Me.GroupBox1.Controls.Add(Me.lstDVDDrive)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(204, 100)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Drives"
        '
        'cmdAbort
        '
        Me.cmdAbort.Location = New System.Drawing.Point(6, 71)
        Me.cmdAbort.Name = "cmdAbort"
        Me.cmdAbort.Size = New System.Drawing.Size(91, 23)
        Me.cmdAbort.TabIndex = 16
        Me.cmdAbort.Text = "Abort"
        Me.cmdAbort.UseVisualStyleBackColor = True
        '
        'cmdLookup
        '
        Me.cmdLookup.Location = New System.Drawing.Point(103, 46)
        Me.cmdLookup.Name = "cmdLookup"
        Me.cmdLookup.Size = New System.Drawing.Size(91, 23)
        Me.cmdLookup.TabIndex = 15
        Me.cmdLookup.Text = "Lookup"
        Me.cmdLookup.UseVisualStyleBackColor = True
        '
        'cmdDeviceScan
        '
        Me.cmdDeviceScan.Location = New System.Drawing.Point(6, 46)
        Me.cmdDeviceScan.Name = "cmdDeviceScan"
        Me.cmdDeviceScan.Size = New System.Drawing.Size(91, 23)
        Me.cmdDeviceScan.TabIndex = 14
        Me.cmdDeviceScan.Text = "Scan"
        Me.cmdDeviceScan.UseVisualStyleBackColor = True
        '
        'cmdRecord
        '
        Me.cmdRecord.Location = New System.Drawing.Point(103, 73)
        Me.cmdRecord.Name = "cmdRecord"
        Me.cmdRecord.Size = New System.Drawing.Size(91, 23)
        Me.cmdRecord.TabIndex = 4
        Me.cmdRecord.Text = "Record"
        Me.cmdRecord.UseVisualStyleBackColor = True
        '
        'lstDVDDrive
        '
        Me.lstDVDDrive.FormattingEnabled = True
        Me.lstDVDDrive.Location = New System.Drawing.Point(6, 19)
        Me.lstDVDDrive.Name = "lstDVDDrive"
        Me.lstDVDDrive.Size = New System.Drawing.Size(91, 21)
        Me.lstDVDDrive.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstStatus)
        Me.GroupBox2.Location = New System.Drawing.Point(222, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(552, 100)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Status"
        '
        'lstStatus
        '
        Me.lstStatus.FormattingEnabled = True
        Me.lstStatus.Location = New System.Drawing.Point(6, 19)
        Me.lstStatus.Name = "lstStatus"
        Me.lstStatus.Size = New System.Drawing.Size(540, 69)
        Me.lstStatus.TabIndex = 3
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtDevice)
        Me.GroupBox3.Controls.Add(Me.lstDevice)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 118)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(762, 222)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Device"
        '
        'txtDevice
        '
        Me.txtDevice.Enabled = False
        Me.txtDevice.Location = New System.Drawing.Point(6, 15)
        Me.txtDevice.Name = "txtDevice"
        Me.txtDevice.Size = New System.Drawing.Size(750, 20)
        Me.txtDevice.TabIndex = 7
        '
        'lstDevice
        '
        Me.lstDevice.FormattingEnabled = True
        Me.lstDevice.Location = New System.Drawing.Point(6, 40)
        Me.lstDevice.Name = "lstDevice"
        Me.lstDevice.Size = New System.Drawing.Size(750, 173)
        Me.lstDevice.TabIndex = 4
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtDatabase)
        Me.GroupBox4.Controls.Add(Me.lstDatabase)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 340)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(762, 201)
        Me.GroupBox4.TabIndex = 4
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Database"
        '
        'txtDatabase
        '
        Me.txtDatabase.Enabled = False
        Me.txtDatabase.Location = New System.Drawing.Point(6, 15)
        Me.txtDatabase.Name = "txtDatabase"
        Me.txtDatabase.Size = New System.Drawing.Size(750, 20)
        Me.txtDatabase.TabIndex = 6
        '
        'lstDatabase
        '
        Me.lstDatabase.FormattingEnabled = True
        Me.lstDatabase.Location = New System.Drawing.Point(6, 45)
        Me.lstDatabase.Name = "lstDatabase"
        Me.lstDatabase.Size = New System.Drawing.Size(750, 147)
        Me.lstDatabase.TabIndex = 5
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(683, 547)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(91, 23)
        Me.cmdClose.TabIndex = 16
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdCheck
        '
        Me.cmdCheck.Location = New System.Drawing.Point(103, 19)
        Me.cmdCheck.Name = "cmdCheck"
        Me.cmdCheck.Size = New System.Drawing.Size(91, 23)
        Me.cmdCheck.TabIndex = 17
        Me.cmdCheck.Text = "Check"
        Me.cmdCheck.UseVisualStyleBackColor = True
        '
        'frmBackupExper
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(786, 576)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmBackupExper"
        Me.Text = "Backup Exper"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdLookup As Button
    Friend WithEvents cmdDeviceScan As Button
    Friend WithEvents cmdRecord As Button
    Friend WithEvents lstDVDDrive As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstStatus As ListBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lstDevice As ListBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lstDatabase As ListBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdAbort As Button
    Friend WithEvents txtDevice As TextBox
    Friend WithEvents txtDatabase As TextBox
    Friend WithEvents cmdCheck As Button
End Class
