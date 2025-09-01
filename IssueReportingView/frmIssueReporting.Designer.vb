<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIssueReporting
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
        Me.txtIssueDesc = New System.Windows.Forms.TextBox()
        Me.lstTitles = New System.Windows.Forms.ComboBox()
        Me.gbReport = New System.Windows.Forms.GroupBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.txtLabel = New System.Windows.Forms.TextBox()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        Me.txtNewDesc = New System.Windows.Forms.TextBox()
        Me.cmdNew = New System.Windows.Forms.Button()
        Me.lstSelectTitles = New System.Windows.Forms.ComboBox()
        Me.txtNewTitle = New System.Windows.Forms.TextBox()
        Me.lstInitiator = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.gbReport.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtIssueDesc)
        Me.GroupBox1.Controls.Add(Me.lstTitles)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(653, 206)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Report List"
        '
        'txtIssueDesc
        '
        Me.txtIssueDesc.Location = New System.Drawing.Point(6, 46)
        Me.txtIssueDesc.Multiline = True
        Me.txtIssueDesc.Name = "txtIssueDesc"
        Me.txtIssueDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtIssueDesc.Size = New System.Drawing.Size(641, 154)
        Me.txtIssueDesc.TabIndex = 4
        '
        'lstTitles
        '
        Me.lstTitles.FormattingEnabled = True
        Me.lstTitles.Location = New System.Drawing.Point(6, 19)
        Me.lstTitles.Name = "lstTitles"
        Me.lstTitles.Size = New System.Drawing.Size(321, 21)
        Me.lstTitles.TabIndex = 3
        '
        'gbReport
        '
        Me.gbReport.Controls.Add(Me.GroupBox3)
        Me.gbReport.Controls.Add(Me.GroupBox2)
        Me.gbReport.Controls.Add(Me.txtLabel)
        Me.gbReport.Controls.Add(Me.cmdUpdate)
        Me.gbReport.Controls.Add(Me.cmdNew)
        Me.gbReport.Controls.Add(Me.lstSelectTitles)
        Me.gbReport.Location = New System.Drawing.Point(11, 255)
        Me.gbReport.Name = "gbReport"
        Me.gbReport.Size = New System.Drawing.Size(653, 245)
        Me.gbReport.TabIndex = 1
        Me.gbReport.TabStop = False
        Me.gbReport.Text = "Report"
        '
        'TextBox1
        '
        Me.TextBox1.Enabled = False
        Me.TextBox1.Location = New System.Drawing.Point(333, 19)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(167, 20)
        Me.TextBox1.TabIndex = 8
        Me.TextBox1.Text = "<-- Title New Issue"
        '
        'txtLabel
        '
        Me.txtLabel.Enabled = False
        Me.txtLabel.Location = New System.Drawing.Point(335, 17)
        Me.txtLabel.Name = "txtLabel"
        Me.txtLabel.Size = New System.Drawing.Size(167, 20)
        Me.txtLabel.TabIndex = 7
        Me.txtLabel.Text = "<-- Select Issue to Update"
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Location = New System.Drawing.Point(537, 15)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(111, 23)
        Me.cmdUpdate.TabIndex = 6
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'txtNewDesc
        '
        Me.txtNewDesc.Location = New System.Drawing.Point(6, 19)
        Me.txtNewDesc.Multiline = True
        Me.txtNewDesc.Name = "txtNewDesc"
        Me.txtNewDesc.Size = New System.Drawing.Size(629, 120)
        Me.txtNewDesc.TabIndex = 5
        '
        'cmdNew
        '
        Me.cmdNew.Location = New System.Drawing.Point(537, 41)
        Me.cmdNew.Name = "cmdNew"
        Me.cmdNew.Size = New System.Drawing.Size(111, 23)
        Me.cmdNew.TabIndex = 2
        Me.cmdNew.Text = "New"
        Me.cmdNew.UseVisualStyleBackColor = True
        '
        'lstSelectTitles
        '
        Me.lstSelectTitles.FormattingEnabled = True
        Me.lstSelectTitles.Location = New System.Drawing.Point(7, 17)
        Me.lstSelectTitles.Name = "lstSelectTitles"
        Me.lstSelectTitles.Size = New System.Drawing.Size(321, 21)
        Me.lstSelectTitles.TabIndex = 0
        '
        'txtNewTitle
        '
        Me.txtNewTitle.Location = New System.Drawing.Point(6, 19)
        Me.txtNewTitle.Name = "txtNewTitle"
        Me.txtNewTitle.Size = New System.Drawing.Size(321, 20)
        Me.txtNewTitle.TabIndex = 1
        '
        'lstInitiator
        '
        Me.lstInitiator.FormattingEnabled = True
        Me.lstInitiator.Location = New System.Drawing.Point(18, 228)
        Me.lstInitiator.Name = "lstInitiator"
        Me.lstInitiator.Size = New System.Drawing.Size(204, 21)
        Me.lstInitiator.TabIndex = 1
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(584, 506)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtNewTitle)
        Me.GroupBox2.Controls.Add(Me.TextBox1)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 44)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(505, 44)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Brief Title"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtNewDesc)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 94)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(641, 145)
        Me.GroupBox3.TabIndex = 8
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Comment"
        '
        'frmIssueReporting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(678, 535)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.gbReport)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lstInitiator)
        Me.Name = "frmIssueReporting"
        Me.Text = "Issue Reporting"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbReport.ResumeLayout(False)
        Me.gbReport.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstTitles As ComboBox
    Friend WithEvents gbReport As GroupBox
    Friend WithEvents cmdNew As Button
    Friend WithEvents lstSelectTitles As ComboBox
    Friend WithEvents txtNewTitle As TextBox
    Friend WithEvents lstInitiator As ComboBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtIssueDesc As TextBox
    Friend WithEvents txtNewDesc As TextBox
    Friend WithEvents cmdUpdate As Button
    Friend WithEvents txtLabel As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
End Class
