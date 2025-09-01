<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIsilonTest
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
        Me.cmdScan = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lstExperiments = New System.Windows.Forms.ListBox()
        Me.cmdDivaExperInfo = New System.Windows.Forms.Button()
        Me.cmdDivaExperLocation = New System.Windows.Forms.Button()
        Me.cmdInsert = New System.Windows.Forms.Button()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.cmdProcess = New System.Windows.Forms.Button()
        Me.cmdProcessAll = New System.Windows.Forms.Button()
        Me.cmdCheckIsilon = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdArchiveIsilon = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.togMissing = New System.Windows.Forms.CheckBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.pbTransfer = New System.Windows.Forms.ProgressBar()
        Me.lstNciUsers = New System.Windows.Forms.ComboBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdScan
        '
        Me.cmdScan.Location = New System.Drawing.Point(6, 21)
        Me.cmdScan.Name = "cmdScan"
        Me.cmdScan.Size = New System.Drawing.Size(75, 23)
        Me.cmdScan.TabIndex = 0
        Me.cmdScan.Text = "Scan"
        Me.cmdScan.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(24, 164)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(763, 22)
        Me.txtStatus.TabIndex = 1
        '
        'lstExperiments
        '
        Me.lstExperiments.FormattingEnabled = True
        Me.lstExperiments.ItemHeight = 16
        Me.lstExperiments.Location = New System.Drawing.Point(24, 192)
        Me.lstExperiments.Name = "lstExperiments"
        Me.lstExperiments.Size = New System.Drawing.Size(763, 228)
        Me.lstExperiments.TabIndex = 2
        '
        'cmdDivaExperInfo
        '
        Me.cmdDivaExperInfo.Location = New System.Drawing.Point(6, 21)
        Me.cmdDivaExperInfo.Name = "cmdDivaExperInfo"
        Me.cmdDivaExperInfo.Size = New System.Drawing.Size(154, 23)
        Me.cmdDivaExperInfo.TabIndex = 3
        Me.cmdDivaExperInfo.Text = "Diva Exper Info"
        Me.cmdDivaExperInfo.UseVisualStyleBackColor = True
        '
        'cmdDivaExperLocation
        '
        Me.cmdDivaExperLocation.Location = New System.Drawing.Point(166, 20)
        Me.cmdDivaExperLocation.Name = "cmdDivaExperLocation"
        Me.cmdDivaExperLocation.Size = New System.Drawing.Size(154, 23)
        Me.cmdDivaExperLocation.TabIndex = 5
        Me.cmdDivaExperLocation.Text = "Diva Exper Location"
        Me.cmdDivaExperLocation.UseVisualStyleBackColor = True
        '
        'cmdInsert
        '
        Me.cmdInsert.Location = New System.Drawing.Point(87, 21)
        Me.cmdInsert.Name = "cmdInsert"
        Me.cmdInsert.Size = New System.Drawing.Size(75, 23)
        Me.cmdInsert.TabIndex = 6
        Me.cmdInsert.Text = "Insert"
        Me.cmdInsert.UseVisualStyleBackColor = True
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(7, 21)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(99, 23)
        Me.cmdVerify.TabIndex = 7
        Me.cmdVerify.Text = "Verify Info"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'cmdProcess
        '
        Me.cmdProcess.Location = New System.Drawing.Point(112, 21)
        Me.cmdProcess.Name = "cmdProcess"
        Me.cmdProcess.Size = New System.Drawing.Size(120, 23)
        Me.cmdProcess.TabIndex = 8
        Me.cmdProcess.Text = "Fill Info"
        Me.cmdProcess.UseVisualStyleBackColor = True
        '
        'cmdProcessAll
        '
        Me.cmdProcessAll.Location = New System.Drawing.Point(168, 21)
        Me.cmdProcessAll.Name = "cmdProcessAll"
        Me.cmdProcessAll.Size = New System.Drawing.Size(120, 23)
        Me.cmdProcessAll.TabIndex = 9
        Me.cmdProcessAll.Text = "ProcessAll"
        Me.cmdProcessAll.UseVisualStyleBackColor = True
        '
        'cmdCheckIsilon
        '
        Me.cmdCheckIsilon.Location = New System.Drawing.Point(6, 21)
        Me.cmdCheckIsilon.Name = "cmdCheckIsilon"
        Me.cmdCheckIsilon.Size = New System.Drawing.Size(120, 23)
        Me.cmdCheckIsilon.TabIndex = 10
        Me.cmdCheckIsilon.Text = "Check Isilon"
        Me.cmdCheckIsilon.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdArchiveIsilon)
        Me.GroupBox1.Controls.Add(Me.cmdCheckIsilon)
        Me.GroupBox1.Location = New System.Drawing.Point(442, 20)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(346, 53)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Isilon"
        '
        'cmdArchiveIsilon
        '
        Me.cmdArchiveIsilon.Location = New System.Drawing.Point(166, 21)
        Me.cmdArchiveIsilon.Name = "cmdArchiveIsilon"
        Me.cmdArchiveIsilon.Size = New System.Drawing.Size(120, 23)
        Me.cmdArchiveIsilon.TabIndex = 11
        Me.cmdArchiveIsilon.Text = "Isilon Archive"
        Me.cmdArchiveIsilon.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperInfo)
        Me.GroupBox2.Controls.Add(Me.cmdDivaExperLocation)
        Me.GroupBox2.Location = New System.Drawing.Point(442, 79)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(346, 52)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Load Table"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.togMissing)
        Me.GroupBox3.Controls.Add(Me.cmdScan)
        Me.GroupBox3.Controls.Add(Me.cmdProcessAll)
        Me.GroupBox3.Controls.Add(Me.cmdInsert)
        Me.GroupBox3.Location = New System.Drawing.Point(25, 20)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(401, 55)
        Me.GroupBox3.TabIndex = 12
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Controls"
        '
        'togMissing
        '
        Me.togMissing.AutoSize = True
        Me.togMissing.Location = New System.Drawing.Point(294, 21)
        Me.togMissing.Name = "togMissing"
        Me.togMissing.Size = New System.Drawing.Size(77, 21)
        Me.togMissing.TabIndex = 10
        Me.togMissing.Text = "Missing"
        Me.togMissing.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.lstNciUsers)
        Me.GroupBox4.Controls.Add(Me.cmdVerify)
        Me.GroupBox4.Controls.Add(Me.cmdProcess)
        Me.GroupBox4.Location = New System.Drawing.Point(24, 81)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(402, 50)
        Me.GroupBox4.TabIndex = 11
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Exper Info"
        '
        'pbTransfer
        '
        Me.pbTransfer.Location = New System.Drawing.Point(24, 135)
        Me.pbTransfer.Name = "pbTransfer"
        Me.pbTransfer.Size = New System.Drawing.Size(763, 23)
        Me.pbTransfer.TabIndex = 13
        '
        'lstNciUsers
        '
        Me.lstNciUsers.FormattingEnabled = True
        Me.lstNciUsers.Location = New System.Drawing.Point(238, 21)
        Me.lstNciUsers.Name = "lstNciUsers"
        Me.lstNciUsers.Size = New System.Drawing.Size(158, 24)
        Me.lstNciUsers.TabIndex = 9
        '
        'frmIsilonTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(799, 429)
        Me.Controls.Add(Me.pbTransfer)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lstExperiments)
        Me.Controls.Add(Me.txtStatus)
        Me.Name = "frmIsilonTest"
        Me.Text = "Isilon Test"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdScan As Windows.Forms.Button
    Friend WithEvents txtStatus As Windows.Forms.TextBox
    Friend WithEvents lstExperiments As Windows.Forms.ListBox
    Friend WithEvents cmdDivaExperInfo As Windows.Forms.Button
    Friend WithEvents cmdDivaExperLocation As Windows.Forms.Button
    Friend WithEvents cmdInsert As Windows.Forms.Button
    Friend WithEvents cmdVerify As Windows.Forms.Button
    Friend WithEvents cmdProcess As Windows.Forms.Button
    Friend WithEvents cmdProcessAll As Windows.Forms.Button
    Friend WithEvents cmdCheckIsilon As Windows.Forms.Button
    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents cmdArchiveIsilon As Windows.Forms.Button
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As Windows.Forms.GroupBox
    Friend WithEvents pbTransfer As Windows.Forms.ProgressBar
    Friend WithEvents togMissing As Windows.Forms.CheckBox
    Friend WithEvents lstNciUsers As Windows.Forms.ComboBox
End Class
