<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCodeAnalysis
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
        Me.cmdBrowseSol = New System.Windows.Forms.Button()
        Me.txtSolutionRoot = New System.Windows.Forms.TextBox()
        Me.cmdScanSol = New System.Windows.Forms.Button()
        Me.lstSolutions = New System.Windows.Forms.ListBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtProjectRoot = New System.Windows.Forms.TextBox()
        Me.cmdSingleSolution = New System.Windows.Forms.Button()
        Me.lstProjects = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtCurrentSolution = New System.Windows.Forms.TextBox()
        Me.txtCurrentProject = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lstSourceCode = New System.Windows.Forms.ListBox()
        Me.cmdSearchSource = New System.Windows.Forms.Button()
        Me.fbdSolutionRoot = New System.Windows.Forms.FolderBrowserDialog()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdSave)
        Me.GroupBox1.Controls.Add(Me.cmdBrowseSol)
        Me.GroupBox1.Controls.Add(Me.txtSolutionRoot)
        Me.GroupBox1.Controls.Add(Me.cmdScanSol)
        Me.GroupBox1.Controls.Add(Me.lstSolutions)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 31)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(297, 321)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Solutions"
        '
        'cmdAbort
        '
        Me.cmdAbort.Location = New System.Drawing.Point(99, 548)
        Me.cmdAbort.Name = "cmdAbort"
        Me.cmdAbort.Size = New System.Drawing.Size(75, 23)
        Me.cmdAbort.TabIndex = 4
        Me.cmdAbort.Text = "Abort"
        Me.cmdAbort.UseVisualStyleBackColor = True
        '
        'cmdBrowseSol
        '
        Me.cmdBrowseSol.Location = New System.Drawing.Point(6, 289)
        Me.cmdBrowseSol.Name = "cmdBrowseSol"
        Me.cmdBrowseSol.Size = New System.Drawing.Size(75, 23)
        Me.cmdBrowseSol.TabIndex = 3
        Me.cmdBrowseSol.Text = "Browse"
        Me.cmdBrowseSol.UseVisualStyleBackColor = True
        '
        'txtSolutionRoot
        '
        Me.txtSolutionRoot.Location = New System.Drawing.Point(6, 263)
        Me.txtSolutionRoot.Name = "txtSolutionRoot"
        Me.txtSolutionRoot.Size = New System.Drawing.Size(285, 20)
        Me.txtSolutionRoot.TabIndex = 2
        '
        'cmdScanSol
        '
        Me.cmdScanSol.Location = New System.Drawing.Point(168, 290)
        Me.cmdScanSol.Name = "cmdScanSol"
        Me.cmdScanSol.Size = New System.Drawing.Size(123, 23)
        Me.cmdScanSol.TabIndex = 1
        Me.cmdScanSol.Text = "Scan Solutions"
        Me.cmdScanSol.UseVisualStyleBackColor = True
        '
        'lstSolutions
        '
        Me.lstSolutions.FormattingEnabled = True
        Me.lstSolutions.Location = New System.Drawing.Point(6, 19)
        Me.lstSolutions.Name = "lstSolutions"
        Me.lstSolutions.Size = New System.Drawing.Size(285, 238)
        Me.lstSolutions.TabIndex = 0
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 7)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(600, 20)
        Me.txtStatus.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtProjectRoot)
        Me.GroupBox2.Controls.Add(Me.cmdSingleSolution)
        Me.GroupBox2.Controls.Add(Me.lstProjects)
        Me.GroupBox2.Location = New System.Drawing.Point(315, 33)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(297, 319)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Projects"
        '
        'txtProjectRoot
        '
        Me.txtProjectRoot.Location = New System.Drawing.Point(6, 263)
        Me.txtProjectRoot.Name = "txtProjectRoot"
        Me.txtProjectRoot.Size = New System.Drawing.Size(285, 20)
        Me.txtProjectRoot.TabIndex = 2
        '
        'cmdSingleSolution
        '
        Me.cmdSingleSolution.Location = New System.Drawing.Point(142, 290)
        Me.cmdSingleSolution.Name = "cmdSingleSolution"
        Me.cmdSingleSolution.Size = New System.Drawing.Size(149, 23)
        Me.cmdSingleSolution.TabIndex = 1
        Me.cmdSingleSolution.Text = "Scan Projects"
        Me.cmdSingleSolution.UseVisualStyleBackColor = True
        '
        'lstProjects
        '
        Me.lstProjects.FormattingEnabled = True
        Me.lstProjects.Location = New System.Drawing.Point(6, 19)
        Me.lstProjects.Name = "lstProjects"
        Me.lstProjects.Size = New System.Drawing.Size(285, 238)
        Me.lstProjects.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(531, 548)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtCurrentSolution
        '
        Me.txtCurrentSolution.Location = New System.Drawing.Point(12, 358)
        Me.txtCurrentSolution.Name = "txtCurrentSolution"
        Me.txtCurrentSolution.Size = New System.Drawing.Size(600, 20)
        Me.txtCurrentSolution.TabIndex = 4
        '
        'txtCurrentProject
        '
        Me.txtCurrentProject.Location = New System.Drawing.Point(12, 384)
        Me.txtCurrentProject.Name = "txtCurrentProject"
        Me.txtCurrentProject.Size = New System.Drawing.Size(600, 20)
        Me.txtCurrentProject.TabIndex = 5
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.lstSourceCode)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 410)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(600, 132)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Source Code"
        '
        'lstSourceCode
        '
        Me.lstSourceCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstSourceCode.FormattingEnabled = True
        Me.lstSourceCode.Location = New System.Drawing.Point(6, 19)
        Me.lstSourceCode.Name = "lstSourceCode"
        Me.lstSourceCode.Size = New System.Drawing.Size(588, 108)
        Me.lstSourceCode.TabIndex = 5
        '
        'cmdSearchSource
        '
        Me.cmdSearchSource.Location = New System.Drawing.Point(18, 548)
        Me.cmdSearchSource.Name = "cmdSearchSource"
        Me.cmdSearchSource.Size = New System.Drawing.Size(75, 23)
        Me.cmdSearchSource.TabIndex = 7
        Me.cmdSearchSource.Text = "Search Source"
        Me.cmdSearchSource.UseVisualStyleBackColor = True
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(87, 290)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 8
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'frmCodeAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Turquoise
        Me.ClientSize = New System.Drawing.Size(622, 583)
        Me.Controls.Add(Me.cmdAbort)
        Me.Controls.Add(Me.cmdSearchSource)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.txtCurrentProject)
        Me.Controls.Add(Me.txtCurrentSolution)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCodeAnalysis"
        Me.Text = "Code Analysis"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdBrowseSol As Button
    Friend WithEvents txtSolutionRoot As TextBox
    Friend WithEvents cmdScanSol As Button
    Friend WithEvents lstSolutions As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtProjectRoot As TextBox
    Friend WithEvents cmdSingleSolution As Button
    Friend WithEvents lstProjects As ListBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtCurrentSolution As TextBox
    Friend WithEvents txtCurrentProject As TextBox
    Friend WithEvents cmdAbort As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lstSourceCode As ListBox
    Friend WithEvents cmdSearchSource As Button
    Friend WithEvents fbdSolutionRoot As FolderBrowserDialog
    Friend WithEvents cmdSave As Button
End Class
