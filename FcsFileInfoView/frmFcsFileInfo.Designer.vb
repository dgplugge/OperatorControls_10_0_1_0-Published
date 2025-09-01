<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFcsFileInfo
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
        Me.lstValues = New System.Windows.Forms.ComboBox()
        Me.lstKeywords = New System.Windows.Forms.ComboBox()
        Me.txtEndData = New System.Windows.Forms.TextBox()
        Me.txtBeginData = New System.Windows.Forms.TextBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.txtDataEnd = New System.Windows.Forms.TextBox()
        Me.txtDataStart = New System.Windows.Forms.TextBox()
        Me.txtHeaderEnd = New System.Windows.Forms.TextBox()
        Me.txtHeaderStart = New System.Windows.Forms.TextBox()
        Me.txtVersion = New System.Windows.Forms.TextBox()
        Me.txtPrefix = New System.Windows.Forms.TextBox()
        Me.txtFileSpec = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.lstServerFiles = New System.Windows.Forms.ComboBox()
        Me.lstServerRuns = New System.Windows.Forms.ComboBox()
        Me.lstNihUsers = New System.Windows.Forms.ComboBox()
        Me.lstUniqueServers = New System.Windows.Forms.ComboBox()
        Me.togServer = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lstLocalFiles = New System.Windows.Forms.ComboBox()
        Me.lstLocalRuns = New System.Windows.Forms.ComboBox()
        Me.togLocal = New System.Windows.Forms.RadioButton()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lstNumber = New System.Windows.Forms.TextBox()
        Me.lstHexData = New System.Windows.Forms.TextBox()
        Me.cmdPlot = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstValues)
        Me.GroupBox1.Controls.Add(Me.lstKeywords)
        Me.GroupBox1.Controls.Add(Me.txtEndData)
        Me.GroupBox1.Controls.Add(Me.txtBeginData)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.txtDataEnd)
        Me.GroupBox1.Controls.Add(Me.txtDataStart)
        Me.GroupBox1.Controls.Add(Me.txtHeaderEnd)
        Me.GroupBox1.Controls.Add(Me.txtHeaderStart)
        Me.GroupBox1.Controls.Add(Me.txtVersion)
        Me.GroupBox1.Controls.Add(Me.txtPrefix)
        Me.GroupBox1.Controls.Add(Me.txtFileSpec)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 168)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 161)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Fcs File Info"
        '
        'lstValues
        '
        Me.lstValues.FormattingEnabled = True
        Me.lstValues.Location = New System.Drawing.Point(605, 96)
        Me.lstValues.Name = "lstValues"
        Me.lstValues.Size = New System.Drawing.Size(153, 21)
        Me.lstValues.TabIndex = 11
        '
        'lstKeywords
        '
        Me.lstKeywords.FormattingEnabled = True
        Me.lstKeywords.Location = New System.Drawing.Point(605, 71)
        Me.lstKeywords.Name = "lstKeywords"
        Me.lstKeywords.Size = New System.Drawing.Size(153, 21)
        Me.lstKeywords.TabIndex = 4
        '
        'txtEndData
        '
        Me.txtEndData.Location = New System.Drawing.Point(430, 97)
        Me.txtEndData.Name = "txtEndData"
        Me.txtEndData.Size = New System.Drawing.Size(100, 20)
        Me.txtEndData.TabIndex = 10
        '
        'txtBeginData
        '
        Me.txtBeginData.Location = New System.Drawing.Point(324, 97)
        Me.txtBeginData.Name = "txtBeginData"
        Me.txtBeginData.Size = New System.Drawing.Size(100, 20)
        Me.txtBeginData.TabIndex = 9
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(6, 135)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(764, 20)
        Me.txtStatus.TabIndex = 8
        '
        'txtDataEnd
        '
        Me.txtDataEnd.Location = New System.Drawing.Point(430, 71)
        Me.txtDataEnd.Name = "txtDataEnd"
        Me.txtDataEnd.Size = New System.Drawing.Size(100, 20)
        Me.txtDataEnd.TabIndex = 7
        '
        'txtDataStart
        '
        Me.txtDataStart.Location = New System.Drawing.Point(324, 71)
        Me.txtDataStart.Name = "txtDataStart"
        Me.txtDataStart.Size = New System.Drawing.Size(100, 20)
        Me.txtDataStart.TabIndex = 6
        '
        'txtHeaderEnd
        '
        Me.txtHeaderEnd.Location = New System.Drawing.Point(218, 71)
        Me.txtHeaderEnd.Name = "txtHeaderEnd"
        Me.txtHeaderEnd.Size = New System.Drawing.Size(100, 20)
        Me.txtHeaderEnd.TabIndex = 5
        '
        'txtHeaderStart
        '
        Me.txtHeaderStart.Location = New System.Drawing.Point(112, 71)
        Me.txtHeaderStart.Name = "txtHeaderStart"
        Me.txtHeaderStart.Size = New System.Drawing.Size(100, 20)
        Me.txtHeaderStart.TabIndex = 4
        '
        'txtVersion
        '
        Me.txtVersion.Location = New System.Drawing.Point(6, 71)
        Me.txtVersion.Name = "txtVersion"
        Me.txtVersion.Size = New System.Drawing.Size(100, 20)
        Me.txtVersion.TabIndex = 3
        '
        'txtPrefix
        '
        Me.txtPrefix.Location = New System.Drawing.Point(6, 45)
        Me.txtPrefix.Name = "txtPrefix"
        Me.txtPrefix.Size = New System.Drawing.Size(764, 20)
        Me.txtPrefix.TabIndex = 1
        '
        'txtFileSpec
        '
        Me.txtFileSpec.Location = New System.Drawing.Point(6, 19)
        Me.txtFileSpec.Name = "txtFileSpec"
        Me.txtFileSpec.Size = New System.Drawing.Size(764, 20)
        Me.txtFileSpec.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 415)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(770, 150)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Runs"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.lstServerFiles)
        Me.GroupBox4.Controls.Add(Me.lstServerRuns)
        Me.GroupBox4.Controls.Add(Me.lstNihUsers)
        Me.GroupBox4.Controls.Add(Me.lstUniqueServers)
        Me.GroupBox4.Controls.Add(Me.togServer)
        Me.GroupBox4.Location = New System.Drawing.Point(365, 19)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(399, 125)
        Me.GroupBox4.TabIndex = 1
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Server"
        '
        'lstServerFiles
        '
        Me.lstServerFiles.FormattingEnabled = True
        Me.lstServerFiles.Location = New System.Drawing.Point(6, 96)
        Me.lstServerFiles.Name = "lstServerFiles"
        Me.lstServerFiles.Size = New System.Drawing.Size(387, 21)
        Me.lstServerFiles.TabIndex = 6
        '
        'lstServerRuns
        '
        Me.lstServerRuns.FormattingEnabled = True
        Me.lstServerRuns.Location = New System.Drawing.Point(6, 69)
        Me.lstServerRuns.Name = "lstServerRuns"
        Me.lstServerRuns.Size = New System.Drawing.Size(387, 21)
        Me.lstServerRuns.TabIndex = 6
        '
        'lstNihUsers
        '
        Me.lstNihUsers.FormattingEnabled = True
        Me.lstNihUsers.Location = New System.Drawing.Point(291, 42)
        Me.lstNihUsers.Name = "lstNihUsers"
        Me.lstNihUsers.Size = New System.Drawing.Size(102, 21)
        Me.lstNihUsers.TabIndex = 7
        '
        'lstUniqueServers
        '
        Me.lstUniqueServers.FormattingEnabled = True
        Me.lstUniqueServers.Location = New System.Drawing.Point(6, 42)
        Me.lstUniqueServers.Name = "lstUniqueServers"
        Me.lstUniqueServers.Size = New System.Drawing.Size(279, 21)
        Me.lstUniqueServers.TabIndex = 6
        '
        'togServer
        '
        Me.togServer.AutoSize = True
        Me.togServer.Location = New System.Drawing.Point(8, 19)
        Me.togServer.Name = "togServer"
        Me.togServer.Size = New System.Drawing.Size(56, 17)
        Me.togServer.TabIndex = 1
        Me.togServer.TabStop = True
        Me.togServer.Text = "Server"
        Me.togServer.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lstLocalFiles)
        Me.GroupBox3.Controls.Add(Me.lstLocalRuns)
        Me.GroupBox3.Controls.Add(Me.togLocal)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 19)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(353, 102)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Local"
        '
        'lstLocalFiles
        '
        Me.lstLocalFiles.FormattingEnabled = True
        Me.lstLocalFiles.Location = New System.Drawing.Point(6, 69)
        Me.lstLocalFiles.Name = "lstLocalFiles"
        Me.lstLocalFiles.Size = New System.Drawing.Size(341, 21)
        Me.lstLocalFiles.TabIndex = 5
        '
        'lstLocalRuns
        '
        Me.lstLocalRuns.FormattingEnabled = True
        Me.lstLocalRuns.Location = New System.Drawing.Point(6, 42)
        Me.lstLocalRuns.Name = "lstLocalRuns"
        Me.lstLocalRuns.Size = New System.Drawing.Size(341, 21)
        Me.lstLocalRuns.TabIndex = 4
        '
        'togLocal
        '
        Me.togLocal.AutoSize = True
        Me.togLocal.Location = New System.Drawing.Point(6, 19)
        Me.togLocal.Name = "togLocal"
        Me.togLocal.Size = New System.Drawing.Size(51, 17)
        Me.togLocal.TabIndex = 0
        Me.togLocal.TabStop = True
        Me.togLocal.Text = "Local"
        Me.togLocal.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lstNumber)
        Me.GroupBox5.Controls.Add(Me.lstHexData)
        Me.GroupBox5.Location = New System.Drawing.Point(12, 332)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(695, 106)
        Me.GroupBox5.TabIndex = 4
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Data"
        '
        'lstNumber
        '
        Me.lstNumber.Location = New System.Drawing.Point(350, 14)
        Me.lstNumber.Multiline = True
        Me.lstNumber.Name = "lstNumber"
        Me.lstNumber.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.lstNumber.Size = New System.Drawing.Size(338, 86)
        Me.lstNumber.TabIndex = 6
        '
        'lstHexData
        '
        Me.lstHexData.Location = New System.Drawing.Point(6, 14)
        Me.lstHexData.Multiline = True
        Me.lstHexData.Name = "lstHexData"
        Me.lstHexData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.lstHexData.Size = New System.Drawing.Size(338, 86)
        Me.lstHexData.TabIndex = 5
        '
        'cmdPlot
        '
        Me.cmdPlot.Location = New System.Drawing.Point(713, 335)
        Me.cmdPlot.Name = "cmdPlot"
        Me.cmdPlot.Size = New System.Drawing.Size(75, 23)
        Me.cmdPlot.TabIndex = 5
        Me.cmdPlot.Text = "Plot"
        Me.cmdPlot.UseVisualStyleBackColor = True
        '
        'frmFcsFileInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmdPlot)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmFcsFileInfo"
        Me.Text = "Fcs File Info"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtPrefix As TextBox
    Friend WithEvents txtFileSpec As TextBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtDataEnd As TextBox
    Friend WithEvents txtDataStart As TextBox
    Friend WithEvents txtHeaderEnd As TextBox
    Friend WithEvents txtHeaderStart As TextBox
    Friend WithEvents txtVersion As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents togServer As RadioButton
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents togLocal As RadioButton
    Friend WithEvents lstLocalFiles As ComboBox
    Friend WithEvents lstLocalRuns As ComboBox
    Friend WithEvents lstUniqueServers As ComboBox
    Friend WithEvents lstServerFiles As ComboBox
    Friend WithEvents lstServerRuns As ComboBox
    Friend WithEvents lstNihUsers As ComboBox
    Friend WithEvents txtEndData As TextBox
    Friend WithEvents txtBeginData As TextBox
    Friend WithEvents lstValues As ComboBox
    Friend WithEvents lstKeywords As ComboBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents lstNumber As TextBox
    Friend WithEvents lstHexData As TextBox
    Friend WithEvents cmdPlot As Button
End Class
