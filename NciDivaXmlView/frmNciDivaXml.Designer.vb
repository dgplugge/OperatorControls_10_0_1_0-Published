<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNciDivaXml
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
        Me.lstExper = New System.Windows.Forms.ListBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.txtXmlNCI = New System.Windows.Forms.TextBox()
        Me.cmdSaveXml = New System.Windows.Forms.Button()
        Me.cmdAnalyze = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dgvExperInfo = New System.Windows.Forms.DataGridView()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstNihUsers = New System.Windows.Forms.ComboBox()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.cmdEdit = New System.Windows.Forms.Button()
        Me.cmdAddDeparted = New System.Windows.Forms.Button()
        Me.cmdAssignUser = New System.Windows.Forms.Button()
        Me.cmdLockIn = New System.Windows.Forms.Button()
        Me.txtModXmlNCI = New System.Windows.Forms.TextBox()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvExperInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lstExper
        '
        Me.lstExper.FormattingEnabled = True
        Me.lstExper.Location = New System.Drawing.Point(12, 12)
        Me.lstExper.Name = "lstExper"
        Me.lstExper.Size = New System.Drawing.Size(529, 121)
        Me.lstExper.TabIndex = 0
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 141)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(529, 20)
        Me.txtStatus.TabIndex = 1
        '
        'txtXmlNCI
        '
        Me.txtXmlNCI.Location = New System.Drawing.Point(12, 167)
        Me.txtXmlNCI.Multiline = True
        Me.txtXmlNCI.Name = "txtXmlNCI"
        Me.txtXmlNCI.Size = New System.Drawing.Size(260, 110)
        Me.txtXmlNCI.TabIndex = 8
        '
        'cmdSaveXml
        '
        Me.cmdSaveXml.Location = New System.Drawing.Point(460, 319)
        Me.cmdSaveXml.Name = "cmdSaveXml"
        Me.cmdSaveXml.Size = New System.Drawing.Size(75, 23)
        Me.cmdSaveXml.TabIndex = 9
        Me.cmdSaveXml.Text = "Save"
        Me.cmdSaveXml.UseVisualStyleBackColor = True
        '
        'cmdAnalyze
        '
        Me.cmdAnalyze.Location = New System.Drawing.Point(374, 290)
        Me.cmdAnalyze.Name = "cmdAnalyze"
        Me.cmdAnalyze.Size = New System.Drawing.Size(75, 23)
        Me.cmdAnalyze.TabIndex = 10
        Me.cmdAnalyze.Text = "Analyze"
        Me.cmdAnalyze.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.dgvExperInfo)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 374)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(529, 217)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Exper Info"
        '
        'dgvExperInfo
        '
        Me.dgvExperInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvExperInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvExperInfo.Location = New System.Drawing.Point(6, 17)
        Me.dgvExperInfo.Name = "dgvExperInfo"
        Me.dgvExperInfo.Size = New System.Drawing.Size(517, 192)
        Me.dgvExperInfo.TabIndex = 1
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(460, 597)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 12
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstNihUsers
        '
        Me.lstNihUsers.FormattingEnabled = True
        Me.lstNihUsers.Location = New System.Drawing.Point(12, 348)
        Me.lstNihUsers.Name = "lstNihUsers"
        Me.lstNihUsers.Size = New System.Drawing.Size(121, 21)
        Me.lstNihUsers.TabIndex = 13
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(143, 319)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(75, 23)
        Me.cmdClear.TabIndex = 14
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(143, 290)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(75, 23)
        Me.cmdEdit.TabIndex = 15
        Me.cmdEdit.Text = "Edit"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'cmdAddDeparted
        '
        Me.cmdAddDeparted.Location = New System.Drawing.Point(12, 319)
        Me.cmdAddDeparted.Name = "cmdAddDeparted"
        Me.cmdAddDeparted.Size = New System.Drawing.Size(121, 23)
        Me.cmdAddDeparted.TabIndex = 16
        Me.cmdAddDeparted.Text = "Add Departed"
        Me.cmdAddDeparted.UseVisualStyleBackColor = True
        '
        'cmdAssignUser
        '
        Me.cmdAssignUser.Location = New System.Drawing.Point(12, 290)
        Me.cmdAssignUser.Name = "cmdAssignUser"
        Me.cmdAssignUser.Size = New System.Drawing.Size(121, 23)
        Me.cmdAssignUser.TabIndex = 17
        Me.cmdAssignUser.Text = "Assign User"
        Me.cmdAssignUser.UseVisualStyleBackColor = True
        '
        'cmdLockIn
        '
        Me.cmdLockIn.Location = New System.Drawing.Point(374, 319)
        Me.cmdLockIn.Name = "cmdLockIn"
        Me.cmdLockIn.Size = New System.Drawing.Size(75, 23)
        Me.cmdLockIn.TabIndex = 18
        Me.cmdLockIn.Text = "Lock In"
        Me.cmdLockIn.UseVisualStyleBackColor = True
        '
        'txtModXmlNCI
        '
        Me.txtModXmlNCI.Location = New System.Drawing.Point(281, 167)
        Me.txtModXmlNCI.Multiline = True
        Me.txtModXmlNCI.Name = "txtModXmlNCI"
        Me.txtModXmlNCI.Size = New System.Drawing.Size(260, 110)
        Me.txtModXmlNCI.TabIndex = 19
        '
        'frmNciDivaXml
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(553, 630)
        Me.Controls.Add(Me.txtModXmlNCI)
        Me.Controls.Add(Me.cmdLockIn)
        Me.Controls.Add(Me.cmdAssignUser)
        Me.Controls.Add(Me.cmdAddDeparted)
        Me.Controls.Add(Me.cmdEdit)
        Me.Controls.Add(Me.cmdClear)
        Me.Controls.Add(Me.lstNihUsers)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdAnalyze)
        Me.Controls.Add(Me.cmdSaveXml)
        Me.Controls.Add(Me.txtXmlNCI)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.lstExper)
        Me.Name = "frmNciDivaXml"
        Me.Text = "Nci Diva Xml"
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvExperInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstExper As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents txtXmlNCI As TextBox
    Friend WithEvents cmdSaveXml As Button
    Friend WithEvents cmdAnalyze As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents dgvExperInfo As DataGridView
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstNihUsers As ComboBox
    Friend WithEvents cmdClear As Button
    Friend WithEvents cmdEdit As Button
    Friend WithEvents cmdAddDeparted As Button
    Friend WithEvents cmdAssignUser As Button
    Friend WithEvents cmdLockIn As Button
    Friend WithEvents txtModXmlNCI As TextBox
End Class
