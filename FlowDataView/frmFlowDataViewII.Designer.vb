<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFlowDataViewII
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.togContour = New System.Windows.Forms.CheckBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.TrackBarDots = New System.Windows.Forms.TrackBar()
        Me.togPoly = New System.Windows.Forms.CheckBox()
        Me.cmdSaveGate = New System.Windows.Forms.Button()
        Me.cmdExpand = New System.Windows.Forms.Button()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.txtHeaderVal = New System.Windows.Forms.TextBox()
        Me.lstHeader = New System.Windows.Forms.ComboBox()
        Me.cmdGateContract = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.fbdRuns = New System.Windows.Forms.FolderBrowserDialog()
        Me.lstParY = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.txtPercent = New System.Windows.Forms.TextBox()
        Me.txtYMax = New System.Windows.Forms.TextBox()
        Me.txtXMax = New System.Windows.Forms.TextBox()
        Me.txtYMin = New System.Windows.Forms.TextBox()
        Me.txtXMin = New System.Windows.Forms.TextBox()
        Me.lstParX = New System.Windows.Forms.ComboBox()
        Me.lstFcsFiles = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.txtDataPath = New System.Windows.Forms.TextBox()
        Me.gbPlotArea = New System.Windows.Forms.GroupBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.cmdBrowse = New System.Windows.Forms.Button()
        Me.txtExportName = New System.Windows.Forms.TextBox()
        Me.txtExportPath = New System.Windows.Forms.TextBox()
        Me.cmdExport = New System.Windows.Forms.Button()
        Me.lstFormats = New System.Windows.Forms.ComboBox()
        Me.fbdExport = New System.Windows.Forms.FolderBrowserDialog()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.TrackBarDots, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.togContour)
        Me.GroupBox6.Controls.Add(Me.GroupBox4)
        Me.GroupBox6.Location = New System.Drawing.Point(547, 308)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(191, 123)
        Me.GroupBox6.TabIndex = 24
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Display"
        '
        'togContour
        '
        Me.togContour.AutoSize = True
        Me.togContour.Location = New System.Drawing.Point(12, 99)
        Me.togContour.Name = "togContour"
        Me.togContour.Size = New System.Drawing.Size(63, 17)
        Me.togContour.TabIndex = 12
        Me.togContour.Text = "Contour"
        Me.togContour.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.TrackBarDots)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 19)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(179, 73)
        Me.GroupBox4.TabIndex = 11
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Dots Displayed"
        '
        'TrackBarDots
        '
        Me.TrackBarDots.Location = New System.Drawing.Point(6, 19)
        Me.TrackBarDots.Maximum = 100
        Me.TrackBarDots.Minimum = 1
        Me.TrackBarDots.Name = "TrackBarDots"
        Me.TrackBarDots.Size = New System.Drawing.Size(167, 45)
        Me.TrackBarDots.TabIndex = 10
        Me.TrackBarDots.Value = 10
        '
        'togPoly
        '
        Me.togPoly.AutoSize = True
        Me.togPoly.Location = New System.Drawing.Point(6, 155)
        Me.togPoly.Name = "togPoly"
        Me.togPoly.Size = New System.Drawing.Size(64, 17)
        Me.togPoly.TabIndex = 9
        Me.togPoly.Text = "Polygon"
        Me.togPoly.UseVisualStyleBackColor = True
        '
        'cmdSaveGate
        '
        Me.cmdSaveGate.Location = New System.Drawing.Point(95, 151)
        Me.cmdSaveGate.Name = "cmdSaveGate"
        Me.cmdSaveGate.Size = New System.Drawing.Size(75, 23)
        Me.cmdSaveGate.TabIndex = 11
        Me.cmdSaveGate.Text = "Save"
        Me.cmdSaveGate.UseVisualStyleBackColor = True
        '
        'cmdExpand
        '
        Me.cmdExpand.Location = New System.Drawing.Point(6, 95)
        Me.cmdExpand.Name = "cmdExpand"
        Me.cmdExpand.Size = New System.Drawing.Size(75, 23)
        Me.cmdExpand.TabIndex = 14
        Me.cmdExpand.Text = "Expand"
        Me.cmdExpand.UseVisualStyleBackColor = True
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.Location = New System.Drawing.Point(547, 90)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(191, 212)
        Me.ListBox1.TabIndex = 23
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(6, 126)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(172, 20)
        Me.txtName.TabIndex = 16
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.txtHeaderVal)
        Me.GroupBox5.Controls.Add(Me.lstHeader)
        Me.GroupBox5.Location = New System.Drawing.Point(12, 411)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(244, 61)
        Me.GroupBox5.TabIndex = 22
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Header"
        '
        'txtHeaderVal
        '
        Me.txtHeaderVal.Location = New System.Drawing.Point(114, 20)
        Me.txtHeaderVal.Name = "txtHeaderVal"
        Me.txtHeaderVal.Size = New System.Drawing.Size(124, 20)
        Me.txtHeaderVal.TabIndex = 14
        '
        'lstHeader
        '
        Me.lstHeader.FormattingEnabled = True
        Me.lstHeader.Location = New System.Drawing.Point(8, 19)
        Me.lstHeader.Name = "lstHeader"
        Me.lstHeader.Size = New System.Drawing.Size(100, 21)
        Me.lstHeader.TabIndex = 13
        '
        'cmdGateContract
        '
        Me.cmdGateContract.Location = New System.Drawing.Point(95, 95)
        Me.cmdGateContract.Name = "cmdGateContract"
        Me.cmdGateContract.Size = New System.Drawing.Size(75, 23)
        Me.cmdGateContract.TabIndex = 15
        Me.cmdGateContract.Text = "Contract"
        Me.cmdGateContract.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(673, 474)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(65, 19)
        Me.cmdClose.TabIndex = 15
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstParY
        '
        Me.lstParY.FormattingEnabled = True
        Me.lstParY.Location = New System.Drawing.Point(6, 55)
        Me.lstParY.Name = "lstParY"
        Me.lstParY.Size = New System.Drawing.Size(173, 21)
        Me.lstParY.TabIndex = 8
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.togPoly)
        Me.GroupBox3.Controls.Add(Me.txtName)
        Me.GroupBox3.Controls.Add(Me.cmdSaveGate)
        Me.GroupBox3.Controls.Add(Me.cmdGateContract)
        Me.GroupBox3.Controls.Add(Me.cmdExpand)
        Me.GroupBox3.Controls.Add(Me.cmdClear)
        Me.GroupBox3.Controls.Add(Me.txtPercent)
        Me.GroupBox3.Controls.Add(Me.txtYMax)
        Me.GroupBox3.Controls.Add(Me.txtXMax)
        Me.GroupBox3.Controls.Add(Me.txtYMin)
        Me.GroupBox3.Controls.Add(Me.txtXMin)
        Me.GroupBox3.Location = New System.Drawing.Point(338, 179)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(185, 180)
        Me.GroupBox3.TabIndex = 21
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Gate"
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(6, 66)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(75, 23)
        Me.cmdClear.TabIndex = 13
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'txtPercent
        '
        Me.txtPercent.Location = New System.Drawing.Point(95, 66)
        Me.txtPercent.Name = "txtPercent"
        Me.txtPercent.Size = New System.Drawing.Size(83, 20)
        Me.txtPercent.TabIndex = 12
        '
        'txtYMax
        '
        Me.txtYMax.Location = New System.Drawing.Point(95, 40)
        Me.txtYMax.Name = "txtYMax"
        Me.txtYMax.Size = New System.Drawing.Size(83, 20)
        Me.txtYMax.TabIndex = 11
        '
        'txtXMax
        '
        Me.txtXMax.Location = New System.Drawing.Point(6, 40)
        Me.txtXMax.Name = "txtXMax"
        Me.txtXMax.Size = New System.Drawing.Size(83, 20)
        Me.txtXMax.TabIndex = 10
        '
        'txtYMin
        '
        Me.txtYMin.Location = New System.Drawing.Point(95, 19)
        Me.txtYMin.Name = "txtYMin"
        Me.txtYMin.Size = New System.Drawing.Size(83, 20)
        Me.txtYMin.TabIndex = 9
        '
        'txtXMin
        '
        Me.txtXMin.Location = New System.Drawing.Point(6, 19)
        Me.txtXMin.Name = "txtXMin"
        Me.txtXMin.Size = New System.Drawing.Size(83, 20)
        Me.txtXMin.TabIndex = 8
        '
        'lstParX
        '
        Me.lstParX.FormattingEnabled = True
        Me.lstParX.Location = New System.Drawing.Point(6, 28)
        Me.lstParX.Name = "lstParX"
        Me.lstParX.Size = New System.Drawing.Size(173, 21)
        Me.lstParX.TabIndex = 7
        '
        'lstFcsFiles
        '
        Me.lstFcsFiles.FormattingEnabled = True
        Me.lstFcsFiles.Location = New System.Drawing.Point(12, 59)
        Me.lstFcsFiles.Margin = New System.Windows.Forms.Padding(2)
        Me.lstFcsFiles.Name = "lstFcsFiles"
        Me.lstFcsFiles.Size = New System.Drawing.Size(726, 21)
        Me.lstFcsFiles.TabIndex = 20
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstParY)
        Me.GroupBox2.Controls.Add(Me.lstParX)
        Me.GroupBox2.Location = New System.Drawing.Point(338, 85)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(185, 88)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Parameters"
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(12, 34)
        Me.lstRuns.Margin = New System.Windows.Forms.Padding(2)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(726, 21)
        Me.lstRuns.TabIndex = 17
        '
        'txtDataPath
        '
        Me.txtDataPath.Location = New System.Drawing.Point(12, 12)
        Me.txtDataPath.Margin = New System.Windows.Forms.Padding(2)
        Me.txtDataPath.Name = "txtDataPath"
        Me.txtDataPath.Size = New System.Drawing.Size(726, 20)
        Me.txtDataPath.TabIndex = 16
        '
        'gbPlotArea
        '
        Me.gbPlotArea.Location = New System.Drawing.Point(12, 85)
        Me.gbPlotArea.Name = "gbPlotArea"
        Me.gbPlotArea.Size = New System.Drawing.Size(320, 320)
        Me.gbPlotArea.TabIndex = 18
        Me.gbPlotArea.TabStop = False
        Me.gbPlotArea.Text = "Plot Area"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.cmdBrowse)
        Me.GroupBox7.Controls.Add(Me.txtExportName)
        Me.GroupBox7.Controls.Add(Me.txtExportPath)
        Me.GroupBox7.Controls.Add(Me.cmdExport)
        Me.GroupBox7.Controls.Add(Me.lstFormats)
        Me.GroupBox7.Location = New System.Drawing.Point(271, 411)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(255, 107)
        Me.GroupBox7.TabIndex = 25
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Export"
        '
        'cmdBrowse
        '
        Me.cmdBrowse.Location = New System.Drawing.Point(174, 19)
        Me.cmdBrowse.Name = "cmdBrowse"
        Me.cmdBrowse.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowse.TabIndex = 4
        Me.cmdBrowse.Text = "Browse"
        Me.cmdBrowse.UseVisualStyleBackColor = True
        '
        'txtExportName
        '
        Me.txtExportName.Location = New System.Drawing.Point(6, 75)
        Me.txtExportName.Name = "txtExportName"
        Me.txtExportName.Size = New System.Drawing.Size(243, 20)
        Me.txtExportName.TabIndex = 3
        '
        'txtExportPath
        '
        Me.txtExportPath.Location = New System.Drawing.Point(6, 49)
        Me.txtExportPath.Name = "txtExportPath"
        Me.txtExportPath.Size = New System.Drawing.Size(243, 20)
        Me.txtExportPath.TabIndex = 2
        '
        'cmdExport
        '
        Me.cmdExport.Location = New System.Drawing.Point(6, 20)
        Me.cmdExport.Name = "cmdExport"
        Me.cmdExport.Size = New System.Drawing.Size(75, 23)
        Me.cmdExport.TabIndex = 1
        Me.cmdExport.Text = "Export"
        Me.cmdExport.UseVisualStyleBackColor = True
        '
        'lstFormats
        '
        Me.lstFormats.FormattingEnabled = True
        Me.lstFormats.Location = New System.Drawing.Point(87, 20)
        Me.lstFormats.Name = "lstFormats"
        Me.lstFormats.Size = New System.Drawing.Size(69, 21)
        Me.lstFormats.TabIndex = 0
        '
        'frmFlowDataViewII
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(754, 525)
        Me.Controls.Add(Me.GroupBox7)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.lstFcsFiles)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lstRuns)
        Me.Controls.Add(Me.txtDataPath)
        Me.Controls.Add(Me.gbPlotArea)
        Me.Name = "frmFlowDataViewII"
        Me.Text = "Flow Data View"
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.TrackBarDots, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents togContour As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents TrackBarDots As System.Windows.Forms.TrackBar
    Friend WithEvents togPoly As System.Windows.Forms.CheckBox
    Friend WithEvents cmdSaveGate As System.Windows.Forms.Button
    Friend WithEvents cmdExpand As System.Windows.Forms.Button
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents txtHeaderVal As System.Windows.Forms.TextBox
    Friend WithEvents lstHeader As System.Windows.Forms.ComboBox
    Friend WithEvents cmdGateContract As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents fbdRuns As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents lstParY As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdClear As System.Windows.Forms.Button
    Friend WithEvents txtPercent As System.Windows.Forms.TextBox
    Friend WithEvents txtYMax As System.Windows.Forms.TextBox
    Friend WithEvents txtXMax As System.Windows.Forms.TextBox
    Friend WithEvents txtYMin As System.Windows.Forms.TextBox
    Friend WithEvents txtXMin As System.Windows.Forms.TextBox
    Friend WithEvents lstParX As System.Windows.Forms.ComboBox
    Friend WithEvents lstFcsFiles As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lstRuns As System.Windows.Forms.ComboBox
    Friend WithEvents txtDataPath As System.Windows.Forms.TextBox
    Friend WithEvents gbPlotArea As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdBrowse As System.Windows.Forms.Button
    Friend WithEvents txtExportName As System.Windows.Forms.TextBox
    Friend WithEvents txtExportPath As System.Windows.Forms.TextBox
    Friend WithEvents cmdExport As System.Windows.Forms.Button
    Friend WithEvents lstFormats As System.Windows.Forms.ComboBox
    Friend WithEvents fbdExport As System.Windows.Forms.FolderBrowserDialog

End Class
