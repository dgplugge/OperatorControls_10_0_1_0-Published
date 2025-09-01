<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProtocolEditor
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
        Me.cmdExtract = New System.Windows.Forms.Button()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.cmdDelete = New System.Windows.Forms.Button()
        Me.cmdEdit = New System.Windows.Forms.Button()
        Me.cmdNew = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.txtProtocolName = New System.Windows.Forms.TextBox()
        Me.cmdPrint = New System.Windows.Forms.Button()
        Me.lstProtocols = New System.Windows.Forms.ComboBox()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdImport = New System.Windows.Forms.Button()
        Me.cmdRestore = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvProtocol = New System.Windows.Forms.DataGridView()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvProtocol, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmdExtract
        '
        Me.cmdExtract.Location = New System.Drawing.Point(6, 46)
        Me.cmdExtract.Name = "cmdExtract"
        Me.cmdExtract.Size = New System.Drawing.Size(114, 23)
        Me.cmdExtract.TabIndex = 11
        Me.cmdExtract.Text = "Extract"
        Me.cmdExtract.UseVisualStyleBackColor = True
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(6, 19)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(319, 21)
        Me.lstRuns.TabIndex = 13
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(183, 77)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(114, 23)
        Me.cmdDelete.TabIndex = 12
        Me.cmdDelete.Text = "Delete"
        Me.cmdDelete.UseVisualStyleBackColor = True
        '
        'cmdEdit
        '
        Me.cmdEdit.Location = New System.Drawing.Point(183, 48)
        Me.cmdEdit.Name = "cmdEdit"
        Me.cmdEdit.Size = New System.Drawing.Size(114, 23)
        Me.cmdEdit.TabIndex = 11
        Me.cmdEdit.Text = "Edit"
        Me.cmdEdit.UseVisualStyleBackColor = True
        '
        'cmdNew
        '
        Me.cmdNew.Location = New System.Drawing.Point(302, 48)
        Me.cmdNew.Name = "cmdNew"
        Me.cmdNew.Size = New System.Drawing.Size(114, 23)
        Me.cmdNew.TabIndex = 10
        Me.cmdNew.Text = "New"
        Me.cmdNew.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdDelete)
        Me.GroupBox2.Controls.Add(Me.cmdEdit)
        Me.GroupBox2.Controls.Add(Me.cmdNew)
        Me.GroupBox2.Controls.Add(Me.cmdSave)
        Me.GroupBox2.Controls.Add(Me.txtProtocolName)
        Me.GroupBox2.Controls.Add(Me.cmdPrint)
        Me.GroupBox2.Controls.Add(Me.lstProtocols)
        Me.GroupBox2.Controls.Add(Me.lstUsers)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(423, 113)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Server Protocols"
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(183, 19)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(113, 23)
        Me.cmdSave.TabIndex = 8
        Me.cmdSave.Text = "Save >>"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'txtProtocolName
        '
        Me.txtProtocolName.Location = New System.Drawing.Point(302, 19)
        Me.txtProtocolName.Name = "txtProtocolName"
        Me.txtProtocolName.Size = New System.Drawing.Size(114, 20)
        Me.txtProtocolName.TabIndex = 7
        '
        'cmdPrint
        '
        Me.cmdPrint.Location = New System.Drawing.Point(302, 77)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(114, 23)
        Me.cmdPrint.TabIndex = 9
        Me.cmdPrint.Text = "Print"
        Me.cmdPrint.UseVisualStyleBackColor = True
        '
        'lstProtocols
        '
        Me.lstProtocols.FormattingEnabled = True
        Me.lstProtocols.Location = New System.Drawing.Point(6, 46)
        Me.lstProtocols.Name = "lstProtocols"
        Me.lstProtocols.Size = New System.Drawing.Size(170, 21)
        Me.lstProtocols.TabIndex = 6
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(6, 19)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(170, 21)
        Me.lstUsers.TabIndex = 4
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdImport)
        Me.GroupBox1.Controls.Add(Me.cmdRestore)
        Me.GroupBox1.Location = New System.Drawing.Point(441, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(134, 82)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Excel and Word"
        '
        'cmdImport
        '
        Me.cmdImport.Location = New System.Drawing.Point(6, 19)
        Me.cmdImport.Name = "cmdImport"
        Me.cmdImport.Size = New System.Drawing.Size(114, 23)
        Me.cmdImport.TabIndex = 3
        Me.cmdImport.Text = "Import"
        Me.cmdImport.UseVisualStyleBackColor = True
        '
        'cmdRestore
        '
        Me.cmdRestore.Location = New System.Drawing.Point(6, 48)
        Me.cmdRestore.Name = "cmdRestore"
        Me.cmdRestore.Size = New System.Drawing.Size(114, 23)
        Me.cmdRestore.TabIndex = 2
        Me.cmdRestore.Text = "Restore"
        Me.cmdRestore.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdExtract)
        Me.GroupBox3.Controls.Add(Me.lstRuns)
        Me.GroupBox3.Location = New System.Drawing.Point(581, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(333, 80)
        Me.GroupBox3.TabIndex = 16
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Runs"
        '
        'dgvProtocol
        '
        Me.dgvProtocol.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvProtocol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProtocol.Location = New System.Drawing.Point(12, 131)
        Me.dgvProtocol.Name = "dgvProtocol"
        Me.dgvProtocol.Size = New System.Drawing.Size(902, 516)
        Me.dgvProtocol.TabIndex = 13
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'frmProtocolEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(925, 659)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.dgvProtocol)
        Me.Name = "frmProtocolEditor"
        Me.Text = "Protocol Editor"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvProtocol, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cmdExtract As Windows.Forms.Button
    Friend WithEvents lstRuns As Windows.Forms.ComboBox
    Friend WithEvents cmdDelete As Windows.Forms.Button
    Friend WithEvents cmdEdit As Windows.Forms.Button
    Friend WithEvents cmdNew As Windows.Forms.Button
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents cmdSave As Windows.Forms.Button
    Friend WithEvents txtProtocolName As Windows.Forms.TextBox
    Friend WithEvents cmdPrint As Windows.Forms.Button
    Friend WithEvents lstProtocols As Windows.Forms.ComboBox
    Friend WithEvents lstUsers As Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents cmdImport As Windows.Forms.Button
    Friend WithEvents cmdRestore As Windows.Forms.Button
    Friend WithEvents GroupBox3 As Windows.Forms.GroupBox
    Public WithEvents dgvProtocol As Windows.Forms.DataGridView
    Friend WithEvents OpenFileDialog1 As Windows.Forms.OpenFileDialog
End Class
