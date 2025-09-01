<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSettings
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
        Me.lblSN = New System.Windows.Forms.Label()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtNewName = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmdViewLog = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstLogFiles = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtCurrentUpload = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.txtMinimum = New System.Windows.Forms.TextBox()
        Me.cmdSaveOrder = New System.Windows.Forms.Button()
        Me.lstFree = New System.Windows.Forms.ListBox()
        Me.lstUploadPoints = New System.Windows.Forms.ListBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.txtRoot = New System.Windows.Forms.TextBox()
        Me.fbdSourceRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblSN
        '
        Me.lblSN.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblSN.Location = New System.Drawing.Point(97, 16)
        Me.lblSN.Name = "lblSN"
        Me.lblSN.Size = New System.Drawing.Size(165, 23)
        Me.lblSN.TabIndex = 8
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(150, 68)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 7
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(479, 429)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 6
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtNewName
        '
        Me.txtNewName.Location = New System.Drawing.Point(97, 42)
        Me.txtNewName.Name = "txtNewName"
        Me.txtNewName.Size = New System.Drawing.Size(165, 20)
        Me.txtNewName.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmdSave)
        Me.GroupBox1.Controls.Add(Me.lblSN)
        Me.GroupBox1.Controls.Add(Me.txtNewName)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 263)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(268, 103)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cytometer Name"
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(6, 42)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 21)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Cytometer Name"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(85, 23)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Serial Number"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmdViewLog
        '
        Me.cmdViewLog.Location = New System.Drawing.Point(187, 46)
        Me.cmdViewLog.Name = "cmdViewLog"
        Me.cmdViewLog.Size = New System.Drawing.Size(75, 23)
        Me.cmdViewLog.TabIndex = 10
        Me.cmdViewLog.Text = "View Log"
        Me.cmdViewLog.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox2.Controls.Add(Me.lstLogFiles)
        Me.GroupBox2.Controls.Add(Me.cmdViewLog)
        Me.GroupBox2.Location = New System.Drawing.Point(286, 263)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(268, 77)
        Me.GroupBox2.TabIndex = 9
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Log Files"
        '
        'lstLogFiles
        '
        Me.lstLogFiles.FormattingEnabled = True
        Me.lstLogFiles.Location = New System.Drawing.Point(6, 19)
        Me.lstLogFiles.Name = "lstLogFiles"
        Me.lstLogFiles.Size = New System.Drawing.Size(256, 21)
        Me.lstLogFiles.TabIndex = 11
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox3.Controls.Add(Me.txtCurrentUpload)
        Me.GroupBox3.Controls.Add(Me.TextBox2)
        Me.GroupBox3.Controls.Add(Me.txtMinimum)
        Me.GroupBox3.Controls.Add(Me.cmdSaveOrder)
        Me.GroupBox3.Controls.Add(Me.lstFree)
        Me.GroupBox3.Controls.Add(Me.lstUploadPoints)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(542, 245)
        Me.GroupBox3.TabIndex = 10
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Upload Points"
        '
        'txtCurrentUpload
        '
        Me.txtCurrentUpload.Location = New System.Drawing.Point(6, 208)
        Me.txtCurrentUpload.Name = "txtCurrentUpload"
        Me.txtCurrentUpload.Size = New System.Drawing.Size(530, 20)
        Me.txtCurrentUpload.TabIndex = 14
        '
        'TextBox2
        '
        Me.TextBox2.Enabled = False
        Me.TextBox2.Location = New System.Drawing.Point(112, 182)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(100, 20)
        Me.TextBox2.TabIndex = 11
        Me.TextBox2.Text = "Minimum Size"
        '
        'txtMinimum
        '
        Me.txtMinimum.Location = New System.Drawing.Point(6, 182)
        Me.txtMinimum.Name = "txtMinimum"
        Me.txtMinimum.Size = New System.Drawing.Size(100, 20)
        Me.txtMinimum.TabIndex = 13
        '
        'cmdSaveOrder
        '
        Me.cmdSaveOrder.Location = New System.Drawing.Point(298, 182)
        Me.cmdSaveOrder.Name = "cmdSaveOrder"
        Me.cmdSaveOrder.Size = New System.Drawing.Size(75, 23)
        Me.cmdSaveOrder.TabIndex = 11
        Me.cmdSaveOrder.Text = "Save"
        Me.cmdSaveOrder.UseVisualStyleBackColor = True
        '
        'lstFree
        '
        Me.lstFree.FormattingEnabled = True
        Me.lstFree.Location = New System.Drawing.Point(433, 16)
        Me.lstFree.Name = "lstFree"
        Me.lstFree.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.lstFree.Size = New System.Drawing.Size(103, 160)
        Me.lstFree.TabIndex = 12
        '
        'lstUploadPoints
        '
        Me.lstUploadPoints.AllowDrop = True
        Me.lstUploadPoints.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.lstUploadPoints.FormattingEnabled = True
        Me.lstUploadPoints.Location = New System.Drawing.Point(6, 16)
        Me.lstUploadPoints.Name = "lstUploadPoints"
        Me.lstUploadPoints.Size = New System.Drawing.Size(421, 160)
        Me.lstUploadPoints.TabIndex = 11
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.LightGreen
        Me.GroupBox4.Controls.Add(Me.txtRoot)
        Me.GroupBox4.Controls.Add(Me.cmdBrowse)
        Me.GroupBox4.Location = New System.Drawing.Point(286, 346)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(268, 77)
        Me.GroupBox4.TabIndex = 12
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Experiment Root"
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(187, 46)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowse.TabIndex = 10
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'txtRoot
        '
        Me.txtRoot.Location = New System.Drawing.Point(6, 20)
        Me.txtRoot.Name = "txtRoot"
        Me.txtRoot.Size = New System.Drawing.Size(256, 20)
        Me.txtRoot.TabIndex = 15
        '
        'frmSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Khaki
        Me.ClientSize = New System.Drawing.Size(561, 459)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmSettings"
        Me.Text = "Settings"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblSN As System.Windows.Forms.Label
    Friend WithEvents cmdSave As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents txtNewName As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdViewLog As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lstLogFiles As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lstUploadPoints As System.Windows.Forms.ListBox
    Friend WithEvents lstFree As System.Windows.Forms.ListBox
    Friend WithEvents cmdSaveOrder As System.Windows.Forms.Button
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents txtMinimum As System.Windows.Forms.TextBox
    Friend WithEvents txtCurrentUpload As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txtRoot As System.Windows.Forms.TextBox
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents fbdSourceRoot As System.Windows.Forms.FolderBrowserDialog
End Class
