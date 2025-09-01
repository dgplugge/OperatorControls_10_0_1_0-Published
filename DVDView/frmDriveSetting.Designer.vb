<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDriveSetting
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
        Me.cmdDeviceScan = New System.Windows.Forms.Button()
        Me.cmdSetDVD = New System.Windows.Forms.Button()
        Me.lstDVDDrive = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtCurrent = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdIdent = New System.Windows.Forms.Button()
        Me.cmdRecord = New System.Windows.Forms.Button()
        Me.cmdScan = New System.Windows.Forms.Button()
        Me.lstPaths = New System.Windows.Forms.ComboBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.txtMediaLabel = New System.Windows.Forms.TextBox()
        Me.txtRootPath = New System.Windows.Forms.TextBox()
        Me.cmdNewConfig = New System.Windows.Forms.Button()
        Me.lstIdent = New System.Windows.Forms.ComboBox()
        Me.cmdSetMedia = New System.Windows.Forms.Button()
        Me.fbdMediaConfig = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdDeviceScan)
        Me.GroupBox1.Controls.Add(Me.cmdSetDVD)
        Me.GroupBox1.Controls.Add(Me.lstDVDDrive)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 83)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 78)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DVD Drive"
        '
        'cmdDeviceScan
        '
        Me.cmdDeviceScan.Location = New System.Drawing.Point(87, 46)
        Me.cmdDeviceScan.Name = "cmdDeviceScan"
        Me.cmdDeviceScan.Size = New System.Drawing.Size(91, 23)
        Me.cmdDeviceScan.TabIndex = 14
        Me.cmdDeviceScan.Text = "Scan"
        Me.cmdDeviceScan.UseVisualStyleBackColor = True
        '
        'cmdSetDVD
        '
        Me.cmdSetDVD.Location = New System.Drawing.Point(6, 46)
        Me.cmdSetDVD.Name = "cmdSetDVD"
        Me.cmdSetDVD.Size = New System.Drawing.Size(75, 23)
        Me.cmdSetDVD.TabIndex = 4
        Me.cmdSetDVD.Text = "Set"
        Me.cmdSetDVD.UseVisualStyleBackColor = True
        '
        'lstDVDDrive
        '
        Me.lstDVDDrive.FormattingEnabled = True
        Me.lstDVDDrive.Location = New System.Drawing.Point(6, 19)
        Me.lstDVDDrive.Name = "lstDVDDrive"
        Me.lstDVDDrive.Size = New System.Drawing.Size(121, 21)
        Me.lstDVDDrive.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(625, 173)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtCurrent
        '
        Me.txtCurrent.Location = New System.Drawing.Point(18, 32)
        Me.txtCurrent.Name = "txtCurrent"
        Me.txtCurrent.Size = New System.Drawing.Size(194, 20)
        Me.txtCurrent.TabIndex = 4
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdIdent)
        Me.GroupBox3.Controls.Add(Me.cmdRecord)
        Me.GroupBox3.Controls.Add(Me.cmdScan)
        Me.GroupBox3.Controls.Add(Me.lstPaths)
        Me.GroupBox3.Controls.Add(Me.txtStatus)
        Me.GroupBox3.Controls.Add(Me.cmdSave)
        Me.GroupBox3.Controls.Add(Me.txtMediaLabel)
        Me.GroupBox3.Controls.Add(Me.txtRootPath)
        Me.GroupBox3.Controls.Add(Me.cmdNewConfig)
        Me.GroupBox3.Controls.Add(Me.lstIdent)
        Me.GroupBox3.Controls.Add(Me.cmdSetMedia)
        Me.GroupBox3.Location = New System.Drawing.Point(218, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(488, 155)
        Me.GroupBox3.TabIndex = 5
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Config File"
        '
        'cmdIdent
        '
        Me.cmdIdent.Location = New System.Drawing.Point(297, 102)
        Me.cmdIdent.Name = "cmdIdent"
        Me.cmdIdent.Size = New System.Drawing.Size(91, 23)
        Me.cmdIdent.TabIndex = 14
        Me.cmdIdent.Text = "Ident"
        Me.cmdIdent.UseVisualStyleBackColor = True
        '
        'cmdRecord
        '
        Me.cmdRecord.Location = New System.Drawing.Point(200, 102)
        Me.cmdRecord.Name = "cmdRecord"
        Me.cmdRecord.Size = New System.Drawing.Size(91, 23)
        Me.cmdRecord.TabIndex = 13
        Me.cmdRecord.Text = "Record"
        Me.cmdRecord.UseVisualStyleBackColor = True
        '
        'cmdScan
        '
        Me.cmdScan.Location = New System.Drawing.Point(103, 102)
        Me.cmdScan.Name = "cmdScan"
        Me.cmdScan.Size = New System.Drawing.Size(91, 23)
        Me.cmdScan.TabIndex = 12
        Me.cmdScan.Text = "Scan"
        Me.cmdScan.UseVisualStyleBackColor = True
        '
        'lstPaths
        '
        Me.lstPaths.FormattingEnabled = True
        Me.lstPaths.Location = New System.Drawing.Point(200, 48)
        Me.lstPaths.Name = "lstPaths"
        Me.lstPaths.Size = New System.Drawing.Size(282, 21)
        Me.lstPaths.TabIndex = 11
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(6, 129)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(476, 20)
        Me.txtStatus.TabIndex = 10
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(6, 101)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(91, 23)
        Me.cmdSave.TabIndex = 9
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'txtMediaLabel
        '
        Me.txtMediaLabel.Location = New System.Drawing.Point(200, 75)
        Me.txtMediaLabel.Name = "txtMediaLabel"
        Me.txtMediaLabel.Size = New System.Drawing.Size(282, 20)
        Me.txtMediaLabel.TabIndex = 8
        '
        'txtRootPath
        '
        Me.txtRootPath.Enabled = False
        Me.txtRootPath.Location = New System.Drawing.Point(6, 20)
        Me.txtRootPath.Name = "txtRootPath"
        Me.txtRootPath.Size = New System.Drawing.Size(476, 20)
        Me.txtRootPath.TabIndex = 7
        '
        'cmdNewConfig
        '
        Me.cmdNewConfig.Location = New System.Drawing.Point(103, 46)
        Me.cmdNewConfig.Name = "cmdNewConfig"
        Me.cmdNewConfig.Size = New System.Drawing.Size(91, 23)
        Me.cmdNewConfig.TabIndex = 6
        Me.cmdNewConfig.Text = "New"
        Me.cmdNewConfig.UseVisualStyleBackColor = True
        '
        'lstIdent
        '
        Me.lstIdent.FormattingEnabled = True
        Me.lstIdent.Location = New System.Drawing.Point(6, 75)
        Me.lstIdent.Name = "lstIdent"
        Me.lstIdent.Size = New System.Drawing.Size(188, 21)
        Me.lstIdent.TabIndex = 4
        '
        'cmdSetMedia
        '
        Me.cmdSetMedia.Location = New System.Drawing.Point(6, 46)
        Me.cmdSetMedia.Name = "cmdSetMedia"
        Me.cmdSetMedia.Size = New System.Drawing.Size(95, 23)
        Me.cmdSetMedia.TabIndex = 5
        Me.cmdSetMedia.Text = "Set"
        Me.cmdSetMedia.UseVisualStyleBackColor = True
        '
        'frmDriveSetting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Lavender
        Me.ClientSize = New System.Drawing.Size(717, 205)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.txtCurrent)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmDriveSetting"
        Me.Text = "Drive Setting"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstDVDDrive As ComboBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdSetDVD As Button
    Friend WithEvents txtCurrent As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdNewConfig As Button
    Friend WithEvents lstIdent As ComboBox
    Friend WithEvents cmdSetMedia As Button
    Friend WithEvents fbdMediaConfig As FolderBrowserDialog
    Friend WithEvents txtMediaLabel As TextBox
    Friend WithEvents txtRootPath As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdSave As Button
    Friend WithEvents lstPaths As ComboBox
    Friend WithEvents cmdScan As Button
    Friend WithEvents cmdRecord As Button
    Friend WithEvents cmdDeviceScan As Button
    Friend WithEvents cmdIdent As Button
End Class
