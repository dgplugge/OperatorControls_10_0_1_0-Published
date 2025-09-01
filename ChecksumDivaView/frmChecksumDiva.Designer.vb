<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChecksumDiva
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
        Me.Tables = New System.Windows.Forms.GroupBox()
        Me.lstChecksums = New System.Windows.Forms.ListBox()
        Me.lstTables = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lstCompChecksum = New System.Windows.Forms.ListBox()
        Me.lstCompTables = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstMatches = New System.Windows.Forms.ListBox()
        Me.Tables.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Tables
        '
        Me.Tables.Controls.Add(Me.lstChecksums)
        Me.Tables.Controls.Add(Me.lstTables)
        Me.Tables.Location = New System.Drawing.Point(12, 12)
        Me.Tables.Name = "Tables"
        Me.Tables.Size = New System.Drawing.Size(459, 232)
        Me.Tables.TabIndex = 0
        Me.Tables.TabStop = False
        Me.Tables.Text = "Tables"
        '
        'lstChecksums
        '
        Me.lstChecksums.FormattingEnabled = True
        Me.lstChecksums.Location = New System.Drawing.Point(6, 46)
        Me.lstChecksums.Name = "lstChecksums"
        Me.lstChecksums.Size = New System.Drawing.Size(447, 173)
        Me.lstChecksums.TabIndex = 1
        '
        'lstTables
        '
        Me.lstTables.FormattingEnabled = True
        Me.lstTables.Location = New System.Drawing.Point(6, 19)
        Me.lstTables.Name = "lstTables"
        Me.lstTables.Size = New System.Drawing.Size(447, 21)
        Me.lstTables.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(861, 493)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 250)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(459, 20)
        Me.txtStatus.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstCompChecksum)
        Me.GroupBox1.Controls.Add(Me.lstCompTables)
        Me.GroupBox1.Location = New System.Drawing.Point(477, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(459, 232)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Comparison"
        '
        'lstCompChecksum
        '
        Me.lstCompChecksum.FormattingEnabled = True
        Me.lstCompChecksum.Location = New System.Drawing.Point(6, 46)
        Me.lstCompChecksum.Name = "lstCompChecksum"
        Me.lstCompChecksum.Size = New System.Drawing.Size(447, 173)
        Me.lstCompChecksum.TabIndex = 1
        '
        'lstCompTables
        '
        Me.lstCompTables.FormattingEnabled = True
        Me.lstCompTables.Location = New System.Drawing.Point(6, 19)
        Me.lstCompTables.Name = "lstCompTables"
        Me.lstCompTables.Size = New System.Drawing.Size(447, 21)
        Me.lstCompTables.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstMatches)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 287)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(924, 200)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Match"
        '
        'lstMatches
        '
        Me.lstMatches.FormattingEnabled = True
        Me.lstMatches.Location = New System.Drawing.Point(6, 19)
        Me.lstMatches.Name = "lstMatches"
        Me.lstMatches.Size = New System.Drawing.Size(912, 173)
        Me.lstMatches.TabIndex = 0
        '
        'frmChecksumDiva
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(944, 528)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.Tables)
        Me.Name = "frmChecksumDiva"
        Me.Text = "Checksum Diva"
        Me.Tables.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Tables As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstTables As ComboBox
    Friend WithEvents lstChecksums As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstCompChecksum As ListBox
    Friend WithEvents lstCompTables As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstMatches As ListBox
End Class
